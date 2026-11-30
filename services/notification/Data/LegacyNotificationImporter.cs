using JamesThew.NotificationService.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.NotificationService.Data;

/// <summary>Copies existing notification history and recipient addresses into the service-owned database.</summary>
public sealed class LegacyNotificationImporter(
    NotificationDbContext notificationDb,
    IConfiguration configuration,
    ILogger<LegacyNotificationImporter> logger)
{
    public async Task ImportAsync(CancellationToken cancellationToken)
    {
        if (notificationDb.Database.IsRelational())
        {
            const string schemaUpgradeSql = """
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('NotificationRecipients') AND name = 'Role')
                    ALTER TABLE NotificationRecipients ADD Role NVARCHAR(20) NOT NULL DEFAULT 'MEMBER';
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('NotificationRecipients') AND name = 'PlanType')
                    ALTER TABLE NotificationRecipients ADD PlanType NVARCHAR(20) NULL;
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('NotificationRecipients') AND name = 'SubscriptionEndUtc')
                    ALTER TABLE NotificationRecipients ADD SubscriptionEndUtc DATETIME2 NULL;
                """;
            await notificationDb.Database.ExecuteSqlRawAsync(schemaUpgradeSql, cancellationToken);
        }

        var legacyConnectionString = configuration.GetConnectionString("LegacyConnection");
        if (string.IsNullOrWhiteSpace(legacyConnectionString))
        {
            logger.LogInformation("Legacy notification import skipped because no legacy connection is configured.");
            return;
        }

        const string importKey = "legacy-notifications-v1";
        var alreadyImportedHistory = await notificationDb.ImportMarkers
            .AnyAsync(marker => marker.ImportKey == importKey, cancellationToken);

        await using var connection = new SqlConnection(legacyConnectionString);
        await connection.OpenAsync(cancellationToken);

        var recipients = await ReadRecipientsAsync(connection, cancellationToken);
        var history = alreadyImportedHistory
            ? []
            : await ReadNotificationsAsync(connection, cancellationToken);

        await using var transaction = await notificationDb.Database.BeginTransactionAsync(cancellationToken);

        var existingRecipients = await notificationDb.Recipients.ToDictionaryAsync(item => item.UserId, cancellationToken);
        foreach (var recipient in recipients)
        {
            if (existingRecipients.TryGetValue(recipient.UserId, out var existing))
            {
                existing.Email = recipient.Email;
                existing.Role = recipient.Role;
                existing.PlanType = recipient.PlanType ?? existing.PlanType;
                if (recipient.SubscriptionEndUtc.HasValue &&
                    (!existing.SubscriptionEndUtc.HasValue || recipient.SubscriptionEndUtc > existing.SubscriptionEndUtc))
                {
                    existing.SubscriptionEndUtc = recipient.SubscriptionEndUtc;
                }

                var effectiveEnd = existing.SubscriptionEndUtc;
                existing.IsActive = existing.Role == "MEMBER" && effectiveEnd.HasValue && effectiveEnd.Value > DateTime.UtcNow;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                notificationDb.Recipients.Add(recipient);
            }
        }

        var importedNotificationsCount = 0;
        if (!alreadyImportedHistory)
        {
            var existingEventKeys = await notificationDb.Notifications
                .Where(item => item.EventKey != null)
                .Select(item => item.EventKey!)
                .ToHashSetAsync(cancellationToken);
            var missingHistory = history
                .Where(item => !existingEventKeys.Contains(item.EventKey!))
                .ToList();

            notificationDb.Notifications.AddRange(missingHistory);
            notificationDb.ImportMarkers.Add(new NotificationImportMarker
            {
                ImportKey = importKey,
                CompletedAt = DateTime.UtcNow
            });
            importedNotificationsCount = missingHistory.Count;
        }

        await notificationDb.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Synchronized {RecipientCount} recipients and imported {NotificationCount} legacy notifications",
            recipients.Count, importedNotificationsCount);
    }

    private static async Task<List<NotificationRecipient>> ReadRecipientsAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        const string sql = """
            IF OBJECT_ID('JamesThewBillingDb.dbo.Subscriptions') IS NOT NULL
            BEGIN
                SELECT u.UserId,
                       u.Email,
                       u.Role,
                       COALESCE(b.PlanType, u.SubscriptionPlan) AS PlanType,
                       COALESCE(b.EndDateUtc, u.SubscriptionEnd) AS SubscriptionEndUtc
                FROM dbo.Users u
                OUTER APPLY (
                    SELECT TOP 1 s.PlanType, s.EndDateUtc
                    FROM JamesThewBillingDb.dbo.Subscriptions s
                    WHERE s.UserId = u.UserId
                    ORDER BY s.EndDateUtc DESC
                ) b;
            END
            ELSE
            BEGIN
                SELECT u.UserId,
                       u.Email,
                       u.Role,
                       u.SubscriptionPlan AS PlanType,
                       u.SubscriptionEnd AS SubscriptionEndUtc
                FROM dbo.Users u;
            END
            """;

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var now = DateTime.UtcNow;
        var recipients = new List<NotificationRecipient>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var role = reader.IsDBNull(2) ? "MEMBER" : reader.GetString(2).Trim().ToUpperInvariant();
            var planType = reader.IsDBNull(3) ? null : reader.GetString(3);
            DateTime? subscriptionEndUtc = reader.IsDBNull(4)
                ? null
                : DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc);
            var isPaidActive = role == "MEMBER" && subscriptionEndUtc.HasValue && subscriptionEndUtc.Value > now;

            recipients.Add(new NotificationRecipient
            {
                UserId = reader.GetInt32(0),
                Email = reader.GetString(1),
                Role = role,
                PlanType = planType,
                SubscriptionEndUtc = subscriptionEndUtc,
                IsActive = isPaidActive,
                UpdatedAt = now
            });
        }

        return recipients;
    }

    private static async Task<List<NotificationRecord>> ReadNotificationsAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT NotificationId, UserId, Title, Message, TargetUrl, IsRead, CreatedAt
            FROM dbo.Notifications;
            """;

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var notifications = new List<NotificationRecord>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var legacyId = reader.GetInt32(0);
            notifications.Add(new NotificationRecord
            {
                UserId = reader.GetInt32(1),
                Title = reader.GetString(2),
                Message = reader.GetString(3),
                TargetUrl = reader.IsDBNull(4) ? null : reader.GetString(4),
                IsRead = reader.GetBoolean(5),
                CreatedAt = reader.GetDateTime(6),
                EventKey = $"legacy:{legacyId}"
            });
        }

        return notifications;
    }
}
