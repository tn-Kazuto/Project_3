using System.Text.Json;
using JamesThew.BillingService.Data;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Messaging;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.BillingService.Services;

/// <summary>
/// Scans elapsed subscriptions and emits SubscriptionExpiredEvent via the transactional outbox.
/// </summary>
public sealed class SubscriptionExpirationService(BillingDbContext dbContext)
{
    public async Task<int> ProcessExpiredSubscriptionsAsync(DateTime utcNow, CancellationToken cancellationToken)
    {
        var expiredBatch = await dbContext.Subscriptions
            .Where(sub => sub.Status == "ACTIVE" && sub.EndDateUtc <= utcNow &&
                          !dbContext.ExpirationMarkers.Any(marker => marker.SubscriptionId == sub.SubscriptionId))
            .OrderBy(sub => sub.EndDateUtc)
            .Take(50)
            .ToListAsync(cancellationToken);

        if (expiredBatch.Count == 0)
        {
            return 0;
        }

        var userIds = expiredBatch.Select(sub => sub.UserId).Distinct().ToArray();
        var usersWithActiveRenewal = await dbContext.Subscriptions.AsNoTracking()
            .Where(sub => userIds.Contains(sub.UserId) && sub.EndDateUtc > utcNow)
            .Select(sub => sub.UserId)
            .ToHashSetAsync(cancellationToken);

        var emailsByUser = await dbContext.SubscriberContacts.AsNoTracking()
            .Where(contact => userIds.Contains(contact.UserId))
            .ToDictionaryAsync(contact => contact.UserId, contact => contact.Email, cancellationToken);

        await using var transaction = dbContext.Database.IsRelational()
            ? await dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var emittedCount = 0;
        var notifiedUsersInBatch = new HashSet<int>();

        foreach (var subscription in expiredBatch)
        {
            subscription.Status = "EXPIRED";
            dbContext.ExpirationMarkers.Add(new SubscriptionExpirationMarker
            {
                SubscriptionId = subscription.SubscriptionId,
                UserId = subscription.UserId,
                ExpiredAtUtc = subscription.EndDateUtc,
                ProcessedAtUtc = utcNow
            });

            if (!usersWithActiveRenewal.Contains(subscription.UserId) &&
                notifiedUsersInBatch.Add(subscription.UserId))
            {
                var email = emailsByUser.TryGetValue(subscription.UserId, out var knownEmail)
                    ? knownEmail
                    : string.Empty;
                var expiredEvent = new SubscriptionExpiredEvent(
                    subscription.UserId,
                    email,
                    subscription.EndDateUtc);

                dbContext.OutboxMessages.Add(new BillingOutboxMessage
                {
                    OutboxMessageId = Guid.NewGuid(),
                    RoutingKey = MessagingConstants.RoutingKeys.SubscriptionExpired,
                    Payload = JsonSerializer.Serialize(expiredEvent),
                    CreatedAtUtc = utcNow
                });
                emittedCount++;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return emittedCount;
    }
}
