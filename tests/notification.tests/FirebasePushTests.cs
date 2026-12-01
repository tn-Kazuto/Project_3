using System.Security.Claims;
using System.Text;
using JamesThew.NotificationService.Controllers;
using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.DTOs;
using JamesThew.NotificationService.Hubs;
using JamesThew.NotificationService.Models;
using JamesThew.NotificationService.Services;
using JamesThew.Shared.Contracts.DTOs.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace JamesThew.NotificationService.Tests;

public sealed class FirebasePushTests
{
    private static NotificationDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<NotificationDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new NotificationDbContext(options);
    }

    private static NotificationsController CreateController(
        NotificationDbContext dbContext,
        IFirebasePushDispatcher dispatcher,
        int? authenticatedUserId)
    {
        var appService = new NotificationApplicationService(dbContext, new NoOpHubContext(), dispatcher);
        var controller = new NotificationsController(appService, dispatcher);
        var httpContext = new DefaultHttpContext();
        if (authenticatedUserId.HasValue)
        {
            httpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(
                    [new Claim(ClaimTypes.NameIdentifier, authenticatedUserId.Value.ToString())],
                    "Bearer"));
        }
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        return controller;
    }

    [Fact]
    public async Task Register_and_unregister_device_token_supports_ownership_transfer()
    {
        await using var dbContext = CreateInMemoryContext($"FcmTokens_{Guid.NewGuid():N}");
        var service = new NotificationApplicationService(dbContext, new NoOpHubContext());

        var firstReg = await service.RegisterDeviceTokenAsync(
            10,
            new RegisterDeviceTokenRequest { Token = "token-abc", Platform = "web" },
            CancellationToken.None);

        Assert.True(firstReg.Success);
        var stored = await dbContext.DeviceTokens.SingleAsync();
        Assert.Equal(10, stored.UserId);
        Assert.Equal("WEB", stored.Platform);

        // Same device signs in with another account -> ownership moves cleanly without duplicate row
        var transferReg = await service.RegisterDeviceTokenAsync(
            20,
            new RegisterDeviceTokenRequest { Token = "token-abc", Platform = "android" },
            CancellationToken.None);

        Assert.True(transferReg.Success);
        var updated = await dbContext.DeviceTokens.SingleAsync();
        Assert.Equal(20, updated.UserId);
        Assert.Equal("ANDROID", updated.Platform);

        // User 10 cannot remove user 20's bound token
        await service.UnregisterDeviceTokenAsync(10, "token-abc", CancellationToken.None);
        Assert.Equal(1, await dbContext.DeviceTokens.CountAsync());

        // User 20 logs out -> token removed
        await service.UnregisterDeviceTokenAsync(20, "token-abc", CancellationToken.None);
        Assert.Equal(0, await dbContext.DeviceTokens.CountAsync());
    }

    [Fact]
    public async Task Register_device_token_rejects_invalid_platform_or_blank_token()
    {
        await using var dbContext = CreateInMemoryContext($"FcmValidation_{Guid.NewGuid():N}");
        var service = new NotificationApplicationService(dbContext, new NoOpHubContext());

        var blankResult = await service.RegisterDeviceTokenAsync(
            1,
            new RegisterDeviceTokenRequest { Token = "   ", Platform = "WEB" },
            CancellationToken.None);
        Assert.False(blankResult.Success);

        var badPlatform = await service.RegisterDeviceTokenAsync(
            1,
            new RegisterDeviceTokenRequest { Token = "valid-token", Platform = "DESKTOP" },
            CancellationToken.None);
        Assert.False(badPlatform.Success);
    }

    [Fact]
    public async Task Controller_supports_query_and_json_body_device_token_unregistration()
    {
        await using var dbContext = CreateInMemoryContext($"FcmCtrl_{Guid.NewGuid():N}");
        var services = new ServiceCollection().BuildServiceProvider();
        var dispatcher = new FirebasePushDispatcher(
            new ConfigurationBuilder().Build(),
            services.GetRequiredService<IServiceScopeFactory>(),
            new RecordingFirebaseTransport(_ => false),
            NullLogger<FirebasePushDispatcher>.Instance);

        var controller = CreateController(dbContext, dispatcher, authenticatedUserId: 55);

        var reg1 = await controller.RegisterDeviceToken(
            new RegisterDeviceTokenRequest { Token = "tok-query", Platform = "WEB" },
            CancellationToken.None);
        Assert.IsType<OkObjectResult>(reg1);

        var reg2 = await controller.RegisterDeviceToken(
            new RegisterDeviceTokenRequest { Token = "tok-json", Platform = "ANDROID" },
            CancellationToken.None);
        Assert.IsType<OkObjectResult>(reg2);
        Assert.Equal(2, await dbContext.DeviceTokens.CountAsync());

        // Unregister via query string (Retrofit / Axios params style)
        var delQuery = await controller.UnregisterDeviceToken("tok-query", CancellationToken.None);
        Assert.IsType<OkObjectResult>(delQuery);
        Assert.Equal(1, await dbContext.DeviceTokens.CountAsync());

        // Unregister via JSON body
        controller.HttpContext.Request.ContentType = "application/json";
        controller.HttpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"token":"tok-json"}"""));
        var delBody = await controller.UnregisterDeviceToken(null, CancellationToken.None);
        Assert.IsType<OkObjectResult>(delBody);
        Assert.Equal(0, await dbContext.DeviceTokens.CountAsync());
    }

    [Fact]
    public async Task Dispatcher_batches_multicast_pushes_and_prunes_unregistered_tokens()
    {
        var dbName = $"FcmDispatch_{Guid.NewGuid():N}";
        var services = new ServiceCollection();
        services.AddDbContext<NotificationDbContext>(options => options.UseInMemoryDatabase(dbName));
        await using var provider = services.BuildServiceProvider();

        await using (var seedScope = provider.CreateAsyncScope())
        {
            var seedDb = seedScope.ServiceProvider.GetRequiredService<NotificationDbContext>();
            for (var i = 0; i < 505; i++)
            {
                seedDb.DeviceTokens.Add(new NotificationDeviceToken
                {
                    UserId = 7,
                    Token = $"tok-{i}",
                    Platform = "WEB",
                    CreatedAtUtc = DateTime.UtcNow,
                    UpdatedAtUtc = DateTime.UtcNow
                });
            }
            await seedDb.SaveChangesAsync();
        }

        var transport = new RecordingFirebaseTransport(invalidPredicate: token => token is "tok-2" or "tok-501");
        var dispatcher = new FirebasePushDispatcher(
            new ConfigurationBuilder().Build(),
            provider.GetRequiredService<IServiceScopeFactory>(),
            transport,
            NullLogger<FirebasePushDispatcher>.Instance);

        await using (var runScope = provider.CreateAsyncScope())
        {
            var runDb = runScope.ServiceProvider.GetRequiredService<NotificationDbContext>();
            var appService = new NotificationApplicationService(runDb, new NoOpHubContext(), dispatcher);

            await appService.PersistAndPushAsync(
                [
                    new NotificationRecord
                    {
                        UserId = 7,
                        Title = "New Truffle Risotto",
                        Message = "Chef James Thew added a recipe.",
                        TargetUrl = "/recipes/42",
                        CreatedAt = DateTime.UtcNow
                    }
                ],
                CancellationToken.None);
        }

        Assert.Equal(2, transport.Batches.Count);
        Assert.Equal(500, transport.Batches[0].Count);
        Assert.Equal(5, transport.Batches[1].Count);

        await using var verifyScope = provider.CreateAsyncScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<NotificationDbContext>();
        Assert.Equal(503, await verifyDb.DeviceTokens.CountAsync());
        Assert.False(await verifyDb.DeviceTokens.AnyAsync(d => d.Token == "tok-2" || d.Token == "tok-501"));
    }

    [Fact]
    public void Public_web_config_is_enabled_only_when_required_fields_exist()
    {
        var services = new ServiceCollection().BuildServiceProvider();
        var transport = new RecordingFirebaseTransport(_ => false);

        var incomplete = new FirebasePushDispatcher(
            new ConfigurationBuilder().Build(),
            services.GetRequiredService<IServiceScopeFactory>(),
            transport,
            NullLogger<FirebasePushDispatcher>.Instance);
        Assert.False(incomplete.GetPublicWebConfig().Enabled);

        var configured = new FirebasePushDispatcher(
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Firebase:Web:ApiKey"] = "AIzaSyTest",
                    ["Firebase:Web:AuthDomain"] = "jamesthew.firebaseapp.com",
                    ["Firebase:Web:ProjectId"] = "jamesthew-test",
                    ["Firebase:Web:MessagingSenderId"] = "123456789",
                    ["Firebase:Web:AppId"] = "1:123456789:web:abc",
                    ["Firebase:Web:VapidKey"] = "BTestVapidKey"
                })
                .Build(),
            services.GetRequiredService<IServiceScopeFactory>(),
            transport,
            NullLogger<FirebasePushDispatcher>.Instance);

        var webConfig = configured.GetPublicWebConfig();
        Assert.True(webConfig.Enabled);
        Assert.Equal("jamesthew-test", webConfig.ProjectId);
        Assert.Equal("BTestVapidKey", webConfig.VapidKey);
    }

    [Fact]
    public void BuildMessages_targets_registration_token_and_avoids_invalid_non_https_webpush_link()
    {
        var notification = new NotificationRecord
        {
            NotificationId = 88,
            UserId = 7,
            Title = "New Truffle Risotto",
            Message = "Chef James Thew added a recipe.",
            TargetUrl = "/recipes/42",
            CreatedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc)
        };

        var copyAndValidate = typeof(FirebaseAdmin.Messaging.Message).GetMethod(
            "CopyAndValidate",
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Public);

        // Relative targetUrl + local http origin must not populate Webpush.FcmOptions.Link (which requires HTTPS)
        var localMessages = FirebaseAdminMessagingTransport.BuildMessages(
            notification,
            ["fcm-token-1"],
            "http://localhost:3000");
        var localMsg = Assert.Single(localMessages);
#pragma warning disable CS0618
        Assert.Equal("fcm-token-1", localMsg.Token);
#pragma warning restore CS0618
        Assert.Null(localMsg.Fid);
        Assert.Equal("/recipes/42", localMsg.Data["targetUrl"]);
        Assert.Null(localMsg.Webpush.FcmOptions);
        if (copyAndValidate is not null)
        {
            copyAndValidate.Invoke(localMsg, null);
        }

        // Valid HTTPS base URL populates Webpush.FcmOptions.Link cleanly
        var httpsMessages = FirebaseAdminMessagingTransport.BuildMessages(
            notification,
            ["fcm-token-1"],
            "https://jamesthew.example.com");
        var httpsMsg = Assert.Single(httpsMessages);
        Assert.Equal("https://jamesthew.example.com/recipes/42", httpsMsg.Webpush.FcmOptions?.Link);
        if (copyAndValidate is not null)
        {
            copyAndValidate.Invoke(httpsMsg, null);
        }
    }

    private sealed class RecordingFirebaseTransport(Func<string, bool> invalidPredicate)
        : IFirebaseMessagingTransport
    {
        public List<IReadOnlyList<string>> Batches { get; } = [];
        public bool IsAvailable => true;

        public Task<FirebaseMulticastAttemptResult> SendMulticastAsync(
            NotificationRecord notification,
            IReadOnlyList<string> tokens,
            CancellationToken cancellationToken)
        {
            Batches.Add(tokens);
            var invalid = tokens.Where(invalidPredicate).ToList();
            return Task.FromResult(new FirebaseMulticastAttemptResult(
                invalid,
                tokens.Count - invalid.Count,
                invalid.Count));
        }
    }

    private sealed class NoOpHubContext : IHubContext<NotificationsHub>
    {
        public IHubClients Clients { get; } = new NoOpHubClients();
        public IGroupManager Groups => throw new NotSupportedException();

        private sealed class NoOpHubClients : IHubClients
        {
            private static readonly IClientProxy Proxy = new NoOpProxy();
            public IClientProxy All => Proxy;
            public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => Proxy;
            public IClientProxy Client(string connectionId) => Proxy;
            public IClientProxy Clients(IReadOnlyList<string> connectionIds) => Proxy;
            public IClientProxy Group(string groupName) => Proxy;
            public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => Proxy;
            public IClientProxy Groups(IReadOnlyList<string> groupNames) => Proxy;
            public IClientProxy User(string userId) => Proxy;
            public IClientProxy Users(IReadOnlyList<string> userIds) => Proxy;
        }

        private sealed class NoOpProxy : IClientProxy
        {
            public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default) =>
                Task.CompletedTask;
        }
    }
}

