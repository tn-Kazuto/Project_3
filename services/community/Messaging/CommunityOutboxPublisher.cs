using JamesThew.CommunityService.Data;
using JamesThew.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.CommunityService.Messaging;

/// <summary>Publishes community feedback and share events to RabbitMQ via transactional outbox.</summary>
public sealed class CommunityOutboxPublisher(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<CommunityOutboxPublisher> logger) : RabbitMqOutboxPublisherBase(scopeFactory, configuration, logger)
{
    protected override string ProducerName => "community-service";

    protected override async Task<IReadOnlyList<OutboxPendingMessage>> FetchPendingAsync(
        IServiceProvider serviceProvider,
        int batchSize,
        CancellationToken cancellationToken)
    {
        var dbContext = serviceProvider.GetRequiredService<CommunityDbContext>();
        var messages = await dbContext.OutboxMessages
            .Where(message => message.PublishedAtUtc == null)
            .OrderBy(message => message.CreatedAtUtc)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        return messages.Select(message => new OutboxPendingMessage(
            message.OutboxMessageId.ToString("N"),
            message.RoutingKey,
            message.Payload,
            message.OutboxMessageId)).ToList();
    }

    protected override async Task MarkPublishedAsync(
        IServiceProvider serviceProvider,
        object persistenceKey,
        DateTime publishedAtUtc,
        CancellationToken cancellationToken)
    {
        var dbContext = serviceProvider.GetRequiredService<CommunityDbContext>();
        var message = await dbContext.OutboxMessages.FindAsync([(Guid)persistenceKey], cancellationToken);
        if (message is null) return;

        message.PublishedAtUtc = publishedAtUtc;
        message.LastError = null;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    protected override async Task MarkFailedAsync(
        IServiceProvider serviceProvider,
        object persistenceKey,
        string errorMessage,
        CancellationToken cancellationToken)
    {
        var dbContext = serviceProvider.GetRequiredService<CommunityDbContext>();
        var message = await dbContext.OutboxMessages.FindAsync([(Guid)persistenceKey], cancellationToken);
        if (message is null) return;

        message.AttemptCount++;
        message.LastError = errorMessage;
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
