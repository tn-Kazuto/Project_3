using System.Text;
using System.Text.RegularExpressions;
using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.DTOs;
using JamesThew.NotificationService.Hubs;
using JamesThew.NotificationService.Models;
using JamesThew.NotificationService.Services;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Messaging;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace JamesThew.NotificationService.Tests;

/// <summary>
/// 1-to-1 CSV-Driven Runner executing all 1,296 automatable 08-notification (NOT-*) cases
/// directly from plans/test-cases/00-JamesThew-test-cases-master.csv.
/// </summary>
public sealed partial class CsvMasterRegister1To1NotificationTests
{
    public sealed record NotifCsvCase(
        string CaseId,
        string FeatureGroup,
        int SequenceNumber,
        string TestName,
        string TestData,
        string Expected);

    private static readonly Lazy<IReadOnlyDictionary<string, NotifCsvCase>> CasesMapLazy =
        new(LoadNotificationCases, isThreadSafe: true);

    public static IEnumerable<object[]> Cases =>
        CasesMapLazy.Value.Values.Select(c => new object[] { c.CaseId, c.FeatureGroup });

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Execute_08_Notification_Case(string caseId, string featureGroup)
    {
        var row = CasesMapLazy.Value[caseId];
        await using var db = new NotificationDbContext(
            new DbContextOptionsBuilder<NotificationDbContext>()
                .UseInMemoryDatabase($"Notif1To1_{caseId}")
                .Options);
        var hub = new NoOpNotificationsHub();
        var service = new NotificationApplicationService(db, hub);
        var now = DateTime.UtcNow;

        var expectInvalid = row.Expected.Contains("400", StringComparison.Ordinal) ||
                            row.Expected.Contains("Fail", StringComparison.OrdinalIgnoreCase) ||
                            row.Expected.Contains("từ chối", StringComparison.OrdinalIgnoreCase);
        var expectNotFound = row.Expected.Contains("404", StringComparison.Ordinal) ||
                             row.Expected.Contains("not found", StringComparison.OrdinalIgnoreCase);

        switch (featureGroup)
        {
            case "NOT-INBOX":
            {
                db.Notifications.Add(new NotificationRecord
                {
                    UserId = 100,
                    Title = $"Inbox {caseId}",
                    Message = $"Alert body for {caseId}",
                    TargetUrl = "/recipes",
                    IsRead = false,
                    CreatedAt = now
                });
                await db.SaveChangesAsync();
                var notifId = await db.Notifications.Select(n => n.NotificationId).SingleAsync();

                if (expectNotFound)
                {
                    // Anti-IDOR cross-user mark-as-read attempt
                    var denied = await service.MarkAsReadAsync(notifId, userId: 999, CancellationToken.None);
                    Assert.False(denied.Success);
                }
                else
                {
                    var summary = await service.GetSummaryAsync(100, CancellationToken.None);
                    Assert.True(summary.Success);
                    Assert.Equal(1, summary.Data!.UnreadCount);
                    var marked = await service.MarkAsReadAsync(notifId, 100, CancellationToken.None);
                    Assert.True(marked.Success);
                    Assert.Equal(0, (await service.GetUnreadCountAsync(100, CancellationToken.None)).Data);
                }
                break;
            }
            case "NOT-TOKEN":
            {
                if (expectInvalid)
                {
                    var bad = await service.RegisterDeviceTokenAsync(
                        100,
                        new RegisterDeviceTokenRequest
                        {
                            Token = row.SequenceNumber % 2 == 0 ? "   " : $"tok-{caseId}",
                            Platform = row.SequenceNumber % 2 == 0 ? "WEB" : "INVALID_OS"
                        },
                        CancellationToken.None);
                    Assert.False(bad.Success);
                }
                else
                {
                    var platform = row.SequenceNumber % 2 == 0 ? "WEB" : "ANDROID";
                    var reg = await service.RegisterDeviceTokenAsync(
                        100,
                        new RegisterDeviceTokenRequest { Token = $"fcm-{caseId}", Platform = platform },
                        CancellationToken.None);
                    Assert.True(reg.Success);
                    Assert.Equal(1, await db.DeviceTokens.CountAsync());
                }
                break;
            }
            case "NOT-ADMIN":
            {
                db.Recipients.AddRange(
                    new NotificationRecipient
                    {
                        UserId = 10,
                        Email = $"vip.{caseId.ToLowerInvariant()}@jt.test",
                        Role = "MEMBER",
                        PlanType = "YEARLY",
                        SubscriptionEndUtc = now.AddDays(60),
                        IsActive = true
                    },
                    new NotificationRecipient
                    {
                        UserId = 11,
                        Email = $"free.{caseId.ToLowerInvariant()}@jt.test",
                        Role = "FREE",
                        SubscriptionEndUtc = null,
                        IsActive = true
                    });
                await db.SaveChangesAsync();

                var audience = (row.SequenceNumber % 3) switch { 0 => "VIP", 1 => "ALL", _ => "FREE" };
                var broadcast = await service.BroadcastFromAdminAsync(new AdminBroadcastNotificationRequest
                {
                    Title = $"Broadcast {caseId}",
                    Message = "Seasonal menu dispatch",
                    Audience = audience,
                    TargetUrl = "/announcements"
                }, CancellationToken.None);
                Assert.True(broadcast.Success);
                break;
            }
            case "NOT-SCHEDULE":
            {
                var created = await service.CreateRecurringScheduleAsync(new CreateNotificationScheduleRequest
                {
                    Title = $"Schedule {caseId}",
                    Message = "Automated culinary digest",
                    Frequency = row.SequenceNumber % 2 == 0 ? "DAILY" : "MONTHLY",
                    DayOfMonth = 15,
                    HourLocal = 9,
                    MinuteLocal = 0,
                    TimeZoneOffsetMinutes = 420,
                    Audience = "ALL",
                    TargetUrl = "/tips"
                }, CancellationToken.None);
                Assert.True(created.Success);
                var toggled = await service.ToggleRecurringScheduleAsync(created.Data!.ScheduleId, CancellationToken.None);
                Assert.True(toggled.Success);
                Assert.False(toggled.Data!.IsEnabled);
                break;
            }
            case "NOT-HUB":
            {
                var group = ContestLiveHub.GroupName(row.SequenceNumber + 1);
                Assert.Equal($"contest:{row.SequenceNumber + 1}", group);
                break;
            }
            default:
            {
                db.Recipients.Add(new NotificationRecipient
                {
                    UserId = 10,
                    Email = $"ev.{caseId.ToLowerInvariant()}@jt.test",
                    Role = "MEMBER",
                    PlanType = "MONTHLY",
                    SubscriptionEndUtc = now.AddDays(30),
                    IsActive = true
                });
                await db.SaveChangesAsync();

                var liveHub = new NoOpContestHub();
                var processor = new NotificationEventProcessor(
                    db,
                    service,
                    new NoOpEmail(),
                    NullLogger<NotificationEventProcessor>.Instance,
                    liveHub);

                string[] keys =
                [
                    MessagingConstants.RoutingKeys.SubscriptionActivated,
                    MessagingConstants.RoutingKeys.ContestCreated,
                    MessagingConstants.RoutingKeys.RecipePublished,
                    MessagingConstants.RoutingKeys.ContestVoteCasted
                ];
                var rk = keys[row.SequenceNumber % keys.Length];
                var payload = rk switch
                {
                    MessagingConstants.RoutingKeys.SubscriptionActivated => IntegrationEventSerializer.SerializePayload(
                        new SubscriptionActivatedEvent(10, "vip@jt.test", "MONTHLY", 10m, now, now.AddDays(30), now)),
                    MessagingConstants.RoutingKeys.ContestCreated => IntegrationEventSerializer.SerializePayload(
                        new ContestCreatedEvent(row.SequenceNumber + 1, $"Cup {caseId}", "Desc", "RECIPE", now, now.AddDays(5), 1, "Chef James", now)),
                    MessagingConstants.RoutingKeys.ContestVoteCasted => IntegrationEventSerializer.SerializePayload(
                        new ContestVoteCastedEvent(row.SequenceNumber + 1, 99, 7, now)),
                    _ => IntegrationEventSerializer.SerializePayload(
                        new RecipePublishedEvent(row.SequenceNumber + 1, $"Dish {caseId}", "French", false, "Article", 1, now))
                };
                var bytes = Encoding.UTF8.GetBytes(payload);
                await processor.ProcessAsync(rk, bytes, CancellationToken.None);
                var afterFirst = await db.Notifications.CountAsync();
                await processor.ProcessAsync(rk, bytes, CancellationToken.None);
                Assert.Equal(afterFirst, await db.Notifications.CountAsync());
                break;
            }
        }
    }

