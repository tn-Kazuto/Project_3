extern alias Billing;
extern alias Catalog;
extern alias Community;
extern alias Contest;
extern alias Notification;

using System.Net;
using System.Text;
using System.Text.Json;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Messaging;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

using BillingDbContext = Billing::JamesThew.BillingService.Data.BillingDbContext;
using BillingModels = Billing::JamesThew.BillingService.Data;
using SubscriptionExpirationService = Billing::JamesThew.BillingService.Services.SubscriptionExpirationService;

using CatalogDbContext = Catalog::JamesThew.CatalogService.Data.CatalogDbContext;
using CatalogModels = Catalog::JamesThew.CatalogService.Models;
using CatalogDtos = Catalog::JamesThew.CatalogService.DTOs;
using CatalogServices = Catalog::JamesThew.CatalogService.Services;

using CommunityDbContext = Community::JamesThew.CommunityService.Data.CommunityDbContext;
using CommunityDtos = Community::JamesThew.CommunityService.DTOs;
using CommunityApplicationService = Community::JamesThew.CommunityService.Services.CommunityApplicationService;

using ContestDbContext = Contest::JamesThew.ContestService.Data.ContestDbContext;
using ContestDtos = Contest::JamesThew.ContestService.DTOs;
using ContestModels = Contest::JamesThew.ContestService.Models;
using ContestServices = Contest::JamesThew.ContestService.Services;

using NotificationDbContext = Notification::JamesThew.NotificationService.Data.NotificationDbContext;
using NotificationHubs = Notification::JamesThew.NotificationService.Hubs;
using NotificationModels = Notification::JamesThew.NotificationService.Models;
using NotificationServices = Notification::JamesThew.NotificationService.Services;

namespace backend.tests;

public sealed class PubSubIntegrationTests
{
    [Fact]
    public async Task Billing_expiration_worker_emits_expired_event_once_and_skips_renewed_users()
    {
        var options = new DbContextOptionsBuilder<BillingDbContext>()
            .UseInMemoryDatabase($"BillingExp_{Guid.NewGuid():N}")
            .Options;
        await using var dbContext = new BillingDbContext(options);
        var now = DateTime.UtcNow;

        dbContext.SubscriberContacts.Add(new BillingModels.BillingSubscriberContact
        {
            UserId = 101,
            Email = "expired@jamesthew.test",
            UpdatedAtUtc = now.AddDays(-35)
        });
        dbContext.Subscriptions.AddRange(
            new BillingModels.SubscriptionRecord
            {
                SubscriptionId = Guid.NewGuid(),
                UserId = 101,
                PlanType = "MONTHLY",
                Amount = 10m,
                StartDateUtc = now.AddDays(-31),
                EndDateUtc = now.AddDays(-1),
                Status = "ACTIVE",
                CreatedAtUtc = now.AddDays(-31)
            },
            new BillingModels.SubscriptionRecord
            {
                SubscriptionId = Guid.NewGuid(),
                UserId = 202,
                PlanType = "MONTHLY",
                Amount = 10m,
                StartDateUtc = now.AddDays(-35),
                EndDateUtc = now.AddDays(-5),
                Status = "ACTIVE",
                CreatedAtUtc = now.AddDays(-35)
            },
            new BillingModels.SubscriptionRecord
            {
                SubscriptionId = Guid.NewGuid(),
                UserId = 202,
                PlanType = "YEARLY",
                Amount = 100m,
                StartDateUtc = now.AddDays(-5),
                EndDateUtc = now.AddDays(360),
                Status = "ACTIVE",
                CreatedAtUtc = now.AddDays(-5)
            });
        await dbContext.SaveChangesAsync();

        var service = new SubscriptionExpirationService(dbContext);
        var firstRun = await service.ProcessExpiredSubscriptionsAsync(now, CancellationToken.None);
        var secondRun = await service.ProcessExpiredSubscriptionsAsync(now, CancellationToken.None);

        Assert.Equal(1, firstRun);
        Assert.Equal(0, secondRun);

        var outbox = Assert.Single(dbContext.OutboxMessages);
        Assert.Equal(MessagingConstants.RoutingKeys.SubscriptionExpired, outbox.RoutingKey);
        var payload = IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(outbox.Payload);
        Assert.Equal(101, payload.UserId);
        Assert.Equal("expired@jamesthew.test", payload.Email);
        Assert.Equal(2, await dbContext.ExpirationMarkers.CountAsync());
    }

