using JamesThew.BillingService.Services;

namespace JamesThew.BillingService.Messaging;

/// <summary>Periodically scans expired subscriptions and queues outbox events.</summary>
public sealed class SubscriptionExpirationWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<SubscriptionExpirationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalSeconds = Math.Clamp(configuration.GetValue("Billing:ExpirationPollSeconds", 60), 5, 3600);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var service = scope.ServiceProvider.GetRequiredService<SubscriptionExpirationService>();
                var emitted = await service.ProcessExpiredSubscriptionsAsync(DateTime.UtcNow, stoppingToken);
                if (emitted > 0)
                {
                    logger.LogInformation("Queued {Count} subscription.expired outbox event(s).", emitted);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Subscription expiration scan failed; retrying next interval.");
            }

            await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), stoppingToken);
        }
    }
}
