extern alias Catalog;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using backend.Data;
using backend.DTOs;
using backend.Entities;
using backend.Repositories;
using backend.Services;
using CatalogDTOs = Catalog::JamesThew.CatalogService.DTOs;
using JamesThew.Shared.Contracts.Constants;
using JamesThew.Shared.Contracts.DTOs.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace backend.tests;

/// <summary>
/// Verifies CHEF role permissions (recipes, tips, VIP access, admin boundaries, role provisioning)
/// and BillingService ledger aggregation in UserService.GetRevenueStatsAsync.
/// </summary>
public class ChefRoleAndRevenueTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ChefRoleAndRevenueTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private sealed class FakeEnabledBillingClient(IReadOnlyList<InternalBillingPaymentDto> payments) : IBillingServiceClient
    {
        public bool IsEnabled => true;
        public Task<BillingSubscriptionDto> CreateRegistrationCheckoutAsync(User user, RegisterRequest request, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
        public Task<BillingSubscriptionDto> RenewSubscriptionAsync(User user, RenewSubscriptionRequest request, string idempotencyKey, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
        public Task<IReadOnlyList<InternalBillingPaymentDto>> GetAllPaymentsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(payments);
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

    private async Task<int> GetFirstCategoryIdAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (await db.Categories.FirstAsync()).CategoryId;
    }

    [Fact]
    public async Task Chef_Provisioned_By_Admin_Can_Create_Manage_Own_Recipes_And_Tips_And_Read_Paid_Content()
    {
        var adminToken = await GetAdminTokenAsync();
        var catId = await GetFirstCategoryIdAsync();
        var suffix = Guid.NewGuid().ToString("N")[..8];

        // 1. Admin creates an exclusive Members-Only recipe
        var adminPaidReq = new HttpRequestMessage(HttpMethod.Post, "/api/recipes")
        {
            Content = JsonContent.Create(new CreateRecipeRequest
            {
                CategoryId = catId,
                Title = $"Admin VIP Dish {suffix}",
                Ingredients = "Lobster, Saffron",
                CookingProcedure = "Poach gently in butter.",
                IsFree = false
            })
        };
        adminPaidReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var adminPaidRes = await _client.SendAsync(adminPaidReq);
        Assert.Equal(HttpStatusCode.Created, adminPaidRes.StatusCode);
        var adminPaidRecipe = (await adminPaidRes.Content.ReadFromJsonAsync<ApiResponse<RecipeDto>>())!.Data!;

        // 2. Admin provisions a Chef account without subscription checkout
        var createChefReq = new HttpRequestMessage(HttpMethod.Post, "/api/users/admin/chefs")
        {
            Content = JsonContent.Create(new CreateChefRequest
            {
                Username = $"chef_{suffix}",
                FullName = $"Chef Test {suffix}",
                Email = $"chef_{suffix}@jamesthew.test",
                Password = "ChefPassword!123"
            })
        };
        createChefReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var createChefRes = await _client.SendAsync(createChefReq);
        Assert.Equal(HttpStatusCode.Created, createChefRes.StatusCode);
        var createdChef = (await createChefRes.Content.ReadFromJsonAsync<ApiResponse<UserDto>>())!.Data!;
        Assert.Equal(AppConstants.Roles.Chef, createdChef.Role);
        Assert.True(createdChef.IsSubscriptionActive);

        // 3. Chef logs in
        var loginRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            EmailOrUsername = $"chef_{suffix}",
            Password = "ChefPassword!123"
        });
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        var chefToken = (await loginRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>())!.Data!.Token;

        // 4. Chef reads Admin's Members-Only recipe without paid subscription
        var viewVipReq = new HttpRequestMessage(HttpMethod.Get, $"/api/recipes/{adminPaidRecipe.RecipeId}");
        viewVipReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var viewVipRes = await _client.SendAsync(viewVipReq);
        Assert.Equal(HttpStatusCode.OK, viewVipRes.StatusCode);

        // 5. Chef creates a recipe (even if IsFree=true is sent, server enforces Members-Only per R-04)
        var createRecipeReq = new HttpRequestMessage(HttpMethod.Post, "/api/recipes")
        {
            Content = JsonContent.Create(new CreateRecipeRequest
            {
                CategoryId = catId,
                Title = $"Chef Signature Pasta {suffix}",
                Ingredients = "Semolina, Egg yolks, Truffle",
                CookingProcedure = "Knead dough, rest 30 mins, boil 3 mins.",
                IsFree = true
            })
        };
        createRecipeReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var createRecipeRes = await _client.SendAsync(createRecipeReq);
        Assert.Equal(HttpStatusCode.Created, createRecipeRes.StatusCode);
        var createdRecipe = (await createRecipeRes.Content.ReadFromJsonAsync<ApiResponse<RecipeDto>>())!.Data!;
        Assert.False(createdRecipe.IsFree);
        Assert.Equal(createdChef.UserId, createdRecipe.AuthorId);

        // 6. Chef reads my-recipes
        var myRecipesReq = new HttpRequestMessage(HttpMethod.Get, "/api/recipes/my-recipes");
        myRecipesReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var myRecipesRes = await _client.SendAsync(myRecipesReq);
        Assert.Equal(HttpStatusCode.OK, myRecipesRes.StatusCode);
        var myRecipes = (await myRecipesRes.Content.ReadFromJsonAsync<ApiResponse<List<RecipeDto>>>())!.Data!;
        Assert.Contains(myRecipes, r => r.RecipeId == createdRecipe.RecipeId);

        // 7. Chef is restricted to recipes only (Tip authoring endpoints return 403 Forbidden)
        var myTipsReq = new HttpRequestMessage(HttpMethod.Get, "/api/tips/my-tips");
        myTipsReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var myTipsRes = await _client.SendAsync(myTipsReq);
        Assert.Equal(HttpStatusCode.Forbidden, myTipsRes.StatusCode);

        var createTipReq = new HttpRequestMessage(HttpMethod.Post, "/api/tips")
        {
            Content = JsonContent.Create(new CreateTipRequest
            {
                Title = $"Chef Knife Tip {suffix}",
                Content = "Hone before every service.",
                IsFree = true
            })
        };
        createTipReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var createTipRes = await _client.SendAsync(createTipReq);
        Assert.Equal(HttpStatusCode.Forbidden, createTipRes.StatusCode);

        // 8. Chef updates & deletes own recipe
        var updateRecipeReq = new HttpRequestMessage(HttpMethod.Put, $"/api/recipes/{createdRecipe.RecipeId}")
        {
            Content = JsonContent.Create(new UpdateRecipeRequest
            {
                CategoryId = catId,
                Title = $"Updated Chef Pasta {suffix}",
                Ingredients = "Semolina, Egg yolks",
                CookingProcedure = "Boil 3 mins.",
                IsFree = true
            })
        };
        updateRecipeReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var updateRecipeRes = await _client.SendAsync(updateRecipeReq);
        Assert.Equal(HttpStatusCode.OK, updateRecipeRes.StatusCode);

        var deleteRecipeReq = new HttpRequestMessage(HttpMethod.Delete, $"/api/recipes/{createdRecipe.RecipeId}");
        deleteRecipeReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var deleteRecipeRes = await _client.SendAsync(deleteRecipeReq);
        Assert.Equal(HttpStatusCode.OK, deleteRecipeRes.StatusCode);

        // 9. Chef cannot edit Admin's recipe or access Admin endpoints
        var forbiddenEditReq = new HttpRequestMessage(HttpMethod.Put, $"/api/recipes/{adminPaidRecipe.RecipeId}")
        {
            Content = JsonContent.Create(new UpdateRecipeRequest
            {
                CategoryId = catId,
                Title = "Hijack",
                Ingredients = "Salt",
                CookingProcedure = "Cook"
            })
        };
        forbiddenEditReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var forbiddenEditRes = await _client.SendAsync(forbiddenEditReq);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenEditRes.StatusCode);

        var forbiddenAdminUsersReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/admin");
        forbiddenAdminUsersReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var forbiddenAdminUsersRes = await _client.SendAsync(forbiddenAdminUsersReq);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenAdminUsersRes.StatusCode);

        var forbiddenContestReq = new HttpRequestMessage(HttpMethod.Post, "/api/contests")
        {
            Content = JsonContent.Create(new CreateContestRequest
            {
                Title = "Unauthorized Contest",
                Description = "Should be forbidden",
                ContestType = "RECIPE",
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(5)
            })
        };
        forbiddenContestReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var forbiddenContestRes = await _client.SendAsync(forbiddenContestReq);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenContestRes.StatusCode);
    }

    [Fact]
    public async Task Admin_Can_Promote_Member_To_Chef_And_Cannot_Assign_Admin_Role()
    {
        var adminToken = await GetAdminTokenAsync();
        var suffix = Guid.NewGuid().ToString("N")[..8];

        var regRes = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Username = $"member_{suffix}",
            FullName = $"Member {suffix}",
            Email = $"member_{suffix}@jamesthew.test",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            PlanType = "MONTHLY",
            CardHolderName = "Member Card",
            CardNumber = "4000123456789010",
            ExpiryDate = "12/28",
            Cvv = "123"
        });
        Assert.Equal(HttpStatusCode.Created, regRes.StatusCode);
        var memberAuth = (await regRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>())!.Data!;

        // Non-Admin cannot promote
        var memberPromoteReq = new HttpRequestMessage(HttpMethod.Put, $"/api/users/admin/{memberAuth.User.UserId}/role")
        {
            Content = JsonContent.Create(new UpdateUserRoleRequest { Role = "CHEF" })
        };
        memberPromoteReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberAuth.Token);
        var memberPromoteRes = await _client.SendAsync(memberPromoteReq);
        Assert.Equal(HttpStatusCode.Forbidden, memberPromoteRes.StatusCode);

        // Admin promotes member -> CHEF
        var adminPromoteReq = new HttpRequestMessage(HttpMethod.Put, $"/api/users/admin/{memberAuth.User.UserId}/role")
        {
            Content = JsonContent.Create(new UpdateUserRoleRequest { Role = "CHEF" })
        };
        adminPromoteReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var adminPromoteRes = await _client.SendAsync(adminPromoteReq);
        Assert.Equal(HttpStatusCode.OK, adminPromoteRes.StatusCode);
        var promoted = (await adminPromoteRes.Content.ReadFromJsonAsync<ApiResponse<UserDto>>())!.Data!;
        Assert.Equal(AppConstants.Roles.Chef, promoted.Role);

        // Admin cannot escalate anyone to ADMIN via role API (R-11)
        var escalateReq = new HttpRequestMessage(HttpMethod.Put, $"/api/users/admin/{memberAuth.User.UserId}/role")
        {
            Content = JsonContent.Create(new UpdateUserRoleRequest { Role = "ADMIN" })
        };
        escalateReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var escalateRes = await _client.SendAsync(escalateReq);
        Assert.Equal(HttpStatusCode.BadRequest, escalateRes.StatusCode);
    }

    [Fact]
    public async Task CatalogService_Chef_Actor_Has_Full_Read_Access_And_Can_Create_Own_Content()
    {
        await using var fixture = await CatalogServiceTestFixture.CreateAsync(subscriptionActive: false);
        var chef = new CatalogDTOs.CatalogActor(99, AppConstants.Roles.Chef, "Chef Marco", "Bearer valid-token");

        var paidRecipe = await fixture.Recipes.GetByIdAsync(2, chef, CancellationToken.None);
        var paidTip = await fixture.Tips.GetByIdAsync(2, chef, CancellationToken.None);
        Assert.True(paidRecipe.Success);
        Assert.Equal("FULL", paidRecipe.Data!.AccessLevel);
        Assert.True(paidTip.Success);
        Assert.Equal("FULL", paidTip.Data!.AccessLevel);

        var created = await fixture.Recipes.CreateAsync(new CatalogDTOs.CreateRecipeRequest
        {
            CategoryId = 1,
            Title = "Chef Catalog Risotto",
            Ingredients = "Arborio rice, Broth",
            CookingProcedure = "Stir continuously.",
            IsFree = true
        }, chef, CancellationToken.None);

        Assert.True(created.Success);
        Assert.False(created.Data!.IsFree);
        Assert.Equal(99, created.Data.AuthorId);

        var deniedUpdate = await fixture.Recipes.UpdateAsync(2, new CatalogDTOs.UpdateRecipeRequest
        {
            CategoryId = 1,
            Title = "Unauthorized edit",
            Ingredients = "Salt",
            CookingProcedure = "Boil"
        }, chef, CancellationToken.None);
        Assert.False(deniedUpdate.Success);
        Assert.Contains("FORBIDDEN", deniedUpdate.Message);
    }

    [Fact]
    public async Task UserService_GetRevenueStatsAsync_Reads_BillingService_Ledger_When_Enabled()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"RevenueSync_{Guid.NewGuid():N}")
            .Options;
        await using var db = new ApplicationDbContext(options);

        db.Users.AddRange(
            new User
            {
                UserId = 201,
                Username = "vip_user_1",
                FullName = "Vip One",
                Email = "vip1@example.com",
                Role = AppConstants.Roles.Member,
                SubscriptionPlan = "MONTHLY",
                SubscriptionEnd = DateTime.UtcNow.AddDays(25),
                PasswordHash = "hash"
            },
            new User
            {
                UserId = 202,
                Username = "chef_staff",
                FullName = "Chef Staff",
                Email = "chefstaff@example.com",
                Role = AppConstants.Roles.Chef,
                PasswordHash = "hash"
            });
        await db.SaveChangesAsync();

        var remotePayments = new List<InternalBillingPaymentDto>
        {
            new(Guid.NewGuid(), 201, "MONTHLY", 10.00m, DateTime.UtcNow.AddDays(-2), "COMPLETED", null),
            new(Guid.NewGuid(), 201, "YEARLY", 100.00m, DateTime.UtcNow.AddDays(-1), "COMPLETED", null)
        };

        var userService = new UserService(new UnitOfWork(db), billingServiceClient: new FakeEnabledBillingClient(remotePayments));
        var result = await userService.GetRevenueStatsAsync();

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(110.00m, result.Data.TotalRevenue);
        Assert.Equal(10.00m, result.Data.MonthlyRevenue);
        Assert.Equal(100.00m, result.Data.YearlyRevenue);
        Assert.Equal(11.00m, result.Data.AdminEarnings);
        Assert.Equal(99.00m, result.Data.ChefPayoutTotal);
        Assert.Equal(2, result.Data.TotalTransactions);
        Assert.Equal(1, result.Data.TotalMembersCount);
        Assert.Equal("MICROSERVICES_SIMULATED_SANDBOX", result.Data.PaymentGatewayMode);
        Assert.Contains("Chef James Thew", result.Data.SettlementAccountName);
        Assert.Equal("Vip One", result.Data.RecentTransactions[0].FullName);

        var chefStats = await userService.GetChefRevenueStatsAsync(202);
        Assert.True(chefStats.Success);
        Assert.NotNull(chefStats.Data);
        Assert.Equal("Chef Staff", chefStats.Data.ChefAccountName);
        Assert.Equal(1, chefStats.Data.TotalSubscribersCount);
        Assert.Equal(1, chefStats.Data.ActiveSubscribersCount);
        Assert.Equal(110.00m, chefStats.Data.TotalGrossRevenue);
        Assert.Equal(99.00m, chefStats.Data.ChefNetEarnings);
        Assert.Equal(9.00m, chefStats.Data.ChefMonthlyEarnings);
        Assert.Equal(90.00m, chefStats.Data.ChefYearlyEarnings);
        Assert.Equal(11.00m, chefStats.Data.AdminPlatformFeeTotal);
    }

    [Fact]
    public async Task New_Subscription_Splits_10Percent_Admin_And_90Percent_Chef_Visible_To_Both_Endpoints()
    {
        var adminToken = await GetAdminTokenAsync();
        var suffix = Guid.NewGuid().ToString("N")[..8];

        // Provision a Chef to inspect /api/users/chef/revenue
        var createChefReq = new HttpRequestMessage(HttpMethod.Post, "/api/users/admin/chefs")
        {
            Content = JsonContent.Create(new CreateChefRequest
            {
                Username = $"chef_rev_{suffix}",
                FullName = $"Chef Revenue {suffix}",
                Email = $"chef_rev_{suffix}@jamesthew.test",
                Password = "ChefPassword!123"
            })
        };
        createChefReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var createChefRes = await _client.SendAsync(createChefReq);
        Assert.Equal(HttpStatusCode.Created, createChefRes.StatusCode);

        var chefLoginRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            EmailOrUsername = $"chef_rev_{suffix}",
            Password = "ChefPassword!123"
        });
        var chefToken = (await chefLoginRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>())!.Data!.Token;

        // Baseline before new member subscribes
        var beforeChefReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/chef/revenue");
        beforeChefReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var beforeChefRes = await _client.SendAsync(beforeChefReq);
        Assert.Equal(HttpStatusCode.OK, beforeChefRes.StatusCode);
        var beforeChefStats = (await beforeChefRes.Content.ReadFromJsonAsync<ApiResponse<ChefRevenueStatsDto>>())!.Data!;

        // Register new YEARLY ($100) subscriber -> Admin +$10, Chef +$90
        var regRes = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Username = $"sub_{suffix}",
            FullName = $"Subscriber {suffix}",
            Email = $"sub_{suffix}@jamesthew.test",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            PlanType = "YEARLY",
            CardHolderName = "Subscriber Card",
            CardNumber = "4000123456789010",
            ExpiryDate = "12/28",
            Cvv = "123"
        });
        Assert.Equal(HttpStatusCode.Created, regRes.StatusCode);
        var memberToken = (await regRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>())!.Data!.Token;

        // Member is forbidden from accessing Chef revenue endpoint
        var memberForbiddenReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/chef/revenue");
        memberForbiddenReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
        var memberForbiddenRes = await _client.SendAsync(memberForbiddenReq);
        Assert.Equal(HttpStatusCode.Forbidden, memberForbiddenRes.StatusCode);

        // Chef sees +1 subscriber, +$100 gross, +$90 received
        var afterChefReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/chef/revenue");
        afterChefReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chefToken);
        var afterChefRes = await _client.SendAsync(afterChefReq);
        Assert.Equal(HttpStatusCode.OK, afterChefRes.StatusCode);
        var afterChefStats = (await afterChefRes.Content.ReadFromJsonAsync<ApiResponse<ChefRevenueStatsDto>>())!.Data!;

        Assert.Equal(beforeChefStats.TotalSubscribersCount + 1, afterChefStats.TotalSubscribersCount);
        Assert.Equal(beforeChefStats.TotalGrossRevenue + 100.00m, afterChefStats.TotalGrossRevenue);
        Assert.Equal(beforeChefStats.ChefNetEarnings + 90.00m, afterChefStats.ChefNetEarnings);
        Assert.Equal(beforeChefStats.AdminPlatformFeeTotal + 10.00m, afterChefStats.AdminPlatformFeeTotal);

        // Admin sees matching gross, 10% Admin earnings, and 90% Chef payout
        var adminRevReq = new HttpRequestMessage(HttpMethod.Get, "/api/users/admin/revenue");
        adminRevReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var adminRevRes = await _client.SendAsync(adminRevReq);
        Assert.Equal(HttpStatusCode.OK, adminRevRes.StatusCode);
        var adminStats = (await adminRevRes.Content.ReadFromJsonAsync<ApiResponse<RevenueStatsDto>>())!.Data!;

        Assert.Equal(afterChefStats.TotalGrossRevenue, adminStats.TotalRevenue);
        Assert.Equal(afterChefStats.AdminPlatformFeeTotal, adminStats.AdminEarnings);
        Assert.Equal(afterChefStats.ChefNetEarnings, adminStats.ChefPayoutTotal);
    }
}
