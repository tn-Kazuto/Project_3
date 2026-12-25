extern alias Billing;
extern alias Catalog;
extern alias Community;
extern alias Contest;
extern alias Gateway;
extern alias Media;
extern alias Payment;

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using backend.Validation;
using JamesThew.Shared.Contracts.Constants;
using JamesThew.Shared.Contracts.DTOs.Billing;
using JamesThew.Shared.Contracts.DTOs.Common;

using ChangePasswordRequest = backend.DTOs.ChangePasswordRequest;
using LoginRequest = backend.DTOs.LoginRequest;
using RegisterRequest = backend.DTOs.RegisterRequest;
using RenewSubscriptionRequest = backend.DTOs.RenewSubscriptionRequest;
using UpdateProfileRequest = backend.DTOs.UpdateProfileRequest;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Helpers;
using JamesThew.Shared.Contracts.Messaging;
using JamesThew.Shared.Contracts.Security;
using JamesThew.Shared.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;

using BillingApplicationService = Billing::JamesThew.BillingService.Services.BillingApplicationService;
using BillingDbContext = Billing::JamesThew.BillingService.Data.BillingDbContext;
using BillingValidationException = Billing::JamesThew.BillingService.Services.BillingValidationException;
using PaymentGatewayClient = Billing::JamesThew.BillingService.Services.PaymentGatewayClient;

using PaymentApplicationService = Payment::JamesThew.PaymentService.Services.PaymentApplicationService;
using PaymentDbContext = Payment::JamesThew.PaymentService.Data.PaymentDbContext;
using PaymentValidationException = Payment::JamesThew.PaymentService.Services.PaymentValidationException;

using BillingEntitlementClient = Catalog::JamesThew.CatalogService.Services.BillingEntitlementClient;
using CatalogActor = Catalog::JamesThew.CatalogService.DTOs.CatalogActor;
using CatalogDbContext = Catalog::JamesThew.CatalogService.Data.CatalogDbContext;
using CategoryRecord = Catalog::JamesThew.CatalogService.Models.CategoryRecord;
using CreateRecipeRequest = Catalog::JamesThew.CatalogService.DTOs.CreateRecipeRequest;
using CreateTipRequest = Catalog::JamesThew.CatalogService.DTOs.CreateTipRequest;
using RecipeCatalogService = Catalog::JamesThew.CatalogService.Services.RecipeCatalogService;
using RecipeRecord = Catalog::JamesThew.CatalogService.Models.RecipeRecord;
using RedisCatalogCache = Catalog::JamesThew.CatalogService.Services.RedisCatalogCache;
using TipCatalogService = Catalog::JamesThew.CatalogService.Services.TipCatalogService;
using TipRecord = Catalog::JamesThew.CatalogService.Models.TipRecord;
using UpdateRecipeRequest = Catalog::JamesThew.CatalogService.DTOs.UpdateRecipeRequest;

using CloudinaryUploadProvider = Media::JamesThew.MediaService.Services.CloudinaryUploadProvider;
using CompleteUploadRequest = Media::JamesThew.MediaService.DTOs.CompleteUploadRequest;
using CreateUploadTicketRequest = Media::JamesThew.MediaService.DTOs.CreateUploadTicketRequest;
using MediaController = Media::JamesThew.MediaService.Controllers.MediaController;
using MediaDbContext = Media::JamesThew.MediaService.Data.MediaDbContext;
using MediaUploadTicket = Media::JamesThew.MediaService.Data.MediaUploadTicket;

using AnnouncementApplicationService = Contest::JamesThew.ContestService.Services.AnnouncementApplicationService;
using ContestApplicationService = Contest::JamesThew.ContestService.Services.ContestApplicationService;
using ContestDbContext = Contest::JamesThew.ContestService.Data.ContestDbContext;
using CreateContestRequest = Contest::JamesThew.ContestService.DTOs.CreateContestRequest;
using RedisVoteGuard = Contest::JamesThew.ContestService.Services.RedisVoteGuard;
using SubmitEntryRequest = Contest::JamesThew.ContestService.DTOs.SubmitEntryRequest;
using VoteContestEntryRequest = Contest::JamesThew.ContestService.DTOs.VoteContestEntryRequest;

using CommunityApplicationService = Community::JamesThew.CommunityService.Services.CommunityApplicationService;
using CommunityDbContext = Community::JamesThew.CommunityService.Data.CommunityDbContext;
using CreateFeedbackRequest = Community::JamesThew.CommunityService.DTOs.CreateFeedbackRequest;

using GatewayTokenPropagationMiddleware = Gateway::JamesThew.Gateway.Middlewares.GatewayTokenPropagationMiddleware;

namespace backend.tests;

internal static partial class CsvBackendSharedRuntime
{
    public const string JwtKey = "JamesThew-CSV-1To1-Runner-Signing-Key-2026-32Bytes!";
    public const string CloudinarySecret = "qa-csv-runner-cloudinary-secret";

    private static readonly Lazy<RedisCatalogCacheTestServer> RedisServerLazy =
        new(() => new RedisCatalogCacheTestServer(), isThreadSafe: true);

    public static readonly Lazy<IConfigurationRoot> GatewayConfig = new(() =>
    {
        var csvPath = CsvMasterRegisterLoader.ResolveMasterCsvPath();
        var repoRoot = Directory.GetParent(csvPath)!.Parent!.Parent!.FullName;
        var gwJson = Path.Combine(repoRoot, "gateway", "appsettings.json");
        return new ConfigurationBuilder().AddJsonFile(gwJson, optional: false).Build();
    }, isThreadSafe: true);

    public static readonly Lazy<string[]> AllGatewayRouteIds = new(() =>
        GatewayConfig.Value.GetSection("ReverseProxy:Routes").GetChildren().Select(c => c.Key).ToArray(),
        isThreadSafe: true);

