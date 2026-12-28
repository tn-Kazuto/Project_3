using JamesThew.CatalogService.Data;
using JamesThew.CatalogService.DTOs;
using JamesThew.CatalogService.Messaging;
using JamesThew.CatalogService.Models;
using JamesThew.Shared.Contracts.DTOs.Common;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Helpers;
using JamesThew.Shared.Contracts.Messaging;
using JamesThew.Shared.Contracts.Security;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.CatalogService.Services;

public sealed class RecipeCatalogService(
    CatalogDbContext dbContext,
    BillingEntitlementClient entitlementClient,
    RedisCatalogCache cache,
    CatalogEventPublisher? eventPublisher = null,
    CatalogEntitlementService? entitlementService = null)
{
    private const int CacheTtlSeconds = 60;
    private readonly CatalogEntitlementService _entitlementService =
        entitlementService ?? new CatalogEntitlementService(dbContext, entitlementClient, cache);

    public async Task<ApiResponse<IEnumerable<RecipeDto>>> GetAllAsync(
        string? search,
        int? categoryId,
        string? contentType,
        bool? isFreeOnly,
        CatalogActor actor,
        CancellationToken cancellationToken,
        bool includePreviews = false,
        string? sortBy = null)
    {
        var hasFullAccess = await HasFullPremiumAccessAsync(actor, cancellationToken);
        var limitToFree = isFreeOnly == true || (!hasFullAccess && !includePreviews);
        var paidOnly = (hasFullAccess || includePreviews) && !limitToFree && isFreeOnly == false;
        var cacheKey = !hasFullAccess && !includePreviews
            ? await BuildListCacheKeyAsync(search, categoryId, contentType, sortBy, cancellationToken)
            : null;

        if (cacheKey is not null)
        {
            var cached = await cache.ReadJsonAsync<List<RecipeDto>>(cacheKey, cancellationToken);
            if (cached is not null)
            {
                var visible = await RetainCurrentlyFreeAsync(cached, cancellationToken);
                return ApiResponse<IEnumerable<RecipeDto>>.Ok(visible);
            }
        }

        var recipes = await ApplySort(BuildQuery(search, categoryId, contentType, limitToFree, paidOnly), sortBy)
            .Take(50)
            .ToListAsync(cancellationToken);
        var result = recipes.Select(recipe => MapForViewer(recipe, hasFullAccess)).ToList();
        if (cacheKey is not null)
        {
            await cache.WriteJsonAsync(cacheKey, result, CacheTtlSeconds, cancellationToken);
        }

        return ApiResponse<IEnumerable<RecipeDto>>.Ok(result);
    }

    public async Task<ApiResponse<PagedResult<RecipeDto>>> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        int? categoryId,
        string? contentType,
        bool? isFreeOnly,
        CatalogActor actor,
        CancellationToken cancellationToken,
        bool includePreviews = false,
        string? sortBy = null)
    {
        var hasFullAccess = await HasFullPremiumAccessAsync(actor, cancellationToken);
        var limitToFree = isFreeOnly == true || (!hasFullAccess && !includePreviews);
        var paidOnly = (hasFullAccess || includePreviews) && !limitToFree && isFreeOnly == false;
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 50);
        var cacheKey = !hasFullAccess && !includePreviews
            ? await BuildPageCacheKeyAsync(search, categoryId, contentType, sortBy, safePage, safePageSize, cancellationToken)
            : null;

        if (cacheKey is not null)
        {
            var cached = await cache.ReadJsonAsync<PagedResult<RecipeDto>>(cacheKey, cancellationToken);
            if (cached is not null)
            {
                cached.Items = await RetainCurrentlyFreeAsync(cached.Items.ToList(), cancellationToken);
                return ApiResponse<PagedResult<RecipeDto>>.Ok(cached);
            }
        }

        var query = BuildQuery(search, categoryId, contentType, limitToFree, paidOnly);
        var totalCount = await query.CountAsync(cancellationToken);
        var recipes = await ApplySort(query, sortBy)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(cancellationToken);
        var result = new PagedResult<RecipeDto>
        {
            Items = recipes.Select(recipe => MapForViewer(recipe, hasFullAccess)).ToList(),
            TotalCount = totalCount,
            PageIndex = safePage,
            PageSize = safePageSize
        };

        if (cacheKey is not null)
        {
            await cache.WriteJsonAsync(cacheKey, result, CacheTtlSeconds, cancellationToken);
        }

        return ApiResponse<PagedResult<RecipeDto>>.Ok(result);
    }

    public async Task<ApiResponse<CatalogPopularityAnalyticsDto>> GetPopularityAnalyticsAsync(
        int limit,
        CancellationToken cancellationToken)
    {
        var safeLimit = Math.Clamp(limit, 1, 50);
        var recipes = await dbContext.Recipes.AsNoTracking()
            .Include(r => r.Category)
            .ToListAsync(cancellationToken);
        var tips = await dbContext.Tips.AsNoTracking()
            .ToListAsync(cancellationToken);

        var topRecipes = recipes
            .Select(r => new TopRecipeStatDto
            {
                RecipeId = r.RecipeId,
                Title = r.Title,
                AuthorId = r.AuthorId,
                AuthorName = r.AuthorName,
                CategoryName = r.Category?.CategoryName ?? "Culinary",
                IsFree = r.IsFree,
                ContentType = r.ContentType,
                ViewCount = r.ViewCount,
                ShareCount = r.ShareCount,
                FeedbackCount = r.FeedbackCount,
                EngagementScore = r.ViewCount + (r.ShareCount * 3) + (r.FeedbackCount * 5),
                CreatedAt = r.CreatedAt
            })
            .OrderByDescending(r => r.EngagementScore)
            .ThenByDescending(r => r.ViewCount)
            .ThenByDescending(r => r.CreatedAt)
            .Take(safeLimit)
            .ToList();

        var topTips = tips
            .Select(t => new TopTipStatDto
            {
                TipId = t.TipId,
                Title = t.Title,
                AuthorId = t.AuthorId,
                AuthorName = t.AuthorName,
                IsFree = t.IsFree,
                HasVideo = !string.IsNullOrWhiteSpace(t.VideoUrl),
                ViewCount = t.ViewCount,
                CreatedAt = t.CreatedAt
            })
            .OrderByDescending(t => t.ViewCount)
            .ThenByDescending(t => t.CreatedAt)
            .Take(safeLimit)
            .ToList();

        var creatorMap = new Dictionary<int, TopCreatorStatDto>();
        foreach (var r in recipes)
        {
            if (!creatorMap.TryGetValue(r.AuthorId, out var creator))
            {
                creator = new TopCreatorStatDto { AuthorId = r.AuthorId, AuthorName = r.AuthorName };
                creatorMap[r.AuthorId] = creator;
            }
            creator.RecipeCount += 1;
            creator.TotalViews += r.ViewCount;
            creator.TotalShares += r.ShareCount;
            creator.TotalFeedbacks += r.FeedbackCount;
        }

        foreach (var t in tips)
        {
            if (!creatorMap.TryGetValue(t.AuthorId, out var creator))
            {
                creator = new TopCreatorStatDto { AuthorId = t.AuthorId, AuthorName = t.AuthorName };
                creatorMap[t.AuthorId] = creator;
            }
            creator.TipCount += 1;
            creator.TotalViews += t.ViewCount;
        }

        foreach (var creator in creatorMap.Values)
        {
            creator.EngagementScore = creator.TotalViews + (creator.TotalShares * 3) + (creator.TotalFeedbacks * 5);
        }

        var topCreators = creatorMap.Values
            .OrderByDescending(c => c.EngagementScore)
            .ThenByDescending(c => c.RecipeCount + c.TipCount)
            .Take(safeLimit)
            .ToList();

        return ApiResponse<CatalogPopularityAnalyticsDto>.Ok(new CatalogPopularityAnalyticsDto
        {
            TotalRecipeViews = recipes.Sum(r => r.ViewCount),
            TotalTipViews = tips.Sum(t => t.ViewCount),
            TotalRecipeShares = recipes.Sum(r => r.ShareCount),
            TotalRecipeFeedbacks = recipes.Sum(r => r.FeedbackCount),
            TopRecipes = topRecipes,
            TopTips = topTips,
            TopCreators = topCreators
        });
    }

    public async Task<ApiResponse<RecipeDto>> GetByIdAsync(
        int id,
        CatalogActor actor,
        CancellationToken cancellationToken)
    {
        var recipe = await dbContext.Recipes.AsNoTracking().Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.RecipeId == id, cancellationToken);
        if (recipe is null) return ApiResponse<RecipeDto>.Fail("Recipe not found.");

        if (!recipe.IsFree)
        {
            if (actor.UserId is null)
            {
                await IncrementViewCountAsync(recipe.RecipeId, cancellationToken);
                recipe.ViewCount += 1;
                return ApiResponse<RecipeDto>.Ok(
                    MapToPreviewDto(recipe),
                    "PREVIEW: Viewing complimentary 30% access of exclusive recipe.");
            }

            var access = await GetPremiumAccessAsync(actor, cancellationToken);
            if (access == SubscriptionAccess.Inactive)
            {
                return ApiResponse<RecipeDto>.Fail(
                    "SUBSCRIPTION_EXPIRED: Please renew your pass to view secret recipes.");
            }

            if (access == SubscriptionAccess.Unavailable)
            {
                return ApiResponse<RecipeDto>.Fail("SUBSCRIPTION_STATUS_UNAVAILABLE: Please retry shortly.");
            }
        }

        await IncrementViewCountAsync(recipe.RecipeId, cancellationToken);
        recipe.ViewCount += 1;
        return ApiResponse<RecipeDto>.Ok(MapToDto(recipe));
    }

    public async Task<ApiResponse<IEnumerable<RecipeDto>>> GetMyRecipesAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var recipes = await dbContext.Recipes.AsNoTracking().Include(recipe => recipe.Category)
            .Where(recipe => recipe.AuthorId == userId)
            .OrderByDescending(recipe => recipe.CreatedAt)
            .ToListAsync(cancellationToken);
        return ApiResponse<IEnumerable<RecipeDto>>.Ok(recipes.Select(MapToDto).ToList());
    }

    public async Task<ApiResponse<RecipeDto>> CreateAsync(
        CreateRecipeRequest request,
        CatalogActor actor,
        CancellationToken cancellationToken)
    {
        if (ProfanityGuard.ContainsProfanity(request.Title, request.Ingredients, request.CookingProcedure))
        {
            return ApiResponse<RecipeDto>.Fail(ProfanityGuard.DefaultViolationMessage);
        }

        var category = await dbContext.Categories
            .FirstOrDefaultAsync(item => item.CategoryId == request.CategoryId, cancellationToken);
        if (category is null)
        {
            return ApiResponse<RecipeDto>.Fail("Selected category does not exist.");
        }

        var recipe = new RecipeRecord
        {
            AuthorId = actor.UserId!.Value,
            AuthorName = ResolveAuthorName(actor),
            CategoryId = category.CategoryId,
            Title = request.Title.Trim(),
            Ingredients = request.Ingredients.Trim(),
            CookingProcedure = request.CookingProcedure.Trim(),
            ImageUrl = request.ImageUrl?.Trim(),
            IsFree = actor.IsAdmin && request.IsFree,
            ContentType = NormalizeContentType(request.ContentType),
            VideoUrl = request.VideoUrl?.Trim(),
            ThumbnailUrl = request.ThumbnailUrl?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await using var transaction = dbContext.Database.IsRelational()
            ? await dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        dbContext.Recipes.Add(recipe);
        await dbContext.SaveChangesAsync(cancellationToken);

        var recipeEvent = new RecipePublishedEvent(
            recipe.RecipeId,
            recipe.Title,
            category.CategoryName,
            recipe.IsFree,
            recipe.ContentType,
            recipe.AuthorId,
            recipe.CreatedAt);
        dbContext.OutboxMessages.Add(new CatalogOutboxMessage
        {
            OutboxMessageId = Guid.NewGuid(),
            RoutingKey = MessagingConstants.RoutingKeys.RecipePublished,
            Payload = IntegrationEventSerializer.SerializePayload(recipeEvent),
            CreatedAtUtc = DateTime.UtcNow
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        recipe.Category = category;
        await cache.InvalidateAsync(cancellationToken);
        if ((actor.IsAdmin || actor.IsChef) && eventPublisher is not null)
        {
            var chefName = string.IsNullOrWhiteSpace(recipe.AuthorName) || recipe.AuthorName == "Unknown"
                ? "Chef James Thew"
                : recipe.AuthorName;
            await eventPublisher.PublishChefRecipeBroadcastAsync(new ChefRecipePublishedEvent(
                recipe.RecipeId,
                recipe.Title,
                category.CategoryName,
                chefName,
                recipe.IsFree,
                recipe.ContentType,
                recipe.AuthorId,
                recipe.CreatedAt), cancellationToken);
        }
        return ApiResponse<RecipeDto>.Ok(MapToDto(recipe), "Recipe created successfully.");
    }

    public async Task<ApiResponse<RecipeDto>> UpdateAsync(
        int id,
        UpdateRecipeRequest request,
        CatalogActor actor,
        CancellationToken cancellationToken)
    {
        if (ProfanityGuard.ContainsProfanity(request.Title, request.Ingredients, request.CookingProcedure))
        {
            return ApiResponse<RecipeDto>.Fail(ProfanityGuard.DefaultViolationMessage);
        }

        var recipe = await dbContext.Recipes.Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.RecipeId == id, cancellationToken);
        if (recipe is null) return ApiResponse<RecipeDto>.Fail("Recipe not found.");
        if (!actor.IsAdmin && recipe.AuthorId != actor.UserId)
        {
            return ApiResponse<RecipeDto>.Fail(
                "FORBIDDEN: You do not have permission to update recipes authored by another user.");
        }

        var category = await dbContext.Categories
            .FirstOrDefaultAsync(item => item.CategoryId == request.CategoryId, cancellationToken);
        if (category is null) return ApiResponse<RecipeDto>.Fail("Selected category does not exist.");

        recipe.Title = request.Title.Trim();
        recipe.CategoryId = category.CategoryId;
        recipe.Category = category;
        recipe.Ingredients = request.Ingredients.Trim();
        recipe.CookingProcedure = request.CookingProcedure.Trim();
        recipe.ImageUrl = request.ImageUrl?.Trim();
        recipe.ContentType = string.IsNullOrWhiteSpace(request.ContentType)
            ? recipe.ContentType
            : NormalizeContentType(request.ContentType);
        recipe.VideoUrl = request.VideoUrl?.Trim();
        recipe.ThumbnailUrl = request.ThumbnailUrl?.Trim();
        recipe.UpdatedAt = DateTime.UtcNow;
        if (actor.IsAdmin) recipe.IsFree = request.IsFree;

        await dbContext.SaveChangesAsync(cancellationToken);
        await cache.InvalidateAsync(cancellationToken);
        return ApiResponse<RecipeDto>.Ok(MapToDto(recipe), "Recipe updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(
        int id,
        CatalogActor actor,
        CancellationToken cancellationToken)
    {
        var recipe = await dbContext.Recipes.FirstOrDefaultAsync(item => item.RecipeId == id, cancellationToken);
        if (recipe is null) return ApiResponse<bool>.Fail("Recipe not found.");
        if (!actor.IsAdmin && recipe.AuthorId != actor.UserId)
        {
            return ApiResponse<bool>.Fail(
                "FORBIDDEN: You do not have permission to delete recipes authored by another user.");
        }

        dbContext.Recipes.Remove(recipe);
        await dbContext.SaveChangesAsync(cancellationToken);
        await cache.InvalidateAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Recipe deleted successfully.");
    }

    private async Task<bool> HasFullPremiumAccessAsync(
        CatalogActor actor,
        CancellationToken cancellationToken)
    {
        if (actor.IsAdmin || actor.IsChef) return true;
        if (actor.IsMember)
        {
            return await GetPremiumAccessAsync(actor, cancellationToken) == SubscriptionAccess.Active;
        }

        return false;
    }

    private Task<SubscriptionAccess> GetPremiumAccessAsync(CatalogActor actor, CancellationToken cancellationToken) =>
        _entitlementService.GetAccessAsync(actor, cancellationToken);

    private IQueryable<RecipeRecord> BuildQuery(
        string? search,
        int? categoryId,
        string? contentType,
        bool limitToFree,
        bool paidOnly)
    {
        var query = dbContext.Recipes.AsNoTracking().Include(recipe => recipe.Category).AsQueryable();
        if (limitToFree) query = query.Where(recipe => recipe.IsFree);
        else if (paidOnly) query = query.Where(recipe => !recipe.IsFree);
        if (categoryId is > 0) query = query.Where(recipe => recipe.CategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(contentType))
        {
            var normalizedType = contentType.Trim().ToUpperInvariant();
            query = query.Where(recipe => recipe.ContentType == normalizedType);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(recipe => recipe.Title.ToLower().Contains(term) ||
                recipe.Ingredients.ToLower().Contains(term));
        }

        return query;
    }

    private async Task IncrementViewCountAsync(int recipeId, CancellationToken cancellationToken)
    {
        if (dbContext.Database.IsRelational())
        {
            await dbContext.Recipes
                .Where(item => item.RecipeId == recipeId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.ViewCount, item => item.ViewCount + 1), cancellationToken);
        }
        else
        {
            var tracked = await dbContext.Recipes.FirstOrDefaultAsync(item => item.RecipeId == recipeId, cancellationToken);
            if (tracked is not null)
            {
                tracked.ViewCount += 1;
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }

    private static IQueryable<RecipeRecord> ApplySort(IQueryable<RecipeRecord> query, string? sortBy) =>
        sortBy?.Trim().ToLowerInvariant() switch
        {
            "most_popular" => query
                .OrderByDescending(r => r.ViewCount + (r.ShareCount * 3) + (r.FeedbackCount * 5))
                .ThenByDescending(r => r.ViewCount)
                .ThenByDescending(r => r.RecipeId),
            "most_viewed" => query
                .OrderByDescending(r => r.ViewCount)
                .ThenByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.RecipeId),
            "most_shared" => query
                .OrderByDescending(r => r.ShareCount)
                .ThenByDescending(r => r.ViewCount)
                .ThenByDescending(r => r.RecipeId),
            "most_reviewed" => query
                .OrderByDescending(r => r.FeedbackCount)
                .ThenByDescending(r => r.ViewCount)
                .ThenByDescending(r => r.RecipeId),
            "oldest" => query
                .OrderBy(r => r.CreatedAt)
                .ThenBy(r => r.RecipeId),
            _ => query
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.RecipeId)
        };

    private async Task<string> BuildListCacheKeyAsync(
        string? search,
        int? categoryId,
        string? contentType,
        string? sortBy,
        CancellationToken cancellationToken)
    {
        var versionedPrefix = await cache.VersionedKeyAsync("catalog:recipes:list", cancellationToken);
        var hash = CatalogCacheJson.HashKey(search, categoryId?.ToString(), contentType, sortBy);
        return $"{versionedPrefix}:{hash}";
    }

    private async Task<string> BuildPageCacheKeyAsync(
        string? search,
        int? categoryId,
        string? contentType,
        string? sortBy,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var versionedPrefix = await cache.VersionedKeyAsync("catalog:recipes:page", cancellationToken);
        var hash = CatalogCacheJson.HashKey(search, categoryId?.ToString(), contentType, sortBy,
            page.ToString(), pageSize.ToString());
        return $"{versionedPrefix}:{hash}";
    }

    private async Task<List<RecipeDto>> RetainCurrentlyFreeAsync(
        List<RecipeDto> cachedRecipes,
        CancellationToken cancellationToken)
    {
        var ids = cachedRecipes.Select(recipe => recipe.RecipeId).Distinct().ToArray();
        var visibleIds = await dbContext.Recipes.AsNoTracking()
            .Where(recipe => ids.Contains(recipe.RecipeId) && recipe.IsFree)
            .Select(recipe => recipe.RecipeId)
            .ToHashSetAsync(cancellationToken);
        return cachedRecipes.Where(recipe => visibleIds.Contains(recipe.RecipeId)).ToList();
    }

    private static RecipeDto MapForViewer(RecipeRecord recipe, bool hasFullAccess) =>
        recipe.IsFree || hasFullAccess ? MapToDto(recipe) : MapToPreviewDto(recipe);

    private static RecipeDto MapToPreviewDto(RecipeRecord recipe) => new()
    {
        RecipeId = recipe.RecipeId,
        AuthorId = recipe.AuthorId,
        AuthorName = recipe.AuthorName,
        CategoryId = recipe.CategoryId,
        CategoryName = recipe.Category.CategoryName,
        Title = recipe.Title,
        Ingredients = ContentPreviewSanitizer.TruncateDelimitedListToHalf(recipe.Ingredients, splitCommaWhenSingleLine: true),
        CookingProcedure = ContentPreviewSanitizer.TruncateDelimitedListToHalf(recipe.CookingProcedure),
        ImageUrl = recipe.ImageUrl,
        IsFree = recipe.IsFree,
        ContentType = recipe.ContentType,
        VideoUrl = null,
        ThumbnailUrl = recipe.ThumbnailUrl,
        ShareCount = recipe.ShareCount,
        FeedbackCount = recipe.FeedbackCount,
        ViewCount = recipe.ViewCount,
        CreatedAt = recipe.CreatedAt,
        UpdatedAt = recipe.UpdatedAt,
        AccessLevel = "PREVIEW",
        IsContentTruncated = true
    };

    private static RecipeDto MapToDto(RecipeRecord recipe) => new()
    {
        RecipeId = recipe.RecipeId,
        AuthorId = recipe.AuthorId,
        AuthorName = recipe.AuthorName,
        CategoryId = recipe.CategoryId,
        CategoryName = recipe.Category.CategoryName,
        Title = recipe.Title,
        Ingredients = recipe.Ingredients,
        CookingProcedure = recipe.CookingProcedure,
        ImageUrl = recipe.ImageUrl,
        IsFree = recipe.IsFree,
        ContentType = recipe.ContentType,
        VideoUrl = recipe.VideoUrl,
        ThumbnailUrl = recipe.ThumbnailUrl,
        ShareCount = recipe.ShareCount,
        FeedbackCount = recipe.FeedbackCount,
        ViewCount = recipe.ViewCount,
        CreatedAt = recipe.CreatedAt,
        UpdatedAt = recipe.UpdatedAt,
        AccessLevel = "FULL",
        IsContentTruncated = false
    };

    private static string ResolveAuthorName(CatalogActor actor) =>
        string.IsNullOrWhiteSpace(actor.DisplayName) ? "Unknown" : actor.DisplayName.Trim();

    private static string NormalizeContentType(string? contentType) =>
        string.IsNullOrWhiteSpace(contentType) ? "ARTICLE" : contentType.Trim().ToUpperInvariant();
}
