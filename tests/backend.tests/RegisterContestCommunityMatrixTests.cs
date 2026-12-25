extern alias Contest;
extern alias Community;

using JamesThew.Shared.Contracts.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

using AnnouncementApplicationService = Contest::JamesThew.ContestService.Services.AnnouncementApplicationService;
using ContestApplicationService = Contest::JamesThew.ContestService.Services.ContestApplicationService;
using ContestDbContext = Contest::JamesThew.ContestService.Data.ContestDbContext;
using CreateAnnouncementRequest = Contest::JamesThew.ContestService.DTOs.CreateAnnouncementRequest;
using CreateContestRequest = Contest::JamesThew.ContestService.DTOs.CreateContestRequest;
using RedisVoteGuard = Contest::JamesThew.ContestService.Services.RedisVoteGuard;
using SubmitEntryRequest = Contest::JamesThew.ContestService.DTOs.SubmitEntryRequest;
using VoteContestEntryRequest = Contest::JamesThew.ContestService.DTOs.VoteContestEntryRequest;

using CommunityApplicationService = Community::JamesThew.CommunityService.Services.CommunityApplicationService;
using CommunityDbContext = Community::JamesThew.CommunityService.Data.CommunityDbContext;
using CreateFeedbackRequest = Community::JamesThew.CommunityService.DTOs.CreateFeedbackRequest;
using RecipeShareBaseline = Community::JamesThew.CommunityService.Models.RecipeShareBaseline;

namespace backend.tests;

/// <summary>
/// Data-driven xUnit automation covering all 6 feature groups of 05-contest (CON-*)
/// and all 6 feature groups of 06-community (COM-*).
/// </summary>
public sealed class RegisterContestCommunityMatrixTests
{
    [Theory]
    [InlineData("RECIPE", true, 1, true, 1)]
    [InlineData("TIP", false, 1, true, 0)]
    [InlineData("SOUP", true, 1, false, 0)]
    [InlineData("RECIPE", true, -1, false, 0)]
    [InlineData("RECIPE", true, 0, false, 0)]
    public async Task CON_MGMT_CON_READ_CreateContestValidationOutboxAndPaginationClampMatrix(
        string contestType,
        bool isActive,
        int endDateDeltaDays,
        bool expectSuccess,
        int expectedOutboxCount)
    {
        await using var db = CreateContestDb();
        using var redisGuard = CreateOfflineRedisGuard();
        var service = new ContestApplicationService(db, redisGuard, NullLogger<ContestApplicationService>.Instance);

        var start = DateTime.UtcNow.AddHours(-1);
        var createRes = await service.CreateContestAsync(new CreateContestRequest
        {
            Title = "Autumn Culinary Challenge",
            Description = "Craft a signature seasonal course.",
            ContestType = contestType,
            StartDate = start,
            EndDate = start.AddDays(endDateDeltaDays),
            IsActive = isActive
        }, adminId: 1, creatorName: "Chef James", CancellationToken.None);

        Assert.Equal(expectSuccess, createRes.Success);
        Assert.Equal(expectedOutboxCount, await db.OutboxMessages.CountAsync());
        if (expectedOutboxCount == 1)
        {
            var msg = await db.OutboxMessages.SingleAsync();
            Assert.Equal(MessagingConstants.RoutingKeys.ContestCreated, msg.RoutingKey);
        }

        var summary = await service.GetSummaryAsync(CancellationToken.None);
        Assert.True(summary.Success);
        Assert.Equal(expectSuccess ? 1 : 0, summary.Data!.TotalContests);

        var paged = await service.GetPagedContestsAsync(page: -5, pageSize: 500, activeOnly: null, CancellationToken.None);
        Assert.True(paged.Success);
        Assert.Equal(1, paged.Data!.PageIndex);
        Assert.Equal(50, paged.Data.PageSize);
    }

