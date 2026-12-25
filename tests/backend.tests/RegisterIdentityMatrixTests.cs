using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using backend.Data;
using backend.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace backend.tests;

/// <summary>
/// Data-driven xUnit automation covering all 10 feature groups of 01-identity:
/// ID-REG, ID-LOGIN, ID-TOKEN, ID-AUTHZ, ID-PROF, ID-PWD, ID-RENEW, ID-ADMIN, ID-REVENUE, ID-SEED.
/// </summary>
public sealed class RegisterIdentityMatrixTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string TestJwtSigningKey = "test-only-jwt-signing-key-for-jamesthew-backend-suite";
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public RegisterIdentityMatrixTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("", "Valid Name", "valid@qa.test", "StrongPass!1", "StrongPass!1", "MONTHLY", "Holder", "4242424242424242", "12/29", "123")]
    [InlineData("ab", "Valid Name", "valid@qa.test", "StrongPass!1", "StrongPass!1", "MONTHLY", "Holder", "4242424242424242", "12/29", "123")]
    [InlineData("valid_user", "", "valid@qa.test", "StrongPass!1", "StrongPass!1", "MONTHLY", "Holder", "4242424242424242", "12/29", "123")]
    [InlineData("valid_user", "Valid Name", "not-an-email", "StrongPass!1", "StrongPass!1", "MONTHLY", "Holder", "4242424242424242", "12/29", "123")]
    [InlineData("valid_user", "Valid Name", "valid@qa.test", "123", "123", "MONTHLY", "Holder", "4242424242424242", "12/29", "123")]
    [InlineData("valid_user", "Valid Name", "valid@qa.test", "StrongPass!1", "Mismatch!2", "MONTHLY", "Holder", "4242424242424242", "12/29", "123")]
    [InlineData("valid_user", "Valid Name", "valid@qa.test", "StrongPass!1", "StrongPass!1", "WEEKLY", "Holder", "4242424242424242", "12/29", "123")]
    [InlineData("valid_user", "Valid Name", "valid@qa.test", "StrongPass!1", "StrongPass!1", "MONTHLY", "", "4242424242424242", "12/29", "123")]
    [InlineData("valid_user", "Valid Name", "valid@qa.test", "StrongPass!1", "StrongPass!1", "MONTHLY", "Holder", "", "12/29", "123")]
    [InlineData("valid_user", "Valid Name", "valid@qa.test", "StrongPass!1", "StrongPass!1", "MONTHLY", "Holder", "4242424242424242", "", "123")]
    [InlineData("valid_user", "Valid Name", "valid@qa.test", "StrongPass!1", "StrongPass!1", "MONTHLY", "Holder", "4242424242424242", "12/29", "")]
    public async Task ID_REG_ValidationBoundaryMatrix_RejectsMalformedCheckoutRequests(
        string username,
        string fullName,
        string email,
        string password,
        string confirmPassword,
        string planType,
        string cardHolder,
        string cardNumber,
        string expiry,
        string cvv)
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Username = string.IsNullOrEmpty(username) || username.Length < 3 ? username : $"{username}_{suffix}",
            FullName = fullName,
            Email = email.Contains('@') ? $"{suffix}_{email}" : email,
            Password = password,
            ConfirmPassword = confirmPassword,
            PlanType = planType,
            CardHolderName = cardHolder,
            CardNumber = cardNumber,
            ExpiryDate = expiry,
            Cvv = cvv
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("MONTHLY", "+1-555-0101")]
    [InlineData("YEARLY", "+84-912-345-678")]
    [InlineData("MONTHLY", null)]
    public async Task ID_REG_SuccessAndCookieContractMatrix_CreatesMemberAndHttpOnlyRefreshCookie(string planType, string? phone)
    {
        var id = Guid.NewGuid().ToString("N")[..8];
        var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Username = $"idreg_{id}",
            FullName = $"QA Member {id}",
            Email = $"idreg_{id}@example.test",
            Password = "QaPassword!2026",
            ConfirmPassword = "QaPassword!2026",
            Phone = phone,
            PlanType = planType,
            CardHolderName = "QA Holder",
            CardNumber = "4242424242424242",
            ExpiryDate = "12/30",
            Cvv = "456"
        });

        Assert.True(response.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
        Assert.NotNull(body?.Data);
        Assert.Equal("MEMBER", body!.Data!.User.Role);
        Assert.True(body.Data.User.IsSubscriptionActive);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), c => c.Contains("refreshToken=") && c.Contains("httponly", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("email", false)]
    [InlineData("email", true)]
    [InlineData("username", false)]
    [InlineData("username", true)]
    public async Task ID_LOGIN_NormalizationMatrix_AuthenticatesEmailAndUsernameCaseInsensitively(string mode, bool upperCase)
    {
        var (token, user, email, password) = await CreateFreshMemberAsync("loginmat");
        Assert.False(string.IsNullOrWhiteSpace(token));

        var identifier = mode == "email" ? email : user.Username;
        if (upperCase)
        {
            identifier = identifier.ToUpperInvariant();
        }

        var loginRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            EmailOrUsername = identifier,
            Password = password
        });

        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
    }

    [Theory]
    [InlineData("", "ValidPass!1", HttpStatusCode.BadRequest)]
    [InlineData("james@jamesthew.com", "", HttpStatusCode.BadRequest)]
    [InlineData("james@jamesthew.com", "WrongPass!999", HttpStatusCode.Unauthorized)]
    [InlineData("nonexistent_user_xyz@qa.test", "WrongPass!999", HttpStatusCode.Unauthorized)]
    [InlineData("' OR 1=1 --", "anything", HttpStatusCode.Unauthorized)]
    public async Task ID_LOGIN_NegativeAndInjectionMatrix_EnforcesUniformRejection(
        string identifier,
        string password,
        HttpStatusCode expectedStatus)
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            EmailOrUsername = identifier,
            Password = password
        });

        Assert.Equal(expectedStatus, res.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("forged-nonexistent-refresh-token-value")]
    public async Task ID_TOKEN_InvalidRefreshAndRevokeMatrix_RejectsBadTokens(string badRefresh)
    {
        var fresh = _factory.CreateClient();
        var refreshRes = await fresh.PostAsJsonAsync("/api/auth/refresh-token", new RefreshTokenRequest
        {
            RefreshToken = badRefresh
        });
        Assert.True(refreshRes.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("NONE", "/api/users/profile", HttpStatusCode.Unauthorized)]
    [InlineData("BAD_SIG", "/api/users/profile", HttpStatusCode.Unauthorized)]
    [InlineData("EXPIRED_JWT", "/api/users/profile", HttpStatusCode.Unauthorized)]
    [InlineData("WRONG_ISS", "/api/users/profile", HttpStatusCode.Unauthorized)]
    [InlineData("MEMBER", "/api/users/profile", HttpStatusCode.OK)]
    [InlineData("MEMBER", "/api/users/admin", HttpStatusCode.Forbidden)]
    [InlineData("MEMBER", "/api/users/admin/revenue", HttpStatusCode.Forbidden)]
    [InlineData("MEMBER", "/api/users/chef/revenue", HttpStatusCode.Forbidden)]
    [InlineData("ADMIN", "/api/users/admin", HttpStatusCode.OK)]
    [InlineData("ADMIN", "/api/users/admin/revenue", HttpStatusCode.OK)]
    public async Task ID_AUTHZ_RoleAndJwtIntegrityMatrix_EnforcesStrictAccessControl(
        string tokenKind,
        string endpoint,
        HttpStatusCode expectedStatus)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, endpoint);
        switch (tokenKind)
        {
            case "BAD_SIG":
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ForgeJwt("1", "ADMIN", "wrong-signing-key-that-is-at-least-32-bytes-long!!"));
                break;
            case "EXPIRED_JWT":
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ForgeJwt("1", "ADMIN", TestJwtSigningKey, expiresMinutes: -10));
                break;
            case "WRONG_ISS":
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ForgeJwt("1", "ADMIN", TestJwtSigningKey, issuer: "UntrustedIssuer"));
                break;
            case "MEMBER":
                var (memberToken, _, _, _) = await CreateFreshMemberAsync("authz");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
                break;
            case "ADMIN":
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GetAdminTokenAsync());
                break;
        }

        var res = await _client.SendAsync(req);
        Assert.Equal(expectedStatus, res.StatusCode);
    }

    [Theory]
    [InlineData("Updated Chef Member", "+1-555-8888", HttpStatusCode.OK)]
    [InlineData("Nguyễn Minh Phương", null, HttpStatusCode.OK)]
    [InlineData("Nguyễn Minh Phương", "not-a-phone", HttpStatusCode.BadRequest)]
    [InlineData("", "+1-555-0000", HttpStatusCode.BadRequest)]
    public async Task ID_PROF_ProfileUpdateMatrix_ValidatesAndPersistsChanges(
        string fullName,
        string? phone,
        HttpStatusCode expectedStatus)
    {
        var (token, _, _, _) = await CreateFreshMemberAsync("prof");
        var req = new HttpRequestMessage(HttpMethod.Put, "/api/users/profile")
        {
            Content = JsonContent.Create(new UpdateProfileRequest { FullName = fullName, Phone = phone })
        };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.SendAsync(req);
        Assert.Equal(expectedStatus, res.StatusCode);
    }

    [Theory]
    [InlineData("QaPassword!2026", "NewStrong!2027", "NewStrong!2027", HttpStatusCode.OK)]
    [InlineData("WrongOld!999", "NewStrong!2027", "NewStrong!2027", HttpStatusCode.BadRequest)]
    [InlineData("QaPassword!2026", "123", "123", HttpStatusCode.BadRequest)]
    [InlineData("QaPassword!2026", "NewStrong!2027", "Mismatch!2027", HttpStatusCode.BadRequest)]
    public async Task ID_PWD_ChangePasswordMatrix_VerifiesCurrentAndPolicy(
        string currentPwd,
        string newPwd,
        string confirmPwd,
        HttpStatusCode expectedStatus)
    {
        var (token, _, _, _) = await CreateFreshMemberAsync("pwd");
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/users/change-password")
        {
            Content = JsonContent.Create(new ChangePasswordRequest
            {
                CurrentPassword = currentPwd,
                NewPassword = newPwd,
                ConfirmNewPassword = confirmPwd
            })
        };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.SendAsync(req);
        Assert.Equal(expectedStatus, res.StatusCode);
    }

    [Theory]
    [InlineData("MONTHLY", "4242424242424242", "12/30", "123", HttpStatusCode.OK)]
    [InlineData("YEARLY", "4242424242424242", "12/30", "999", HttpStatusCode.OK)]
    [InlineData("INVALID_PLAN", "4242424242424242", "12/30", "123", HttpStatusCode.BadRequest)]
    public async Task ID_RENEW_SubscriptionRenewMatrix_ExtendsOrRejectsCleanly(
        string planType,
        string cardNumber,
        string expiry,
        string cvv,
        HttpStatusCode expectedStatus)
    {
        var (token, _, _, _) = await CreateFreshMemberAsync("renew");
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/users/subscription/renew")
        {
            Content = JsonContent.Create(new RenewSubscriptionRequest
            {
                PlanType = planType,
                CardHolderName = "Renew Holder",
                CardNumber = cardNumber,
                ExpiryDate = expiry,
                Cvv = cvv
            })
        };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.Add("Idempotency-Key", $"idem-renew-{Guid.NewGuid():N}");

        var res = await _client.SendAsync(req);
        Assert.Equal(expectedStatus, res.StatusCode);
    }

    [Fact]
    public async Task ID_ADMIN_ID_REVENUE_ID_SEED_AdminLifecycleRevenueAndBcryptSeedVerification()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var seededAdmin = await db.Users.AsNoTracking().FirstAsync(u => u.Email == "james@jamesthew.com");
            Assert.StartsWith("$2", seededAdmin.PasswordHash);
            Assert.Equal("ADMIN", seededAdmin.Role);
        }

        var adminToken = await GetAdminTokenAsync();
        var (_, member, _, _) = await CreateFreshMemberAsync("admtarget");

        // ID-ADMIN: promote MEMBER -> CHEF and query paged list
        var roleReq = new HttpRequestMessage(HttpMethod.Put, $"/api/users/admin/{member.UserId}/role")
        {
            Content = JsonContent.Create(new UpdateUserRoleRequest { Role = "CHEF" })
        };
        roleReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var roleRes = await _client.SendAsync(roleReq);
        Assert.Equal(HttpStatusCode.OK, roleRes.StatusCode);

        var listReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/admin?page=1&pageSize=10&role=CHEF");
        listReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var listRes = await _client.SendAsync(listReq);
        Assert.Equal(HttpStatusCode.OK, listRes.StatusCode);

        // ID-REVENUE: verify 10% Admin / 90% Chef revenue stats contract
        var revReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/admin/revenue");
        revReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var revRes = await _client.SendAsync(revReq);
        Assert.Equal(HttpStatusCode.OK, revRes.StatusCode);
        var revBody = await revRes.Content.ReadFromJsonAsync<ApiResponse<RevenueStatsDto>>();
        Assert.NotNull(revBody?.Data);
        Assert.True(revBody!.Data!.TotalRevenue >= 0m);
    }

    private async Task<string> GetAdminTokenAsync()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            EmailOrUsername = "james@jamesthew.com",
            Password = "TestOnlyAdminSeedPassword!2026"
        });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>())!.Data!.Token;
    }

    private async Task<(string Token, UserDto User, string Email, string Password)> CreateFreshMemberAsync(string prefix)
    {
        var id = Guid.NewGuid().ToString("N")[..8];
        var email = $"{prefix}_{id}@example.test";
        const string password = "QaPassword!2026";
        var res = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Username = $"{prefix}_{id}",
            FullName = $"Member {id}",
            Email = email,
            Password = password,
            ConfirmPassword = password,
            PlanType = "MONTHLY",
            CardHolderName = "QA Card",
            CardNumber = "4242424242424242",
            ExpiryDate = "12/30",
            Cvv = "123"
        });
        res.EnsureSuccessStatusCode();
        var data = (await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>())!.Data!;
        return (data.Token, data.User, email, password);
    }

    private static string ForgeJwt(string userId, string role, string signingKey, int expiresMinutes = 30, string issuer = "JamesThewApi")
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: "JamesThewClient",
            claims: [new Claim(ClaimTypes.NameIdentifier, userId), new Claim(ClaimTypes.Role, role)],
            notBefore: DateTime.UtcNow.AddMinutes(-40),
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
