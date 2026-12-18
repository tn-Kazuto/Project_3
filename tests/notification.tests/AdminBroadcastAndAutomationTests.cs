using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.DTOs;
using JamesThew.NotificationService.Hubs;
using JamesThew.NotificationService.Models;
using JamesThew.NotificationService.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace JamesThew.NotificationService.Tests;

public sealed class AdminBroadcastAndAutomationTests
{
    [Fact]
    public async Task BroadcastFromAdmin_targets_audience_and_dispatches_via_signalr_and_firebase()
    {
        var dbName = $"AdminBroadcast_{Guid.NewGuid():N}";
        var services = new ServiceCollection();
        services.AddDbContext<NotificationDbContext>(options => options.UseInMemoryDatabase(dbName));
        services.AddSingleton<IHubContext<NotificationsHub>, StubHubContext>();
        var transport = new StubFirebaseTransport();
        var emailDispatcher = new StubEmailDispatcher();
        services.AddSingleton<IFirebaseMessagingTransport>(transport);
        services.AddSingleton<IEmailDispatcher>(emailDispatcher);
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection().Build());
        services.AddLogging();
        services.AddSingleton<IFirebasePushDispatcher, FirebasePushDispatcher>();
        services.AddScoped<NotificationApplicationService>();

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
        var appService = scope.ServiceProvider.GetRequiredService<NotificationApplicationService>();

        var now = DateTime.UtcNow;
        db.Recipients.AddRange(
            new NotificationRecipient { UserId = 1, Email = "vip@example.com", Role = "MEMBER", SubscriptionEndUtc = now.AddDays(10), IsActive = true },
            new NotificationRecipient { UserId = 2, Email = "free@example.com", Role = "FREE", SubscriptionEndUtc = null, IsActive = true },
            new NotificationRecipient { UserId = 3, Email = "inactive@example.com", Role = "MEMBER", SubscriptionEndUtc = now.AddDays(-2), IsActive = false }
        );
        db.DeviceTokens.AddRange(
            new NotificationDeviceToken { UserId = 1, Token = "web-vip-token", Platform = "WEB", CreatedAtUtc = now, UpdatedAtUtc = now },
            new NotificationDeviceToken { UserId = 4, Token = "android-device-only", Platform = "ANDROID", CreatedAtUtc = now, UpdatedAtUtc = now }
        );
        await db.SaveChangesAsync();

        var vipResult = await appService.BroadcastFromAdminAsync(new AdminBroadcastNotificationRequest
        {
            Title = "VIP Tasting",
            Message = "Exclusive menu tonight",
            Audience = "VIP",
            TargetUrl = "/recipes",
            SendEmail = true
        }, CancellationToken.None);

        Assert.True(vipResult.Success);
        Assert.Equal(1, vipResult.Data!.RecipientCount);
        Assert.True(vipResult.Data.FirebasePushEnabled);
        Assert.True(vipResult.Data.EmailEnabled);
        Assert.Equal(1, vipResult.Data.EmailsSentCount);
        Assert.Single(transport.SentUserTokens);
        Assert.Equal("web-vip-token", transport.SentUserTokens[0]);
        Assert.Single(emailDispatcher.SentEmails);
        Assert.Equal("vip@example.com", emailDispatcher.SentEmails[0]);

        var allResult = await appService.BroadcastFromAdminAsync(new AdminBroadcastNotificationRequest
        {
            Title = "All Hands",
            Message = "New season menu",
            Audience = "ALL",
            TargetUrl = "/announcements"
        }, CancellationToken.None);

        Assert.True(allResult.Success);
        // Active recipients (1, 2) + device-only user (4) = 3
        Assert.Equal(3, allResult.Data!.RecipientCount);