    [Theory]
    [InlineData("RECIPE", true, "Guest Linh", "linh@guest.vn", "Flour, Butter", "Bake 180C", null, true, true)]
    [InlineData("RECIPE", true, "", "linh@guest.vn", "Flour, Butter", "Bake 180C", null, false, true)]
    [InlineData("RECIPE", true, "Guest Linh", "linh@guest.vn", "", "Bake 180C", null, false, true)]
    [InlineData("TIP", false, null, null, null, null, "Keep herbs dry in paper towel.", true, false)]
    [InlineData("TIP", false, null, null, null, null, "   ", false, false)]
    public async Task CON_ENTRY_GuestAndMemberSubmissionValidationMatrix(
        string contestType,
        bool isGuest,
        string? guestName,
        string? guestEmail,
        string? ingredients,
        string? procedure,
        string? tipContent,
        bool expectSuccess,
        bool expectIsGuestFlag)
    {
        await using var db = CreateContestDb();
        using var redisGuard = CreateOfflineRedisGuard();
        var service = new ContestApplicationService(db, redisGuard, NullLogger<ContestApplicationService>.Instance);

        var contestRes = await service.CreateContestAsync(new CreateContestRequest
        {
            Title = $"Open {contestType} Contest",
            Description = "Submit your best creation.",
            ContestType = contestType,
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(7),
            IsActive = true
        }, 1, "Chef James", CancellationToken.None);
        var contestId = contestRes.Data!.ContestId;

        var submitRes = await service.SubmitEntryAsync(
            contestId,
            new SubmitEntryRequest
            {
                Title = "Signature Entry",
                GuestName = guestName,
                GuestEmail = guestEmail,
                Ingredients = ingredients,
                CookingProcedure = procedure,
                TipContent = tipContent
            },
            userId: isGuest ? null : 42,
            submitterName: isGuest ? string.Empty : "Member Khoa",
            submitterEmail: isGuest ? string.Empty : "khoa@member.vn",
            CancellationToken.None);

        Assert.Equal(expectSuccess, submitRes.Success);
        if (expectSuccess)
        {
            Assert.Equal(expectIsGuestFlag, submitRes.Data!.IsGuest);
            if (!isGuest)
            {
                Assert.Equal("Member Khoa", submitRes.Data.SubmitterName);
            }
        }
    }

    [Fact]
    public async Task CON_VOTE_CON_WINNER_CON_EVENT_VotingDeduplicationWinnerLockoutAndIdempotentAnnouncement()
    {
        await using var db = CreateContestDb();
        using var redisGuard = CreateOfflineRedisGuard();
        var contestService = new ContestApplicationService(db, redisGuard, NullLogger<ContestApplicationService>.Instance);
        var announcementService = new AnnouncementApplicationService(db);

        var contest = (await contestService.CreateContestAsync(new CreateContestRequest
        {
            Title = "Grand Truffle Cup",
            Description = "Annual competition",
            ContestType = "RECIPE",
            StartDate = DateTime.UtcNow.AddDays(-2),
            EndDate = DateTime.UtcNow.AddDays(5),
            IsActive = true
        }, 1, "Chef James", CancellationToken.None)).Data!;

        var entry = (await contestService.SubmitEntryAsync(contest.ContestId, new SubmitEntryRequest
        {
            Title = "Black Truffle Consomme",
            Ingredients = "Beef stock, black truffle",
            CookingProcedure = "Clarify with raft."
        }, 105, "Chef Minh", "minh@chef.vn", CancellationToken.None)).Data!;

        // 1. First member vote succeeds & emits contest.vote.casted outbox
        var firstVote = await contestService.VoteAsync(entry.EntryId, new VoteContestEntryRequest(), userId: 200, guestVoteToken: "tok1", CancellationToken.None);
        Assert.True(firstVote.Success);
        Assert.Equal(1, firstVote.Data!.NewVoteCount);

        // 2. Duplicate member vote rejected via SQL fallback when Redis is offline
        var dupMemberVote = await contestService.VoteAsync(entry.EntryId, new VoteContestEntryRequest(), userId: 200, guestVoteToken: "tok2", CancellationToken.None);
        Assert.False(dupMemberVote.Success);

        // 3. Guest vote succeeds, duplicate guest vote rejected
        var firstGuestVote = await contestService.VoteAsync(entry.EntryId, new VoteContestEntryRequest { GuestEmail = "guest@vote.vn" }, userId: null, guestVoteToken: "guest-cookie-1", CancellationToken.None);
        Assert.True(firstGuestVote.Success);
        Assert.Equal(2, firstGuestVote.Data!.NewVoteCount);

        var dupGuestVote = await contestService.VoteAsync(entry.EntryId, new VoteContestEntryRequest { GuestEmail = "guest@vote.vn" }, userId: null, guestVoteToken: "guest-cookie-1", CancellationToken.None);
        Assert.False(dupGuestVote.Success);

        // 4. Public entries listing scrubs SubmitterEmail while tracking HasUserVoted
        var publicEntries = (await contestService.GetEntriesAsync(contest.ContestId, userId: 200, guestVoteToken: "x", orderByVotes: true, includePrivateDetails: false, CancellationToken.None)).Data!.ToList();
        Assert.Single(publicEntries);
        Assert.Equal(string.Empty, publicEntries[0].SubmitterEmail);
        Assert.True(publicEntries[0].HasUserVoted);

        // 5. Cross-contest announcement mismatch is rejected
        var secondContest = (await contestService.CreateContestAsync(new CreateContestRequest
        {
            Title = "Pastry Sprint",
            Description = "Other contest",
            ContestType = "TIP",
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(3),
            IsActive = true
        }, 1, "Chef James", CancellationToken.None)).Data!;

        var mismatch = await announcementService.CreateAsync(new CreateAnnouncementRequest
        {
            ContestId = secondContest.ContestId,
            WinnerEntryId = entry.EntryId,
            Title = "Mismatched Winner",
            Content = "Should fail"
        }, CancellationToken.None);
        Assert.False(mismatch.Success);

        // 6. SelectWinnerAsync closes contest, creates 1 announcement + 1 contest.announced outbox, and is idempotent on 2nd call
        var outboxBeforeWinner = await db.OutboxMessages.CountAsync();
        var win1 = await announcementService.SelectWinnerAsync(entry.EntryId, CancellationToken.None);
        Assert.True(win1.Success);
        Assert.True(win1.Data!.IsWinner);
        Assert.Equal(1, await db.Announcements.CountAsync());
        Assert.Equal(outboxBeforeWinner + 1, await db.OutboxMessages.CountAsync());

        var win2 = await announcementService.SelectWinnerAsync(entry.EntryId, CancellationToken.None);
        Assert.True(win2.Success);
        Assert.Equal(1, await db.Announcements.CountAsync());
        Assert.Equal(outboxBeforeWinner + 1, await db.OutboxMessages.CountAsync());

        // 7. Subsequent votes and submissions on winner-declared contest are blocked
        var lateVote = await contestService.VoteAsync(entry.EntryId, new VoteContestEntryRequest(), userId: 300, guestVoteToken: "tok3", CancellationToken.None);
        Assert.False(lateVote.Success);

        var lateEntry = await contestService.SubmitEntryAsync(contest.ContestId, new SubmitEntryRequest
        {
            Title = "Too Late Dish",
            Ingredients = "Salt",
            CookingProcedure = "Sprinkle"
        }, 301, "Late", "late@member.vn", CancellationToken.None);
        Assert.False(lateEntry.Success);
    }

