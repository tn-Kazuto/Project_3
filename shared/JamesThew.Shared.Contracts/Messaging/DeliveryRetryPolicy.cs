using System.Text.Json;

namespace JamesThew.Shared.Contracts.Messaging;

/// <summary>
/// Shared bounded-retry helper so transient broker/DB errors retry safely before dead-lettering.
/// </summary>
public static class DeliveryRetryPolicy
{
    public static int ReadRetryCount(IDictionary<string, object?>? headers)
    {
        if (headers is null || !headers.TryGetValue(MessagingConstants.Headers.RetryCount, out var raw) || raw is null)
        {
            return 0;
        }

        return raw switch
        {
            int count => count,
            long longCount => (int)longCount,
            byte[] bytes when int.TryParse(System.Text.Encoding.UTF8.GetString(bytes), out var parsed) => parsed,
            _ => 0
        };
    }

    public static bool CanRetry(Exception exception, int currentRetryCount, int maxRetries = MessagingConstants.MaxRetryAttempts)
    {
        if (exception is JsonException)
        {
            return false;
        }

        return currentRetryCount < maxRetries;
    }
}
