namespace JamesThew.NotificationService.DTOs;

/// <summary>Notification data exposed to the web client.</summary>
public sealed class NotificationDto
{
    public int NotificationId { get; init; }
    public int UserId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? TargetUrl { get; init; }
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
}

/// <summary>Unread count and the newest notifications shown in the navigation bar.</summary>
public sealed class NotificationSummaryDto
{
    public int UnreadCount { get; init; }
    public IEnumerable<NotificationDto> RecentNotifications { get; init; } = [];
}

/// <summary>Request payload to bind an FCM device token to the authenticated user.</summary>
public sealed class RegisterDeviceTokenRequest
{
    public string Token { get; init; } = string.Empty;
    public string Platform { get; init; } = "WEB";
}

/// <summary>Request payload to unbind an FCM device token on logout.</summary>
public sealed class UnregisterDeviceTokenRequest
{
    public string Token { get; init; } = string.Empty;
}

/// <summary>Public Firebase Web SDK settings served to the browser SPA.</summary>
public sealed class FirebaseWebPushConfigDto
{
    public bool Enabled { get; init; }
    public string ApiKey { get; init; } = string.Empty;
    public string AuthDomain { get; init; } = string.Empty;
    public string ProjectId { get; init; } = string.Empty;
    public string StorageBucket { get; init; } = string.Empty;
    public string MessagingSenderId { get; init; } = string.Empty;
    public string AppId { get; init; } = string.Empty;
    public string VapidKey { get; init; } = string.Empty;
}

/// <summary>Request payload for an administrator to broadcast a notification across in-app, SignalR, Firebase push, and email.</summary>
public sealed class AdminBroadcastNotificationRequest
{
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? TargetUrl { get; init; }
    public string Audience { get; init; } = "ALL";
    public string Category { get; init; } = "GENERAL";
    public bool SendEmail { get; init; } = true;
}

/// <summary>Result returned after an administrator broadcasts a notification.</summary>
public sealed class AdminBroadcastNotificationResultDto
{
    public int RecipientCount { get; init; }
    public bool FirebasePushEnabled { get; init; }
    public bool EmailEnabled { get; init; }
    public int EmailsSentCount { get; init; }
    public DateTime SentAtUtc { get; init; }
}

/// <summary>Summary of Firebase push, SMTP email connectivity, and registered device tokens for the Admin console.</summary>
public sealed class AdminPushStatusDto
{
    public bool FirebaseEnabled { get; init; }
    public bool WebPushConfigured { get; init; }
    public bool EmailConfigured { get; init; }
    public int RegisteredDeviceCount { get; init; }
    public int WebDeviceCount { get; init; }
    public int AndroidDeviceCount { get; init; }
    public int ActiveRecipientCount { get; init; }
}

/// <summary>Request payload to create a recurring daily or monthly Admin notification schedule.</summary>
public sealed class CreateNotificationScheduleRequest
{
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? TargetUrl { get; init; }
    public string Audience { get; init; } = "ALL";
    public string Frequency { get; init; } = "DAILY";
    public int? DayOfMonth { get; init; }
    public int HourLocal { get; init; } = 9;
    public int MinuteLocal { get; init; }
    public int TimeZoneOffsetMinutes { get; init; } = 420;
    public bool SendEmail { get; init; }
}

/// <summary>Recurring notification schedule returned to the Admin console.</summary>
public sealed class NotificationScheduleDto
{
    public int ScheduleId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string TargetUrl { get; init; } = "/announcements";
    public string Audience { get; init; } = "ALL";
    public string Frequency { get; init; } = "DAILY";
    public int? DayOfMonth { get; init; }
    public int HourLocal { get; init; }
    public int MinuteLocal { get; init; }
    public int TimeZoneOffsetMinutes { get; init; }
    public bool SendEmail { get; init; }
    public bool IsEnabled { get; init; }
    public DateTime? LastTriggeredUtc { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