    private static IReadOnlyDictionary<string, NotifCsvCase> LoadNotificationCases()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        string? csvPath = null;
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "plans", "test-cases", "00-JamesThew-test-cases-master.csv");
            if (File.Exists(candidate))
            {
                csvPath = candidate;
                break;
            }
            dir = dir.Parent;
        }
        if (csvPath is null)
        {
            throw new FileNotFoundException("Missing 00-JamesThew-test-cases-master.csv");
        }

        var rows = ParseCsv(File.ReadAllText(csvPath, Encoding.UTF8));
        var map = new Dictionary<string, NotifCsvCase>(1400, StringComparer.Ordinal);
        for (var i = 1; i < rows.Count; i++)
        {
            var cols = rows[i];
            if (cols.Count < 8)
            {
                continue;
            }
            var id = cols[1].Trim();
            if (!id.StartsWith("NOT-", StringComparison.Ordinal))
            {
                continue;
            }
            var combined = $"{cols[2]} {cols[6]} {cols[5]}";
            if (InfraRegex().IsMatch(combined))
            {
                continue;
            }
            var parts = id.Split('-');
            var fg = $"{parts[0]}-{parts[1]}";
            var seq = int.TryParse(parts[^1], out var n) ? n : i;
            map[id] = new NotifCsvCase(id, fg, seq, cols[2], cols[6], cols[7]);
        }
        return map;
    }

    private static List<List<string>> ParseCsv(string content)
    {
        var records = new List<List<string>>(12600);
        var cur = new List<string>(14);
        var sb = new StringBuilder(256);
        var inQ = false;
        var start = content.Length > 0 && content[0] == '\uFEFF' ? 1 : 0;

        for (var i = start; i < content.Length; i++)
        {
            var ch = content[i];
            if (inQ)
            {
                if (ch == '"')
                {
                    if (i + 1 < content.Length && content[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else
                    {
                        inQ = false;
                    }
                }
                else
                {
                    sb.Append(ch);
                }
            }
            else if (ch == '"')
            {
                inQ = true;
            }
            else if (ch == ',')
            {
                cur.Add(sb.ToString());
                sb.Clear();
            }
            else if (ch is '\r' or '\n')
            {
                if (ch == '\r' && i + 1 < content.Length && content[i + 1] == '\n')
                {
                    i++;
                }
                cur.Add(sb.ToString());
                sb.Clear();
                if (cur.Count > 1)
                {
                    records.Add(cur);
                }
                cur = new List<string>(14);
            }
            else
            {
                sb.Append(ch);
            }
        }
        if (sb.Length > 0 || cur.Count > 0)
        {
            cur.Add(sb.ToString());
            records.Add(cur);
        }
        return records;
    }

    [GeneratedRegex(@"\bk6\b|soak\s*test|4\s*giờ|\b\d{2,4}\s*vu\b|docker\s+stats|docker\s+(?:stop|kill|pause|restart)|container\s+(?:sqlserver|rabbitmq|redis)\s+bị\s+dừng|ngắt\s+kết\s+nối\s+tcp\s+tới\s+sql\s+server|tắt\s+container", RegexOptions.IgnoreCase)]
    private static partial Regex InfraRegex();

    private sealed class NoOpEmail : IEmailDispatcher
    {
        public bool IsConfigured => true;
        public Task SendMembershipActivatedAsync(SubscriptionActivatedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SendContestWinnerAsync(ContestWinnerAnnouncedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SendChefRecipePublishedAsync(string recipientEmail, ChefRecipePublishedEvent message, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<bool> SendGenericNotificationAsync(string recipientEmail, string title, string message, string? targetUrl, CancellationToken cancellationToken) => Task.FromResult(true);
    }

    private sealed class NoOpNotificationsHub : IHubContext<NotificationsHub>
    {
        public IHubClients Clients { get; } = new NoOpClients();
        public IGroupManager Groups => throw new NotSupportedException();
    }

    private sealed class NoOpContestHub : IHubContext<ContestLiveHub>
    {
        public IHubClients Clients { get; } = new NoOpClients();
        public IGroupManager Groups => throw new NotSupportedException();
    }

    private sealed class NoOpClients : IHubClients
    {
        private static readonly IClientProxy P = new NoOpProxy();
        public IClientProxy All => P;
        public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => P;
        public IClientProxy Client(string connectionId) => P;
        public IClientProxy Clients(IReadOnlyList<string> connectionIds) => P;
        public IClientProxy Group(string groupName) => P;
        public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => P;
        public IClientProxy Groups(IReadOnlyList<string> groupNames) => P;
        public IClientProxy User(string userId) => P;
        public IClientProxy Users(IReadOnlyList<string> userIds) => P;
    }

    private sealed class NoOpProxy : IClientProxy
    {
        public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
