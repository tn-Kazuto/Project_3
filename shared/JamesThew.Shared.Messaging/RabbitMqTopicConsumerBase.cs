using JamesThew.Shared.Contracts.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace JamesThew.Shared.Messaging;

/// <summary>
/// Reusable RabbitMQ topic consumer base with dead-letter exchange and bounded retry republishing.
/// </summary>
public abstract class RabbitMqTopicConsumerBase(
    IConfiguration configuration,
    ILogger logger) : BackgroundService
{
    private IConnection? _connection;
    private IChannel? _channel;

    protected abstract string ConsumerName { get; }
    protected abstract string QueueName { get; }
    protected abstract string DeadLetterExchange { get; }
    protected abstract string DeadLetterQueue { get; }
    protected abstract IReadOnlyCollection<string> RoutingKeys { get; }
    protected virtual ushort PrefetchCount => 1;

    protected virtual void OnReadyStateChanged(bool isReady) { }

    protected abstract Task HandleMessageAsync(
        string routingKey,
        string? messageId,
        ReadOnlyMemory<byte> body,
        CancellationToken cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!RabbitMqConnectionHelper.IsEnabled(configuration))
        {
            logger.LogInformation("{ConsumerName} consumer disabled by configuration.", ConsumerName);
            return;
        }

        var factory = RabbitMqConnectionHelper.CreateFactory(configuration);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _connection = await factory.CreateConnectionAsync(stoppingToken);
                var connectionClosed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                _connection.ConnectionShutdownAsync += (_, _) =>
                {
                    OnReadyStateChanged(false);
                    connectionClosed.TrySetResult();
                    return Task.CompletedTask;
                };

                _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);
                await _channel.ExchangeDeclareAsync(
                    MessagingConstants.ExchangeName,
                    ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    cancellationToken: stoppingToken);
                await _channel.ExchangeDeclareAsync(
                    DeadLetterExchange,
                    ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    cancellationToken: stoppingToken);
                await _channel.QueueDeclareAsync(
                    DeadLetterQueue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);
                await _channel.QueueBindAsync(
                    DeadLetterQueue,
                    DeadLetterExchange,
                    "#",
                    cancellationToken: stoppingToken);
                _channel = await DeclareMainQueueWithFallbackAsync(_connection, _channel, stoppingToken);

                foreach (var routingKey in RoutingKeys)
                {
                    await _channel.QueueBindAsync(
                        QueueName,
                        MessagingConstants.ExchangeName,
                        routingKey,
                        cancellationToken: stoppingToken);
                }

                await _channel.BasicQosAsync(0, PrefetchCount, false, stoppingToken);
                var consumerChannel = _channel ?? throw new InvalidOperationException("RabbitMQ channel was not created.");
                var consumer = new AsyncEventingBasicConsumer(consumerChannel);
                consumer.ReceivedAsync += async (_, delivery) =>
                    await ProcessDeliveryAsync(consumerChannel, delivery, stoppingToken);
                await consumerChannel.BasicConsumeAsync(QueueName, autoAck: false, consumer, stoppingToken);

                OnReadyStateChanged(true);
                logger.LogInformation("{ConsumerName} is consuming integration events from {QueueName}.", ConsumerName, QueueName);
                await connectionClosed.Task.WaitAsync(stoppingToken);
                await CloseConnectionsAsync();
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                OnReadyStateChanged(false);
                logger.LogError(exception, "{ConsumerName} event consumer failed; retrying in five seconds.", ConsumerName);
                await CloseConnectionsAsync();
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ProcessDeliveryAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        CancellationToken cancellationToken)
    {
        try
        {
            await HandleMessageAsync(
                delivery.RoutingKey,
                delivery.BasicProperties?.MessageId,
                delivery.Body,
                cancellationToken);

            if (channel.IsOpen)
            {
                await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
            }
        }
        catch (Exception exception)
        {
            var retryCount = DeliveryRetryPolicy.ReadRetryCount(delivery.BasicProperties?.Headers);
            logger.LogError(exception,
                "{ConsumerName} failed to process event {RoutingKey} (attempt {Attempt}).",
                ConsumerName, delivery.RoutingKey, retryCount + 1);

            if (!channel.IsOpen)
            {
                return;
            }

            if (DeliveryRetryPolicy.CanRetry(exception, retryCount))
            {
                await Task.Delay(TimeSpan.FromMilliseconds(250 * (retryCount + 1)), cancellationToken);

                var headers = delivery.BasicProperties?.Headers is not null
                    ? new Dictionary<string, object?>(delivery.BasicProperties.Headers)
                    : new Dictionary<string, object?>();
                headers[MessagingConstants.Headers.RetryCount] = retryCount + 1;
                headers[MessagingConstants.Headers.EventType] = delivery.RoutingKey;

                var retryProps = new BasicProperties
                {
                    ContentType = delivery.BasicProperties?.ContentType ?? "application/json",
                    DeliveryMode = DeliveryModes.Persistent,
                    MessageId = delivery.BasicProperties?.MessageId,
                    Type = delivery.BasicProperties?.Type ?? delivery.RoutingKey,
                    Headers = headers
                };

                // Requeue directly to this service's own queue so sibling consumers do not re-process it.
                await channel.BasicPublishAsync(
                    exchange: string.Empty,
                    routingKey: QueueName,
                    mandatory: false,
                    basicProperties: retryProps,
                    body: delivery.Body,
                    cancellationToken: cancellationToken);

                await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
            }
            else
            {
                // Dead-letter poison or retry-exhausted messages instead of infinite requeue loops.
                await channel.BasicNackAsync(
                    delivery.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken);
            }
        }
    }

    private async Task<IChannel> DeclareMainQueueWithFallbackAsync(
        IConnection connection,
        IChannel channel,
        CancellationToken cancellationToken)
    {
        var dlxArgs = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = DeadLetterExchange
        };

        try
        {
            await channel.QueueDeclareAsync(
                QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: dlxArgs,
                cancellationToken: cancellationToken);
            return channel;
        }
        catch (OperationInterruptedException ex) when (ex.ShutdownReason?.ReplyCode == 406)
        {
            await channel.DisposeAsync();
            var recoveryChannel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);
            try
            {
                // Replace legacy queue without DLX if it is empty; otherwise attach passively so pending messages drain.
                await recoveryChannel.QueueDeleteAsync(QueueName, ifUnused: true, ifEmpty: true, cancellationToken: cancellationToken);
                await recoveryChannel.QueueDeclareAsync(
                    QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: dlxArgs,
                    cancellationToken: cancellationToken);
                logger.LogInformation("{ConsumerName} upgraded legacy queue {QueueName} with DLX.", ConsumerName, QueueName);
                return recoveryChannel;
            }
            catch (OperationInterruptedException)
            {
                await recoveryChannel.DisposeAsync();
                var passiveChannel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);
                await passiveChannel.QueueDeclarePassiveAsync(QueueName, cancellationToken: cancellationToken);
                logger.LogWarning(
                    "{ConsumerName} attached passively to non-empty legacy queue {QueueName} without DLX.",
                    ConsumerName, QueueName);
                return passiveChannel;
            }
        }
    }

    protected async Task CloseConnectionsAsync()
    {
        OnReadyStateChanged(false);
        if (_channel is not null)
        {
            await _channel.DisposeAsync();
            _channel = null;
        }

        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await CloseConnectionsAsync();
        await base.StopAsync(cancellationToken);
    }
}
