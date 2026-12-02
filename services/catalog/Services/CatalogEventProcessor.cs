using JamesThew.CatalogService.Data;
using JamesThew.CatalogService.Models;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Messaging;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.CatalogService.Services;

/// <summary>
/// Projects subscription entitlement and community feedback events into Catalog's local database and Redis cache.
/// </summary>
public sealed class CatalogEventProcessor(
    CatalogDbContext dbContext,
    CatalogEntitlementService entitlementService,
    RedisCatalogCache cache,
    ILogger<CatalogEventProcessor> logger)
{
    public async Task ProcessAsync(
        string routingKey,
        string? messageId,
        ReadOnlyMemory<byte> body,
        CancellationToken cancellationToken)
    {
        var eventId = IntegrationEventSerializer.ResolveEventId(messageId, routingKey, body.Span);
        if (await dbContext.ProcessedEvents.AsNoTracking().AnyAsync(item => item.EventId == eventId, cancellationToken))
        {
            return;
        }

        switch (routingKey)
        {
            case MessagingConstants.RoutingKeys.SubscriptionActivated:
                await HandleSubscriptionActivatedAsync(
                    IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(body.Span),
                    cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.SubscriptionExpired:
                await HandleSubscriptionExpiredAsync(
                    IntegrationEventSerializer.Deserialize<SubscriptionExpiredEvent>(body.Span),
                    cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.FeedbackSubmitted:
                await HandleFeedbackDeltaAsync(
                    IntegrationEventSerializer.Deserialize<FeedbackSubmittedEvent>(body.Span).RecipeId,
                    +1,
                    cancellationToken);
                break;
            case MessagingConstants.RoutingKeys.FeedbackDeleted:
                await HandleFeedbackDeltaAsync(
                    IntegrationEventSerializer.Deserialize<FeedbackDeletedEvent>(body.Span).RecipeId,
                    -1,
                    cancellationToken);
                break;
            default:
                logger.LogDebug("Catalog ignored unsupported routing key {RoutingKey}.", routingKey);
                return;
        }

        dbContext.ProcessedEvents.Add(new CatalogProcessedEvent
        {
            EventId = eventId,
            RoutingKey = routingKey,
            ProcessedAtUtc = DateTime.UtcNow
        });
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task HandleSubscriptionActivatedAsync(
        SubscriptionActivatedEvent message,
        CancellationToken cancellationToken)
    {
        var projection = await dbContext.UserEntitlements.FindAsync([message.UserId], cancellationToken);
        if (projection is null)
        {
            projection = new UserEntitlementProjection
            {
                UserId = message.UserId,
                PlanType = message.PlanType,
                IsActive = true,
                EndDateUtc = message.EndDate,
                UpdatedAtUtc = DateTime.UtcNow
            };
            dbContext.UserEntitlements.Add(projection);
        }
        else if (projection.EndDateUtc <= message.EndDate)
        {
            projection.PlanType = message.PlanType;
            projection.IsActive = true;
            projection.EndDateUtc = message.EndDate;
            projection.UpdatedAtUtc = DateTime.UtcNow;
        }

        await entitlementService.CacheProjectionAsync(message.UserId, true, projection.EndDateUtc, cancellationToken);
    }

    private async Task HandleSubscriptionExpiredAsync(
        SubscriptionExpiredEvent message,
        CancellationToken cancellationToken)
    {
        var projection = await dbContext.UserEntitlements.FindAsync([message.UserId], cancellationToken);
        if (projection is null)
        {
            projection = new UserEntitlementProjection
            {
                UserId = message.UserId,
                PlanType = "EXPIRED",
                IsActive = false,
                EndDateUtc = message.ExpiredAt,
                UpdatedAtUtc = DateTime.UtcNow
            };
            dbContext.UserEntitlements.Add(projection);
        }
        else if (projection.EndDateUtc <= message.ExpiredAt)
        {
            projection.IsActive = false;
            projection.EndDateUtc = message.ExpiredAt;
            projection.UpdatedAtUtc = DateTime.UtcNow;
        }

        await entitlementService.CacheProjectionAsync(message.UserId, false, message.ExpiredAt, cancellationToken);
    }

    private async Task HandleFeedbackDeltaAsync(
        int? recipeId,
        int delta,
        CancellationToken cancellationToken)
    {
        if (!recipeId.HasValue || recipeId.Value <= 0)
        {
            return;
        }

        var recipe = await dbContext.Recipes.FirstOrDefaultAsync(item => item.RecipeId == recipeId.Value, cancellationToken);
        if (recipe is null)
        {
            return;
        }

        recipe.FeedbackCount = Math.Max(0, recipe.FeedbackCount + delta);
        await cache.InvalidateAsync(cancellationToken);
    }
}
