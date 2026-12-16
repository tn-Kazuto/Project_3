using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.Models;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.NotificationService.Services;

/// <summary>
/// Periodically evaluates Admin-configured daily and monthly notification schedules
/// and dispatches due notifications across in-app storage, SignalR, Firebase FCM, and email.
/// </summary>
public sealed class RecurringNotificationWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<RecurringNotificationWorker> logger) : BackgroundService
{
    private static readonly TimeSpan DefaultInterval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalSeconds = configuration.GetValue<int?>("Notifications:RecurringCheckIntervalSeconds");
        var interval = intervalSeconds is > 0
            ? TimeSpan.FromSeconds(intervalSeconds.Value)
            : DefaultInterval;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(DateTime.UtcNow, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error while evaluating recurring notification schedules.");
            }

            await Task.Delay(interval, stoppingToken);
        }
    }

    /// <summary>Evaluates all enabled schedules at the supplied UTC timestamp and dispatches due items.</summary>
    public async Task<int> RunOnceAsync(DateTime utcNow, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
        var notificationService = scope.ServiceProvider.GetRequiredService<NotificationApplicationService>();

        var enabledSchedules = await dbContext.Schedules.AsNoTracking()
            .Where(schedule => schedule.IsEnabled)
            .ToListAsync(cancellationToken);

        var totalDispatched = 0;
        foreach (var schedule in enabledSchedules)
        {
            var periodKey = ResolveDuePeriodKey(schedule, utcNow);
            if (periodKey is null)
            {
                continue;
            }

            var result = await notificationService.DispatchScheduleAsync(
                schedule.ScheduleId,
                periodKey,
                utcNow,
                cancellationToken);

            if (result.Success && result.Data is not null)
            {
                totalDispatched += result.Data.RecipientCount;
            }
        }

        return totalDispatched;
    }

    internal static string? ResolveDuePeriodKey(NotificationSchedule schedule, DateTime utcNow)
    {
        var localNow = utcNow.AddMinutes(schedule.TimeZoneOffsetMinutes);
        var hasReachedTimeOfDay =
            localNow.Hour > schedule.HourLocal ||
            (localNow.Hour == schedule.HourLocal && localNow.Minute >= schedule.MinuteLocal);

        if (!hasReachedTimeOfDay)
        {
            return null;
        }

        string periodKey;
        if (string.Equals(schedule.Frequency, "MONTHLY", StringComparison.OrdinalIgnoreCase))
        {
            var targetDay = Math.Clamp(schedule.DayOfMonth ?? 1, 1, DateTime.DaysInMonth(localNow.Year, localNow.Month));
            if (localNow.Day != targetDay)
            {
                return null;
            }

            periodKey = localNow.ToString("yyyyMM");
        }
        else
        {
            periodKey = localNow.ToString("yyyyMMdd");
        }

        if (schedule.LastTriggeredUtc is not null)
        {
            var lastLocal = schedule.LastTriggeredUtc.Value.AddMinutes(schedule.TimeZoneOffsetMinutes);
            var lastPeriodKey = string.Equals(schedule.Frequency, "MONTHLY", StringComparison.OrdinalIgnoreCase)
                ? lastLocal.ToString("yyyyMM")
                : lastLocal.ToString("yyyyMMdd");

            if (string.Equals(lastPeriodKey, periodKey, StringComparison.Ordinal))
            {
                return null;
            }
        }

        return periodKey;
    }
}
