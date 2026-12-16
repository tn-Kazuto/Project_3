using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.DTOs;
using JamesThew.NotificationService.Hubs;
using JamesThew.NotificationService.Models;
using JamesThew.Shared.Contracts.DTOs.Common;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.NotificationService.Services;

/// <summary>Reads and updates the notification center for authenticated users.</summary>
public sealed class NotificationApplicationService(
    NotificationDbContext dbContext,
    IHubContext<NotificationsHub> hubContext,
    IFirebasePushDispatcher? pushDispatcher = null,
    IEmailDispatcher? emailDispatcher = null)
{
    /// <summary>Returns the user's notifications, newest first.</summary>
    public async Task<ApiResponse<IEnumerable<NotificationDto>>> GetAllAsync(int userId, CancellationToken cancellationToken)
    {
        var notifications = await dbContext.Notifications.AsNoTracking()
            .Where(notification => notification.UserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .Select(notification => ToDto(notification))
            .ToListAsync(cancellationToken);

        return ApiResponse<IEnumerable<NotificationDto>>.Ok(notifications);
    }

    /// <summary>Builds the notification bell summary for one user.</summary>
    public async Task<ApiResponse<NotificationSummaryDto>> GetSummaryAsync(int userId, CancellationToken cancellationToken)
    {
        var userNotifications = dbContext.Notifications.AsNoTracking()
            .Where(notification => notification.UserId == userId);

        var unreadCount = await userNotifications.CountAsync(notification => !notification.IsRead, cancellationToken);
        var recentNotifications = await userNotifications
            .OrderByDescending(notification => notification.CreatedAt)
            .Take(10)
            .Select(notification => ToDto(notification))
            .ToListAsync(cancellationToken);

        return ApiResponse<NotificationSummaryDto>.Ok(new NotificationSummaryDto
        {
            UnreadCount = unreadCount,
            RecentNotifications = recentNotifications
        });
    }

    /// <summary>Counts unread notifications for one user.</summary>
    public async Task<ApiResponse<int>> GetUnreadCountAsync(int userId, CancellationToken cancellationToken)
    {
        var count = await dbContext.Notifications.CountAsync(
            notification => notification.UserId == userId && !notification.IsRead,
            cancellationToken);

        return ApiResponse<int>.Ok(count);
    }

    /// <summary>Marks a notification as read if it belongs to the supplied user.</summary>
    public async Task<ApiResponse<bool>> MarkAsReadAsync(int notificationId, int userId, CancellationToken cancellationToken)
    {
        var notification = await dbContext.Notifications.FirstOrDefaultAsync(
            item => item.NotificationId == notificationId && item.UserId == userId,
            cancellationToken);

        if (notification is null)
        {
            return ApiResponse<bool>.Fail("Notification not found.");
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return ApiResponse<bool>.Ok(true, "Notification marked as read.");
    }

    /// <summary>Marks every unread notification for one user as read.</summary>
    public async Task<ApiResponse<int>> MarkAllAsReadAsync(int userId, CancellationToken cancellationToken)
    {
        var unread = await dbContext.Notifications
            .Where(notification => notification.UserId == userId && !notification.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var notification in unread)
        {
            notification.IsRead = true;
        }

        if (unread.Count > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return ApiResponse<int>.Ok(unread.Count, unread.Count == 0
            ? "All notifications are already read."
            : $"{unread.Count} notifications marked as read.");
    }

    /// <summary>Registers or transfers ownership of an FCM device token for the authenticated user.</summary>
    public async Task<ApiResponse<bool>> RegisterDeviceTokenAsync(
        int userId,
        RegisterDeviceTokenRequest request,
        CancellationToken cancellationToken)
    {
        var token = request.Token?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token) || token.Length > 512)
        {
            return ApiResponse<bool>.Fail("A valid device token (1-512 characters) is required.");
        }

        var platform = (request.Platform ?? "WEB").Trim().ToUpperInvariant();
        if (platform is not ("WEB" or "ANDROID"))
        {
            return ApiResponse<bool>.Fail("Platform must be either WEB or ANDROID.");
        }

        var now = DateTime.UtcNow;
        var existing = await dbContext.DeviceTokens
            .FirstOrDefaultAsync(device => device.Token == token, cancellationToken);

        if (existing is null)
        {
            dbContext.DeviceTokens.Add(new NotificationDeviceToken
            {
                UserId = userId,
                Token = token,
                Platform = platform,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });
        }
        else
        {
            existing.UserId = userId;
            existing.Platform = platform;
            existing.UpdatedAtUtc = now;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Device push token registered.");
    }

    /// <summary>Removes an FCM device token belonging to the authenticated user (used on logout).</summary>
    public async Task<ApiResponse<bool>> UnregisterDeviceTokenAsync(
        int userId,
        string? rawToken,
        CancellationToken cancellationToken)
    {
        var token = rawToken?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            return ApiResponse<bool>.Fail("Device token is required.");
        }

        var matches = await dbContext.DeviceTokens
            .Where(device => device.UserId == userId && device.Token == token)
            .ToListAsync(cancellationToken);

        if (matches.Count > 0)
        {
            dbContext.DeviceTokens.RemoveRange(matches);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return ApiResponse<bool>.Ok(true, "Device push token removed.");
    }

    /// <summary>Persists notifications before broadcasting them via SignalR and Firebase FCM.</summary>
    public async Task PersistAndPushAsync(IEnumerable<NotificationRecord> notifications, CancellationToken cancellationToken)
    {
        var additions = notifications.ToList();
        if (additions.Count == 0)
        {
            return;
        }

        dbContext.Notifications.AddRange(additions);
        await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var notification in additions)
        {
            await hubContext.Clients.Group(notification.UserId.ToString())
                .SendAsync("notificationReceived", ToDto(notification), cancellationToken);
        }

        if (pushDispatcher is not null)
        {
            await pushDispatcher.DispatchAsync(additions, cancellationToken);
        }
    }

    /// <summary>Returns Firebase push connectivity and registered device counts for the Admin dashboard.</summary>
    public async Task<ApiResponse<AdminPushStatusDto>> GetAdminPushStatusAsync(CancellationToken cancellationToken)
    {
        var webConfig = pushDispatcher?.GetPublicWebConfig();
        var deviceCounts = await dbContext.DeviceTokens.AsNoTracking()
            .GroupBy(device => device.Platform)
            .Select(group => new { Platform = group.Key, Count = group.Count() })
            .ToListAsync(cancellationToken);

        var webCount = deviceCounts.FirstOrDefault(item => item.Platform == "WEB")?.Count ?? 0;
        var androidCount = deviceCounts.FirstOrDefault(item => item.Platform == "ANDROID")?.Count ?? 0;
        var activeRecipients = await dbContext.Recipients.AsNoTracking()
            .CountAsync(recipient => recipient.IsActive, cancellationToken);

        return ApiResponse<AdminPushStatusDto>.Ok(new AdminPushStatusDto
        {
            FirebaseEnabled = pushDispatcher?.IsConfigured ?? false,
            WebPushConfigured = webConfig?.Enabled ?? false,
            EmailConfigured = emailDispatcher?.IsConfigured ?? false,
            RegisteredDeviceCount = webCount + androidCount,
            WebDeviceCount = webCount,
            AndroidDeviceCount = androidCount,
            ActiveRecipientCount = activeRecipients
        });
    }

    /// <summary>Creates, persists, and dispatches an Admin broadcast notification to in-app, SignalR, and Firebase FCM.</summary>
    public async Task<ApiResponse<AdminBroadcastNotificationResultDto>> BroadcastFromAdminAsync(
        AdminBroadcastNotificationRequest request,
        CancellationToken cancellationToken)
    {
        var title = request.Title?.Trim() ?? string.Empty;
        var message = request.Message?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title) || title.Length > 150)
        {
            return ApiResponse<AdminBroadcastNotificationResultDto>.Fail("Title is required (1-150 characters).");
        }

        if (string.IsNullOrWhiteSpace(message) || message.Length > 1000)
        {
            return ApiResponse<AdminBroadcastNotificationResultDto>.Fail("Message is required (1-1000 characters).");
        }

        var audience = (request.Audience ?? "ALL").Trim().ToUpperInvariant();
        if (audience is not ("ALL" or "VIP" or "FREE"))
        {
            return ApiResponse<AdminBroadcastNotificationResultDto>.Fail("Audience must be ALL, VIP, or FREE.");
        }

        var normalizedTargetUrl = NormalizeTargetUrl(request.TargetUrl);
        if (request.TargetUrl is not null && !string.IsNullOrWhiteSpace(request.TargetUrl) && normalizedTargetUrl is null)
        {
            return ApiResponse<AdminBroadcastNotificationResultDto>.Fail("TargetUrl must be a relative path starting with '/' or an https:// URL.");
        }

        var now = DateTime.UtcNow;
        var recipientUserIds = await ResolveAudienceUserIdsAsync(audience, now, cancellationToken);

        if (recipientUserIds.Count == 0)
        {
            return ApiResponse<AdminBroadcastNotificationResultDto>.Fail("No eligible recipients found for the selected audience.");
        }

        var broadcastId = Guid.NewGuid().ToString("N");
        var resolvedTargetUrl = normalizedTargetUrl ?? "/announcements";
        var records = recipientUserIds.Select(userId => new NotificationRecord
        {
            UserId = userId,
            Title = title,
            Message = message,
            TargetUrl = resolvedTargetUrl,
            IsRead = false,
            CreatedAt = now,
            EventKey = $"admin.broadcast:{broadcastId}:user:{userId}"
        }).ToList();

        await PersistAndPushAsync(records, cancellationToken);

        var (emailEnabled, emailsSent) = await SendOptionalAdminEmailsAsync(
            request.SendEmail,
            recipientUserIds,
            title,
            message,
            resolvedTargetUrl,
            cancellationToken);

        return ApiResponse<AdminBroadcastNotificationResultDto>.Ok(new AdminBroadcastNotificationResultDto
        {
            RecipientCount = records.Count,
            FirebasePushEnabled = pushDispatcher?.IsConfigured ?? false,
            EmailEnabled = emailEnabled,
            EmailsSentCount = emailsSent,
            SentAtUtc = now
        }, $"Notification sent to {records.Count} recipient(s).");
    }

    /// <summary>Lists all Admin-configured recurring notification schedules.</summary>
    public async Task<ApiResponse<IReadOnlyList<NotificationScheduleDto>>> GetRecurringSchedulesAsync(CancellationToken cancellationToken)
    {
        var items = await dbContext.Schedules.AsNoTracking()
            .OrderByDescending(schedule => schedule.IsEnabled)
            .ThenByDescending(schedule => schedule.CreatedAtUtc)
            .Select(schedule => ToScheduleDto(schedule))
            .ToListAsync(cancellationToken);

        return ApiResponse<IReadOnlyList<NotificationScheduleDto>>.Ok(items);
    }

    /// <summary>Creates a new recurring daily or monthly Admin notification schedule.</summary>
    public async Task<ApiResponse<NotificationScheduleDto>> CreateRecurringScheduleAsync(
        CreateNotificationScheduleRequest request,
        CancellationToken cancellationToken)
    {
        var title = request.Title?.Trim() ?? string.Empty;
        var message = request.Message?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title) || title.Length > 150)
        {
            return ApiResponse<NotificationScheduleDto>.Fail("Title is required (1-150 characters).");
        }

        if (string.IsNullOrWhiteSpace(message) || message.Length > 1000)
        {
            return ApiResponse<NotificationScheduleDto>.Fail("Message is required (1-1000 characters).");
        }

        var audience = (request.Audience ?? "ALL").Trim().ToUpperInvariant();
        if (audience is not ("ALL" or "VIP" or "FREE"))
        {
            return ApiResponse<NotificationScheduleDto>.Fail("Audience must be ALL, VIP, or FREE.");
        }

        var frequency = (request.Frequency ?? "DAILY").Trim().ToUpperInvariant();
        if (frequency is not ("DAILY" or "MONTHLY"))
        {
            return ApiResponse<NotificationScheduleDto>.Fail("Frequency must be DAILY or MONTHLY.");
        }

        int? dayOfMonth = null;
        if (frequency == "MONTHLY")
        {
            if (request.DayOfMonth is null or < 1 or > 31)
            {
                return ApiResponse<NotificationScheduleDto>.Fail("DayOfMonth must be between 1 and 31 for monthly schedules.");
            }
            dayOfMonth = request.DayOfMonth;
        }

        if (request.HourLocal is < 0 or > 23 || request.MinuteLocal is < 0 or > 59)
        {
            return ApiResponse<NotificationScheduleDto>.Fail("HourLocal (0-23) and MinuteLocal (0-59) must be valid.");
        }

        if (request.TimeZoneOffsetMinutes is < -720 or > 840)
        {
            return ApiResponse<NotificationScheduleDto>.Fail("TimeZoneOffsetMinutes must be between -720 and 840.");
        }

        var normalizedTargetUrl = NormalizeTargetUrl(request.TargetUrl);
        if (request.TargetUrl is not null && !string.IsNullOrWhiteSpace(request.TargetUrl) && normalizedTargetUrl is null)
        {
            return ApiResponse<NotificationScheduleDto>.Fail("TargetUrl must be a relative path starting with '/' or an https:// URL.");
        }

        var now = DateTime.UtcNow;
        var schedule = new NotificationSchedule
        {
            Title = title,
            Message = message,
            TargetUrl = normalizedTargetUrl ?? "/announcements",
            Audience = audience,
            Frequency = frequency,
            DayOfMonth = dayOfMonth,
            HourLocal = request.HourLocal,
            MinuteLocal = request.MinuteLocal,
            TimeZoneOffsetMinutes = request.TimeZoneOffsetMinutes,
            SendEmail = request.SendEmail,
            IsEnabled = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        dbContext.Schedules.Add(schedule);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<NotificationScheduleDto>.Ok(ToScheduleDto(schedule), "Recurring schedule created.");
    }

    /// <summary>Toggles an existing recurring schedule between enabled and paused.</summary>
    public async Task<ApiResponse<NotificationScheduleDto>> ToggleRecurringScheduleAsync(
        int scheduleId,
        CancellationToken cancellationToken)
    {
        var schedule = await dbContext.Schedules.FirstOrDefaultAsync(item => item.ScheduleId == scheduleId, cancellationToken);
        if (schedule is null)
        {
            return ApiResponse<NotificationScheduleDto>.Fail("Recurring schedule not found.");
        }

        schedule.IsEnabled = !schedule.IsEnabled;
        schedule.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<NotificationScheduleDto>.Ok(
            ToScheduleDto(schedule),
            schedule.IsEnabled ? "Recurring schedule enabled." : "Recurring schedule paused.");
    }

    /// <summary>Deletes an Admin recurring notification schedule.</summary>
    public async Task<ApiResponse<bool>> DeleteRecurringScheduleAsync(int scheduleId, CancellationToken cancellationToken)
    {
        var schedule = await dbContext.Schedules.FirstOrDefaultAsync(item => item.ScheduleId == scheduleId, cancellationToken);
        if (schedule is null)
        {
            return ApiResponse<bool>.Fail("Recurring schedule not found.");
        }

        dbContext.Schedules.Remove(schedule);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Recurring schedule deleted.");
    }

    /// <summary>Dispatches a recurring schedule immediately or for a scheduled period key with idempotency protection.</summary>
    public async Task<ApiResponse<AdminBroadcastNotificationResultDto>> DispatchScheduleAsync(
        int scheduleId,
        string periodKey,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var schedule = await dbContext.Schedules.FirstOrDefaultAsync(item => item.ScheduleId == scheduleId, cancellationToken);
        if (schedule is null)
        {
            return ApiResponse<AdminBroadcastNotificationResultDto>.Fail("Recurring schedule not found.");
        }

        var recipientUserIds = await ResolveAudienceUserIdsAsync(schedule.Audience, utcNow, cancellationToken);
        if (recipientUserIds.Count == 0)
        {
            return ApiResponse<AdminBroadcastNotificationResultDto>.Fail("No eligible recipients found for the selected audience.");
        }

        var targetUrl = schedule.TargetUrl ?? "/announcements";
        var candidates = recipientUserIds.Select(userId => new NotificationRecord
        {
            UserId = userId,
            Title = schedule.Title,
            Message = schedule.Message,
            TargetUrl = targetUrl,
            IsRead = false,
            CreatedAt = utcNow,
            EventKey = $"admin.schedule:{schedule.ScheduleId}:{periodKey}:user:{userId}"
        }).ToList();

        var additions = new List<NotificationRecord>();
        foreach (var batch in candidates.Chunk(500))
        {
            var keys = batch.Select(item => item.EventKey!).ToArray();
            var existingKeys = await dbContext.Notifications.AsNoTracking()
                .Where(item => keys.Contains(item.EventKey!))
                .Select(item => item.EventKey!)
                .ToHashSetAsync(cancellationToken);

            additions.AddRange(batch.Where(item => !existingKeys.Contains(item.EventKey!)));
        }

        if (additions.Count > 0)
        {
            await PersistAndPushAsync(additions, cancellationToken);
        }

        schedule.LastTriggeredUtc = utcNow;
        schedule.UpdatedAtUtc = utcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        var sentUserIds = additions.Select(item => item.UserId).ToList();
        var (emailEnabled, emailsSent) = sentUserIds.Count > 0
            ? await SendOptionalAdminEmailsAsync(schedule.SendEmail, sentUserIds, schedule.Title, schedule.Message, targetUrl, cancellationToken)
            : (emailDispatcher?.IsConfigured ?? false, 0);

        return ApiResponse<AdminBroadcastNotificationResultDto>.Ok(new AdminBroadcastNotificationResultDto
        {
            RecipientCount = additions.Count,
            FirebasePushEnabled = pushDispatcher?.IsConfigured ?? false,
            EmailEnabled = emailEnabled,
            EmailsSentCount = emailsSent,
            SentAtUtc = utcNow
        }, $"Schedule dispatched to {additions.Count} recipient(s).");
    }

    private async Task<List<int>> ResolveAudienceUserIdsAsync(string audience, DateTime now, CancellationToken cancellationToken)
    {
        IQueryable<NotificationRecipient> recipientQuery = dbContext.Recipients.AsNoTracking()
            .Where(recipient => recipient.IsActive);

        if (audience == "VIP")
        {
            recipientQuery = recipientQuery.Where(recipient =>
                recipient.Role == "MEMBER" &&
                recipient.SubscriptionEndUtc != null &&
                recipient.SubscriptionEndUtc > now);
        }
        else if (audience == "FREE")
        {
            recipientQuery = recipientQuery.Where(recipient =>
                !(recipient.Role == "MEMBER" &&
                  recipient.SubscriptionEndUtc != null &&
                  recipient.SubscriptionEndUtc > now));
        }

        var recipientUserIds = await recipientQuery
            .Select(recipient => recipient.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (audience == "ALL")
        {
            var deviceUserIds = await dbContext.DeviceTokens.AsNoTracking()
                .Select(device => device.UserId)
                .Distinct()
                .ToListAsync(cancellationToken);

            recipientUserIds = recipientUserIds
                .Union(deviceUserIds)
                .Distinct()
                .ToList();
        }

        return recipientUserIds;
    }

    private async Task<(bool EmailEnabled, int EmailsSent)> SendOptionalAdminEmailsAsync(
        bool sendEmail,
        IReadOnlyCollection<int> recipientUserIds,
        string title,
        string message,
        string targetUrl,
        CancellationToken cancellationToken)
    {
        var emailsSent = 0;
        var emailEnabled = emailDispatcher?.IsConfigured ?? false;
        if (!sendEmail || !emailEnabled || recipientUserIds.Count == 0)
        {
            return (emailEnabled, emailsSent);
        }

        var recipientEmails = await dbContext.Recipients.AsNoTracking()
            .Where(recipient => recipientUserIds.Contains(recipient.UserId) && !string.IsNullOrWhiteSpace(recipient.Email))
            .Select(recipient => recipient.Email)
            .Distinct()
            .ToListAsync(cancellationToken);

        foreach (var email in recipientEmails)
        {
            if (await emailDispatcher!.SendGenericNotificationAsync(email, title, message, targetUrl, cancellationToken))
            {
                emailsSent++;
            }
        }

        return (emailEnabled, emailsSent);
    }

    private static NotificationScheduleDto ToScheduleDto(NotificationSchedule schedule) => new()
    {
        ScheduleId = schedule.ScheduleId,
        Title = schedule.Title,
        Message = schedule.Message,
        TargetUrl = schedule.TargetUrl ?? "/announcements",
        Audience = schedule.Audience,
        Frequency = schedule.Frequency,
        DayOfMonth = schedule.DayOfMonth,
        HourLocal = schedule.HourLocal,
        MinuteLocal = schedule.MinuteLocal,
        TimeZoneOffsetMinutes = schedule.TimeZoneOffsetMinutes,
        SendEmail = schedule.SendEmail,
        IsEnabled = schedule.IsEnabled,
        LastTriggeredUtc = schedule.LastTriggeredUtc.HasValue
            ? DateTime.SpecifyKind(schedule.LastTriggeredUtc.Value, DateTimeKind.Utc)
            : null,
        CreatedAtUtc = DateTime.SpecifyKind(schedule.CreatedAtUtc, DateTimeKind.Utc)
    };

    private static string? NormalizeTargetUrl(string? rawTargetUrl)
    {
        if (string.IsNullOrWhiteSpace(rawTargetUrl))
        {
            return null;
        }

        var trimmed = rawTargetUrl.Trim();
        if (trimmed.StartsWith('/') && !trimmed.StartsWith("//", StringComparison.Ordinal))
        {
            return trimmed;
        }

        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var parsed) && parsed.Scheme == Uri.UriSchemeHttps)
        {
            return parsed.ToString();
        }

        return null;
    }

    public static NotificationDto ToDto(NotificationRecord notification) => new()
    {
        NotificationId = notification.NotificationId,
        UserId = notification.UserId,
        Title = notification.Title,
        Message = notification.Message,
        TargetUrl = notification.TargetUrl,
        IsRead = notification.IsRead,
        CreatedAt = DateTime.SpecifyKind(notification.CreatedAt, DateTimeKind.Utc)
    };
}
