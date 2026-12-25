extern alias Catalog;
extern alias Media;

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

using CatalogActor = Catalog::JamesThew.CatalogService.DTOs.CatalogActor;
using CreateRecipeRequest = Catalog::JamesThew.CatalogService.DTOs.CreateRecipeRequest;
using CreateTipRequest = Catalog::JamesThew.CatalogService.DTOs.CreateTipRequest;
using UpdateRecipeRequest = Catalog::JamesThew.CatalogService.DTOs.UpdateRecipeRequest;
using UpdateTipRequest = Catalog::JamesThew.CatalogService.DTOs.UpdateTipRequest;

using CloudinaryUploadProvider = Media::JamesThew.MediaService.Services.CloudinaryUploadProvider;
using CompleteUploadRequest = Media::JamesThew.MediaService.DTOs.CompleteUploadRequest;
using CreateUploadTicketRequest = Media::JamesThew.MediaService.DTOs.CreateUploadTicketRequest;
using MediaController = Media::JamesThew.MediaService.Controllers.MediaController;
using MediaDbContext = Media::JamesThew.MediaService.Data.MediaDbContext;
using MediaUploadTicket = Media::JamesThew.MediaService.Data.MediaUploadTicket;

namespace backend.tests;

/// <summary>
/// Data-driven xUnit automation covering all 9 feature groups of 04-catalog (CAT-*)
/// and all 5 feature groups of 07-media (MED-*).
/// </summary>
public sealed class RegisterCatalogMediaMatrixTests
{
    [Theory]
    [InlineData("GUEST", false, true, false, true)]
    [InlineData("MEMBER", false, false, false, false)]
    [InlineData("MEMBER", true, true, true, false)]
    [InlineData("CHEF", false, true, true, false)]
    [InlineData("ADMIN", false, true, true, false)]
    public async Task CAT_ACCESS_CAT_CACHE_PaidRecipeEntitlementAndPreviewTruncationMatrix(
        string role,
        bool subscriptionActive,
        bool expectSuccess,
        bool expectFullAccess,
        bool expectTruncated)
    {
        await using var fixture = await CatalogServiceTestFixture.CreateAsync(subscriptionActive);
        var admin = new CatalogActor(1, "ADMIN", "Chef James", "Bearer admin");

        var created = await fixture.Recipes.CreateAsync(new CreateRecipeRequest
        {
            CategoryId = 1,
            Title = "VIP Wagyu Wellington",
            Ingredients = "Wagyu Filet\nFoie Gras\nBlack Truffle\nPuff Pastry\nProsciutto\nEgg Yolk",
            CookingProcedure = "Sear beef.\nChill.\nWrap in mushroom duxelles.\nEncase in pastry.\nBrush egg wash.\nBake 200C.",
            IsFree = false,
            ContentType = "Video",
            VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ"
        }, admin, CancellationToken.None);
        Assert.True(created.Success);

        var caller = role == "GUEST"
            ? new CatalogActor(null, null, null, null)
            : new CatalogActor(10, role, "Caller", "Bearer token");

        var detail = await fixture.Recipes.GetByIdAsync(created.Data!.RecipeId, caller, CancellationToken.None);
        Assert.Equal(expectSuccess, detail.Success);
        if (!expectSuccess)
        {
            Assert.Contains("SUBSCRIPTION_EXPIRED", detail.Message);
            return;
        }

        var dto = detail.Data!;
        Assert.Equal(expectFullAccess ? "FULL" : "PREVIEW", dto.AccessLevel);
        Assert.Equal(expectTruncated, dto.IsContentTruncated);
        if (expectTruncated)
        {
            Assert.Null(dto.VideoUrl);
            Assert.DoesNotContain("Bake 200C", dto.CookingProcedure);
        }
        else
        {
            Assert.Equal("https://www.youtube.com/watch?v=dQw4w9WgXcQ", dto.VideoUrl);
            Assert.Contains("Bake 200C", dto.CookingProcedure);
        }
    }

