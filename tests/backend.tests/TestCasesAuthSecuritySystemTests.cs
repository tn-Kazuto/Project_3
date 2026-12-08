using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using backend.Data;
using backend.DTOs;
using backend.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace backend.tests
{
    /// <summary>
    /// Automated test coverage traced to James Thew Test Cases.md:
    /// Auth, Subscription security/boundaries, OWASP Security, Admin & System checks.
    /// </summary>
    public class TestCasesAuthSecuritySystemTests : IClassFixture<CustomWebApplicationFactory>
    {
        private const string TestJwtSigningKey = "test-only-jwt-signing-key-for-jamesthew-backend-suite";
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public TestCasesAuthSecuritySystemTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        private async Task<string> GetAdminTokenAsync()
        {
            var res = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                EmailOrUsername = "james@jamesthew.com",
                Password = "TestOnlyAdminSeedPassword!2026"
            });
            res.EnsureSuccessStatusCode();
            var body = await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
            return body!.Data!.Token;
        }

        private async Task<(string Token, UserDto User, string Email, string Password)> RegisterMemberAsync(
            string prefix,
            string planType = "MONTHLY")
        {
            var unique = Guid.NewGuid().ToString("N")[..8];
            var email = $"{prefix}_{unique}@example.com";
            var password = "MemberPass!2026";
            var res = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
            {
                Username = $"{prefix}_{unique}",
                FullName = $"User {prefix}",
                Email = email,
                Password = password,
                ConfirmPassword = password,
                PlanType = planType,
                CardHolderName = $"Holder {prefix}",
                CardNumber = "4242424242424242",
                ExpiryDate = "12/29",
                Cvv = "789"
            });
            res.EnsureSuccessStatusCode();
            var body = await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
            return (body!.Data!.Token, body.Data.User, email, password);
        }

        // AUTH-03 & AUTH-04: Duplicate email (case-insensitive) & duplicate username rejected cleanly
        [Fact]
        public async Task AUTH_03_04_Register_DuplicateEmail_CaseInsensitive_And_DuplicateUsername_ReturnsConflict()
        {
            var (_, user, email, _) = await RegisterMemberAsync("dupcheck");

            var upperEmailReq = new RegisterRequest
            {
                Username = "other_" + Guid.NewGuid().ToString("N")[..8],
                FullName = "Duplicate Email Attempt",
                Email = email.ToUpperInvariant(),
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                PlanType = "MONTHLY",
                CardHolderName = "Test",
                CardNumber = "4242424242424242",
                ExpiryDate = "12/29",
                Cvv = "123"
            };
            var dupEmailRes = await _client.PostAsJsonAsync("/api/auth/register", upperEmailReq);
            Assert.Equal(HttpStatusCode.Conflict, dupEmailRes.StatusCode);

            var dupUsernameReq = new RegisterRequest
            {
                Username = user.Username.ToUpperInvariant(),
                FullName = "Duplicate Username Attempt",
                Email = $"unique_{Guid.NewGuid():N}@example.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                PlanType = "MONTHLY",
                CardHolderName = "Test",
                CardNumber = "4242424242424242",
                ExpiryDate = "12/29",
                Cvv = "123"
            };
            var dupUserRes = await _client.PostAsJsonAsync("/api/auth/register", dupUsernameReq);
            Assert.Equal(HttpStatusCode.Conflict, dupUserRes.StatusCode);
        }

        // AUTH-17 & AUTH-18: Non-existent user gives same generic 401 message as wrong password; blank fields give 400
        [Fact]
        public async Task AUTH_17_18_Login_NonExistentEmail_Matches_WrongPassword_And_BlankFields_ReturnBadRequest()
        {
            var (_, _, email, _) = await RegisterMemberAsync("loginneg");

            var wrongPassRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                EmailOrUsername = email,
                Password = "WrongPassword!999"
            });
            var nobodyRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                EmailOrUsername = $"nobody_{Guid.NewGuid():N}@example.com",
                Password = "WrongPassword!999"
            });

            Assert.Equal(HttpStatusCode.Unauthorized, wrongPassRes.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, nobodyRes.StatusCode);

            var wrongBody = await wrongPassRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
            var nobodyBody = await nobodyRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
            Assert.Equal(wrongBody!.Message, nobodyBody!.Message);

            var blankRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                EmailOrUsername = "",
                Password = ""
            });
            Assert.Equal(HttpStatusCode.BadRequest, blankRes.StatusCode);
        }

        // AUTH-24 & AUTH-25: Expired token and role-tampered token both rejected with 401
        [Fact]
        public async Task AUTH_24_25_ExpiredOrTamperedJwtToken_IsRejectedWithUnauthorized()
        {
            var (validToken, user, _, _) = await RegisterMemberAsync("jwtsec");

            // AUTH-24: Craft expired token signed with key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestJwtSigningKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiredJwt = new JwtSecurityToken(
                issuer: "JamesThewApi",
                audience: "JamesThewClient",
                claims: new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Role, "MEMBER")
                },
                notBefore: DateTime.UtcNow.AddMinutes(-30),
                expires: DateTime.UtcNow.AddMinutes(-5),
                signingCredentials: creds);
            var expiredString = new JwtSecurityTokenHandler().WriteToken(expiredJwt);

            var expiredReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/profile");
            expiredReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", expiredString);
            var expiredRes = await _client.SendAsync(expiredReq);
            Assert.Equal(HttpStatusCode.Unauthorized, expiredRes.StatusCode);

            // AUTH-25: Tamper role in payload from MEMBER to ADMIN without updating signature
            var parts = validToken.Split('.');
            Assert.Equal(3, parts.Length);
            var payloadJson = Encoding.UTF8.GetString(Base64UrlEncoder.DecodeBytes(parts[1]));
            var tamperedJson = payloadJson.Replace("\"MEMBER\"", "\"ADMIN\"");
            var tamperedPayload = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(tamperedJson));
            var tamperedToken = $"{parts[0]}.{tamperedPayload}.{parts[2]}";

            var tamperedReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/admin");
            tamperedReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tamperedToken);
            var tamperedRes = await _client.SendAsync(tamperedReq);
            Assert.Equal(HttpStatusCode.Unauthorized, tamperedRes.StatusCode);
        }

        // AUTH-30: Updating profile ignores any injected email/role escalation fields
        [Fact]
        public async Task AUTH_30_UpdateProfile_CannotModifyEmailOrEscalateRole()
        {
            var (token, user, email, _) = await RegisterMemberAsync("profsec");

            var req = new HttpRequestMessage(HttpMethod.Put, "/api/users/profile");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            req.Content = JsonContent.Create(new
            {
                fullName = "Updated Chef Name",
                phone = "+1-555-8899",
                email = "hijack@evil.com",
                role = "ADMIN"
            });

            var res = await _client.SendAsync(req);
            res.EnsureSuccessStatusCode();
            var body = await res.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();

            Assert.True(body!.Success);
            Assert.Equal("Updated Chef Name", body.Data!.FullName);
            Assert.Equal(email.ToLowerInvariant(), body.Data.Email);
            Assert.Equal("MEMBER", body.Data.Role);
        }

        // AUTH-32, AUTH-33 & AUTH-34: Change password rejects wrong old password, short new password, and rotates valid password
        [Fact]
        public async Task AUTH_32_33_34_ChangePassword_EnforcesValidationAndRotatesCredentials()
        {
            var (token, _, email, oldPassword) = await RegisterMemberAsync("chgpwd");
            var newPassword = "RotatedPass!2026";

            // AUTH-33: Wrong current password rejected
            var wrongOldReq = new HttpRequestMessage(HttpMethod.Post, "/api/users/change-password");
            wrongOldReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            wrongOldReq.Content = JsonContent.Create(new ChangePasswordRequest
            {
                CurrentPassword = "NotTheCurrentPassword!",
                NewPassword = newPassword,
                ConfirmNewPassword = newPassword
            });
            var wrongOldRes = await _client.SendAsync(wrongOldReq);
            Assert.Equal(HttpStatusCode.BadRequest, wrongOldRes.StatusCode);

            // AUTH-34: Weak/short new password rejected (< 6 chars)
            var weakReq = new HttpRequestMessage(HttpMethod.Post, "/api/users/change-password");
            weakReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            weakReq.Content = JsonContent.Create(new ChangePasswordRequest
            {
                CurrentPassword = oldPassword,
                NewPassword = "abc",
                ConfirmNewPassword = "abc"
            });
            var weakRes = await _client.SendAsync(weakReq);
            Assert.Equal(HttpStatusCode.BadRequest, weakRes.StatusCode);

            // AUTH-32: Valid change succeeds; old password fails and new password logs in
            var okReq = new HttpRequestMessage(HttpMethod.Post, "/api/users/change-password");
            okReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            okReq.Content = JsonContent.Create(new ChangePasswordRequest
            {
                CurrentPassword = oldPassword,
                NewPassword = newPassword,
                ConfirmNewPassword = newPassword
            });
            var okRes = await _client.SendAsync(okReq);
            okRes.EnsureSuccessStatusCode();

            var oldLoginRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                EmailOrUsername = email,
                Password = oldPassword
            });
            Assert.Equal(HttpStatusCode.Unauthorized, oldLoginRes.StatusCode);

            var newLoginRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                EmailOrUsername = email,
                Password = newPassword
            });
            newLoginRes.EnsureSuccessStatusCode();
        }

        // SUB-04, SEC-07 & SEC-08: Never persist full card/CVV; PasswordHash is salted BCrypt; JWT contains valid claims without secrets
        [Fact]
        public async Task SUB_04_SEC_07_08_PasswordsHashedWithSalt_JwtClaimsValid_And_NoCardSecretsStored()
        {
            var (_, user1, _, _) = await RegisterMemberAsync("hash1");
            var (token2, user2, _, _) = await RegisterMemberAsync("hash2");

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var dbUser1 = await db.Users.FirstAsync(u => u.UserId == user1.UserId);
            var dbUser2 = await db.Users.FirstAsync(u => u.UserId == user2.UserId);

            // SEC-07: Distinct salted BCrypt hashes even for identical plaintext password
            Assert.StartsWith("$2", dbUser1.PasswordHash);
            Assert.NotEqual("MemberPass!2026", dbUser1.PasswordHash);
            Assert.NotEqual(dbUser1.PasswordHash, dbUser2.PasswordHash);

            // SEC-08: JWT claims valid, short-lived, and no sensitive fields
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token2);
            Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.NameIdentifier && c.Value == user2.UserId.ToString());
            Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "MEMBER");
            Assert.True(jwt.ValidTo <= DateTime.UtcNow.AddMinutes(60));
            Assert.DoesNotContain(jwt.Claims, c => c.Value.Contains("MemberPass!2026"));

            // SUB-04: Payment records only store PlanType, Amount, PaymentDate, Status — never CardNumber or Cvv
            var paymentProps = typeof(Payment).GetProperties().Select(p => p.Name).ToList();
            Assert.DoesNotContain("CardNumber", paymentProps);
            Assert.DoesNotContain("Cvv", paymentProps);
        }

        // SUB-06, SUB-07 & SUB-10: Expired member logs in, views Free & Profile, blocked on MembersOnly until renewal
        [Fact]
        public async Task SUB_06_07_10_ExpiredMember_AccessRestrictions_And_RenewalFromToday()
        {
            var adminToken = await GetAdminTokenAsync();
            var (token, member, _, _) = await RegisterMemberAsync("expflow");

            // Admin creates a MembersOnly recipe and a Free recipe
            int catId;
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                catId = (await db.Categories.FirstAsync()).CategoryId;
                var dbUser = await db.Users.FirstAsync(u => u.UserId == member.UserId);
                dbUser.SubscriptionEnd = DateTime.UtcNow.AddDays(-2);
                await db.SaveChangesAsync();
            }

            var paidCreate = new HttpRequestMessage(HttpMethod.Post, "/api/recipes");
            paidCreate.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
            paidCreate.Content = JsonContent.Create(new CreateRecipeRequest
            {
                CategoryId = catId,
                Title = "Members Only Truffle Broth " + Guid.NewGuid().ToString("N")[..6],
                Ingredients = "Truffle\nStock",
                CookingProcedure = "1. Simmer.",
                IsFree = false
            });
            var paidRes = await _client.SendAsync(paidCreate);
            paidRes.EnsureSuccessStatusCode();
            var paidRecipeId = (await paidRes.Content.ReadFromJsonAsync<ApiResponse<RecipeDto>>())!.Data!.RecipeId;

            // SUB-07: Expired member still reads Profile
            var profileReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/profile");
            profileReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var profileRes = await _client.SendAsync(profileReq);
            profileRes.EnsureSuccessStatusCode();

            // SUB-06: Expired member blocked with 403 on MembersOnly recipe
            var paidReq = new HttpRequestMessage(HttpMethod.Get, $"/api/recipes/{paidRecipeId}");
            paidReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var blockedRes = await _client.SendAsync(paidReq);
            Assert.Equal(HttpStatusCode.Forbidden, blockedRes.StatusCode);

            // SUB-10: Renew with MONTHLY sets SubscriptionEnd to now + 30 days and immediately unlocks paid recipes
            var renewReq = new HttpRequestMessage(HttpMethod.Post, "/api/users/subscription/renew");
            renewReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            renewReq.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
            renewReq.Content = JsonContent.Create(new RenewSubscriptionRequest
            {
                PlanType = "MONTHLY",
                CardHolderName = "Expired Renewer",
                CardNumber = "4242424242424242",
                ExpiryDate = "12/29",
                Cvv = "123"
            });
            var renewRes = await _client.SendAsync(renewReq);
            renewRes.EnsureSuccessStatusCode();
            var renewedUser = (await renewRes.Content.ReadFromJsonAsync<ApiResponse<UserDto>>())!.Data!;
            Assert.NotNull(renewedUser.SubscriptionEnd);
            Assert.True(renewedUser.SubscriptionEnd!.Value >= DateTime.UtcNow.AddDays(29));

            var unlockedReq = new HttpRequestMessage(HttpMethod.Get, $"/api/recipes/{paidRecipeId}");
            unlockedReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var unlockedRes = await _client.SendAsync(unlockedReq);
            unlockedRes.EnsureSuccessStatusCode();
        }

        // SEC-01 & SEC-02: SQL Injection in login and recipe search
        [Fact]
        public async Task SEC_01_02_SqlInjectionPayloads_DoNotBypassAuthOrCorruptCatalog()
        {
            var sqliLogin = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                EmailOrUsername = "' OR 1=1 --",
                Password = "' OR '1'='1"
            });
            Assert.Equal(HttpStatusCode.Unauthorized, sqliLogin.StatusCode);

            var sqliSearch = await _client.GetAsync("/api/recipes?search=" + Uri.EscapeDataString("'; DROP TABLE Recipes;--"));
            sqliSearch.EnsureSuccessStatusCode();

            // Verify catalog still responds normally afterward
            var followUp = await _client.GetAsync("/api/recipes");
            followUp.EnsureSuccessStatusCode();
        }

        // SEC-03, SEC-04 & ADM-02: Authorization matrix (401 guest / 403 member) and Admin users DTO excludes PasswordHash
        [Fact]
        public async Task SEC_03_04_ADM_02_AdminEndpoints_EnforceRoles_And_NeverExposePasswordHash()
        {
            var adminToken = await GetAdminTokenAsync();
            var (memberToken, _, _, _) = await RegisterMemberAsync("secmat");

            var adminEndpoints = new[]
            {
                (HttpMethod.Get, "/api/users/admin"),
                (HttpMethod.Get, "/api/users/admin/revenue"),
                (HttpMethod.Get, "/api/feedbacks"),
                (HttpMethod.Post, "/api/contests"),
                (HttpMethod.Post, "/api/announcements")
            };

            foreach (var (method, path) in adminEndpoints)
            {
                // Anonymous -> 401
                var anonRes = await _client.SendAsync(new HttpRequestMessage(method, path));
                Assert.Equal(HttpStatusCode.Unauthorized, anonRes.StatusCode);

                // Member -> 403
                var memberReq = new HttpRequestMessage(method, path);
                memberReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
                if (method == HttpMethod.Post)
                {
                    memberReq.Content = JsonContent.Create(new { title = "Unauthorized Probe" });
                }
                var memberRes = await _client.SendAsync(memberReq);
                Assert.Equal(HttpStatusCode.Forbidden, memberRes.StatusCode);
            }

            // ADM-02: Admin user listing never serializes PasswordHash
            var adminReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/admin?page=1&pageSize=10");
            adminReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
            var adminRes = await _client.SendAsync(adminReq);
            adminRes.EnsureSuccessStatusCode();
            var rawJson = await adminRes.Content.ReadAsStringAsync();

            Assert.DoesNotContain("passwordHash", rawJson, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("james@jamesthew.com", rawJson, StringComparison.OrdinalIgnoreCase);
        }

        // SYS-01 & SYS-02: DbInitializer seeds core data cleanly and is idempotent on repeat runs
        [Fact]
        public async Task SYS_01_02_DbInitializer_IsIdempotentAcrossRepeatedInvocations()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("SysSeedTest_" + Guid.NewGuid())
                .Options;

            await using var context = new ApplicationDbContext(options);
            await DbInitializer.InitializeAsync(context, "TestOnlyAdminSeedPassword!2026", "TestOnlyMemberSeedPassword!2026");

            var firstAdminCount = await context.Users.CountAsync(u => u.Role == "ADMIN");
            var firstCategoryCount = await context.Categories.CountAsync();
            var firstFaqCount = await context.Faqs.CountAsync();

            // Re-run seeding (SYS-02)
            await DbInitializer.InitializeAsync(context, "TestOnlyAdminSeedPassword!2026", "TestOnlyMemberSeedPassword!2026");

            Assert.Equal(1, firstAdminCount);
            Assert.Equal(4, firstCategoryCount);
            Assert.Equal(7, firstFaqCount);
            Assert.Equal(firstAdminCount, await context.Users.CountAsync(u => u.Role == "ADMIN"));
            Assert.Equal(firstCategoryCount, await context.Categories.CountAsync());
            Assert.Equal(firstFaqCount, await context.Faqs.CountAsync());
        }
    }
}
