using System.Text;
using JamesThew.Shared.Contracts.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace JamesThew.Shared.Messaging;

public sealed record OutboxPendingMessage(
    string MessageId,
    string RoutingKey,
    string Payload,
    object PersistenceKey
);

/// <summary>
/// Reusable Transactional Outbox publisher base using RabbitMQ publisher confirmations.
/// </summary>
public abstract class RabbitMqOutboxPublisherBase(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger logger) : BackgroundService
{
    protected abstract string ProducerName { get; }
    protected virtual int BatchSize => 20;
    protected virtual TimeSpan IdleDelay => TimeSpan.FromSeconds(1);

    protected abstract Task<IReadOnlyList<OutboxPendingMessage>> FetchPendingAsync(
        IServiceProvider serviceProvider,
        int batchSize,
        CancellationToken cancellationToken);

    protected abstract Task MarkPublishedAsync(
        IServiceProvider serviceProvider,
        object persistenceKey,
        DateTime publishedAtUtc,
        CancellationToken cancellationToken);

    protected abstract Task MarkFailedAsync(
        IServiceProvider serviceProvider,
        object persistenceKey,
        string errorMessage,
        CancellationToken cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!RabbitMqConnectionHelper.IsEnabled(configuration))
        {
            logger.LogInformation("{ProducerName} outbox publisher disabled by configuration.", ProducerName);
            return;
        }

        var factory = RabbitMqConnectionHelper.CreateFactory(configuration);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync(stoppingToken);
                var channelOptions = new CreateChannelOptions(
                    publisherConfirmationsEnabled: true,
                    publisherConfirmationTrackingEnabled: true);
                await using var channel = await connection.CreateChannelAsync(channelOptions, stoppingToken);
                await channel.ExchangeDeclareAsync(
                    MessagingConstants.ExchangeName,
                    ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    cancellationToken: stoppingToken);

                logger.LogInformation("{ProducerName} outbox publisher connected to RabbitMQ.", ProducerName);

                while (!stoppingToken.IsCancellationRequested)
                {
                    var publishedCount = await PublishBatchAsync(channel, stoppingToken);
                    if (publishedCount == 0)
                    {
                        await Task.Delay(IdleDelay, stoppingToken);
                    }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "{ProducerName} outbox publisher failed; retrying shortly.", ProducerName);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task<int> PublishBatchAsync(IChannel channel, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var pending = await FetchPendingAsync(scope.ServiceProvider, BatchSize, cancellationToken);

        foreach (var message in pending)
        {
            try
            {
                var properties = new BasicProperties
                {
                    ContentType = "application/json",
                    DeliveryMode = DeliveryModes.Persistent,
                    MessageId = message.MessageId,
                    Type = message.RoutingKey,
                    AppId = ProducerName,
                    Headers = new Dictionary<string, object?>
                    {
                        [MessagingConstants.Headers.SchemaVersion] = MessagingConstants.DefaultSchemaVersion,
                        [MessagingConstants.Headers.EventType] = message.RoutingKey,
                        [MessagingConstants.Headers.Producer] = ProducerName
                    }
                };

                await channel.BasicPublishAsync(
                    MessagingConstants.ExchangeName,
                    message.RoutingKey,
                    mandatory: true,
                    basicProperties: properties,
                    body: Encoding.UTF8.GetBytes(message.Payload),
                    cancellationToken: cancellationToken);

                await MarkPublishedAsync(scope.ServiceProvider, message.PersistenceKey, DateTime.UtcNow, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                var truncated = exception.Message.Length > 1000
                    ? exception.Message[..1000]
                    : exception.Message;
                await MarkFailedAsync(scope.ServiceProvider, message.PersistenceKey, truncated, cancellationToken);
                logger.LogWarning(exception,
                    "{ProducerName} failed to publish outbox message {MessageId}.",
                    ProducerName, message.MessageId);
                throw;
            }
        }

        return pending.Count;
    }
}