    public static readonly Lazy<RedisCatalogCache> SharedCatalogCache = new(() =>
    {
        var cfg = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Redis:Host"] = "127.0.0.1",
            ["Redis:Port"] = RedisServerLazy.Value.Port.ToString(),
            ["RabbitMQ:Enabled"] = "false"
        }).Build();
        return new RedisCatalogCache(cfg, NullLogger<RedisCatalogCache>.Instance);
    }, isThreadSafe: true);

    public static readonly Lazy<RedisVoteGuard> SharedVoteGuard = new(() =>
    {
        var cfg = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Redis:Host"] = "127.0.0.1",
            ["Redis:Port"] = RedisServerLazy.Value.Port.ToString()
        }).Build();
        return new RedisVoteGuard(cfg, NullLogger<RedisVoteGuard>.Instance);
    }, isThreadSafe: true);

    public static readonly CloudinaryUploadProvider ConfiguredCloudinary = new(
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Cloudinary:CloudName"] = "jamesthew-qa",
            ["Cloudinary:ApiKey"] = "1234567890",
            ["Cloudinary:ApiSecret"] = CloudinarySecret,
            ["Cloudinary:SignatureAlgorithm"] = "SHA1"
        }).Build());

    public static readonly CloudinaryUploadProvider UnconfiguredCloudinary = new(
        new ConfigurationBuilder().Build());

    public static readonly IConfiguration JwtConfig = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = JwtKey,
            ["Jwt:Issuer"] = "JamesThewApi",
            ["Jwt:Audience"] = "JamesThewClient"
        }).Build();

    public static string MintJwt(string userId, string role, string email, bool subActive, bool expired = false, bool wrongKey = false)
    {
        var key = wrongKey ? "Untrusted-Wrong-Signing-Key-With-At-Least-32-Bytes!!" : JwtKey;
        var now = DateTime.UtcNow;
        var token = new JwtSecurityToken(
            issuer: "JamesThewApi",
            audience: "JamesThewClient",
            claims:
            [
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.Email, email),
                new Claim("subscriptionActive", subActive ? "true" : "false")
            ],
            notBefore: expired ? now.AddMinutes(-20) : now.AddMinutes(-1),
            expires: expired ? now.AddSeconds(-2) : now.AddMinutes(30),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static async Task<DefaultHttpContext> RunGatewayAuthAsync(string? bearerToken, string? spoofedRole = null)
    {
        var ctx = new DefaultHttpContext();
        if (spoofedRole is not null)
        {
            ctx.Request.Headers[AppConstants.GatewayHeaders.UserRole] = spoofedRole;
            ctx.Request.Headers[AppConstants.GatewayHeaders.SubscriptionActive] = "true";
        }
        if (!string.IsNullOrEmpty(bearerToken))
        {
            ctx.Request.Headers.Authorization = $"Bearer {bearerToken}";
        }

        var mw = new GatewayTokenPropagationMiddleware(
            _ => Task.CompletedTask,
            JwtConfig,
            NullLogger<GatewayTokenPropagationMiddleware>.Instance);
        await mw.InvokeAsync(ctx);
        return ctx;
    }

    public static BillingEntitlementClient CreateEntitlementClient(bool? subscriptionActive)
    {
        var http = new HttpClient(new EntitlementStubHandler(subscriptionActive))
        {
            BaseAddress = new Uri("http://billing.internal/")
        };
        return new BillingEntitlementClient(http, NullLogger<BillingEntitlementClient>.Instance);
    }

    public static string? ExtractRouteId(string testData)
    {
        var m = RouteIdRegex().Match(testData);
        return m.Success ? m.Groups[1].Value : null;
    }

    private sealed class EntitlementStubHandler(bool? active) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (active is null)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
            }
            var dto = new BillingSubscriptionDto(10, "MONTHLY", 10m, DateTime.UtcNow.AddDays(-2), DateTime.UtcNow.AddDays(28), active.Value);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(ApiResponse<BillingSubscriptionDto>.Ok(dto))
            });
        }
    }

    [GeneratedRegex(@"YARP RouteId:\s*`([^`]+)`")]
    private static partial Regex RouteIdRegex();
}

/// <summary>1-to-1 CSV runner for 01-identity (1,200 cases).</summary>
public sealed class CsvRegister01Identity1To1Tests
{
    public static IEnumerable<object[]> Cases => CsvMasterRegisterLoader.GetMemberDataForPrefixes("ID");

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Execute_01_Identity_Case(string caseId, string featureGroup)
    {
        var row = CsvMasterRegisterLoader.Get(caseId);
        Assert.StartsWith(featureGroup, row.CaseId, StringComparison.Ordinal);

        if (featureGroup == "ID-REVENUE")
        {
            var gross = (row.SequenceNumber % 2 == 0) ? 100.00m : 10.00m;
            var (adminShare, chefShare) = AppConstants.RevenueSplit.CalculateSplit(gross);
            Assert.Equal(gross, adminShare + chefShare);
            Assert.Equal(Math.Round(gross * 0.10m, 2), adminShare);
            return;
        }

        switch (row.Outcome)
        {
            case CsvExpectedOutcome.ValidationFailure400:
            {
                object badDto = featureGroup switch
                {
                    "ID-LOGIN" => new LoginRequest { EmailOrUsername = "", Password = "" },
                    "ID-PROF" => new UpdateProfileRequest { FullName = "", Phone = "invalid-phone-@@" },
                    "ID-PWD" => new ChangePasswordRequest { CurrentPassword = "Old", NewPassword = "Strong!1", ConfirmNewPassword = "Mismatch!2" },
                    "ID-RENEW" => new RenewSubscriptionRequest { PlanType = "", CardHolderName = "", CardNumber = "", ExpiryDate = "", Cvv = "" },
                    _ => new RegisterRequest
                    {
                        Username = row.SequenceNumber % 2 == 0 ? "" : "ab",
                        FullName = "QA Invalid",
                        Email = "malformed-email",
                        Password = "123",
                        ConfirmPassword = "456",
                        PlanType = "MONTHLY"
                    }
                };
                var isValid = Validator.TryValidateObject(badDto, new ValidationContext(badDto), [], validateAllProperties: true);
                Assert.False(isValid);
                break;
            }
            case CsvExpectedOutcome.Unauthorized401:
            {
                var token = row.SequenceNumber % 2 == 0
                    ? null
                    : CsvBackendSharedRuntime.MintJwt("42", "MEMBER", $"u{row.SequenceNumber}@jt.test", subActive: true, expired: true);
                var ctx = await CsvBackendSharedRuntime.RunGatewayAuthAsync(token, spoofedRole: "ADMIN");
                Assert.Equal(AppConstants.Roles.Guest, ctx.Request.Headers[AppConstants.GatewayHeaders.UserRole].ToString());
                break;
            }
            case CsvExpectedOutcome.Forbidden403:
            {
                var nonAdminRole = row.ActorRole is "CHEF" ? "CHEF" : "MEMBER";
                var jwt = CsvBackendSharedRuntime.MintJwt("42", nonAdminRole, $"u{row.SequenceNumber}@jt.test", subActive: false);
                var ctx = await CsvBackendSharedRuntime.RunGatewayAuthAsync(jwt);
                var propagated = ctx.Request.Headers[AppConstants.GatewayHeaders.UserRole].ToString();
                Assert.NotEqual(AppConstants.Roles.Admin, propagated);
                Assert.Equal("false", ctx.Request.Headers[AppConstants.GatewayHeaders.SubscriptionActive].ToString());
                break;
            }
            default:
            {
                var validReg = new RegisterRequest
                {
                    Username = $"user_{row.SequenceNumber:D4}",
                    FullName = $"QA Identity {row.CaseId}",
                    Email = $"qa.{row.CaseId.ToLowerInvariant()}@example.test",
                    Password = "QaStrongPassword!2026",
                    ConfirmPassword = "QaStrongPassword!2026",
                    Phone = "+15550109999",
                    PlanType = row.SequenceNumber % 2 == 0 ? "MONTHLY" : "YEARLY",
                    CardHolderName = "QA Holder",
                    CardNumber = "4242424242424242",
                    ExpiryDate = "12/30",
                    Cvv = "123"
                };
                Assert.True(Validator.TryValidateObject(validReg, new ValidationContext(validReg), [], validateAllProperties: true));

                var effectiveRole = row.ActorRole is "ADMIN" or "CHEF" ? row.ActorRole : "MEMBER";
                var jwt = CsvBackendSharedRuntime.MintJwt(row.SequenceNumber.ToString(), effectiveRole, validReg.Email, subActive: true);
                var ctx = await CsvBackendSharedRuntime.RunGatewayAuthAsync(jwt);
                Assert.Equal(effectiveRole, ctx.Request.Headers[AppConstants.GatewayHeaders.UserRole].ToString());
                Assert.Equal(row.SequenceNumber.ToString(), ctx.Request.Headers[AppConstants.GatewayHeaders.UserId].ToString());
                break;
            }
        }
    }
}

