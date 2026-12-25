extern alias Gateway;

using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using backend.Middlewares;
using backend.Validation;
using JamesThew.Shared.Contracts.Constants;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Helpers;
using JamesThew.Shared.Contracts.Messaging;
using JamesThew.Shared.Contracts.Security;
using JamesThew.Shared.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;

using GatewayTokenPropagationMiddleware = Gateway::JamesThew.Gateway.Middlewares.GatewayTokenPropagationMiddleware;

namespace backend.tests;

/// <summary>
/// Data-driven xUnit automation covering all 4 feature groups of 09-gateway (GW-*),
/// all 5 feature groups of 10-shared (SH-*), and backend 13-nfr security/contract matrices.
/// </summary>
public sealed class RegisterGatewaySharedNfrMatrixTests
{
    private const string TestJwtKey = "JamesThew-QA-Automation-Signing-Key-2026-32BytesMin!";

    [Theory]
    [InlineData("api-route", "backend-cluster", "/api/{**catch-all}", 0)]
    [InlineData("notifications-root-route", "notification-cluster", "/api/notifications", -2)]
    [InlineData("notifications-route", "notification-cluster", "/api/notifications/{**catch-all}", -1)]
    [InlineData("media-root-route", "media-cluster", "/api/media", -2)]
    [InlineData("media-route", "media-cluster", "/api/media/{**catch-all}", -1)]
    [InlineData("billing-subscriptions-root-route", "billing-cluster", "/api/subscriptions", -2)]
    [InlineData("billing-payments-root-route", "payment-cluster", "/api/payments", -2)]
    [InlineData("contests-root-route", "contest-cluster", "/api/contests", -2)]
    [InlineData("announcements-root-route", "contest-cluster", "/api/announcements", -2)]
    [InlineData("feedbacks-root-route", "community-cluster", "/api/feedbacks", -2)]
    [InlineData("recipe-comments-root-route", "community-cluster", "/api/recipes/{recipeId:int}/comments", -2)]
    [InlineData("recipe-share-route", "community-cluster", "/api/recipes/{recipeId:int}/share", -1)]
    [InlineData("recipe-share-counts-route", "community-cluster", "/api/recipes/share-counts", -2)]
    [InlineData("notification-hub-root-route", "notification-cluster", "/hub/notifications", -2)]
    [InlineData("contest-hub-root-route", "notification-cluster", "/hub/contests", -2)]
    [InlineData("recipes-root-route", "catalog-cluster", "/api/recipes", -2)]
    [InlineData("tips-root-route", "catalog-cluster", "/api/tips", -2)]
    [InlineData("categories-root-route", "catalog-cluster", "/api/categories", -2)]
    [InlineData("faqs-root-route", "catalog-cluster", "/api/faqs", -2)]
    public void GW_ROUTE_GW_MATCH_YarpRouteInventoryOrderAndClusterPrecedenceMatrix(
        string routeId,
        string expectedCluster,
        string expectedPath,
        int expectedOrder)
    {
        var gatewayConfigPath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "gateway", "appsettings.json"));
        Assert.True(File.Exists(gatewayConfigPath), $"Missing gateway config at {gatewayConfigPath}");

        var config = new ConfigurationBuilder().AddJsonFile(gatewayConfigPath, optional: false).Build();
        var routesSection = config.GetSection("ReverseProxy:Routes");
        Assert.Equal(46, routesSection.GetChildren().Count());

        var route = routesSection.GetSection(routeId);
        Assert.True(route.Exists(), $"Route '{routeId}' not found in gateway/appsettings.json");
        Assert.Equal(expectedCluster, route["ClusterId"]);
        Assert.Equal(expectedPath, route["Match:Path"]);
        Assert.Equal(expectedOrder, route.GetValue("Order", 0));

        var clustersSection = config.GetSection("ReverseProxy:Clusters");
        Assert.True(clustersSection.GetSection(expectedCluster).Exists());
    }

    [Theory]
    [InlineData("VALID_STD", "MEMBER", "True", "MEMBER", "true", "42", "member@jt.com")]
    [InlineData("VALID_OIDC", "CHEF", "FALSE", "CHEF", "false", "77", "chef@jt.com")]
    [InlineData("EXPIRED_1S", "ADMIN", "true", "GUEST", "false", null, null)]
    [InlineData("WRONG_KEY", "ADMIN", "true", "GUEST", "false", null, null)]
    [InlineData("NO_TOKEN_SPOOF", "ADMIN", "true", "GUEST", "false", null, null)]
    public async Task GW_CORS_GW_INFRA_TokenPropagationClockSkewAndHeaderAntiSpoofingMatrix(
        string tokenMode,
        string claimRole,
        string claimSubActive,
        string expectedPropagatedRole,
        string expectedPropagatedSub,
        string? expectedUserId,
        string? expectedEmail)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = TestJwtKey,
                ["Jwt:Issuer"] = "JamesThewApi",
                ["Jwt:Audience"] = "JamesThewClient"
            })
            .Build();

        var nextCalled = false;
        var middleware = new GatewayTokenPropagationMiddleware(
            _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            },
            config,
            NullLogger<GatewayTokenPropagationMiddleware>.Instance);

        var ctx = new DefaultHttpContext();
        // Pre-seed spoofed headers to verify middleware overwrites X-User-Role and X-Subscription-Active
        ctx.Request.Headers[AppConstants.GatewayHeaders.UserRole] = "ADMIN";
        ctx.Request.Headers[AppConstants.GatewayHeaders.SubscriptionActive] = "true";
        if (tokenMode == "NO_TOKEN_SPOOF")
        {
            ctx.Request.Headers[AppConstants.GatewayHeaders.UserId] = "999";
            ctx.Request.Headers[AppConstants.GatewayHeaders.UserEmail] = "spoof@evil.com";
        }
        else
        {
            var signingKey = tokenMode == "WRONG_KEY"
                ? "Different-Untrusted-Signing-Key-With-32-Plus-Bytes!!"
                : TestJwtKey;
            var notBefore = tokenMode == "EXPIRED_1S" ? DateTime.UtcNow.AddMinutes(-10) : DateTime.UtcNow.AddMinutes(-1);
            var expires = tokenMode == "EXPIRED_1S" ? DateTime.UtcNow.AddSeconds(-1) : DateTime.UtcNow.AddMinutes(15);
            var claims = tokenMode == "VALID_OIDC"
                ? new[]
                {
                    new Claim("sub", "77"),
                    new Claim("role", claimRole),
                    new Claim("email", "chef@jt.com"),
                    new Claim("subscriptionActive", claimSubActive)
                }
                : new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "42"),
                    new Claim(ClaimTypes.Role, claimRole),
                    new Claim(ClaimTypes.Email, "member@jt.com"),
                    new Claim("subscriptionActive", claimSubActive)
                };

            var jwt = new JwtSecurityToken(
                issuer: "JamesThewApi",
                audience: "JamesThewClient",
                claims: claims,
                notBefore: notBefore,
                expires: expires,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                    SecurityAlgorithms.HmacSha256));
            ctx.Request.Headers.Authorization = $"Bearer {new JwtSecurityTokenHandler().WriteToken(jwt)}";
        }

        await middleware.InvokeAsync(ctx);

        Assert.True(nextCalled);
        Assert.Equal(expectedPropagatedRole, ctx.Request.Headers[AppConstants.GatewayHeaders.UserRole].ToString());
        Assert.Equal(expectedPropagatedSub, ctx.Request.Headers[AppConstants.GatewayHeaders.SubscriptionActive].ToString());
        if (expectedUserId is not null)
        {
            Assert.Equal(expectedUserId, ctx.Request.Headers[AppConstants.GatewayHeaders.UserId].ToString());
            Assert.Equal(expectedEmail, ctx.Request.Headers[AppConstants.GatewayHeaders.UserEmail].ToString());
        }
        else
        {
            Assert.False(ctx.Request.Headers.ContainsKey(AppConstants.GatewayHeaders.UserId));
            Assert.False(ctx.Request.Headers.ContainsKey(AppConstants.GatewayHeaders.UserEmail));
        }
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("wrong-secret", false)]
    [InlineData("valid-shared-gateway-secret", true)]
    public async Task GW_IDENTITY_IdentityPropagationRequiresValidGatewaySecret(string? suppliedSecret, bool shouldAuthenticate)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Gateway:InternalSecret"] = "valid-shared-gateway-secret"
            })
            .Build();

        var middleware = new IdentityPropagationMiddleware(_ => Task.CompletedTask, config);
        var ctx = new DefaultHttpContext();
        ctx.Request.Headers[AppConstants.GatewayHeaders.UserRole] = "ADMIN";
        ctx.Request.Headers[AppConstants.GatewayHeaders.UserId] = "1";
        ctx.Request.Headers[AppConstants.GatewayHeaders.UserEmail] = "admin@jamesthew.com";
        if (suppliedSecret is not null)
        {
            ctx.Request.Headers[AppConstants.GatewayHeaders.InternalSecret] = suppliedSecret;
        }

        await middleware.InvokeAsync(ctx);

        Assert.Equal(shouldAuthenticate, ctx.User.Identity?.IsAuthenticated == true);
        if (shouldAuthenticate)
        {
            Assert.True(ctx.User.IsInRole("ADMIN"));
        }
        else
        {
            Assert.False(ctx.User.IsInRole("ADMIN"));
        }
    }

    [Theory]
    [InlineData("camelEnvelope")]
    [InlineData("pascalEnvelope")]
    [InlineData("directPayload")]
    public void SH_ENVELOPE_SH_EVENTID_EnvelopeDeserializationAndDeterministicEventIdMatrix(string format)
    {
        var evt = new RecipePublishedEvent(42, "Beef Bourguignon", "French", false, "Article", 1, DateTime.UtcNow);
        var json = format switch
        {
            "camelEnvelope" => JsonSerializer.Serialize(new
            {
                eventId = Guid.NewGuid(),
                eventType = nameof(RecipePublishedEvent),
                schemaVersion = 1,
                payload = evt
            }),
            "pascalEnvelope" => JsonSerializer.Serialize(new IntegrationEventEnvelope<RecipePublishedEvent>(
                Guid.NewGuid(), nameof(RecipePublishedEvent), 1, "corr-1", "catalog", DateTime.UtcNow, evt)),
            _ => IntegrationEventSerializer.SerializePayload(evt)
        };

        var parsed = IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(Encoding.UTF8.GetBytes(json));
        Assert.Equal(42, parsed.RecipeId);
        Assert.Equal("Beef Bourguignon", parsed.Title);

        Assert.ThrowsAny<JsonException>(() => IntegrationEventSerializer.Deserialize<RecipePublishedEvent>("{bad json"));

        var bodyBytes = Encoding.UTF8.GetBytes(json);
        Assert.Equal("msg-123", IntegrationEventSerializer.ResolveEventId("  msg-123  ", "recipe.published", bodyBytes));
        var fallbackId1 = IntegrationEventSerializer.ResolveEventId(null, "recipe.published", bodyBytes);
        var fallbackId2 = IntegrationEventSerializer.ResolveEventId("   ", "recipe.published", bodyBytes);
        Assert.StartsWith("recipe.published:", fallbackId1);
        Assert.Equal(fallbackId1, fallbackId2);
    }

    [Theory]
    [InlineData(0, false, true)]
    [InlineData(2, false, true)]
    [InlineData(3, false, false)]
    [InlineData(0, true, false)]
    public void SH_OUTBOX_SH_CONSUMER_SH_CONTRACT_RetryPolicyJwtKeyPreviewSanitizerAndRevenueSplitMatrix(
        int retryCount,
        bool isJsonException,
        bool expectedCanRetry)
    {
        Exception ex = isJsonException ? new JsonException("Poison payload") : new IOException("Transient socket reset");
        Assert.Equal(expectedCanRetry, DeliveryRetryPolicy.CanRetry(ex, retryCount));

        var headers = new Dictionary<string, object?>
        {
            [MessagingConstants.Headers.RetryCount] = Encoding.UTF8.GetBytes(retryCount.ToString())
        };
        Assert.Equal(retryCount, DeliveryRetryPolicy.ReadRetryCount(headers));

        var emptyMqConfig = new ConfigurationBuilder().Build();
        Assert.True(RabbitMqConnectionHelper.IsEnabled(emptyMqConfig));
        var factory = RabbitMqConnectionHelper.CreateFactory(emptyMqConfig);
        Assert.Equal("localhost", factory.HostName);
        Assert.Equal(5672, factory.Port);
        Assert.Equal(string.Empty, factory.UserName);

        Assert.Throws<InvalidOperationException>(() => JwtKeyValidator.GetRequiredKey("short-key"));
        Assert.Equal(TestJwtKey, JwtKeyValidator.GetRequiredKey(TestJwtKey));

        var split = AppConstants.RevenueSplit.CalculateSplit(100m);
        Assert.Equal(10.00m, split.AdminShare);
        Assert.Equal(90.00m, split.ChefShare);

        var preview = ContentPreviewSanitizer.TruncateDelimitedListToHalf(
            "1. Butter (unsalted, cold), 2. Flour, 3. Sea salt, 4. Ice water, 5. Thyme, 6. Rosemary, 7. Black pepper, 8. Garlic, 9. Shallot, 10. Truffle oil",
            splitCommaWhenSingleLine: true);
        Assert.Contains("Butter (unsalted, cold)", preview);
        Assert.DoesNotContain("Truffle oil", preview);
    }

    [Theory]
    [InlineData("https://res.cloudinary.com/demo/image/upload/v1/dish.webp", true, true)]
    [InlineData("/uploads/recipes/dish.webp", true, true)]
    [InlineData("/uploads/recipes/dish.webp", false, false)]
    [InlineData("/uploads/../appsettings.json", true, false)]
    [InlineData("http://insecure.example.com/dish.webp", true, false)]
    [InlineData("javascript:alert(1)", true, false)]
    [InlineData("data:text/html,<script>alert(1)</script>", true, false)]
    [InlineData("https://user:pass@evil.example.com/x.png", true, false)]
    [InlineData("//evil.example.com/x.png", true, false)]
    public void NFR_SEC_SafeUrlAndSafeInternalPathSecurityValidationMatrix(
        string candidateUrl,
        bool allowLocalUpload,
        bool expectedValid)
    {
        var attr = new SafeUrlAttribute { AllowLocalUploadPath = allowLocalUpload };
        var ctx = new ValidationContext(new object());
        var result = attr.GetValidationResult(candidateUrl, ctx);
        Assert.Equal(expectedValid, result == ValidationResult.Success);

        var pathAttr = new SafeInternalPathAttribute();
        Assert.Equal(ValidationResult.Success, pathAttr.GetValidationResult("/recipes/42", ctx));
        Assert.NotEqual(ValidationResult.Success, pathAttr.GetValidationResult("//evil.com", ctx));
        Assert.NotEqual(ValidationResult.Success, pathAttr.GetValidationResult("/\\evil.com", ctx));
        Assert.NotEqual(ValidationResult.Success, pathAttr.GetValidationResult("/recipes\r\nSet-Cookie:x", ctx));
        Assert.NotEqual(ValidationResult.Success, pathAttr.GetValidationResult("https://evil.com", ctx));
    }
}
