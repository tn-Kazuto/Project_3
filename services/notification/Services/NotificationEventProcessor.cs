using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.Hubs;
using JamesThew.NotificationService.Models;
using JamesThew.Shared.Contracts.Constants;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Messaging;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.NotificationService.Services;

/// <summary>Projects integration events into notification records, live SignalR broadcasts, and transactional email.</summary>
public sealed class NotificationEventProcessor(
    NotificationDbContext dbContext,
    NotificationApplicationService notifications,
    IEmailDispatcher emailDispatcher,
    ILogger<NotificationEventProcessor> logger,
    IHubContext<ContestLiveHub>? contestHub = null,
    IConfiguration? configuration = null)
{
    /// <summary>Handles one RabbitMQ event using its routing key and serialized body.</summary>
    public async Task ProcessAsync(string routingKey, ReadOnlyMemory<byte> body, CancellationToken cancellationToken)
    {
        switch (routingKey)
        {
            case MessagingConstants.RoutingKeys.SubscriptionActivated:
                await ProcessSubscriptionActivatedAsync(
                    IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(body.Span), cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.SubscriptionExpired:
                await ProcessSubscriptionExpiredAsync(
                    IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(body.Span), cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.ContestCreated:
                await ProcessContestCreatedAsync(
                    IntegrationEventSerializer.Deserialize<ContestCreatedEvent>(body.Span), cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.ContestAnnounced:
                await ProcessContestWinnerAsync(
                    IntegrationEventSerializer.Deserialize<ContestWinnerAnnouncedEvent>(body.Span), cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.ContestVoteCasted:
                await ProcessContestVoteCastedAsync(
                    IntegrationEventSerializer.Deserialize<ContestVoteCastedEvent>(body.Span), cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.RecipePublished:
                await ProcessRecipePublishedAsync(
                    IntegrationEventSerializer.Deserialize<RecipePublishedEvent>(body.Span), cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.TipPublished:
                await ProcessTipPublishedAsync(
                    IntegrationEventSerializer.Deserialize<TipPublishedEvent>(body.Span), cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.FeedbackSubmitted:
                await ProcessFeedbackSubmittedAsync(
                    IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>(body.Span), cancellationToken);
                break;
            default:
                logger.LogWarning("Ignoring unsupported integration event {RoutingKey}", routingKey);
                break;
        }
    }

    private async Task ProcessSubscriptionActivatedAsync(SubscriptionActivatedEvent message, CancellationToken cancellationToken)
    {
        var recipient = await dbContext.Recipients.FindAsync([message.UserId], cancellationToken);
        if (recipient is null)
        {
            recipient = new NotificationRecipient { UserId = message.UserId };
            dbContext.Recipients.Add(recipient);
        }

        var normalizedEndUtc = DateTime.SpecifyKind(message.EndDate,
            message.EndDate.Kind == DateTimeKind.Unspecified ? DateTimeKind.Utc : message.EndDate.Kind).ToUniversalTime();

        recipient.Email = message.Email;
        recipient.Role = "MEMBER";
        recipient.PlanType = message.PlanType;
        recipient.SubscriptionEndUtc = normalizedEndUtc;
        recipient.IsActive = normalizedEndUtc > DateTime.UtcNow;
        recipient.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        var eventKey = $"subscription.activated:{message.UserId}:{message.Timestamp.Ticks}";
        await AddNotificationsAsync(
            [CreateNotification(message.UserId, "Welcome to Chef James Thew VIP Pass!",
                $"Your {message.PlanType} pass (${message.Amount:N2}) is activated. You will now automatically receive instant alerts whenever Chef James Thew publishes new recipes.",
                "/recipes", eventKey)],
            cancellationToken);

        await emailDispatcher.SendMembershipActivatedAsync(message, cancellationToken);
    }

    private async Task ProcessSubscriptionExpiredAsync(SubscriptionExpiredEvent message, CancellationToken cancellationToken)
    {
        var recipient = await dbContext.Recipients.FindAsync([message.UserId], cancellationToken);
        if (recipient is not null)
        {
            recipient.IsActive = false;
            recipient.SubscriptionEndUtc = DateTime.SpecifyKind(message.ExpiredAt,
                message.ExpiredAt.Kind == DateTimeKind.Unspecified ? DateTimeKind.Utc : message.ExpiredAt.Kind).ToUniversalTime();
            recipient.UpdatedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var eventKey = $"subscription.expired:{message.UserId}:{message.ExpiredAt.Ticks}";
        await AddNotificationsAsync(
            [CreateNotification(message.UserId, "Your VIP pass has expired",
                "Renew your membership to regain access to members-only recipes and masterclasses.",
                "/profile", eventKey)],
            cancellationToken);
    }

    private async Task ProcessContestCreatedAsync(ContestCreatedEvent message, CancellationToken cancellationToken)
    {
        var eventKey = $"contest.created:{message.ContestId}";
        var activeSubscriberIds = await GetActivePaidSubscriberIdsAsync(message.CreatedBy, cancellationToken);

        if (activeSubscriberIds.Count == 0)
        {
            return;
        }

        var typeLabel = message.ContestType.Equals("TIP", StringComparison.OrdinalIgnoreCase)
            ? "cooking tip"
            : "recipe";

        var items = activeSubscriberIds.Select(userId => CreateNotification(
            userId,
            $"New contest: {message.Title}",
            $"{message.CreatorName} launched a new {typeLabel} contest! Submit your entry before {message.EndDate:MMM dd, yyyy}.",
            $"/contests/{message.ContestId}",
            $"{eventKey}:user:{userId}"));

        await AddNotificationsAsync(items, cancellationToken);
        logger.LogInformation(
            "Delivered automatic contest notification for ContestId {ContestId} ({Title}) to {Count} active paid subscribers.",
            message.ContestId,
            message.Title,
            activeSubscriberIds.Count);
    }

    private async Task ProcessContestWinnerAsync(ContestWinnerAnnouncedEvent message, CancellationToken cancellationToken)
    {
        var eventKey = $"contest.announced:{message.ContestId}:{message.WinnerEntryId}";
        var activeSubscriberIds = await GetActivePaidSubscriberIdsAsync(null, cancellationToken);

        var notificationsToCreate = activeSubscriberIds.Select(userId => CreateNotification(
            userId,
            "A new culinary contest champion has been crowned",
            $"{message.WinnerName} won {message.ContestTitle} with '{message.PrizeDetails}'.",
            "/announcements",
            $"{eventKey}:user:{userId}")).ToList();

        if (message.WinnerUserId is int winnerUserId && activeSubscriberIds.Contains(winnerUserId))
        {
            notificationsToCreate.Add(CreateNotification(
                winnerUserId,
                "Grand Champion Honors!",
                $"Chef James Thew has crowned you the winner of {message.ContestTitle}!",
                "/announcements",
                $"{eventKey}:winner:{winnerUserId}"));
        }

        await AddNotificationsAsync(notificationsToCreate, cancellationToken);
        await emailDispatcher.SendContestWinnerAsync(message, cancellationToken);
    }

    private async Task ProcessContestVoteCastedAsync(ContestVoteCastedEvent message, CancellationToken cancellationToken)
    {
        if (contestHub is null)
        {
            return;
        }

        await contestHub.Clients.Group(ContestLiveHub.GroupName(message.ContestId))
            .SendAsync("contestVoteUpdated", new
            {
                contestId = message.ContestId,
                entryId = message.EntryId,
                totalVotes = message.TotalVotes,
                votedAt = message.VotedAt
            }, cancellationToken);
    }

    /// <summary>Fanout Pub/Sub Subscriber 1: Delivers in-app web &amp; FCM push notifications exclusively to active paid subscribers.</summary>
    public async Task ProcessChefRecipeWebNotificationAsync(ReadOnlyMemory<byte> body, CancellationToken cancellationToken)
    {
        var message = IntegrationEventSerializer.Deserialize<ChefRecipePublishedEvent>(body.Span);
        var eventKey = $"recipe.published:{message.RecipeId}";
        var paidSubscriberIds = await GetActivePaidSubscriberIdsAsync(message.AuthorId, cancellationToken);

        var tierLabel = message.IsFree ? "complimentary" : "VIP members-only";
        var items = paidSubscriberIds.Select(userId => CreateNotification(
            userId,
            $"{message.ChefName} published a new recipe: {message.Title}",
            $"Explore this new {tierLabel} {message.ContentType.ToLowerInvariant()} in {message.CategoryName}.",
            $"/recipes/{message.RecipeId}",
            $"{eventKey}:user:{userId}"));

        await AddNotificationsAsync(items, cancellationToken);
        logger.LogInformation(
            "Delivered automatic recipe notification for RecipeId {RecipeId} ({Title}) to {Count} active paid subscribers.",
            message.RecipeId,
            message.Title,
            paidSubscriberIds.Count);
    }

    /// <summary>Fanout Pub/Sub Subscriber 2: Dispatches email alerts to all active paid subscribers.</summary>
    public async Task ProcessChefRecipeEmailNotificationAsync(ReadOnlyMemory<byte> body, CancellationToken cancellationToken)
    {
        var message = IntegrationEventSerializer.Deserialize<ChefRecipePublishedEvent>(body.Span);
        var now = DateTime.UtcNow;

        var paidSubscriberEmails = await dbContext.Recipients.AsNoTracking()
            .Where(recipient => recipient.IsActive
                && recipient.Role == "MEMBER"
                && recipient.SubscriptionEndUtc != null
                && recipient.SubscriptionEndUtc > now
                && recipient.UserId != message.AuthorId)
            .Select(recipient => recipient.Email)
            .Distinct()
            .ToListAsync(cancellationToken);

        foreach (var email in paidSubscriberEmails)
        {
            await emailDispatcher.SendChefRecipePublishedAsync(email, message, cancellationToken);
        }

        logger.LogInformation(
            "Processed email recipe alert for RecipeId {RecipeId} ({Title}) across {Count} active paid subscribers.",
            message.RecipeId,
            message.Title,
            paidSubscriberEmails.Count);
    }

    private async Task ProcessRecipePublishedAsync(RecipePublishedEvent message, CancellationToken cancellationToken)
    {
        var eventKey = $"recipe.published:{message.RecipeId}";
        var recipientIds = await GetActivePaidSubscriberIdsAsync(message.AuthorId, cancellationToken);

        var items = recipientIds.Select(userId => CreateNotification(
            userId,
            $"New recipe: {message.Title}",
            $"A new {message.ContentType.ToLowerInvariant()} was added to {message.CategoryName}.",
            $"/recipes/{message.RecipeId}",
            $"{eventKey}:user:{userId}"));

        await AddNotificationsAsync(items, cancellationToken);
    }

    private async Task ProcessTipPublishedAsync(TipPublishedEvent message, CancellationToken cancellationToken)
    {
        var eventKey = $"tip.published:{message.TipId}";
        var recipientIds = await GetActivePaidSubscriberIdsAsync(message.AuthorId, cancellationToken);

        var items = recipientIds.Select(userId => CreateNotification(
            userId,
            $"New culinary tip: {message.Title}",
            "Chef James Thew's community shared a new kitchen technique.",
            "/tips",
            $"{eventKey}:user:{userId}"));

        await AddNotificationsAsync(items, cancellationToken);
    }

    private Task<List<int>> GetActivePaidSubscriberIdsAsync(int? excludeUserId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return dbContext.Recipients.AsNoTracking()
            .Where(recipient => recipient.IsActive
                && recipient.Role == AppConstants.Roles.Member
                && recipient.SubscriptionEndUtc != null
                && recipient.SubscriptionEndUtc > now
                && (!excludeUserId.HasValue || recipient.UserId != excludeUserId.Value))
            .Select(recipient => recipient.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    private async Task ProcessFeedbackSubmittedAsync(FeedbackSubmittedEvent message, CancellationToken cancellationToken)
    {
        var eventKey = $"feedback.submitted:{message.FeedbackId}";
        var adminIds = await dbContext.Recipients.AsNoTracking()
            .Where(recipient => recipient.Role == AppConstants.Roles.Admin &&
                                (!message.UserId.HasValue || recipient.UserId != message.UserId.Value))
            .Select(recipient => recipient.UserId)
            .ToListAsync(cancellationToken);

        var title = message.RecipeId.HasValue
            ? "New recipe review received"
            : "New site feedback received";
        var ratingText = message.Rating.HasValue ? $" ({message.Rating}/5 stars)" : string.Empty;
        var targetUrl = message.RecipeId.HasValue ? $"/recipes/{message.RecipeId}" : "/admin";

        var items = adminIds.Select(adminId => CreateNotification(
            adminId,
            title,
            $"{message.SenderName} submitted new feedback{ratingText}.",
            targetUrl,
            $"{eventKey}:admin:{adminId}")).ToList();

        if (message.RecipeId.HasValue)
        {
            var recipeOwner = await LookupRecipeOwnerAsync(message.RecipeId.Value, cancellationToken);
            if (recipeOwner is not null &&
                (!message.UserId.HasValue || recipeOwner.Value.AuthorId != message.UserId.Value) &&
                !adminIds.Contains(recipeOwner.Value.AuthorId))
            {
                items.Add(CreateNotification(
                    recipeOwner.Value.AuthorId,
                    "New comment on your recipe",
                    $"{message.SenderName} commented on your recipe \"{recipeOwner.Value.Title}\"{ratingText}.",
                    targetUrl,
                    $"{eventKey}:author:{recipeOwner.Value.AuthorId}"));
            }
        }

        if (items.Count == 0)
        {
            return;
        }

        await AddNotificationsAsync(items, cancellationToken);
    }

    private async Task<(int AuthorId, string Title)?> LookupRecipeOwnerAsync(int recipeId, CancellationToken cancellationToken)
    {
        var baseConnection = configuration?.GetConnectionString("CatalogConnection")
            ?? configuration?.GetConnectionString("NotificationConnection");
        if (string.IsNullOrWhiteSpace(baseConnection))
        {
            return null;
        }

        try
        {
            var builder = new SqlConnectionStringBuilder(baseConnection);
            if (string.IsNullOrWhiteSpace(configuration?.GetConnectionString("CatalogConnection")))
            {
                builder.InitialCatalog = "JamesThewCatalogDb";
            }

            await using var connection = new SqlConnection(builder.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT TOP (1) AuthorId, Title FROM dbo.Recipes WHERE RecipeId = @recipeId;";
            command.Parameters.AddWithValue("@recipeId", recipeId);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken) && !reader.IsDBNull(0))
            {
                var authorId = reader.GetInt32(0);
                var recipeTitle = reader.IsDBNull(1) ? "your recipe" : reader.GetString(1);
                return (authorId, recipeTitle);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogDebug(ex, "Could not resolve recipe author for recipe {RecipeId}.", recipeId);
        }

        return null;
    }

    private async Task AddNotificationsAsync(IEnumerable<NotificationRecord> candidates, CancellationToken cancellationToken)
    {
        var candidateList = candidates.ToList();
        var additions = new List<NotificationRecord>();
        foreach (var batch in candidateList.Chunk(500))
        {
            var eventKeys = batch.Select(notification => notification.EventKey!).ToArray();
            var existingKeys = await dbContext.Notifications.AsNoTracking()
                .Where(notification => eventKeys.Contains(notification.EventKey!))
                .Select(notification => notification.EventKey!)
                .ToHashSetAsync(cancellationToken);

            foreach (var candidate in batch)
            {
                if (!existingKeys.Contains(candidate.EventKey!))
                {
                    additions.Add(candidate);
                }
            }
        }

        await notifications.PersistAndPushAsync(additions, cancellationToken);
    }

    private static NotificationRecord CreateNotification(
        int userId,
        string title,
        string message,
        string targetUrl,
        string eventKey) => new()
    {
        UserId = userId,
        Title = title,
        Message = message,
        TargetUrl = targetUrl,
        IsRead = false,
        CreatedAt = DateTime.UtcNow,
        EventKey = eventKey
    };
}