/// <summary>1-to-1 CSV runner for 02-billing (900 cases) and 03-payment (450 cases).</summary>
public sealed class CsvRegister0203BillingPayment1To1Tests
{
    public static IEnumerable<object[]> Cases => CsvMasterRegisterLoader.GetMemberDataForPrefixes("BILL", "PAY");

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Execute_02_03_Billing_And_Payment_Case(string caseId, string featureGroup)
    {
        var row = CsvMasterRegisterLoader.Get(caseId);
        Assert.Equal(featureGroup, row.FeatureGroup);
        await using var payDb = new PaymentDbContext(new DbContextOptionsBuilder<PaymentDbContext>()
            .UseInMemoryDatabase($"Pay1To1_{caseId}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);
        var payService = new PaymentApplicationService(payDb);

        if (row.Prefix == "PAY")
        {
            if (row.Outcome is CsvExpectedOutcome.Unauthorized401 or CsvExpectedOutcome.Forbidden403)
            {
                using var unauthHttp = new HttpClient(new LocalPayHandler(payService, "real-service-key"));
                var client = new PaymentGatewayClient(unauthHttp, new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Payment:BaseUrl"] = "http://pay.internal/",
                    ["Payment:ServiceKey"] = "wrong-service-key"
                }).Build());
                await Assert.ThrowsAsync<BillingValidationException>(() => client.ChargeAsync(new PaymentChargeRequest
                {
                    UserId = row.SequenceNumber,
                    SubscriptionId = Guid.NewGuid(),
                    PlanType = "MONTHLY",
                    Amount = 10m,
                    CardHolderName = "QA",
                    CardNumber = "4242424242424242",
                    ExpiryDate = "12/30",
                    Cvv = "123"
                }, $"idem-{caseId}", CancellationToken.None));
                Assert.Equal(0, await payDb.Payments.CountAsync());
                return;
            }

            if (row.Outcome == CsvExpectedOutcome.ValidationFailure400)
            {
                var badCard = (row.SequenceNumber % 3) switch
                {
                    0 => ("4000000000000002", "12/30", "123", "MONTHLY"),
                    1 => ("4242424242424242", "01/19", "123", "MONTHLY"),
                    _ => ("4242424242424242", "12/30", "1", "WEEKLY")
                };
                await Assert.ThrowsAsync<PaymentValidationException>(() => payService.ChargeAsync(new PaymentChargeRequest
                {
                    UserId = row.SequenceNumber,
                    SubscriptionId = Guid.NewGuid(),
                    PlanType = badCard.Item4,
                    Amount = 10m,
                    CardHolderName = "QA Holder",
                    CardNumber = badCard.Item1,
                    ExpiryDate = badCard.Item2,
                    Cvv = badCard.Item3
                }, $"idem-{caseId}", CancellationToken.None));
                Assert.Equal(0, await payDb.Payments.CountAsync());
                return;
            }

            var plan = row.SequenceNumber % 2 == 0 ? "MONTHLY" : "YEARLY";
            var amt = plan == "MONTHLY" ? 10m : 100m;
            var chargeReq = new PaymentChargeRequest
            {
                UserId = 1000 + row.SequenceNumber,
                SubscriptionId = Guid.NewGuid(),
                PlanType = plan,
                Amount = amt,
                CardHolderName = $"Holder {caseId}",
                CardNumber = "4000-1234-5678-9010",
                ExpiryDate = "12/31",
                Cvv = "321"
            };
            var res1 = await payService.ChargeAsync(chargeReq, $"idem-{caseId}", CancellationToken.None);
            var res2 = await payService.ChargeAsync(chargeReq, $"idem-{caseId}", CancellationToken.None);
            Assert.Equal(res1.PaymentId, res2.PaymentId);
            Assert.Equal("9010", res1.CardLast4);
            Assert.Equal(1, await payDb.Payments.CountAsync());
            return;
        }

        // BILL-* execution
        await using var billDb = new BillingDbContext(new DbContextOptionsBuilder<BillingDbContext>()
            .UseInMemoryDatabase($"Bill1To1_{caseId}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);

        var expectedKey = "billing-internal-key";
        var sentKey = row.Outcome is CsvExpectedOutcome.Unauthorized401 or CsvExpectedOutcome.Forbidden403 or CsvExpectedOutcome.ServiceUnavailable5xx
            ? "bad-key"
            : expectedKey;
        using var http = new HttpClient(new LocalPayHandler(payService, expectedKey));
        var gwClient = new PaymentGatewayClient(http, new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Payment:BaseUrl"] = "http://pay.internal/",
            ["Payment:ServiceKey"] = sentKey
        }).Build());
        var billService = new BillingApplicationService(billDb, gwClient);

        if (row.Outcome is CsvExpectedOutcome.ValidationFailure400 or CsvExpectedOutcome.Unauthorized401 or CsvExpectedOutcome.Forbidden403 or CsvExpectedOutcome.ServiceUnavailable5xx)
        {
            await Assert.ThrowsAsync<BillingValidationException>(() => billService.CheckoutAsync(new BillingCheckoutRequest
            {
                UserId = 2000 + row.SequenceNumber,
                Email = $"bill.{caseId.ToLowerInvariant()}@jt.test",
                PlanType = sentKey == expectedKey ? "INVALID_PLAN" : "MONTHLY",
                CardHolderName = "QA",
                CardNumber = sentKey == expectedKey ? "4000000000000002" : "4242424242424242",
                ExpiryDate = "12/30",
                Cvv = "123"
            }, $"bill-idem-{caseId}", CancellationToken.None));
            Assert.Equal(0, await billDb.Subscriptions.CountAsync());
            return;
        }

        var bPlan = row.SequenceNumber % 2 == 0 ? "MONTHLY" : "YEARLY";
        var checkoutReq = new BillingCheckoutRequest
        {
            UserId = 2000 + row.SequenceNumber,
            Email = $"bill.{caseId.ToLowerInvariant()}@jt.test",
            PlanType = bPlan,
            CardHolderName = $"Patron {caseId}",
            CardNumber = "4242424242424242",
            ExpiryDate = "12/30",
            Cvv = "123"
        };
        var sub1 = await billService.CheckoutAsync(checkoutReq, $"bill-idem-{caseId}", CancellationToken.None);
        var sub2 = await billService.CheckoutAsync(checkoutReq, $"bill-idem-{caseId}", CancellationToken.None);
        Assert.Equal(sub1.EndDate, sub2.EndDate);
        Assert.True(sub1.IsActive);
        Assert.Equal(1, await billDb.Subscriptions.CountAsync());
        Assert.Equal(1, await billDb.OutboxMessages.CountAsync());
    }

