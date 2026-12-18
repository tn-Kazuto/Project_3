using System.Text;
using JamesThew.NotificationService.Services;
using JamesThew.Shared.Contracts.Constants;
using JamesThew.Shared.Contracts.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace JamesThew.NotificationService.Messaging;

/// <summary>Consumes integration events and fanout pub/sub broadcasts, delegating delivery to scoped processors.</summary>
public sealed class RabbitMqNotificationWorker(
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    NotificationWorkerStatus workerStatus,
    ILogger<RabbitMqNotificationWorker> logger) : BackgroundService
{
    private const string ExchangeName = AppConstants.RabbitMq.EventsExchange;
    private const string ChefPubSubExchange = AppConstants.RabbitMq.ChefRecipePubSubExchange;
    private const string QueueName = "jamesthew.notification.queue";
    private const string VipWebNotifQueue = AppConstants.RabbitMq.VipWebNotificationQueue;
    private const string VipEmailNotifQueue = AppConstants.RabbitMq.VipEmailNotificationQueue;
    private const string DeadLetterExchange = "jamesthew.notification.dead";
    private const string DeadLetterQueue = "jamesthew.notification.dead.queue";
    private static readonly string[] RoutingKeys =
    [
        MessagingConstants.RoutingKeys.SubscriptionActivated,
        MessagingConstants.RoutingKeys.SubscriptionExpired,
        MessagingConstants.RoutingKeys.ContestCreated,
        MessagingConstants.RoutingKeys.ContestAnnounced,
        MessagingConstants.RoutingKeys.ContestVoteCasted,
        MessagingConstants.RoutingKeys.RecipePublished,
        MessagingConstants.RoutingKeys.TipPublished,
        MessagingConstants.RoutingKeys.FeedbackSubmitted
    ];

    private IConnection? _connection;
    private IChannel? _channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = configuration.GetValue("RabbitMQ:Port", 5672),
            UserName = configuration["RabbitMQ:UserName"] ?? string.Empty,
            Password = configuration["RabbitMQ:Password"] ?? string.Empty
        };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _connection = await factory.CreateConnectionAsync(stoppingToken);
                var connectionClosed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                _connection.ConnectionShutdownAsync += (_, _) =>
                {
                    workerStatus.IsReady = false;
                    connectionClosed.TrySetResult();
                    return Task.CompletedTask;
                };
                _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

                // 1. Topic Exchange & Dead-Letter Exchange
                await _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);
                await _channel.ExchangeDeclareAsync(DeadLetterExchange, ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);
                await _channel.QueueDeclareAsync(DeadLetterQueue, durable: true, exclusive: false, autoDelete: false,
                    arguments: null, cancellationToken: stoppingToken);
                await _channel.QueueBindAsync(DeadLetterQueue, DeadLetterExchange, "#", cancellationToken: stoppingToken);

                var dlxArgs = new Dictionary<string, object?>
                {
                    ["x-dead-letter-exchange"] = DeadLetterExchange
                };

                // 2. General Domain Events Queue (Topic)
                await _channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false,
                    arguments: dlxArgs, cancellationToken: stoppingToken);
                foreach (var routingKey in RoutingKeys)
                {
                    await _channel.QueueBindAsync(QueueName, ExchangeName, routingKey, cancellationToken: stoppingToken);
                }

                // 3. Pure Pub/Sub Fanout Exchange for Chef's New Recipes -> 2 Independent Subscriber Queues
                await _channel.ExchangeDeclareAsync(ChefPubSubExchange, ExchangeType.Fanout, durable: true, autoDelete: false,
                    cancellationToken: stoppingToken);

                await _channel.QueueDeclareAsync(VipWebNotifQueue, durable: true, exclusive: false, autoDelete: false,
                    arguments: dlxArgs, cancellationToken: stoppingToken);
                await _channel.QueueBindAsync(VipWebNotifQueue, ChefPubSubExchange, routingKey: string.Empty, cancellationToken: stoppingToken);

                await _channel.QueueDeclareAsync(VipEmailNotifQueue, durable: true, exclusive: false, autoDelete: false,
                    arguments: dlxArgs, cancellationToken: stoppingToken);
                await _channel.QueueBindAsync(VipEmailNotifQueue, ChefPubSubExchange, routingKey: string.Empty, cancellationToken: stoppingToken);

                await _channel.BasicQosAsync(0, 1, false, stoppingToken);
                var consumerChannel = _channel ?? throw new InvalidOperationException("RabbitMQ channel was not created.");

                // Consumer A: Topic Queue
                var topicConsumer = new AsyncEventingBasicConsumer(consumerChannel);
                topicConsumer.ReceivedAsync += async (_, delivery) =>
                    await HandleDeliveryAsync(
                        consumerChannel,
                        delivery,
                        (processor, ct) => processor.ProcessAsync(delivery.RoutingKey, delivery.Body, ct),
                        stoppingToken);
                await consumerChannel.BasicConsumeAsync(QueueName, autoAck: false, topicConsumer, stoppingToken);

                // Consumer B: Fanout Subscriber 1 (Web In-App Notification for Paid Members)
                var webNotifConsumer = new AsyncEventingBasicConsumer(consumerChannel);
                webNotifConsumer.ReceivedAsync += async (_, delivery) =>
                    await HandleDeliveryAsync(
                        consumerChannel,
                        delivery,
                        (processor, ct) => processor.ProcessChefRecipeWebNotificationAsync(delivery.Body, ct),
                        stoppingToken);
                await consumerChannel.BasicConsumeAsync(VipWebNotifQueue, autoAck: false, webNotifConsumer, stoppingToken);

                // Consumer C: Fanout Subscriber 2 (Email Alert for Paid Members)
                var emailNotifConsumer = new AsyncEventingBasicConsumer(consumerChannel);
                emailNotifConsumer.ReceivedAsync += async (_, delivery) =>
                    await HandleDeliveryAsync(
                        consumerChannel,
                        delivery,
                        (processor, ct) => processor.ProcessChefRecipeEmailNotificationAsync(delivery.Body, ct),
                        stoppingToken);
                await consumerChannel.BasicConsumeAsync(VipEmailNotifQueue, autoAck: false, emailNotifConsumer, stoppingToken);

                workerStatus.IsReady = true;
                logger.LogInformation(
                    "Notification service is consuming queues [{TopicQueue}, {WebQueue}, {EmailQueue}]",
                    QueueName, VipWebNotifQueue, VipEmailNotifQueue);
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
                workerStatus.IsReady = false;
                logger.LogError(exception, "Notification event consumer failed; retrying in five seconds");
                await CloseConnectionsAsync();
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task HandleDeliveryAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        Func<NotificationEventProcessor, CancellationToken, Task> handler,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var processor = scope.ServiceProvider.GetRequiredService<NotificationEventProcessor>();
            await handler(processor, cancellationToken);
            if (channel.IsOpen)
            {
                await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to process notification delivery from exchange {Exchange}", delivery.Exchange);
            if (channel.IsOpen)
            {
                var isMalformedMessage = exception is System.Text.Json.JsonException;
                await channel.BasicNackAsync(
                    delivery.DeliveryTag,
                    multiple: false,
                    requeue: !isMalformedMessage,
                    cancellationToken);
            }
        }
    }

    private async Task CloseConnectionsAsync()
    {
        workerStatus.IsReady = false;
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

/// <summary>Reports whether the event queue is declared and actively consumed.</summary>
public sealed class NotificationWorkerStatus
{
    public volatile bool IsReady;
    public volatile bool LegacyImportReady;
}
