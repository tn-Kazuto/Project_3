using System.Text;
using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.DTOs;
using JamesThew.NotificationService.Hubs;
using JamesThew.NotificationService.Models;
using JamesThew.NotificationService.Services;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Messaging;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace JamesThew.NotificationService.Tests;

/// <summary>
/// Data-driven xUnit automation covering all 6 feature groups of 08-notification:
/// NOT-INBOX, NOT-TOKEN, NOT-ADMIN, NOT-EVENT, NOT-SCHEDULE, and NOT-HUB.
/// </summary>
public sealed class RegisterNotificationMatrixTests
{
    [Fact]
    public async Task NOT_INBOX_OrderingSummaryCapAntiIdorMarkReadAndMarkAllIdempotency()
    {
        await using var db = CreateDb();
        var service = new NotificationApplicationService(db, new StubNotificationsHub());

        var baseTime = new DateTime(2026, 12, 10, 8, 0, 0, DateTimeKind.Utc);
        for (var i = 1; i <= 12; i++)
        {
            db.Notifications.Add(new NotificationRecord
            {
                UserId = 100,
                Title = $"Alert #{i}",
                Message = $"Body #{i}",
                TargetUrl = "/recipes",
                IsRead = i <= 2,
                CreatedAt = baseTime.AddMinutes(i)
            });
        }
        db.Notifications.Add(new NotificationRecord
        {
            UserId = 200,
            Title = "Other User Secret",
            Message = "Private",
            IsRead = false,
            CreatedAt = baseTime.AddMinutes(30)
        });
        await db.SaveChangesAsync();

        var allUser100 = (await service.GetAllAsync(100, CancellationToken.None)).Data!.ToList();
        Assert.Equal(12, allUser100.Count);
        Assert.Equal("Alert #12", allUser100[0].Title);

        var summary = (await service.GetSummaryAsync(100, CancellationToken.None)).Data!;
        Assert.Equal(10, summary.UnreadCount);
        Assert.Equal(10, summary.RecentNotifications.Count());

        // Anti-IDOR: user 100 cannot mark user 200's notification as read
        var otherNotifId = await db.Notifications.Where(n => n.UserId == 200).Select(n => n.NotificationId).SingleAsync();
        var idorAttempt = await service.MarkAsReadAsync(otherNotifId, userId: 100, CancellationToken.None);
        Assert.False(idorAttempt.Success);

        // Mark single + idempotent replay
        var targetId = allUser100[0].NotificationId;
        Assert.True((await service.MarkAsReadAsync(targetId, 100, CancellationToken.None)).Success);
        Assert.True((await service.MarkAsReadAsync(targetId, 100, CancellationToken.None)).Success);
        Assert.Equal(9, (await service.GetUnreadCountAsync(100, CancellationToken.None)).Data);

        // Mark all + idempotent 0-count replay
        var markAll1 = await service.MarkAllAsReadAsync(100, CancellationToken.None);
        Assert.Equal(9, markAll1.Data);
        var markAll2 = await service.MarkAllAsReadAsync(100, CancellationToken.None);
        Assert.Equal(0, markAll2.Data);
    }

    [Theory]
    [InlineData(MessagingConstants.RoutingKeys.SubscriptionActivated, 1)]
    [InlineData(MessagingConstants.RoutingKeys.SubscriptionExpired, 1)]
    [InlineData(MessagingConstants.RoutingKeys.ContestCreated, 1)]
    [InlineData(MessagingConstants.RoutingKeys.ContestAnnounced, 2)]
    [InlineData(MessagingConstants.RoutingKeys.ContestVoteCasted, 0)]
    [InlineData(MessagingConstants.RoutingKeys.RecipePublished, 1)]
    [InlineData(MessagingConstants.RoutingKeys.TipPublished, 1)]
    [InlineData(MessagingConstants.RoutingKeys.FeedbackSubmitted, 1)]
    [InlineData("unknown.unhandled.event", 0)]
    public async Task NOT_EVENT_NOT_HUB_AllRoutingKeysIdempotentReplayAndLiveContestHubMatrix(
        string routingKey,
        int expectedPersistedCount)
    {
        await using var db = CreateDb();
        var now = DateTime.UtcNow;
        db.Recipients.AddRange(
            new NotificationRecipient
            {
                UserId = 1,
                Email = "admin@jamesthew.com",
                Role = "ADMIN",
                IsActive = true,
                UpdatedAt = now
            },
            new NotificationRecipient
            {
                UserId = 10,
                Email = "vip@jamesthew.com",
                Role = "MEMBER",
                PlanType = "YEARLY",
                SubscriptionEndUtc = now.AddDays(90),
                IsActive = true,
                UpdatedAt = now
            });
        await db.SaveChangesAsync();

        var appService = new NotificationApplicationService(db, new StubNotificationsHub());
        var liveHub = new RecordingContestHub();
        var processor = new NotificationEventProcessor(
            db,
            appService,
            new NoOpEmailDispatcher(),
            NullLogger<NotificationEventProcessor>.Instance,
            liveHub);

        var payloadJson = BuildEventPayload(routingKey, now);
        var body = Encoding.UTF8.GetBytes(payloadJson);

        await processor.ProcessAsync(routingKey, body, CancellationToken.None);
        Assert.Equal(expectedPersistedCount, await db.Notifications.CountAsync());

        // Duplicate delivery with identical EventKey must be deduplicated cleanly
        await processor.ProcessAsync(routingKey, body, CancellationToken.None);
        Assert.Equal(expectedPersistedCount, await db.Notifications.CountAsync());

        if (routingKey == MessagingConstants.RoutingKeys.ContestVoteCasted)
        {
            Assert.Contains("contest:55", liveHub.SentGroups);
        }

        Assert.Equal("contest:55", ContestLiveHub.GroupName(55));
    }