    [Fact]
    public async Task Catalog_create_recipe_and_tip_persist_outbox_with_generated_ids()
    {
        await using var fixture = await CatalogServiceTestFixture.CreateAsync(subscriptionActive: true);
        var admin = new CatalogDtos.CatalogActor(1, "ADMIN", "Chef James", "Bearer admin-token");

        var recipeResult = await fixture.Recipes.CreateAsync(new CatalogDtos.CreateRecipeRequest
        {
            CategoryId = 1,
            Title = "Truffle Veloute",
            Ingredients = "Truffle, Cream",
            CookingProcedure = "Simmer gently",
            IsFree = true,
            ContentType = "VIDEO"
        }, admin, CancellationToken.None);

        var tipResult = await fixture.Tips.CreateAsync(new CatalogDtos.CreateTipRequest
        {
            Title = "Warm Knife Clean Slices",
            Content = "Dip blade in hot water before slicing ganache.",
            IsFree = false
        }, admin, CancellationToken.None);

        Assert.True(recipeResult.Success);
        Assert.True(tipResult.Success);
        Assert.Equal(2, await fixture.Database.OutboxMessages.CountAsync());

        var recipeOutbox = await fixture.Database.OutboxMessages
            .SingleAsync(item => item.RoutingKey == MessagingConstants.RoutingKeys.RecipePublished);
        var recipeEvent = IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(recipeOutbox.Payload);
        Assert.Equal(recipeResult.Data!.RecipeId, recipeEvent.RecipeId);
        Assert.True(recipeEvent.RecipeId > 0);
        Assert.Equal("Truffle Veloute", recipeEvent.Title);

        var tipOutbox = await fixture.Database.OutboxMessages
            .SingleAsync(item => item.RoutingKey == MessagingConstants.RoutingKeys.TipPublished);
        var tipEvent = IntegrationEventSerializer.Deserialize<TipPublishedEvent>(tipOutbox.Payload);
        Assert.Equal(tipResult.Data!.TipId, tipEvent.TipId);
        Assert.True(tipEvent.TipId > 0);
    }

