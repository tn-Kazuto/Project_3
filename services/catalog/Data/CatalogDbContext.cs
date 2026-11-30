using JamesThew.CatalogService.Models;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.CatalogService.Data;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<CategoryRecord> Categories => Set<CategoryRecord>();
    public DbSet<RecipeRecord> Recipes => Set<RecipeRecord>();
    public DbSet<TipRecord> Tips => Set<TipRecord>();
    public DbSet<FaqRecord> Faqs => Set<FaqRecord>();
    public DbSet<CatalogMigrationMarker> MigrationMarkers => Set<CatalogMigrationMarker>();
    public DbSet<CatalogOutboxMessage> OutboxMessages => Set<CatalogOutboxMessage>();
    public DbSet<CatalogProcessedEvent> ProcessedEvents => Set<CatalogProcessedEvent>();
    public DbSet<UserEntitlementProjection> UserEntitlements => Set<UserEntitlementProjection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoryRecord>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(category => category.CategoryId);
            entity.Property(category => category.CategoryName).HasMaxLength(100).IsRequired();
            entity.Property(category => category.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<RecipeRecord>(entity =>
        {
            entity.ToTable("Recipes");
            entity.HasKey(recipe => recipe.RecipeId);
            entity.Property(recipe => recipe.AuthorName).HasMaxLength(100).IsRequired();
            entity.Property(recipe => recipe.Title).HasMaxLength(200).IsRequired();
            entity.Property(recipe => recipe.Ingredients).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(recipe => recipe.CookingProcedure).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(recipe => recipe.ImageUrl).HasMaxLength(500);
            entity.Property(recipe => recipe.ContentType).HasMaxLength(20).IsRequired();
            entity.Property(recipe => recipe.VideoUrl).HasMaxLength(500);
            entity.Property(recipe => recipe.ThumbnailUrl).HasMaxLength(500);
            entity.HasIndex(recipe => new { recipe.IsFree, recipe.CreatedAt });
            entity.HasIndex(recipe => new { recipe.CategoryId, recipe.IsFree, recipe.CreatedAt });
            entity.HasOne(recipe => recipe.Category).WithMany(category => category.Recipes)
                .HasForeignKey(recipe => recipe.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TipRecord>(entity =>
        {
            entity.ToTable("Tips");
            entity.HasKey(tip => tip.TipId);
            entity.Property(tip => tip.AuthorName).HasMaxLength(100).IsRequired();
            entity.Property(tip => tip.Title).HasMaxLength(200).IsRequired();
            entity.Property(tip => tip.Content).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(tip => tip.VideoUrl).HasMaxLength(500);
            entity.HasIndex(tip => new { tip.IsFree, tip.CreatedAt });
        });

        modelBuilder.Entity<FaqRecord>(entity =>
        {
            entity.ToTable("Faqs");
            entity.HasKey(faq => faq.FaqId);
            entity.Property(faq => faq.Question).HasMaxLength(500).IsRequired();
            entity.Property(faq => faq.Answer).HasColumnType("nvarchar(max)").IsRequired();
        });

        modelBuilder.Entity<CatalogMigrationMarker>(entity =>
        {
            entity.ToTable("CatalogMigrationMarkers");
            entity.HasKey(marker => marker.MigrationKey);
            entity.Property(marker => marker.MigrationKey).HasMaxLength(100);
        });

        modelBuilder.Entity<CatalogOutboxMessage>(entity =>
        {
            entity.ToTable("CatalogOutboxMessages");
            entity.HasKey(message => message.OutboxMessageId);
            entity.Property(message => message.RoutingKey).HasMaxLength(150).IsRequired();
            entity.Property(message => message.Payload).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(message => message.LastError).HasMaxLength(1000);
            entity.HasIndex(message => new { message.PublishedAtUtc, message.CreatedAtUtc });
        });

        modelBuilder.Entity<CatalogProcessedEvent>(entity =>
        {
            entity.ToTable("CatalogProcessedEvents");
            entity.HasKey(item => item.EventId);
            entity.Property(item => item.EventId).HasMaxLength(200);
            entity.Property(item => item.RoutingKey).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<UserEntitlementProjection>(entity =>
        {
            entity.ToTable("UserEntitlementProjections");
            entity.HasKey(item => item.UserId);
            entity.Property(item => item.UserId).ValueGeneratedNever();
            entity.Property(item => item.PlanType).HasMaxLength(20).IsRequired();
        });
    }
}