        var status = await appService.GetAdminPushStatusAsync(CancellationToken.None);
        Assert.True(status.Success);
        Assert.True(status.Data!.FirebaseEnabled);
        Assert.True(status.Data.EmailConfigured);
        Assert.Equal(2, status.Data.RegisteredDeviceCount);
        Assert.Equal(1, status.Data.WebDeviceCount);
        Assert.Equal(1, status.Data.AndroidDeviceCount);
        Assert.Equal(2, status.Data.ActiveRecipientCount);
    }

    [Fact]
    public async Task SubscriptionReminderWorker_automates_expiring_and_expired_notifications_idempotently()
    {
        var dbName = $"ReminderWorker_{Guid.NewGuid():N}";
        var services = new ServiceCollection();
        services.AddDbContext<NotificationDbContext>(options => options.UseInMemoryDatabase(dbName));
        services.AddSingleton<IHubContext<NotificationsHub>, StubHubContext>();
        services.AddScoped<NotificationApplicationService>();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection().Build());
        services.AddLogging();

        await using var provider = services.BuildServiceProvider();
        var utcNow = new DateTime(2026, 12, 4, 9, 0, 0, DateTimeKind.Utc);

        await using (var seedScope = provider.CreateAsyncScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<NotificationDbContext>();
            db.Recipients.AddRange(
                new NotificationRecipient { UserId = 10, Email = "soon@example.com", Role = "MEMBER", SubscriptionEndUtc = utcNow.AddDays(2), IsActive = true },
                new NotificationRecipient { UserId = 11, Email = "past@example.com", Role = "MEMBER", SubscriptionEndUtc = utcNow.AddHours(-1), IsActive = true },
                new NotificationRecipient { UserId = 12, Email = "long@example.com", Role = "MEMBER", SubscriptionEndUtc = utcNow.AddDays(30), IsActive = true }
            );
            await db.SaveChangesAsync();
        }

        var worker = new SubscriptionReminderWorker(
            provider.GetRequiredService<IServiceScopeFactory>(),
            provider.GetRequiredService<IConfiguration>(),
            NullLogger<SubscriptionReminderWorker>.Instance);

        var firstRunCount = await worker.RunOnceAsync(utcNow, CancellationToken.None);
        Assert.Equal(2, firstRunCount);

        // Second run at the same time must be idempotent (0 duplicates)
        var secondRunCount = await worker.RunOnceAsync(utcNow, CancellationToken.None);
        Assert.Equal(0, secondRunCount);

        await using var verifyScope = provider.CreateAsyncScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<NotificationDbContext>();
        var notifications = await verifyDb.Notifications.OrderBy(n => n.UserId).ToListAsync();
        Assert.Equal(2, notifications.Count);
        Assert.Contains(notifications, n => n.UserId == 10 && n.Title.Contains("expiring soon", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(notifications, n => n.UserId == 11 && n.Title.Contains("expired", StringComparison.OrdinalIgnoreCase));

        var expiredRecipient = await verifyDb.Recipients.FindAsync(11);
        Assert.False(expiredRecipient!.IsActive);
    }

    private sealed class StubEmailDispatcher : IEmailDispatcher
    {
        public List<string> SentEmails { get; } = [];
        public bool IsConfigured => true;

        public Task SendMembershipActivatedAsync(JamesThew.Shared.Contracts.Events.SubscriptionActivatedEvent message, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task SendContestWinnerAsync(JamesThew.Shared.Contracts.Events.ContestWinnerAnnouncedEvent message, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task SendChefRecipePublishedAsync(string recipientEmail, JamesThew.Shared.Contracts.Events.ChefRecipePublishedEvent message, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<bool> SendGenericNotificationAsync(string recipientEmail, string title, string message, string? targetUrl, CancellationToken cancellationToken)
        {
            SentEmails.Add(recipientEmail);
            return Task.FromResult(true);
        }
    }

    [Fact]
    public async Task RecurringNotificationWorker_dispatches_daily_and_monthly_schedules_once_per_period()
    {
        var dbName = $"RecurringSchedule_{Guid.NewGuid():N}";
        var services = new ServiceCollection();
        services.AddDbContext<NotificationDbContext>(options => options.UseInMemoryDatabase(dbName));
        services.AddSingleton<IHubContext<NotificationsHub>, StubHubContext>();
        var transport = new StubFirebaseTransport();
        services.AddSingleton<IFirebaseMessagingTransport>(transport);
        services.AddSingleton<IEmailDispatcher>(new StubEmailDispatcher());
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection().Build());
        services.AddLogging();
        services.AddSingleton<IFirebasePushDispatcher, FirebasePushDispatcher>();
        services.AddScoped<NotificationApplicationService>();

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
        var appService = scope.ServiceProvider.GetRequiredService<NotificationApplicationService>();

        var seedTime = new DateTime(2026, 12, 14, 1, 0, 0, DateTimeKind.Utc);
        db.Recipients.Add(new NotificationRecipient
        {
            UserId = 10,
            Email = "member@example.com",
            Role = "MEMBER",
            SubscriptionEndUtc = seedTime.AddDays(30),
            IsActive = true
        });
        db.DeviceTokens.Add(new NotificationDeviceToken
        {
            UserId = 10,
            Token = "fcm-recurring-token",
            Platform = "WEB",
            CreatedAtUtc = seedTime,
            UpdatedAtUtc = seedTime
        });
        await db.SaveChangesAsync();

        var dailyCreated = await appService.CreateRecurringScheduleAsync(new CreateNotificationScheduleRequest
        {
            Title = "Daily Tip",
            Message = "Check today's tip",
            Frequency = "DAILY",
            HourLocal = 9,
            MinuteLocal = 0,
            TimeZoneOffsetMinutes = 420, // UTC+7 -> 02:00 UTC
            Audience = "ALL",
            TargetUrl = "/tips"
        }, CancellationToken.None);
        Assert.True(dailyCreated.Success);

        var monthlyCreated = await appService.CreateRecurringScheduleAsync(new CreateNotificationScheduleRequest
        {
            Title = "Monthly Contest",
            Message = "New monthly contest is live",
            Frequency = "MONTHLY",
            DayOfMonth = 14,
            HourLocal = 9,
            MinuteLocal = 30,
            TimeZoneOffsetMinutes = 420, // UTC+7 -> 02:30 UTC
            Audience = "VIP",
            TargetUrl = "/contests"
        }, CancellationToken.None);
        Assert.True(monthlyCreated.Success);

        var worker = new RecurringNotificationWorker(
            provider.GetRequiredService<IServiceScopeFactory>(),
            provider.GetRequiredService<IConfiguration>(),
            NullLogger<RecurringNotificationWorker>.Instance);

        // 08:30 UTC+7 -> neither is due yet
        var beforeDue = await worker.RunOnceAsync(new DateTime(2026, 12, 14, 1, 30, 0, DateTimeKind.Utc), CancellationToken.None);
        Assert.Equal(0, beforeDue);

        // 09:45 UTC+7 -> both daily and monthly are due
        var firstRun = await worker.RunOnceAsync(new DateTime(2026, 12, 14, 2, 45, 0, DateTimeKind.Utc), CancellationToken.None);
        Assert.Equal(2, firstRun);
        Assert.Equal(2, transport.SentUserTokens.Count);

        // Re-running on the same day/month should not duplicate
        var secondRun = await worker.RunOnceAsync(new DateTime(2026, 12, 14, 3, 0, 0, DateTimeKind.Utc), CancellationToken.None);
        Assert.Equal(0, secondRun);

        // Toggle pauses the daily schedule
        var toggled = await appService.ToggleRecurringScheduleAsync(dailyCreated.Data!.ScheduleId, CancellationToken.None);
        Assert.True(toggled.Success);
        Assert.False(toggled.Data!.IsEnabled);

        // Delete removes it
        var deleted = await appService.DeleteRecurringScheduleAsync(dailyCreated.Data.ScheduleId, CancellationToken.None);
        Assert.True(deleted.Success);
    }

    private sealed class StubFirebaseTransport : IFirebaseMessagingTransport
    {
        public List<string> SentUserTokens { get; } = [];
        public bool IsAvailable => true;

        public Task<FirebaseMulticastAttemptResult> SendMulticastAsync(
            NotificationRecord notification,
            IReadOnlyList<string> tokens,
            CancellationToken cancellationToken)
        {
            SentUserTokens.AddRange(tokens);
            return Task.FromResult(new FirebaseMulticastAttemptResult([], tokens.Count, 0));
        }
    }

    private sealed class StubHubContext : IHubContext<NotificationsHub>
    {
        public IHubClients Clients { get; } = new StubClients();
        public IGroupManager Groups => throw new NotSupportedException();

        private sealed class StubClients : IHubClients
        {
            private static readonly IClientProxy Proxy = new StubProxy();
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

        private sealed class StubProxy : IClientProxy
        {
            public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default) =>
                Task.CompletedTask;
        }
    }
}