    [Fact]
    public async Task Catalog_event_processor_projects_entitlement_and_feedback_count_idempotently()
    {
        var dbOptions = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase($"CatalogSync_{Guid.NewGuid():N}")
            .Options;
        await using var dbContext = new CatalogDbContext(dbOptions);
        var category = new CatalogModels.CategoryRecord { CategoryId = 1, CategoryName = "Italian" };
        dbContext.Categories.Add(category);
        dbContext.Recipes.Add(new CatalogModels.RecipeRecord
        {
            RecipeId = 55,
            AuthorId = 1,
            AuthorName = "Chef James",
            CategoryId = 1,
            Category = category,
            Title = "Osso Buco",
            Ingredients = "Veal shanks",
            CookingProcedure = "Braise slow",
            IsFree = false,
            FeedbackCount = 2,
            CreatedAt = DateTime.UtcNow
        });
        await dbContext.SaveChangesAsync();

        using var failingBillingClient = new HttpClient(new Always503Handler())
        {
            BaseAddress = new Uri("http://billing.unavailable/")
        };
        var billingClient = new CatalogServices.BillingEntitlementClient(
            failingBillingClient, NullLogger<CatalogServices.BillingEntitlementClient>.Instance);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Redis:Host"] = "127.0.0.1",
            ["Redis:Port"] = "1" // unreachable fast fail -> falls back to SQL projection
        }).Build();
        var cache = new CatalogServices.RedisCatalogCache(config, NullLogger<CatalogServices.RedisCatalogCache>.Instance);
        var entitlementService = new CatalogServices.CatalogEntitlementService(dbContext, billingClient, cache);
        var recipeService = new CatalogServices.RecipeCatalogService(
            dbContext, billingClient, cache, null, entitlementService);
        var processor = new CatalogServices.CatalogEventProcessor(
            dbContext, entitlementService, cache, NullLogger<CatalogServices.CatalogEventProcessor>.Instance);

        var activeEnd = DateTime.UtcNow.AddDays(30);
        var activatedPayload = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new SubscriptionActivatedEvent(
            77, "member77@jamesthew.test", "MONTHLY", 10m, DateTime.UtcNow, activeEnd, DateTime.UtcNow)));
        await processor.ProcessAsync(MessagingConstants.RoutingKeys.SubscriptionActivated, "evt-sub-77", activatedPayload, CancellationToken.None);

        // Even though Billing HTTP returns 503, Catalog serves paid content from local Pub/Sub projection!
        var member = new CatalogDtos.CatalogActor(77, "MEMBER", "Member 77", "Bearer valid");
        var paidRecipe = await recipeService.GetByIdAsync(55, member, CancellationToken.None);
        Assert.True(paidRecipe.Success);
        Assert.Equal("FULL", paidRecipe.Data!.AccessLevel);

        // Feedback submitted increments FeedbackCount once per EventId (idempotent Inbox)
        var feedbackPayload = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new FeedbackSubmittedEvent(
            900, 55, 77, "Member 77", 5, DateTime.UtcNow)));
        await processor.ProcessAsync(MessagingConstants.RoutingKeys.FeedbackSubmitted, "evt-fb-900", feedbackPayload, CancellationToken.None);
        await processor.ProcessAsync(MessagingConstants.RoutingKeys.FeedbackSubmitted, "evt-fb-900", feedbackPayload, CancellationToken.None);

        Assert.Equal(3, dbContext.Recipes.Single(item => item.RecipeId == 55).FeedbackCount);

        // Feedback deleted decrements FeedbackCount
        var deletePayload = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new FeedbackDeletedEvent(900, 55, DateTime.UtcNow)));
        await processor.ProcessAsync(MessagingConstants.RoutingKeys.FeedbackDeleted, "evt-fb-del-900", deletePayload, CancellationToken.None);
        Assert.Equal(2, dbContext.Recipes.Single(item => item.RecipeId == 55).FeedbackCount);

        // Subscription expired revokes paid access cleanly when Billing is unavailable
        var expiredPayload = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new SubscriptionExpiredEvent(
            77, "member77@jamesthew.test", activeEnd)));
        await processor.ProcessAsync(MessagingConstants.RoutingKeys.SubscriptionExpired, "evt-exp-77", expiredPayload, CancellationToken.None);

        var revokedResult = await recipeService.GetByIdAsync(55, member, CancellationToken.None);
        Assert.False(revokedResult.Success);
        Assert.Contains("SUBSCRIPTION_EXPIRED", revokedResult.Message);
    }

    [Fact]
    public async Task Community_feedback_share_and_delete_write_outbox_events()
    {
        var options = new DbContextOptionsBuilder<CommunityDbContext>()
            .UseInMemoryDatabase($"CommunityOutbox_{Guid.NewGuid():N}")
            .Options;
        await using var dbContext = new CommunityDbContext(options);
        var service = new CommunityApplicationService(dbContext);

        var create = await service.CreateFeedbackAsync(new CommunityDtos.CreateFeedbackRequest
        {
            RecipeId = 15,
            Comment = "Silky emulsion!",
            Rating = 5
        }, 42, "Elena", "elena@jamesthew.test", CancellationToken.None);
        Assert.True(create.Success);

        var share = await service.RecordShareAsync(15, 42, "facebook", CancellationToken.None);
        Assert.True(share.Success);

        var delete = await service.DeleteAsync(create.Data!.FeedbackId, CancellationToken.None);
        Assert.True(delete.Success);

        var keys = await dbContext.OutboxMessages
            .OrderBy(item => item.CreatedAtUtc)
            .Select(item => item.RoutingKey)
            .ToListAsync();
        Assert.Equal(
            [
                MessagingConstants.RoutingKeys.FeedbackSubmitted,
                MessagingConstants.RoutingKeys.RecipeShared,
                MessagingConstants.RoutingKeys.FeedbackDeleted
            ],
            keys);
    }

    [Fact]
    public async Task Contest_vote_writes_contest_vote_casted_event_to_outbox()
    {
        var options = new DbContextOptionsBuilder<ContestDbContext>()
            .UseInMemoryDatabase($"ContestVoteOutbox_{Guid.NewGuid():N}")
            .Options;
        await using var dbContext = new ContestDbContext(options);

        var contest = new ContestModels.ContestRecord
        {
            ContestId = 10,
            Title = "Risotto Masters",
            Description = "Carnaroli mastery",
            ContestType = "RECIPE",
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(5),
            IsActive = true,
            CreatorName = "Admin"
        };
        var entry = new ContestModels.ContestEntryRecord
        {
            EntryId = 50,
            ContestId = 10,
            Contest = contest,
            SubmitterName = "Member Chef",
            SubmitterEmail = "chef@jamesthew.test",
            Title = "Saffron Milanese",
            VoteCount = 3,
            SubmittedAt = DateTime.UtcNow
        };
        dbContext.Contests.Add(contest);
        dbContext.Entries.Add(entry);
        await dbContext.SaveChangesAsync();

        var redisConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Redis:Host"] = "127.0.0.1",
            ["Redis:Port"] = "1"
        }).Build();
        using var voteGuard = new ContestServices.RedisVoteGuard(
            redisConfig, NullLogger<ContestServices.RedisVoteGuard>.Instance);
        var service = new ContestServices.ContestApplicationService(
            dbContext, voteGuard, NullLogger<ContestServices.ContestApplicationService>.Instance);

        var voteResult = await service.VoteAsync(
            50, new ContestDtos.VoteContestEntryRequest(), userId: 99, guestVoteToken: string.Empty, CancellationToken.None);

        Assert.True(voteResult.Success);
        Assert.Equal(4, voteResult.Data!.NewVoteCount);

        var outbox = Assert.Single(dbContext.OutboxMessages);
        Assert.Equal(MessagingConstants.RoutingKeys.ContestVoteCasted, outbox.RoutingKey);
        var evt = IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>(outbox.Payload);
        Assert.Equal(10, evt.ContestId);
        Assert.Equal(50, evt.EntryId);
        Assert.Equal(4, evt.TotalVotes);
    }

    [Fact]
    public async Task Notification_processor_handles_tip_feedback_and_live_contest_vote_pushes()
    {
        var options = new DbContextOptionsBuilder<NotificationDbContext>()
            .UseInMemoryDatabase($"NotifProcessor_{Guid.NewGuid():N}")
            .Options;
        await using var dbContext = new NotificationDbContext(options);
        dbContext.Recipients.AddRange(
            new NotificationModels.NotificationRecipient { UserId = 1, Email = "admin@jamesthew.test", Role = "ADMIN", IsActive = true },
            new NotificationModels.NotificationRecipient
            {
                UserId = 2,
                Email = "member@jamesthew.test",
                Role = "MEMBER",
                IsActive = true,
                PlanType = "MONTHLY",
                SubscriptionEndUtc = DateTime.UtcNow.AddDays(30)
            });
        await dbContext.SaveChangesAsync();

        var notifHub = new RecordingHubContext<NotificationHubs.NotificationsHub>();
        var contestHub = new RecordingHubContext<NotificationHubs.ContestLiveHub>();
        var appService = new NotificationServices.NotificationApplicationService(dbContext, notifHub);
        var processor = new NotificationServices.NotificationEventProcessor(
            dbContext,
            appService,
            new NoOpEmailDispatcher(),
            NullLogger<NotificationServices.NotificationEventProcessor>.Instance,
            contestHub);

        await processor.ProcessAsync(
            MessagingConstants.RoutingKeys.TipPublished,
            Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new TipPublishedEvent(7, "Salt Crust Fish", true, 1, DateTime.UtcNow))),
            CancellationToken.None);

        await processor.ProcessAsync(
            MessagingConstants.RoutingKeys.FeedbackSubmitted,
            Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new FeedbackSubmittedEvent(88, 5, 2, "Elena", 5, DateTime.UtcNow))),
            CancellationToken.None);

        await processor.ProcessAsync(
            MessagingConstants.RoutingKeys.ContestVoteCasted,
            Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new ContestVoteCastedEvent(10, 50, 12, DateTime.UtcNow))),
            CancellationToken.None);

        var notifications = await dbContext.Notifications.ToListAsync();
        Assert.Equal(2, notifications.Count); // Member received tip notification; Admin received feedback notification
        Assert.Contains(notifications, item => item.UserId == 2 && item.TargetUrl == "/tips");
        Assert.Contains(notifications, item => item.UserId == 1 && item.Title.Contains("recipe review"));

        Assert.Contains(notifHub.SentMessages, msg => msg.Group == "2" && msg.Method == "notificationReceived");
        Assert.Contains(notifHub.SentMessages, msg => msg.Group == "1" && msg.Method == "notificationReceived");
        Assert.Contains(contestHub.SentMessages, msg => msg.Group == "contest:10" && msg.Method == "contestVoteUpdated");
    }

    [Fact]
    public void Bounded_retry_policy_dead_letters_json_errors_and_caps_attempts()
    {
        Assert.False(DeliveryRetryPolicy.CanRetry(new JsonException("bad payload"), 0));
        Assert.True(DeliveryRetryPolicy.CanRetry(new InvalidOperationException("transient"), 0));
        Assert.True(DeliveryRetryPolicy.CanRetry(new InvalidOperationException("transient"), 2));
        Assert.False(DeliveryRetryPolicy.CanRetry(new InvalidOperationException("transient"), 3));
        Assert.Equal(2, DeliveryRetryPolicy.ReadRetryCount(new Dictionary<string, object?> { [MessagingConstants.Headers.RetryCount] = 2 }));
    }

    private sealed class Always503Handler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
    }

    private sealed class NoOpEmailDispatcher : NotificationServices.IEmailDispatcher
    {
        public bool IsConfigured => false;

        public Task SendMembershipActivatedAsync(SubscriptionActivatedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SendContestWinnerAsync(ContestWinnerAnnouncedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SendChefRecipePublishedAsync(string recipientEmail, ChefRecipePublishedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<bool> SendGenericNotificationAsync(string recipientEmail, string title, string message, string? targetUrl, CancellationToken cancellationToken) => Task.FromResult(false);
    }

    private sealed class RecordingHubContext<THub> : IHubContext<THub> where THub : Hub
    {
        public List<(string Group, string Method, object?[] Args)> SentMessages { get; } = new();
        public IHubClients Clients { get; }
        public IGroupManager Groups => throw new NotSupportedException();

        public RecordingHubContext()
        {
            Clients = new RecordingClients(SentMessages);
        }

        private sealed class RecordingClients(List<(string Group, string Method, object?[] Args)> sent) : IHubClients
        {
            public IClientProxy All => new RecordingProxy("*", sent);
            public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => All;
            public IClientProxy Client(string connectionId) => All;
            public IClientProxy Clients(IReadOnlyList<string> connectionIds) => All;
            public IClientProxy Group(string groupName) => new RecordingProxy(groupName, sent);
            public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => Group(groupName);
            public IClientProxy Groups(IReadOnlyList<string> groupNames) => All;
            public IClientProxy User(string userId) => Group(userId);
            public IClientProxy Users(IReadOnlyList<string> userIds) => All;
        }

        private sealed class RecordingProxy(string groupName, List<(string Group, string Method, object?[] Args)> sent) : IClientProxy
        {
            public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default)
            {
                sent.Add((groupName, method, args));
                return Task.CompletedTask;
            }
        }
    }
}
