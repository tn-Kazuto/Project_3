using JamesThew.NotificationService.Models;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.NotificationService.Data;

/// <summary>Database owned by the notification service.</summary>
public sealed class NotificationDbContext(DbContextOptions<NotificationDbContext> options) : DbContext(options)
{
    public DbSet<NotificationRecord> Notifications => Set<NotificationRecord>();
    public DbSet<NotificationRecipient> Recipients => Set<NotificationRecipient>();
    public DbSet<NotificationImportMarker> ImportMarkers => Set<NotificationImportMarker>();
    public DbSet<NotificationDeviceToken> DeviceTokens => Set<NotificationDeviceToken>();
    public DbSet<NotificationSchedule> Schedules => Set<NotificationSchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationRecord>(entity =>
        {
            entity.ToTable("Notifications");
            entity.HasKey(notification => notification.NotificationId);
            entity.Property(notification => notification.Title).HasMaxLength(200).IsRequired();
            entity.Property(notification => notification.Message).HasMaxLength(2000).IsRequired();
            entity.Property(notification => notification.TargetUrl).HasMaxLength(500);
            entity.Property(notification => notification.EventKey).HasMaxLength(350);
            entity.HasIndex(notification => new { notification.UserId, notification.CreatedAt });
            entity.HasIndex(notification => notification.EventKey)
                .IsUnique()
                .HasFilter("[EventKey] IS NOT NULL");
        });

        modelBuilder.Entity<NotificationRecipient>(entity =>
        {
            entity.ToTable("NotificationRecipients");
            entity.HasKey(recipient => recipient.UserId);
            entity.Property(recipient => recipient.UserId).ValueGeneratedNever();
            entity.Property(recipient => recipient.Email).HasMaxLength(150).IsRequired();
            entity.Property(recipient => recipient.Role).HasMaxLength(20).IsRequired();
            entity.Property(recipient => recipient.PlanType).HasMaxLength(20);
            entity.HasIndex(recipient => new { recipient.IsActive, recipient.Role, recipient.SubscriptionEndUtc });
        });

        modelBuilder.Entity<NotificationImportMarker>(entity =>
        {
            entity.ToTable("NotificationImportMarkers");
            entity.HasKey(marker => marker.ImportKey);
            entity.Property(marker => marker.ImportKey).HasMaxLength(100);
        });

        modelBuilder.Entity<NotificationDeviceToken>(entity =>
        {
            entity.ToTable("NotificationDeviceTokens");
            entity.HasKey(device => device.DeviceTokenId);
            entity.Property(device => device.Token).HasMaxLength(512).IsRequired();
            entity.Property(device => device.Platform).HasMaxLength(20).IsRequired();
            entity.HasIndex(device => device.Token).IsUnique();
            entity.HasIndex(device => new { device.UserId, device.Platform });
        });

        modelBuilder.Entity<NotificationSchedule>(entity =>
        {
            entity.ToTable("NotificationSchedules");
            entity.HasKey(schedule => schedule.ScheduleId);
            entity.Property(schedule => schedule.Title).HasMaxLength(150).IsRequired();
            entity.Property(schedule => schedule.Message).HasMaxLength(1000).IsRequired();
            entity.Property(schedule => schedule.TargetUrl).HasMaxLength(500);
            entity.Property(schedule => schedule.Audience).HasMaxLength(20).IsRequired();
            entity.Property(schedule => schedule.Frequency).HasMaxLength(20).IsRequired();
            entity.HasIndex(schedule => new { schedule.IsEnabled, schedule.Frequency });
        });
    }
}
