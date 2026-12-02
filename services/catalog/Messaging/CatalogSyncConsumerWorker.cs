using JamesThew.CatalogService.Services;
using JamesThew.Shared.Contracts.Messaging;
using JamesThew.Shared.Messaging;

namespace JamesThew.CatalogService.Messaging;

/// <summary>Consumes subscription and community feedback events to keep Catalog projections synchronized.</summary>
public sealed class CatalogSyncConsumerWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<CatalogSyncConsumerWorker> logger) : RabbitMqTopicConsumerBase(configuration, logger)
{
    private static readonly string[] SubscribedKeys =
    [
        MessagingConstants.RoutingKeys.SubscriptionActivated,
        MessagingConstants.RoutingKeys.SubscriptionExpired,
        MessagingConstants.RoutingKeys.FeedbackSubmitted,
        MessagingConstants.RoutingKeys.FeedbackDeleted
    ];

    protected override string ConsumerName => "catalog-service";
    protected override string QueueName => MessagingConstants.Queues.CatalogSyncQueue;
    protected override string DeadLetterExchange => MessagingConstants.Queues.CatalogSyncDeadLetterExchange;
    protected override string DeadLetterQueue => MessagingConstants.Queues.CatalogSyncDeadLetterQueue;
    protected override IReadOnlyCollection<string> RoutingKeys => SubscribedKeys;

    protected override async Task HandleMessageAsync(
        string routingKey,
        string? messageId,
        ReadOnlyMemory<byte> body,
        CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var processor = scope.ServiceProvider.GetRequiredService<CatalogEventProcessor>();
        await processor.ProcessAsync(routingKey, messageId, body, cancellationToken);
    }
}
