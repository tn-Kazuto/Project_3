using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.Models;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.NotificationService.Services;

/// <summary>
/// Periodically automates VIP subscription expiration and 3-day renewal reminder notifications
/// across in-app storage, SignalR, and Firebase FCM.
/// </summary>
public sealed class SubscriptionReminderWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<SubscriptionReminderWorker> logger) : BackgroundService
{
    private static readonly TimeSpan DefaultInterval = TimeSpan.FromHours(1);
    private static readonly TimeSpan ReminderWindow = TimeSpan.FromDays(3);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalMinutes = configuration.GetValue<int?>("Notifications:ReminderIntervalMinutes");
        var interval = intervalMinutes is > 0
            ? TimeSpan.FromMinutes(intervalMinutes.Value)
            : DefaultInterval;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(DateTime.UtcNow, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error while running scheduled subscription reminder worker.");
            }

            await Task.Delay(interval, stoppingToken);
        }
    }

    /// <summary>Evaluates expiring and expired VIP recipients once at the supplied UTC timestamp.</summary>
    public async Task<int> RunOnceAsync(DateTime utcNow, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
        var notificationService = scope.ServiceProvider.GetRequiredService<NotificationApplicationService>();

        var reminderCutoff = utcNow.Add(ReminderWindow);
        var activeMembers = await dbContext.Recipients
            .Where(recipient => recipient.IsActive && recipient.Role == "MEMBER" && recipient.SubscriptionEndUtc != null)
            .ToListAsync(cancellationToken);

        if (activeMembers.Count == 0)
        {
            return 0;
        }

        var candidates = new List<NotificationRecord>();
        var expiredAny = false;

        foreach (var member in activeMembers)
        {
            var endUtc = DateTime.SpecifyKind(member.SubscriptionEndUtc!.Value, DateTimeKind.Utc);
            if (endUtc <= utcNow)
            {
                member.IsActive = false;
                member.UpdatedAt = utcNow;
                expiredAny = true;

                candidates.Add(new NotificationRecord
                {
                    UserId = member.UserId,
                    Title = "Your VIP pass has expired",
                    Message = "Renew your membership to regain access to members-only recipes and masterclasses.",
                    TargetUrl = "/profile",
                    IsRead = false,
                    CreatedAt = utcNow,
                    EventKey = $"subscription.expired:{member.UserId}:{endUtc.Ticks}"
                });
            }
            else if (endUtc <= reminderCutoff)
            {
                var daysLeft = Math.Max(1, (int)Math.Ceiling((endUtc - utcNow).TotalDays));
                var dayWord = daysLeft == 1 ? "day" : "days";
                candidates.Add(new NotificationRecord
                {
                    UserId = member.UserId,
                    Title = "Your VIP pass is expiring soon",
                    Message = $"Your VIP membership expires in {daysLeft} {dayWord}. Renew now to keep uninterrupted access to exclusive recipes.",
                    TargetUrl = "/profile",
                    IsRead = false,
                    CreatedAt = utcNow,
                    EventKey = $"subscription.expiring.3d:{member.UserId}:{endUtc:yyyyMMdd}"
                });
            }
        }

        if (expiredAny)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (candidates.Count == 0)
        {
            return 0;
        }

        var additions = new List<NotificationRecord>();
        foreach (var batch in candidates.Chunk(500))
        {
            var keys = batch.Select(item => item.EventKey!).ToArray();
            var existingKeys = await dbContext.Notifications.AsNoTracking()
                .Where(item => keys.Contains(item.EventKey!))
                .Select(item => item.EventKey!)
                .ToHashSetAsync(cancellationToken);

            foreach (var candidate in batch)
            {
                if (!existingKeys.Contains(candidate.EventKey!))
                {
                    additions.Add(candidate);
                }
            }
        }

        if (additions.Count > 0)
        {
            await notificationService.PersistAndPushAsync(additions, cancellationToken);

            var emailDispatcher = scope.ServiceProvider.GetService<IEmailDispatcher>();
            if (emailDispatcher?.IsConfigured == true)
            {
                var emailsByUser = activeMembers
                    .Where(member => !string.IsNullOrWhiteSpace(member.Email))
                    .ToDictionary(member => member.UserId, member => member.Email);

                foreach (var item in additions)
                {
                    if (emailsByUser.TryGetValue(item.UserId, out var email))
                    {
                        await emailDispatcher.SendGenericNotificationAsync(
                            email,
                            item.Title,
                            item.Message,
                            item.TargetUrl,
                            cancellationToken);
                    }
                }
            }
        }

        return additions.Count;
    }
}
