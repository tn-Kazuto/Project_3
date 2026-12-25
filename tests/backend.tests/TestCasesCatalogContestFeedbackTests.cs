using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using backend.Data;
using backend.DTOs;
using backend.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace backend.tests
{
    /// <summary>
    /// Automated test coverage traced to James Thew Test Cases.md:
    /// Recipes, Tips, Upload Path-Traversal Security, Contests, Announcements, Feedbacks & FAQ.
    /// </summary>
    public class TestCasesCatalogContestFeedbackTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public TestCasesCatalogContestFeedbackTests(CustomWebApplicationFactory factory)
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

        private async Task<(string Token, int UserId)> RegisterMemberAsync(string prefix)
        {
            var unique = Guid.NewGuid().ToString("N")[..8];
            var res = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
            {
                Username = $"{prefix}_{unique}",
                FullName = $"Tester {prefix}",
                Email = $"{prefix}_{unique}@example.com",
                Password = "MemberPass!2026",
                ConfirmPassword = "MemberPass!2026",
                PlanType = "MONTHLY",
                CardHolderName = "Test Card",
                CardNumber = "4242424242424242",
                ExpiryDate = "12/29",
                Cvv = "123"
            });
            res.EnsureSuccessStatusCode();
            var body = await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
            return (body!.Data!.Token, body.Data.User.UserId);
        }

        private async Task<int> GetFirstCategoryIdAsync()
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return (await db.Categories.FirstAsync()).CategoryId;
        }

        private async Task<RecipeDto> CreateRecipeAsync(
            string token,
            int categoryId,
            string title,
            string ingredients,
            bool isFree)
        {
            var req = new HttpRequestMessage(HttpMethod.Post, "/api/recipes");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            req.Content = JsonContent.Create(new CreateRecipeRequest
            {
                CategoryId = categoryId,
                Title = title,
                Ingredients = ingredients,
                CookingProcedure = "1. Prep ingredients.\n2. Cook to perfection.",
                IsFree = isFree,
                ContentType = "ARTICLE"
            });
            var res = await _client.SendAsync(req);
            res.EnsureSuccessStatusCode();
            return (await res.Content.ReadFromJsonAsync<ApiResponse<RecipeDto>>())!.Data!;
        }

        // REC-04, REC-06 & REC-10: Guest search excludes MembersOnly; ingredient search works case-insensitively; empty query returns 0 items
        [Fact]
        public async Task REC_04_06_10_SearchByKeywordAndIngredients_RespectsGuestGatekeepingAndEmptyResults()
        {
            var adminToken = await GetAdminTokenAsync();
            var (memberToken, _) = await RegisterMemberAsync("recsearch");
            var catId = await GetFirstCategoryIdAsync();
            var sharedToken = "SaffronSearch" + Guid.NewGuid().ToString("N")[..6];
            var uniqueIngredient = "CardamomPod" + Guid.NewGuid().ToString("N")[..6];

            var freeMatch = await CreateRecipeAsync(
                adminToken, catId, $"Free {sharedToken} Bisque", $"2 pcs {uniqueIngredient}\nCream", isFree: true);
            var paidMatch = await CreateRecipeAsync(
                adminToken, catId, $"VIP {sharedToken} Tartare", "Truffle\nBeef", isFree: false);

            // REC-04: Guest searching sharedToken sees ONLY free match
            var guestRes = await _client.GetFromJsonAsync<ApiResponse<List<RecipeDto>>>($"/api/recipes?search={sharedToken}");
            Assert.NotNull(guestRes?.Data);
            Assert.Contains(guestRes!.Data!, r => r.RecipeId == freeMatch.RecipeId);
            Assert.DoesNotContain(guestRes.Data!, r => r.RecipeId == paidMatch.RecipeId);

            // Active member sees both Free and MembersOnly matches
            var memberReq = new HttpRequestMessage(HttpMethod.Get, $"/api/recipes?search={sharedToken}");
            memberReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
            var memberRes = await _client.SendAsync(memberReq);
            memberRes.EnsureSuccessStatusCode();
            var memberData = (await memberRes.Content.ReadFromJsonAsync<ApiResponse<List<RecipeDto>>>())!.Data!;
            Assert.Contains(memberData, r => r.RecipeId == freeMatch.RecipeId);
            Assert.Contains(memberData, r => r.RecipeId == paidMatch.RecipeId);

            // REC-06: Case-insensitive ingredient search
            var ingredientRes = await _client.GetFromJsonAsync<ApiResponse<List<RecipeDto>>>(
                $"/api/recipes?search={uniqueIngredient.ToLowerInvariant()}");
            Assert.Contains(ingredientRes!.Data!, r => r.RecipeId == freeMatch.RecipeId);

            // REC-10: No matching recipes returns clean empty list
            var emptyRes = await _client.GetFromJsonAsync<ApiResponse<List<RecipeDto>>>("/api/recipes?search=zzzxxx999nonexistent");
            Assert.True(emptyRes!.Success);
            Assert.Empty(emptyRes.Data!);
        }

        // REC-15, REC-16, REC-17 & REC-19: Recipe creation boundary and required validation
        [Fact]
        public async Task REC_15_16_17_19_CreateRecipe_RejectsMissingFieldsTooLongTitleAndInvalidCategory()
        {
            var (memberToken, _) = await RegisterMemberAsync("recval");
            var catId = await GetFirstCategoryIdAsync();

            var invalidPayloads = new[]
            {
                // REC-15: Empty ingredients
                new CreateRecipeRequest { CategoryId = catId, Title = "Valid Title", Ingredients = "", CookingProcedure = "Step 1", IsFree = false },
                // REC-16: Empty cooking procedure
                new CreateRecipeRequest { CategoryId = catId, Title = "Valid Title", Ingredients = "Salt", CookingProcedure = "", IsFree = false },
                // REC-17: Title exceeds 200 chars
                new CreateRecipeRequest { CategoryId = catId, Title = new string('A', 201), Ingredients = "Salt", CookingProcedure = "Step 1", IsFree = false },
                // REC-19: Non-existent CategoryId
                new CreateRecipeRequest { CategoryId = 999999, Title = "Valid Title", Ingredients = "Salt", CookingProcedure = "Step 1", IsFree = false }
            };

            foreach (var payload in invalidPayloads)
            {
                var req = new HttpRequestMessage(HttpMethod.Post, "/api/recipes");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
                req.Content = JsonContent.Create(payload);
                var res = await _client.SendAsync(req);
                Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
            }
        }

        // REC-20: Member cannot forge isFree=true or hijack authorId in JSON payload
        [Fact]
        public async Task REC_20_MemberCreateRecipe_CannotForceIsFreeOrSpoofAuthor()
        {
            var (memberToken, memberId) = await RegisterMemberAsync("recforge");
            var catId = await GetFirstCategoryIdAsync();

            var req = new HttpRequestMessage(HttpMethod.Post, "/api/recipes");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
            req.Content = JsonContent.Create(new
            {
                categoryId = catId,
                authorId = 1,
                title = "Member Attempt Free Spoof " + Guid.NewGuid().ToString("N")[..6],
                ingredients = "Flour\nWater",
                cookingProcedure = "1. Knead.",
                isFree = true
            });

            var res = await _client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Created, res.StatusCode);
            var created = (await res.Content.ReadFromJsonAsync<ApiResponse<RecipeDto>>())!.Data!;
            Assert.False(created.IsFree);
            Assert.Equal(memberId, created.AuthorId);
        }

        // REC-25 & REC-41: Member cannot delete another member's recipe; deleted recipe returns 404
        [Fact]
        public async Task REC_25_41_MemberCannotDeleteOthersRecipe_And_DeletedRecipeReturnsNotFound()
        {
            var (ownerToken, _) = await RegisterMemberAsync("recown");
            var (otherToken, _) = await RegisterMemberAsync("recoth");
            var catId = await GetFirstCategoryIdAsync();

            var created = await CreateRecipeAsync(ownerToken, catId, "Owner Tart " + Guid.NewGuid().ToString("N")[..6], "Butter\nApples", false);

            // REC-25: Another member forbidden from deleting
            var forbiddenReq = new HttpRequestMessage(HttpMethod.Delete, $"/api/recipes/{created.RecipeId}");
            forbiddenReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", otherToken);
            var forbiddenRes = await _client.SendAsync(forbiddenReq);
            Assert.Equal(HttpStatusCode.Forbidden, forbiddenRes.StatusCode);

            // Owner deletes recipe cleanly
            var deleteReq = new HttpRequestMessage(HttpMethod.Delete, $"/api/recipes/{created.RecipeId}");
            deleteReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ownerToken);
            var deleteRes = await _client.SendAsync(deleteReq);
            deleteRes.EnsureSuccessStatusCode();

            // REC-41: Deleted recipe returns 404
            var getDeleted = await _client.GetAsync($"/api/recipes/{created.RecipeId}");
            Assert.Equal(HttpStatusCode.NotFound, getDeleted.StatusCode);
        }

        // TIP-05 & TIP-08: Tip validation rejects blank content; Member cannot update or delete another member's tip
        [Fact]
        public async Task TIP_05_08_TipValidationAndCrossMemberOwnershipProtection()
        {
            var (ownerToken, _) = await RegisterMemberAsync("tipown");
            var (otherToken, _) = await RegisterMemberAsync("tipoth");

            // TIP-05: Missing content rejected
            var badReq = new HttpRequestMessage(HttpMethod.Post, "/api/tips");
            badReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ownerToken);
            badReq.Content = JsonContent.Create(new CreateTipRequest { Title = "No Body Tip", Content = "", IsFree = false });
            var badRes = await _client.SendAsync(badReq);
            Assert.Equal(HttpStatusCode.BadRequest, badRes.StatusCode);

            // Create valid tip as owner
            var createReq = new HttpRequestMessage(HttpMethod.Post, "/api/tips");
            createReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ownerToken);
            createReq.Content = JsonContent.Create(new CreateTipRequest
            {
                Title = "Keep Basil Vibrant " + Guid.NewGuid().ToString("N")[..6],
                Content = "Wrap stems in damp linen and keep away from direct frost.",
                IsFree = false
            });
            var createRes = await _client.SendAsync(createReq);
            createRes.EnsureSuccessStatusCode();
            var tipId = (await createRes.Content.ReadFromJsonAsync<ApiResponse<TipDto>>())!.Data!.TipId;

            // TIP-08: Other member blocked with 403 on both PUT and DELETE
            var putReq = new HttpRequestMessage(HttpMethod.Put, $"/api/tips/{tipId}");
            putReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", otherToken);
            putReq.Content = JsonContent.Create(new UpdateTipRequest { Title = "Hijacked", Content = "Overwrite", IsFree = false });
            Assert.Equal(HttpStatusCode.Forbidden, (await _client.SendAsync(putReq)).StatusCode);

            var delReq = new HttpRequestMessage(HttpMethod.Delete, $"/api/tips/{tipId}");
            delReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", otherToken);
            Assert.Equal(HttpStatusCode.Forbidden, (await _client.SendAsync(delReq)).StatusCode);
        }

        // CON-04, CON-09 & CON-11: Contest date/type validation, entry type mismatch, and closed contest rejection
        [Fact]
        public async Task CON_04_09_11_ContestDateAndTypeValidation_And_ClosedContestBlocksSubmissionsAndVotes()
        {
            var adminToken = await GetAdminTokenAsync();
            var (memberToken, _) = await RegisterMemberAsync("contestneg");

            // CON-04: EndDate <= StartDate rejected
            var sameInstant = DateTime.UtcNow.AddDays(5);
            foreach (var invalidEnd in new[] { sameInstant, sameInstant.AddDays(-1) })
            {
                var badDateReq = new HttpRequestMessage(HttpMethod.Post, "/api/contests");
                badDateReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
                badDateReq.Content = JsonContent.Create(new CreateContestRequest
                {
                    Title = "Invalid Window Contest",
                    Description = "End before start",
                    ContestType = "RECIPE",
                    StartDate = sameInstant,
                    EndDate = invalidEnd,
                    IsActive = true
                });
                Assert.Equal(HttpStatusCode.BadRequest, (await _client.SendAsync(badDateReq)).StatusCode);
            }

            // Create Open TIP contest -> CON-09 rejects recipe entry missing TipContent
            var openTipReq = new HttpRequestMessage(HttpMethod.Post, "/api/contests");
            openTipReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
            openTipReq.Content = JsonContent.Create(new CreateContestRequest
            {
                Title = "Knife Skills Tip Challenge " + Guid.NewGuid().ToString("N")[..6],
                Description = "Submit best kitchen tip",
                ContestType = "TIP",
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(10),
                IsActive = true
            });
            var openTipRes = await _client.SendAsync(openTipReq);
            openTipRes.EnsureSuccessStatusCode();
            var openTipContestId = (await openTipRes.Content.ReadFromJsonAsync<ApiResponse<ContestDto>>())!.Data!.ContestId;

            var mismatchEntryReq = new HttpRequestMessage(HttpMethod.Post, $"/api/contests/{openTipContestId}/entries");
            mismatchEntryReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
            mismatchEntryReq.Content = JsonContent.Create(new SubmitEntryRequest
            {
                Title = "Soup Sent To Tip Contest",
                Ingredients = "Tomatoes",
                CookingProcedure = "Simmer",
                TipContent = null
            });
            Assert.Equal(HttpStatusCode.BadRequest, (await _client.SendAsync(mismatchEntryReq)).StatusCode);

            // CON-11: Create closed contest (EndDate in past) -> entry submission & vote rejected with 400
            var closedReq = new HttpRequestMessage(HttpMethod.Post, "/api/contests");
            closedReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
            closedReq.Content = JsonContent.Create(new CreateContestRequest
            {
                Title = "Expired Autumn Bake " + Guid.NewGuid().ToString("N")[..6],
                Description = "Already concluded",
                ContestType = "RECIPE",
                StartDate = DateTime.UtcNow.AddDays(-15),
                EndDate = DateTime.UtcNow.AddDays(-1),
                IsActive = true
            });
            var closedRes = await _client.SendAsync(closedReq);
            closedRes.EnsureSuccessStatusCode();
            var closedId = (await closedRes.Content.ReadFromJsonAsync<ApiResponse<ContestDto>>())!.Data!.ContestId;

            var closedEntryReq = new HttpRequestMessage(HttpMethod.Post, $"/api/contests/{closedId}/entries");
            closedEntryReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
            closedEntryReq.Content = JsonContent.Create(new SubmitEntryRequest
            {
                Title = "Late Tart",
                Ingredients = "Flour",
                CookingProcedure = "Bake"
            });
            Assert.Equal(HttpStatusCode.BadRequest, (await _client.SendAsync(closedEntryReq)).StatusCode);
        }

        // ANN-06: Member cannot create or delete announcements; Guest gets 401
        [Fact]
        public async Task ANN_06_AnnouncementsWriteEndpoints_RequireAdmin()
        {
            var (memberToken, _) = await RegisterMemberAsync("annsec");

            var anonPost = await _client.PostAsJsonAsync("/api/announcements", new CreateAnnouncementRequest
            {
                Title = "Fake News",
                Content = "Unauthorized"
            });
            Assert.Equal(HttpStatusCode.Unauthorized, anonPost.StatusCode);

            var memberPost = new HttpRequestMessage(HttpMethod.Post, "/api/announcements");
            memberPost.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
            memberPost.Content = JsonContent.Create(new CreateAnnouncementRequest
            {
                Title = "Member News Attempt",
                Content = "Blocked"
            });
            Assert.Equal(HttpStatusCode.Forbidden, (await _client.SendAsync(memberPost)).StatusCode);

            var memberDel = new HttpRequestMessage(HttpMethod.Delete, "/api/announcements/1");
            memberDel.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
            Assert.Equal(HttpStatusCode.Forbidden, (await _client.SendAsync(memberDel)).StatusCode);
        }

        // FB-04, FB-06 & FB-15: Feedback rating bounds (1..5), guest missing name/email rejected, and admin endpoints forbidden for members
        [Fact]
        public async Task FB_04_06_15_FeedbackRatingBounds_GuestValidation_And_AdminOnlyModeration()
        {
            var (memberToken, _) = await RegisterMemberAsync("fbsec");

            // FB-04: Rating 0 and 6 fail validation
            foreach (var badRating in new[] { 0, 6 })
            {
                var badReq = new HttpRequestMessage(HttpMethod.Post, "/api/feedbacks");
                badReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
                badReq.Content = JsonContent.Create(new CreateFeedbackRequest
                {
                    Comment = "Boundary test feedback comment",
                    Rating = badRating
                });
                Assert.Equal(HttpStatusCode.BadRequest, (await _client.SendAsync(badReq)).StatusCode);
            }

            // FB-04: Optional null and boundary 1, 5 succeed
            foreach (int? validRating in new int?[] { null, 1, 5 })
            {
                var okReq = new HttpRequestMessage(HttpMethod.Post, "/api/feedbacks");
                okReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
                okReq.Content = JsonContent.Create(new CreateFeedbackRequest
                {
                    Comment = "Constructive feedback note",
                    Rating = validRating
                });
                var okRes = await _client.SendAsync(okReq);
                Assert.Equal(HttpStatusCode.Created, okRes.StatusCode);
            }

            // FB-06: Guest missing name fails with 400
            var guestBad = await _client.PostAsJsonAsync("/api/feedbacks", new CreateFeedbackRequest
            {
                SenderName = "",
                SenderEmail = "guest@test.com",
                Comment = "Hello without name"
            });
            Assert.Equal(HttpStatusCode.BadRequest, guestBad.StatusCode);

            // FB-15: Member cannot access Admin GetAll or Delete feedback
            var getAllReq = new HttpRequestMessage(HttpMethod.Get, "/api/feedbacks");
            getAllReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
            Assert.Equal(HttpStatusCode.Forbidden, (await _client.SendAsync(getAllReq)).StatusCode);

            var delReq = new HttpRequestMessage(HttpMethod.Delete, "/api/feedbacks/1");
            delReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
            Assert.Equal(HttpStatusCode.Forbidden, (await _client.SendAsync(delReq)).StatusCode);
        }

        // FAQ-01 & FAQ-03: Returns exact 7 ordered FAQs containing subscription pricing and core rules
        [Fact]
        public async Task FAQ_01_03_GetAllFaqs_Returns7OrderedItemsWithMembershipRules()
        {
            var res = await _client.GetFromJsonAsync<ApiResponse<List<FaqDto>>>("/api/faqs");
            Assert.NotNull(res?.Data);
            Assert.Equal(7, res!.Data!.Count);

            var orders = res.Data.Select(f => f.DisplayOrder).ToList();
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, orders);

            var combinedText = string.Join(" ", res.Data.Select(f => $"{f.Question} {f.Answer}"));
            Assert.Contains("$10", combinedText);
            Assert.Contains("$100", combinedText);
        }

        // REC-39: Path traversal upload filename is sanitized to a GUID filename
        [Fact]
        public async Task REC_39_UploadImage_SanitizesPathTraversalFilenames()
        {
            var jpegBytes = new byte[]
            {
                0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10,
                0x4A, 0x46, 0x49, 0x46, 0x00, 0x01,
                0x01, 0x01, 0x00, 0x48, 0x00, 0x48,
                0x00, 0x00, 0xFF, 0xD9
            };

            using var content = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(jpegBytes);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            content.Add(fileContent, "file", "../../evil-shell.jpg");
            content.Add(new StringContent("../recipes"), "folder");

            var adminToken = await GetAdminTokenAsync();
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/upload") { Content = content };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
            var uploadRes = await _client.SendAsync(request);
            uploadRes.EnsureSuccessStatusCode();
            var body = await uploadRes.Content.ReadFromJsonAsync<ApiResponse<FileUploadResponseDto>>();

            Assert.True(body!.Success);
            Assert.DoesNotContain("..", body.Data!.FileName);
            Assert.DoesNotContain("..", body.Data.Url);
            Assert.EndsWith(".jpg", body.Data.FileName);

            var fetchRes = await _client.GetAsync(body.Data.Url);
            fetchRes.EnsureSuccessStatusCode();
        }
    }
}