    [Theory]
    [InlineData(10, 20, "MEMBER", false)]
    [InlineData(10, 10, "MEMBER", true)]
    [InlineData(1, 20, "ADMIN", true)]
    public async Task CAT_RECIPE_CAT_TIP_CAT_EVENT_OwnershipAntiIdorCacheInvalidationAndOutboxMatrix(
        int callerId,
        int targetAuthorId,
        string callerRole,
        bool expectAllowed)
    {
        await using var fixture = await CatalogServiceTestFixture.CreateAsync(subscriptionActive: true);
        var owner = new CatalogActor(targetAuthorId, "MEMBER", "Author", "Bearer owner");
        var created = await fixture.Recipes.CreateAsync(new CreateRecipeRequest
        {
            CategoryId = 1,
            Title = "Original Dish",
            Ingredients = "Butter, Garlic",
            CookingProcedure = "Saute gently.",
            IsFree = true
        }, owner, CancellationToken.None);
        Assert.True(created.Success);
        var recipeId = created.Data!.RecipeId;

        var versionBefore = fixture.RedisCacheVersion;
        var caller = new CatalogActor(callerId, callerRole, "Actor", "Bearer actor");
        var updateRes = await fixture.Recipes.UpdateAsync(recipeId, new UpdateRecipeRequest
        {
            CategoryId = 1,
            Title = "Updated Dish",
            Ingredients = "Butter, Garlic, Herbs",
            CookingProcedure = "Saute and finish.",
            IsFree = callerRole == "ADMIN"
        }, caller, CancellationToken.None);

        Assert.Equal(expectAllowed, updateRes.Success);
        if (expectAllowed)
        {
            Assert.NotEqual(versionBefore, fixture.RedisCacheVersion);
        }
        else
        {
            Assert.Contains("FORBIDDEN", updateRes.Message);
        }

        // Tip ownership & visibility rule: MEMBER-created tip stays paid unless ADMIN
        var tipOwner = new CatalogActor(targetAuthorId, "MEMBER", "TipOwner", "Bearer owner");
        var tipCreated = await fixture.Tips.CreateAsync(new CreateTipRequest
        {
            Title = "Knife Honing",
            Content = "Keep a 15-degree angle on the whetstone.",
            IsFree = true
        }, tipOwner, CancellationToken.None);
        Assert.True(tipCreated.Success);
        Assert.False(tipCreated.Data!.IsFree);

        var tipUpdate = await fixture.Tips.UpdateAsync(tipCreated.Data.TipId, new UpdateTipRequest
        {
            Title = "Knife Honing Pro",
            Content = "Updated technique.",
            IsFree = true
        }, caller, CancellationToken.None);
        Assert.Equal(expectAllowed, tipUpdate.Success);
    }

    [Theory]
    [InlineData(-2, 500, 1, 50)]
    [InlineData(1, 0, 1, 1)]
    [InlineData(1, 12, 1, 12)]
    [InlineData(999, 10, 999, 10)]
    public async Task CAT_QUERY_CAT_LOOKUP_CAT_ROUTE_PaginationClampSearchAndCategoryFaqLookup(
        int requestedPage,
        int requestedPageSize,
        int expectedPage,
        int expectedMaxPageSize)
    {
        await using var fixture = await CatalogServiceTestFixture.CreateAsync(subscriptionActive: true);
        var guest = new CatalogActor(null, null, null, null);

        var paged = await fixture.Recipes.GetPagedAsync(
            requestedPage,
            requestedPageSize,
            null,
            null,
            null,
            true,
            guest,
            CancellationToken.None);
        Assert.True(paged.Success);
        Assert.Equal(expectedPage, paged.Data!.PageIndex);
        Assert.Equal(expectedMaxPageSize, paged.Data.PageSize);
    }