    [Theory]
    [InlineData(10, null, "Guest An", "an@guest.vn", "https://res.cloudinary.com/demo/image/upload/v1/dish.webp", 5, true)]
    [InlineData(0, null, "Guest An", "an@guest.vn", null, 4, false)]
    [InlineData(10, null, "", "an@guest.vn", null, 4, false)]
    [InlineData(10, 88, "IgnoredSpoof", "ignored@spoof.vn", "https://res.cloudinary.com/demo/image/upload/v1/dish.webp", 5, true)]
    [InlineData(10, 88, null, null, "http://insecure.example.com/dish.jpg", 4, false)]
    [InlineData(10, 88, null, null, "javascript:alert(1)", 4, false)]
    public async Task COM_FEEDBACK_COM_COMMENT_CreateFeedbackSecurityAndPiiScrubbingMatrix(
        int? recipeId,
        int? userId,
        string? senderName,
        string? senderEmail,
        string? mediaUrl,
        int? rating,
        bool expectSuccess)
    {
        await using var db = CreateCommunityDb();
        var service = new CommunityApplicationService(db);

        var res = await service.CreateFeedbackAsync(
            new CreateFeedbackRequest
            {
                RecipeId = recipeId,
                SenderName = senderName,
                SenderEmail = senderEmail,
                Comment = "Balanced acidity and aroma.",
                MediaUrl = mediaUrl,
                Rating = rating
            },
            userId,
            authenticatedName: userId.HasValue ? "Verified Member" : null,
            authenticatedEmail: userId.HasValue ? "verified@jamesthew.com" : null,
            CancellationToken.None);

        Assert.Equal(expectSuccess, res.Success);
        if (expectSuccess)
        {
            if (userId.HasValue)
            {
                Assert.Equal("Verified Member", res.Data!.SenderName);
                Assert.Equal("verified@jamesthew.com", res.Data.SenderEmail);
            }

            if (recipeId > 0)
            {
                var publicComments = (await service.GetByRecipeAsync(recipeId.Value, CancellationToken.None)).Data!.ToList();
                Assert.Single(publicComments);
                Assert.Equal(string.Empty, publicComments[0].SenderEmail);
                Assert.Null(publicComments[0].UserId);
            }
        }
    }