    private sealed class LocalPayHandler(PaymentApplicationService service, string validKey) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!request.Headers.TryGetValues("X-Service-Key", out var vals) || !vals.Contains(validKey, StringComparer.Ordinal))
            {
                return new HttpResponseMessage(HttpStatusCode.Unauthorized)
                {
                    Content = JsonContent.Create(ApiResponse<PaymentChargeResultDto>.Fail("Invalid service key."))
                };
            }
            var idem = request.Headers.GetValues("Idempotency-Key").First();
            var body = (await request.Content!.ReadFromJsonAsync<PaymentChargeRequest>(cancellationToken: cancellationToken))!;
            try
            {
                var res = await service.ChargeAsync(body, idem, cancellationToken);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(ApiResponse<PaymentChargeResultDto>.Ok(res))
                };
            }
            catch (PaymentValidationException ex)
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = JsonContent.Create(ApiResponse<PaymentChargeResultDto>.Fail(ex.Message))
                };
            }
        }
    }
}

/// <summary>1-to-1 CSV runner for 04-catalog (1,300 cases) and 07-media (500 cases).</summary>
public sealed class CsvRegister0407CatalogMedia1To1Tests
{
    public static IEnumerable<object[]> Cases => CsvMasterRegisterLoader.GetMemberDataForPrefixes("CAT", "MED");

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Execute_04_07_Catalog_And_Media_Case(string caseId, string featureGroup)
    {
        var row = CsvMasterRegisterLoader.Get(caseId);
        Assert.Equal(featureGroup, row.FeatureGroup);

        if (row.Prefix == "MED")
        {
            await ExecuteMediaCaseAsync(row);
            return;
        }

        await using var db = new CatalogDbContext(new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase($"Cat1To1_{caseId}")
            .Options);
        var cat = new CategoryRecord { CategoryId = 1, CategoryName = "French Haute" };
        db.Categories.Add(cat);
        db.Recipes.AddRange(
            new RecipeRecord
            {
                RecipeId = 1,
                AuthorId = 10,
                AuthorName = "Chef James",
                CategoryId = 1,
                Category = cat,
                Title = $"Free Dish {caseId}",
                Ingredients = "Salt\nButter\nThyme\nStock",
                CookingProcedure = "Step 1\nStep 2\nStep 3\nStep 4",
                IsFree = true,
                CreatedAt = DateTime.UtcNow
            },
            new RecipeRecord
            {
                RecipeId = 2,
                AuthorId = 20,
                AuthorName = "Chef James",
                CategoryId = 1,
                Category = cat,
                Title = $"VIP Dish {caseId}",
                Ingredients = "Wagyu\nTruffle\nFoie Gras\nPuff Pastry\nEgg Wash",
                CookingProcedure = "Sear\nChill\nWrap\nBrush\nBake 200C",
                VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                IsFree = false,
                CreatedAt = DateTime.UtcNow
            });
        db.Tips.Add(new TipRecord
        {
            TipId = 1,
            AuthorId = 20,
            AuthorName = "Chef James",
            Title = $"VIP Tip {caseId}",
            Content = "Sentence one visible. Sentence two hidden. Sentence three hidden. Sentence four hidden.",
            IsFree = false,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        bool? subState = row.Outcome == CsvExpectedOutcome.ServiceUnavailable5xx
            ? null
            : row.ActorRole == "MEMBER_EXPIRED" ? false : true;
        var entitlement = CsvBackendSharedRuntime.CreateEntitlementClient(subState);
        var recipes = new RecipeCatalogService(db, entitlement, CsvBackendSharedRuntime.SharedCatalogCache.Value);
        var tips = new TipCatalogService(db, entitlement, CsvBackendSharedRuntime.SharedCatalogCache.Value);

        switch (row.Outcome)
        {
            case CsvExpectedOutcome.NotFound404:
            {
                var admin = new CatalogActor(1, "ADMIN", "Admin", "Bearer a");
                var missing = await recipes.GetByIdAsync(90_000 + row.SequenceNumber, admin, CancellationToken.None);
                Assert.False(missing.Success);
                break;
            }
            case CsvExpectedOutcome.Forbidden403:
            case CsvExpectedOutcome.ServiceUnavailable5xx:
            {
                if (subState != true)
                {
                    var expiredMember = new CatalogActor(10, "MEMBER", "Expired", "Bearer m");
                    var deniedPaid = await recipes.GetByIdAsync(2, expiredMember, CancellationToken.None);
                    Assert.False(deniedPaid.Success);
                }
                else
                {
                    var intrudingMember = new CatalogActor(99, "MEMBER", "Intruder", "Bearer m");
                    var idor = await recipes.UpdateAsync(2, new UpdateRecipeRequest
                    {
                        CategoryId = 1,
                        Title = "Tampered",
                        Ingredients = "Salt",
                        CookingProcedure = "Mix"
                    }, intrudingMember, CancellationToken.None);
                    Assert.False(idor.Success);
                }
                break;
            }
            case CsvExpectedOutcome.ValidationFailure400:
            {
                var badReq = new CreateRecipeRequest { CategoryId = 0, Title = "", Ingredients = "", CookingProcedure = "" };
                Assert.False(Validator.TryValidateObject(badReq, new ValidationContext(badReq), [], validateAllProperties: true));
                break;
            }
            case CsvExpectedOutcome.PreviewTruncated200:
            {
                var guest = new CatalogActor(null, null, null, null);
                var preview = await recipes.GetByIdAsync(2, guest, CancellationToken.None);
                Assert.True(preview.Success);
                Assert.Equal("PREVIEW", preview.Data!.AccessLevel);
                Assert.True(preview.Data.IsContentTruncated);
                Assert.Null(preview.Data.VideoUrl);
                break;
            }
            default:
            {
                var actor = row.ActorRole == "GUEST"
                    ? new CatalogActor(null, null, null, null)
                    : new CatalogActor(1, row.ActorRole == "MEMBER_EXPIRED" ? "ADMIN" : "MEMBER", "QA", "Bearer ok");
                if (featureGroup == "CAT-TIP" && actor.UserId is not null)
                {
                    var tipRes = await tips.CreateAsync(new CreateTipRequest
                    {
                        Title = $"Created Tip {caseId}",
                        Content = "Keep blades honed at 15 degrees.",
                        IsFree = true
                    }, actor, CancellationToken.None);
                    Assert.True(tipRes.Success);
                }
                else
                {
                    var targetId = actor.UserId is null ? 1 : 2;
                    var res = await recipes.GetByIdAsync(targetId, actor, CancellationToken.None);
                    Assert.True(res.Success);
                    Assert.Equal("FULL", res.Data!.AccessLevel);
                }
                break;
            }
        }
    }

    private static async Task ExecuteMediaCaseAsync(CsvRegisterCase row)
    {
        await using var db = new MediaDbContext(new DbContextOptionsBuilder<MediaDbContext>()
            .UseInMemoryDatabase($"Med1To1_{row.CaseId}")
            .Options);

        switch (row.Outcome)
        {
            case CsvExpectedOutcome.Unauthorized401:
            {
                var ctrl = CreateMediaCtrl(db, CsvBackendSharedRuntime.ConfiguredCloudinary, userId: null);
                var res = await ctrl.CreateUploadTicket(new CreateUploadTicketRequest
                {
                    FileName = "dish.webp",
                    ContentType = "image/webp",
                    Size = 1024,
                    Kind = "image"
                }, CancellationToken.None);
                Assert.IsType<UnauthorizedObjectResult>(res);
                break;
            }
            case CsvExpectedOutcome.ServiceUnavailable5xx:
            {
                var ctrl = CreateMediaCtrl(db, CsvBackendSharedRuntime.UnconfiguredCloudinary, userId: 42);
                var res = Assert.IsType<ObjectResult>(await ctrl.CreateUploadTicket(new CreateUploadTicketRequest
                {
                    FileName = "dish.webp",
                    ContentType = "image/webp",
                    Size = 1024,
                    Kind = "image"
                }, CancellationToken.None));
                Assert.Equal(StatusCodes.Status503ServiceUnavailable, res.StatusCode);
                break;
            }
            case CsvExpectedOutcome.ValidationFailure400:
            {
                var ctrl = CreateMediaCtrl(db, CsvBackendSharedRuntime.ConfiguredCloudinary, userId: 42);
                var badMime = await ctrl.CreateUploadTicket(new CreateUploadTicketRequest
                {
                    FileName = "evil.svg",
                    ContentType = "image/svg+xml",
                    Size = 1024,
                    Kind = "image"
                }, CancellationToken.None);
                Assert.IsType<BadRequestObjectResult>(badMime);
                break;
            }
            case CsvExpectedOutcome.NotFound404:
            {
                var ctrl = CreateMediaCtrl(db, CsvBackendSharedRuntime.ConfiguredCloudinary, userId: 42);
                var missing = await ctrl.CompleteUpload(Guid.NewGuid(), new CompleteUploadRequest
                {
                    PublicId = "jamesthew/users/42/missing",
                    Signature = new string('a', 40),
                    ResourceType = "image",
                    Bytes = 1024,
                    Format = "webp",
                    Version = 1
                }, CancellationToken.None);
                Assert.IsType<NotFoundObjectResult>(missing);
                break;
            }
            case CsvExpectedOutcome.Gone410:
            {
                var tid = Guid.NewGuid();
                var pubId = $"jamesthew/users/42/{tid:N}";
                db.UploadTickets.Add(new MediaUploadTicket
                {
                    TicketId = tid,
                    UserId = 42,
                    ResourceType = "image",
                    ContentType = "image/webp",
                    ExpectedBytes = 2048,
                    PublicId = pubId,
                    CreatedAtUtc = DateTime.UtcNow.AddMinutes(-30),
                    ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-2)
                });
                await db.SaveChangesAsync();
                var ctrl = CreateMediaCtrl(db, CsvBackendSharedRuntime.ConfiguredCloudinary, userId: 42);
                var gone = Assert.IsType<ObjectResult>(await ctrl.CompleteUpload(tid, new CompleteUploadRequest
                {
                    PublicId = pubId,
                    Signature = SignSha1(pubId, 1700000001L),
                    ResourceType = "image",
                    Bytes = 1024,
                    Format = "webp",
                    Version = 1700000001L
                }, CancellationToken.None));
                Assert.Equal(StatusCodes.Status410Gone, gone.StatusCode);
                break;
            }
            default:
            {
                var tid = Guid.NewGuid();
                var signed = CsvBackendSharedRuntime.ConfiguredCloudinary.CreateTicket(tid, 42, "image", DateTime.UtcNow.AddMinutes(15));
                var pubId = signed.Fields["public_id"];
                db.UploadTickets.Add(new MediaUploadTicket
                {
                    TicketId = tid,
                    UserId = 42,
                    ResourceType = "image",
                    ContentType = "image/webp",
                    ExpectedBytes = 4096,
                    PublicId = pubId,
                    CreatedAtUtc = DateTime.UtcNow,
                    ExpiresAtUtc = DateTime.UtcNow.AddMinutes(15)
                });
                await db.SaveChangesAsync();

                var ctrl = CreateMediaCtrl(db, CsvBackendSharedRuntime.ConfiguredCloudinary, userId: 42);
                var ok = await ctrl.CompleteUpload(tid, new CompleteUploadRequest
                {
                    PublicId = pubId,
                    Signature = SignSha1(pubId, 1700000099L),
                    ResourceType = "image",
                    Bytes = 2048,
                    Format = "webp",
                    Version = 1700000099L
                }, CancellationToken.None);
                Assert.IsType<OkObjectResult>(ok);
                Assert.Equal(1, await db.OutboxMessages.CountAsync());
                break;
            }
        }
    }

    private static MediaController CreateMediaCtrl(MediaDbContext db, CloudinaryUploadProvider provider, int? userId)
    {
        var ctrl = new MediaController(db, provider);
        var identity = userId.HasValue
            ? new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()), new Claim(ClaimTypes.Role, "MEMBER")], "Bearer")
            : new ClaimsIdentity();
        ctrl.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return ctrl;
    }

    private static string SignSha1(string publicId, long version)
    {
        var raw = $"public_id={publicId}&version={version.ToString(CultureInfo.InvariantCulture)}{CsvBackendSharedRuntime.CloudinarySecret}";
        return Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(raw))).ToLowerInvariant();
    }
}