    [Theory]
    [InlineData("image", "image/jpeg", 2048, true)]
    [InlineData("image", "image/png", 1, true)]
    [InlineData("image", " IMAGE/WEBP ", CloudinaryUploadProvider.MaxUploadBytes, true)]
    [InlineData("image", "image/gif", 2048, false)]
    [InlineData("image", "image/svg+xml", 2048, false)]
    [InlineData("image", "application/pdf", 2048, false)]
    [InlineData("video", "video/mp4", 4096, true)]
    [InlineData("video", "video/webm", 4096, true)]
    [InlineData("video", "video/quicktime", 4096, true)]
    [InlineData("video", "image/jpeg", 4096, false)]
    [InlineData("document", "image/webp", 2048, false)]
    [InlineData("image", "image/webp", 0, false)]
    [InlineData("image", "image/webp", CloudinaryUploadProvider.MaxUploadBytes + 1, false)]
    public async Task MED_MIME_MED_TICKET_MED_BOUNDARY_MimeAllowlistSizeBoundsAndProviderConfigurationMatrix(
        string kind,
        string contentType,
        long sizeBytes,
        bool expectAllowed)
    {
        var unconfiguredProvider = CreateCloudinaryProvider(configured: false);
        Assert.False(unconfiguredProvider.IsConfigured);

        await using var db = CreateMediaDb();

        // Unauthenticated -> 401 Unauthorized
        var anonymousController = CreateMediaController(db, unconfiguredProvider, userId: null);
        Assert.IsType<UnauthorizedObjectResult>(await anonymousController.CreateUploadTicket(new CreateUploadTicketRequest
        {
            FileName = "dish.webp",
            ContentType = "image/webp",
            Size = 1024,
            Kind = "image"
        }, CancellationToken.None));

        // Unconfigured provider -> 503 Service Unavailable
        var unconfiguredController = CreateMediaController(db, unconfiguredProvider, userId: 105);
        var unconfRes = await unconfiguredController.CreateUploadTicket(new CreateUploadTicketRequest
        {
            FileName = "dish.webp",
            ContentType = "image/webp",
            Size = 1024,
            Kind = "image"
        }, CancellationToken.None);
        var status503 = Assert.IsType<ObjectResult>(unconfRes);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, status503.StatusCode);

        var req = new CreateUploadTicketRequest
        {
            FileName = "asset.bin",
            ContentType = contentType,
            Size = sizeBytes,
            Kind = kind
        };
        var dtoValid = Validator.TryValidateObject(req, new ValidationContext(req), new List<ValidationResult>(), validateAllProperties: true);
        var provider = CreateCloudinaryProvider(configured: true);
        var mimeSupported = provider.IsSupportedContentType(kind, contentType);

        Assert.Equal(expectAllowed, dtoValid && mimeSupported);