    [Theory]
    [InlineData("facebook", "facebook")]
    [InlineData("  LINK ", "link")]
    [InlineData("twitter", "external")]
    [InlineData(null, "external")]
    public async Task COM_RATING_COM_ADMIN_COM_SHARE_COM_OUTBOX_RatingModerationAndShareAggregationMatrix(
        string? rawChannel,
        string expectedNormalizedChannel)
    {
        await using var db = CreateCommunityDb();
        db.RecipeShareBaselines.Add(new RecipeShareBaseline { RecipeId = 55, LegacyShareCount = 12 });
        await db.SaveChangesAsync();

        var service = new CommunityApplicationService(db);

        // Empty rating summary
        var emptySummary = (await service.GetRatingSummaryAsync(55, CancellationToken.None)).Data!;
        Assert.Equal(0, emptySummary.RatingCount);
        Assert.Null(emptySummary.AverageRating);

        // Seed 2 rated recipe feedbacks + 1 unrated recipe feedback + 1 general feedback
        await service.CreateFeedbackAsync(new CreateFeedbackRequest { RecipeId = 55, Comment = "Five stars", Rating = 5 }, 1, "M1", "m1@jt.com", CancellationToken.None);
        var second = await service.CreateFeedbackAsync(new CreateFeedbackRequest { RecipeId = 55, Comment = "Three stars", Rating = 3 }, 2, "M2", "m2@jt.com", CancellationToken.None);
        await service.CreateFeedbackAsync(new CreateFeedbackRequest { RecipeId = 55, Comment = "Comment without rating", Rating = null }, 3, "M3", "m3@jt.com", CancellationToken.None);
        await service.CreateFeedbackAsync(new CreateFeedbackRequest { RecipeId = null, Comment = "General site praise", Rating = null }, 4, "M4", "m4@jt.com", CancellationToken.None);

        var summary = (await service.GetRatingSummaryAsync(55, CancellationToken.None)).Data!;
        Assert.Equal(2, summary.RatingCount);
        Assert.Equal(3, summary.FeedbackCount);
        Assert.Equal(4.0d, summary.AverageRating!.Value, precision: 2);

        // Admin paged filter RECIPE vs GENERAL & clamp
        var recipeOnly = (await service.GetPagedAsync(-1, 200, "RECIPE", CancellationToken.None)).Data!;
        Assert.Equal(3, recipeOnly.TotalCount);
        Assert.Equal(50, recipeOnly.PageSize);
        var generalOnly = (await service.GetPagedAsync(1, 10, "GENERAL", CancellationToken.None)).Data!;
        Assert.Equal(1, generalOnly.TotalCount);

        // Share normalization + legacy baseline aggregation + RecipeShared outbox
        var shareRes = await service.RecordShareAsync(55, userId: 1, rawChannel, CancellationToken.None);
        Assert.True(shareRes.Success);
        Assert.Equal(13, shareRes.Data);
        var shareLog = await db.ShareLogs.SingleAsync();
        Assert.Equal(expectedNormalizedChannel, shareLog.Channel);

        var batchCounts = (await service.GetShareCountsAsync([55, 55, 999], CancellationToken.None)).Data!;
        Assert.Equal(13, batchCounts[55]);
        Assert.Equal(0, batchCounts[999]);

        // Delete feedback + FeedbackDeleted outbox
        var delRes = await service.DeleteAsync(second.Data!.FeedbackId, CancellationToken.None);
        Assert.True(delRes.Success);
        Assert.Contains(await db.OutboxMessages.ToListAsync(), m => m.RoutingKey == MessagingConstants.RoutingKeys.FeedbackDeleted);
    }

    private static ContestDbContext CreateContestDb() =>
        new(new DbContextOptionsBuilder<ContestDbContext>()
            .UseInMemoryDatabase($"ContestMatrix_{Guid.NewGuid():N}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);

    private static CommunityDbContext CreateCommunityDb() =>
        new(new DbContextOptionsBuilder<CommunityDbContext>()
            .UseInMemoryDatabase($"CommunityMatrix_{Guid.NewGuid():N}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);

    private static RedisVoteGuard CreateOfflineRedisGuard()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Redis:Host"] = "127.0.0.1",
                ["Redis:Port"] = "1"
            })
            .Build();
        return new RedisVoteGuard(config, NullLogger<RedisVoteGuard>.Instance);
    }
}