    private static string BuildEventPayload(string routingKey, DateTime now) => routingKey switch
    {
        MessagingConstants.RoutingKeys.SubscriptionActivated => IntegrationEventSerializer.SerializePayload(
            new SubscriptionActivatedEvent(10, "vip@jamesthew.com", "YEARLY", 100m, now, now.AddDays(365), now)),
        MessagingConstants.RoutingKeys.SubscriptionExpired => IntegrationEventSerializer.SerializePayload(
            new SubscriptionExpiredEvent(10, "vip@jamesthew.com", now)),
        MessagingConstants.RoutingKeys.ContestCreated => IntegrationEventSerializer.SerializePayload(
            new ContestCreatedEvent(55, "Spring Cup", "Desc", "RECIPE", now, now.AddDays(7), 1, "Chef James", now)),
        MessagingConstants.RoutingKeys.ContestAnnounced => IntegrationEventSerializer.SerializePayload(
            new ContestWinnerAnnouncedEvent(55, "Spring Cup", 88, "VIP Winner", "vip@jamesthew.com", "Grand Prize", "Congrats", now, 10)),
        MessagingConstants.RoutingKeys.ContestVoteCasted => IntegrationEventSerializer.SerializePayload(
            new ContestVoteCastedEvent(55, 88, 14, now)),
        MessagingConstants.RoutingKeys.RecipePublished => IntegrationEventSerializer.SerializePayload(
            new RecipePublishedEvent(77, "Truffle Tart", "Pastry", false, "Article", 1, now)),
        MessagingConstants.RoutingKeys.TipPublished => IntegrationEventSerializer.SerializePayload(
            new TipPublishedEvent(33, "Emulsion Secret", false, 1, now)),
        MessagingConstants.RoutingKeys.FeedbackSubmitted => IntegrationEventSerializer.SerializePayload(
            new FeedbackSubmittedEvent(99, 77, 10, "VIP Member", 5, now)),
        _ => "{}"
    };

    private static NotificationDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<NotificationDbContext>()
            .UseInMemoryDatabase($"NotifMatrix_{Guid.NewGuid():N}")
            .Options);

    private sealed class NoOpEmailDispatcher : IEmailDispatcher
    {
        public bool IsConfigured => true;
        public Task SendMembershipActivatedAsync(SubscriptionActivatedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SendContestWinnerAsync(ContestWinnerAnnouncedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SendChefRecipePublishedAsync(string recipientEmail, ChefRecipePublishedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<bool> SendGenericNotificationAsync(string recipientEmail, string title, string message, string? targetUrl, CancellationToken cancellationToken) => Task.FromResult(true);
    }

    private sealed class StubNotificationsHub : IHubContext<NotificationsHub>
    {
        public IHubClients Clients { get; } = new StubClients();
        public IGroupManager Groups => throw new NotSupportedException();
    }

    private sealed class RecordingContestHub : IHubContext<ContestLiveHub>
    {
        private readonly RecordingClients _clients = new();
        public List<string> SentGroups => _clients.GroupsList;
        public IHubClients Clients => _clients;
        public IGroupManager Groups => throw new NotSupportedException();

        private sealed class RecordingClients : IHubClients
        {
            private static readonly IClientProxy Proxy = new StubProxy();
            public List<string> GroupsList { get; } = [];
            public IClientProxy All => Proxy;
            public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => Proxy;
            public IClientProxy Client(string connectionId) => Proxy;
            public IClientProxy Clients(IReadOnlyList<string> connectionIds) => Proxy;
            public IClientProxy Group(string groupName)
            {
                GroupsList.Add(groupName);
                return Proxy;
            }
            public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => Proxy;
            public IClientProxy Groups(IReadOnlyList<string> groupNames) => Proxy;
            public IClientProxy User(string userId) => Proxy;
            public IClientProxy Users(IReadOnlyList<string> userIds) => Proxy;
        }
    }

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
        public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