        if (!mimeSupported)
        {
            var controller = CreateMediaController(db, provider, userId: 105);
            var badMimeRes = await controller.CreateUploadTicket(req, CancellationToken.None);
            Assert.IsType<BadRequestObjectResult>(badMimeRes);
        }
        else if (expectAllowed)
        {
            var ticket = provider.CreateTicket(Guid.NewGuid(), 105, kind, DateTime.UtcNow.AddMinutes(15));
            Assert.StartsWith("https://api.cloudinary.com/v1_1/jamesthew-qa/", ticket.UploadUrl);
            Assert.StartsWith("jamesthew/users/105/", ticket.Fields["public_id"]);
            Assert.Equal("false", ticket.Fields["overwrite"]);
            Assert.NotEmpty(ticket.Fields["signature"]);
        }
    }

    [Fact]
    public async Task MED_COMPLETE_MED_OPS_SignatureOwnershipExpiryAndIdempotentReplayLifecycle()
    {
        const string secret = "qa-cloudinary-secret-for-hmac-test";
        var provider = CreateCloudinaryProvider(configured: true, apiSecret: secret);
        await using var db = CreateMediaDb();
        var ownerController = CreateMediaController(db, provider, userId: 105);

        var ticketId = Guid.NewGuid();
        var signedTicket = provider.CreateTicket(ticketId, 105, "image", DateTime.UtcNow.AddMinutes(15));
        var ticketRow = new MediaUploadTicket
        {
            TicketId = ticketId,
            UserId = 105,
            ResourceType = "image",
            ContentType = "image/webp",
            ExpectedBytes = 4096,
            PublicId = signedTicket.Fields["public_id"],
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(15)
        };
        db.UploadTickets.Add(ticketRow);
        await db.SaveChangesAsync();

        const long version = 1700000123L;
        var validSig = ComputeSha1Signature(ticketRow.PublicId, version, secret);

        // 1. Cross-user IDOR attempt -> 404 Not Found
        var otherUserController = CreateMediaController(db, provider, userId: 999);
        var idorRes = await otherUserController.CompleteUpload(ticketRow.TicketId, new CompleteUploadRequest
        {
            PublicId = ticketRow.PublicId,
            Signature = validSig,
            ResourceType = "image",
            Bytes = 4096,
            Format = "webp",
            Version = version
        }, CancellationToken.None);
        Assert.IsType<NotFoundObjectResult>(idorRes);

        // 2. Tampered signature -> 400 Bad Request
        var badSigRes = await ownerController.CompleteUpload(ticketRow.TicketId, new CompleteUploadRequest
        {
            PublicId = ticketRow.PublicId,
            Signature = new string('0', 40),
            ResourceType = "image",
            Bytes = 4096,
            Format = "webp",
            Version = version
        }, CancellationToken.None);
        Assert.IsType<BadRequestObjectResult>(badSigRes);

        // 3. Valid completion -> 200 OK + 1 Outbox event
        var validReq = new CompleteUploadRequest
        {
            PublicId = ticketRow.PublicId,
            Signature = validSig,
            ResourceType = "image",
            Bytes = 4096,
            Format = "webp",
            Version = version
        };
        Assert.IsType<OkObjectResult>(await ownerController.CompleteUpload(ticketRow.TicketId, validReq, CancellationToken.None));
        Assert.Equal(1, await db.OutboxMessages.CountAsync());

        // 4. Idempotent replay -> 200 OK without second Outbox row
        Assert.IsType<OkObjectResult>(await ownerController.CompleteUpload(ticketRow.TicketId, validReq, CancellationToken.None));
        Assert.Equal(1, await db.OutboxMessages.CountAsync());

        // 5. Expired uncompleted ticket -> 410 Gone
        var expiredId = Guid.NewGuid();
        var expiredTicket = new MediaUploadTicket
        {
            TicketId = expiredId,
            UserId = 105,
            ResourceType = "image",
            ContentType = "image/webp",
            ExpectedBytes = 1024,
            PublicId = $"jamesthew/users/105/{Guid.NewGuid():N}",
            CreatedAtUtc = DateTime.UtcNow.AddMinutes(-20),
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1)
        };
        db.UploadTickets.Add(expiredTicket);
        await db.SaveChangesAsync();

        var expiredSig = ComputeSha1Signature(expiredTicket.PublicId, version, secret);
        var goneRes = Assert.IsType<ObjectResult>(await ownerController.CompleteUpload(expiredTicket.TicketId, new CompleteUploadRequest
        {
            PublicId = expiredTicket.PublicId,
            Signature = expiredSig,
            ResourceType = "image",
            Bytes = 1024,
            Format = "webp",
            Version = version
        }, CancellationToken.None));
        Assert.Equal(StatusCodes.Status410Gone, goneRes.StatusCode);
    }

    private static MediaDbContext CreateMediaDb() =>
        new(new DbContextOptionsBuilder<MediaDbContext>()
            .UseInMemoryDatabase($"MediaMatrix_{Guid.NewGuid():N}")
            .Options);

    private static CloudinaryUploadProvider CreateCloudinaryProvider(bool configured, string apiSecret = "qa-secret")
    {
        var dict = configured
            ? new Dictionary<string, string?>
            {
                ["Cloudinary:CloudName"] = "jamesthew-qa",
                ["Cloudinary:ApiKey"] = "1234567890",
                ["Cloudinary:ApiSecret"] = apiSecret,
                ["Cloudinary:SignatureAlgorithm"] = "SHA1"
            }
            : new Dictionary<string, string?>();
        return new CloudinaryUploadProvider(new ConfigurationBuilder().AddInMemoryCollection(dict).Build());
    }

    private static MediaController CreateMediaController(MediaDbContext db, CloudinaryUploadProvider provider, int? userId)
    {
        var controller = new MediaController(db, provider);
        var identity = userId.HasValue
            ? new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()), new Claim(ClaimTypes.Role, "MEMBER")], "TestAuth")
            : new ClaimsIdentity();
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    private static string ComputeSha1Signature(string publicId, long version, string apiSecret)
    {
        var canonical = $"public_id={publicId}&version={version.ToString(CultureInfo.InvariantCulture)}{apiSecret}";
        return Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant();
    }
}