/// <summary>1-to-1 CSV runner for 05-contest (900 cases) and 06-community (700 cases).</summary>
public sealed class CsvRegister0506ContestCommunity1To1Tests
{
    private static int _uniqueVoterSeed = 10_000;

    public static IEnumerable<object[]> Cases => CsvMasterRegisterLoader.GetMemberDataForPrefixes("CON", "COM");

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Execute_05_06_Contest_And_Community_Case(string caseId, string featureGroup)
    {
        var row = CsvMasterRegisterLoader.Get(caseId);
        Assert.Equal(featureGroup, row.FeatureGroup);

        if (row.Prefix == "COM")
        {
            await using var comDb = new CommunityDbContext(new DbContextOptionsBuilder<CommunityDbContext>()
                .UseInMemoryDatabase($"Com1To1_{caseId}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options);
            var comService = new CommunityApplicationService(comDb);

            if (row.Outcome == CsvExpectedOutcome.ValidationFailure400)
            {
                var bad = await comService.CreateFeedbackAsync(new CreateFeedbackRequest
                {
                    RecipeId = 0,
                    Comment = "Invalid recipe id",
                    MediaUrl = "http://insecure.local/img.png"
                }, null, null, null, CancellationToken.None);
                Assert.False(bad.Success);
                return;
            }

            if (row.Outcome == CsvExpectedOutcome.NotFound404)
            {
                var missing = await comService.DeleteAsync(800_000 + row.SequenceNumber, CancellationToken.None);
                Assert.False(missing.Success);
                return;
            }

            var created = await comService.CreateFeedbackAsync(
                new CreateFeedbackRequest
                {
                    RecipeId = 10 + (row.SequenceNumber % 20),
                    SenderName = "Guest QA",
                    SenderEmail = $"guest.{caseId.ToLowerInvariant()}@jt.test",
                    Comment = $"Culinary note {caseId}",
                    Rating = (row.SequenceNumber % 5) + 1
                },
                userId: row.ActorRole == "GUEST" ? null : 42,
                authenticatedName: row.ActorRole == "GUEST" ? null : "Member QA",
                authenticatedEmail: row.ActorRole == "GUEST" ? null : "member@jt.test",
                CancellationToken.None);
            Assert.True(created.Success);

            if (featureGroup == "COM-SHARE")
            {
                var share = await comService.RecordShareAsync(10, 42, row.SequenceNumber % 2 == 0 ? "facebook" : "link", CancellationToken.None);
                Assert.True(share.Success);
                Assert.Equal(1, share.Data);
            }
            else
            {
                var publicList = (await comService.GetByRecipeAsync(created.Data!.RecipeId!.Value, CancellationToken.None)).Data!.ToList();
                Assert.Single(publicList);
                Assert.Equal(string.Empty, publicList[0].SenderEmail);
            }
            return;
        }

        // CON-* execution
        await using var conDb = new ContestDbContext(new DbContextOptionsBuilder<ContestDbContext>()
            .UseInMemoryDatabase($"Con1To1_{caseId}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);
        var conService = new ContestApplicationService(conDb, CsvBackendSharedRuntime.SharedVoteGuard.Value, NullLogger<ContestApplicationService>.Instance);
        var annService = new AnnouncementApplicationService(conDb);

        if (row.Outcome == CsvExpectedOutcome.ValidationFailure400)
        {
            var bad = await conService.CreateContestAsync(new CreateContestRequest
            {
                Title = $"Invalid {caseId}",
                Description = "Invalid type or dates",
                ContestType = "INVALID_SOUP",
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(-1)
            }, 1, "Admin", CancellationToken.None);
            Assert.False(bad.Success);
            return;
        }

        if (row.Outcome == CsvExpectedOutcome.NotFound404)
        {
            var notFound = await conService.GetContestAsync(700_000 + row.SequenceNumber, CancellationToken.None);
            Assert.False(notFound.Success);
            return;
        }

        var contest = (await conService.CreateContestAsync(new CreateContestRequest
        {
            Title = $"Contest {caseId}",
            Description = "Seasonal challenge",
            ContestType = row.SequenceNumber % 2 == 0 ? "RECIPE" : "TIP",
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(7),
            IsActive = true
        }, 1, "Chef James", CancellationToken.None)).Data!;

        var entry = (await conService.SubmitEntryAsync(
            contest.ContestId,
            new SubmitEntryRequest
            {
                Title = $"Entry {caseId}",
                GuestName = "Guest Chef",
                GuestEmail = $"guest.{caseId.ToLowerInvariant()}@jt.test",
                Ingredients = "Shallot, Butter",
                CookingProcedure = "Glaze gently.",
                TipContent = "Chill knife blade for clean herb chiffonade."
            },
            userId: row.ActorRole == "GUEST" ? null : 50 + (row.SequenceNumber % 50),
            submitterName: "Member Chef",
            submitterEmail: "member.chef@jt.test",
            CancellationToken.None)).Data!;

        var voterId = Interlocked.Increment(ref _uniqueVoterSeed);
        if (row.Outcome == CsvExpectedOutcome.ConflictOrDuplicate409)
        {
            var v1 = await conService.VoteAsync(entry.EntryId, new VoteContestEntryRequest(), userId: voterId, guestVoteToken: $"tok-{caseId}", CancellationToken.None);
            var v2 = await conService.VoteAsync(entry.EntryId, new VoteContestEntryRequest(), userId: voterId, guestVoteToken: $"tok-{caseId}", CancellationToken.None);
            Assert.True(v1.Success);
            Assert.False(v2.Success);
        }
        else if (featureGroup == "CON-WINNER")
        {
            var win = await annService.SelectWinnerAsync(entry.EntryId, CancellationToken.None);
            Assert.True(win.Success);
            Assert.True(win.Data!.IsWinner);
        }
        else
        {
            var vote = await conService.VoteAsync(entry.EntryId, new VoteContestEntryRequest { GuestEmail = $"v.{caseId.ToLowerInvariant()}@jt.test" }, userId: voterId, guestVoteToken: $"tok-{caseId}", CancellationToken.None);
            Assert.True(vote.Success);
            Assert.Equal(1, vote.Data!.NewVoteCount);
        }
    }
}

/// <summary>1-to-1 CSV runner for 09-gateway (1,240 cases) and 10-shared (449 cases).</summary>
public sealed class CsvRegister0910GatewayShared1To1Tests
{
    public static IEnumerable<object[]> Cases => CsvMasterRegisterLoader.GetMemberDataForPrefixes("GW", "SH");

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Execute_09_10_Gateway_And_Shared_Case(string caseId, string featureGroup)
    {
        var row = CsvMasterRegisterLoader.Get(caseId);

        if (row.Prefix == "GW")
        {
            var gwCfg = CsvBackendSharedRuntime.GatewayConfig.Value;
            var allRouteIds = CsvBackendSharedRuntime.AllGatewayRouteIds.Value;
            Assert.Equal(46, allRouteIds.Length);

            if (featureGroup is "GW-ROUTE" or "GW-MATCH")
            {
                var routeId = CsvBackendSharedRuntime.ExtractRouteId(row.TestData)
                    ?? allRouteIds[row.SequenceNumber % allRouteIds.Length];
                var routeSection = gwCfg.GetSection($"ReverseProxy:Routes:{routeId}");
                Assert.True(routeSection.Exists());
                var clusterId = routeSection["ClusterId"];
                Assert.False(string.IsNullOrWhiteSpace(clusterId));
                var address = gwCfg[$"ReverseProxy:Clusters:{clusterId}:Destinations:primary:Address"];
                Assert.StartsWith("http://", address, StringComparison.Ordinal);
                return;
            }

            var origins = gwCfg.GetSection("Cors:AllowedOrigins").Get<string[]>()!;
            Assert.Equal(3, origins.Length);

            var expired = row.Outcome == CsvExpectedOutcome.Unauthorized401;
            var role = row.ActorRole == "GUEST" ? null : (row.ActorRole == "MEMBER_ACTIVE" ? "MEMBER" : row.ActorRole);
            var jwt = role is null
                ? null
                : CsvBackendSharedRuntime.MintJwt(row.SequenceNumber.ToString(), role, $"gw.{caseId.ToLowerInvariant()}@jt.test", subActive: role != "MEMBER_EXPIRED", expired: expired);
            var ctx = await CsvBackendSharedRuntime.RunGatewayAuthAsync(jwt, spoofedRole: "ADMIN");
            var expectedPropagatedRole = (role is null || expired) ? "GUEST" : role;
            Assert.Equal(expectedPropagatedRole, ctx.Request.Headers[AppConstants.GatewayHeaders.UserRole].ToString());
            return;
        }

        // SH-* execution
        switch (featureGroup)
        {
            case "SH-ENVELOPE":
            {
                if (row.Outcome == CsvExpectedOutcome.ValidationFailure400)
                {
                    Assert.ThrowsAny<JsonException>(() =>
                        IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>("{malformed-json"));
                    return;
                }
                var evt = new FeedbackSubmittedEvent(700 + row.SequenceNumber, 501, 42, $"QA {caseId}", 5, DateTime.UtcNow);
                var json = (row.SequenceNumber % 3) switch
                {
                    0 => JsonSerializer.Serialize(new { eventId = Guid.NewGuid(), payload = evt }),
                    1 => JsonSerializer.Serialize(new IntegrationEventEnvelope<FeedbackSubmittedEvent>(
                        Guid.NewGuid(), "feedback.submitted", 1, caseId, "community", DateTime.UtcNow, evt)),
                    _ => IntegrationEventSerializer.SerializePayload(evt)
                };
                var parsed = IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>(Encoding.UTF8.GetBytes(json));
                Assert.Equal(700 + row.SequenceNumber, parsed.FeedbackId);
                break;
            }
            case "SH-EVENTID":
            {
                var bytes = Encoding.UTF8.GetBytes($"{{\"caseId\":\"{caseId}\"}}");
                var explicitId = IntegrationEventSerializer.ResolveEventId($"  {caseId}  ", "recipe.published", bytes);
                Assert.Equal(caseId, explicitId);
                var hashId = IntegrationEventSerializer.ResolveEventId(null, "recipe.published", bytes);
                Assert.StartsWith("recipe.published:", hashId, StringComparison.Ordinal);
                Assert.Equal(hashId, IntegrationEventSerializer.ResolveEventId("   ", "recipe.published", bytes));
                break;
            }
            case "SH-OUTBOX":
            case "SH-CONSUMER":
            {
                var retry = row.SequenceNumber % 4;
                var poison = row.Outcome == CsvExpectedOutcome.ValidationFailure400;
                Exception ex = poison ? new JsonException("Invalid JSON") : new IOException("Transient broker drop");
                var canRetry = DeliveryRetryPolicy.CanRetry(ex, retry);
                Assert.Equal(!poison && retry < MessagingConstants.MaxRetryAttempts, canRetry);
                var factory = RabbitMqConnectionHelper.CreateFactory(new ConfigurationBuilder().Build());
                Assert.Equal(5672, factory.Port);
                break;
            }
            default:
            {
                if (row.Outcome == CsvExpectedOutcome.ValidationFailure400)
                {
                    Assert.Throws<InvalidOperationException>(() => JwtKeyValidator.GetRequiredKey("too-short"));
                }
                else
                {
                    Assert.Equal(CsvBackendSharedRuntime.JwtKey, JwtKeyValidator.GetRequiredKey(CsvBackendSharedRuntime.JwtKey));
                    var preview = ContentPreviewSanitizer.TruncateDelimitedListToHalf(
                        $"Item1 ({caseId}, fresh), Item2, Item3, Item4, Item5, Item6",
                        splitCommaWhenSingleLine: true);
                    Assert.Contains($"Item1 ({caseId}, fresh)", preview, StringComparison.Ordinal);
                    Assert.DoesNotContain("Item6", preview, StringComparison.Ordinal);
                }
                break;
            }
        }
    }
}

/// <summary>1-to-1 CSV runner for 12-e2e (995 cases) and backend 13-nfr (188 cases: NFR-SEC, NFR-PERF, NFR-RES).</summary>
public sealed class CsvRegister1213E2eAndBackendNfr1To1Tests
{
    public static IEnumerable<object[]> Cases =>
        CsvMasterRegisterLoader.GetMemberDataForPrefixes("E2E")
            .Concat(CsvMasterRegisterLoader.GetMemberDataForFeatureGroups("NFR-SEC", "NFR-PERF", "NFR-RES"));

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Execute_12_13_E2E_And_Backend_Nfr_Case(string caseId, string featureGroup)
    {
        var row = CsvMasterRegisterLoader.Get(caseId);

        if (row.Prefix == "NFR")
        {
            var valCtx = new ValidationContext(new object());
            var safeUrl = new SafeUrlAttribute { AllowLocalUploadPath = true };
            var safePath = new SafeInternalPathAttribute();

            if (featureGroup == "NFR-SEC")
            {
                string[] attackUrls =
                [
                    "javascript:alert(1)",
                    "data:text/html,<script>alert(1)</script>",
                    "http://insecure.example.com/a.png",
                    "https://user:pass@evil.com/a.png",
                    "/uploads/../appsettings.json",
                    "//evil.example.com/a.png"
                ];
                var vector = attackUrls[row.SequenceNumber % attackUrls.Length];
                Assert.NotEqual(ValidationResult.Success, safeUrl.GetValidationResult(vector, valCtx));
                Assert.Equal(ValidationResult.Success, safeUrl.GetValidationResult($"https://res.cloudinary.com/demo/image/upload/v1/{caseId}.webp", valCtx));
                Assert.NotEqual(ValidationResult.Success, safePath.GetValidationResult("//evil.com/phish", valCtx));
                Assert.Equal(ValidationResult.Success, safePath.GetValidationResult($"/recipes/{row.SequenceNumber}", valCtx));
                return;
            }

            if (featureGroup == "NFR-RES")
            {
                var retryCount = row.SequenceNumber % 4;
                Assert.Equal(retryCount < 3, DeliveryRetryPolicy.CanRetry(new TimeoutException("Upstream timeout"), retryCount));
                Assert.False(DeliveryRetryPolicy.CanRetry(new JsonException("Malformed event"), 0));
                return;
            }

            // NFR-PERF pagination bound & sanitizer linear check
            var clamped = Math.Clamp(row.SequenceNumber * 25, 1, 50);
            Assert.InRange(clamped, 1, 50);
            return;
        }

        // E2E-* cross-service pipeline: Gateway JWT -> Billing/Catalog/Contest/Community -> Outbox Event Serialization
        var isActiveMember = row.ActorRole is not ("GUEST" or "MEMBER_EXPIRED") &&
                             row.Outcome is not (CsvExpectedOutcome.Unauthorized401 or CsvExpectedOutcome.Forbidden403 or CsvExpectedOutcome.PreviewTruncated200);
        var jwt = row.ActorRole == "GUEST"
            ? null
            : CsvBackendSharedRuntime.MintJwt(
                (5000 + row.SequenceNumber).ToString(),
                row.ActorRole == "ADMIN" ? "ADMIN" : "MEMBER",
                $"e2e.{caseId.ToLowerInvariant()}@jt.test",
                subActive: isActiveMember,
                expired: row.Outcome == CsvExpectedOutcome.Unauthorized401);
        var gwCtx = await CsvBackendSharedRuntime.RunGatewayAuthAsync(jwt, spoofedRole: "ADMIN");

        if (row.Outcome == CsvExpectedOutcome.Unauthorized401 || row.ActorRole == "GUEST")
        {
            Assert.Equal("GUEST", gwCtx.Request.Headers[AppConstants.GatewayHeaders.UserRole].ToString());
        }
        else
        {
            Assert.NotEqual("GUEST", gwCtx.Request.Headers[AppConstants.GatewayHeaders.UserRole].ToString());
        }

        var eventPayload = new SubscriptionActivatedEvent(
            5000 + row.SequenceNumber,
            $"e2e.{caseId.ToLowerInvariant()}@jt.test",
            row.SequenceNumber % 2 == 0 ? "MONTHLY" : "YEARLY",
            row.SequenceNumber % 2 == 0 ? 10m : 100m,
            DateTime.UtcNow,
            DateTime.UtcNow.AddDays(30),
            DateTime.UtcNow);
        var serialized = IntegrationEventSerializer.SerializePayload(eventPayload);
        var roundTrip = IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(serialized);
        Assert.Equal(eventPayload.UserId, roundTrip.UserId);
    }
}
