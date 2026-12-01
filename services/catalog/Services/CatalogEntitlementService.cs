using JamesThew.CatalogService.Data;
using JamesThew.CatalogService.DTOs;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.CatalogService.Services;

/// <summary>
/// Resolves paid catalog access from local pub/sub projections and Redis before falling back to Billing HTTP.
/// </summary>
public sealed class CatalogEntitlementService(
    CatalogDbContext dbContext,
    BillingEntitlementClient entitlementClient,
    RedisCatalogCache cache)
{
    private sealed record CachedEntitlement(bool IsActive, DateTime EndDateUtc);

    public async Task<SubscriptionAccess> GetAccessAsync(CatalogActor actor, CancellationToken cancellationToken)
    {
        if (actor.IsAdmin || actor.IsChef) return SubscriptionAccess.Active;
        if (!actor.IsMember || actor.UserId is null) return SubscriptionAccess.Inactive;

        var userId = actor.UserId.Value;
        var now = DateTime.UtcNow;
        var redisKey = BuildCacheKey(userId);
        var cached = await cache.ReadJsonAsync<CachedEntitlement>(redisKey, cancellationToken);
        if (cached is not null)
        {
            if (cached.IsActive && cached.EndDateUtc > now)
            {
                return SubscriptionAccess.Active;
            }
        }

        var projection = await dbContext.UserEntitlements.AsNoTracking()
            .FirstOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        if (projection is not null && projection.IsActive && projection.EndDateUtc > now)
        {
            var ttlSeconds = Math.Clamp((int)(projection.EndDateUtc - now).TotalSeconds, 1, 60);
            await cache.WriteJsonAsync(redisKey, new CachedEntitlement(true, projection.EndDateUtc), ttlSeconds, cancellationToken);
            return SubscriptionAccess.Active;
        }

        var remoteAccess = await entitlementClient.GetAccessAsync(actor.AuthorizationHeader, cancellationToken);
        if (remoteAccess == SubscriptionAccess.Unavailable && projection is not null && (!projection.IsActive || projection.EndDateUtc <= now))
        {
            return SubscriptionAccess.Inactive;
        }

        return remoteAccess;
    }

    public Task CacheProjectionAsync(int userId, bool isActive, DateTime endDateUtc, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var ttlSeconds = isActive && endDateUtc > now
            ? Math.Clamp((int)(endDateUtc - now).TotalSeconds, 1, 60)
            : 30;
        return cache.WriteJsonAsync(BuildCacheKey(userId), new CachedEntitlement(isActive, endDateUtc), ttlSeconds, cancellationToken);
    }

    private static string BuildCacheKey(int userId) => $"catalog:entitlement:{userId}";
}
