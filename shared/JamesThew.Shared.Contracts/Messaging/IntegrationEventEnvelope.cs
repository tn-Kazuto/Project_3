using System.Text;
using System.Text.Json;

namespace JamesThew.Shared.Contracts.Messaging;

/// <summary>
/// Standardized metadata envelope for integration events across microservices.
/// </summary>
public sealed record IntegrationEventEnvelope<T>(
    Guid EventId,
    string EventType,
    int SchemaVersion,
    string CorrelationId,
    string Producer,
    DateTime OccurredAtUtc,
    T Payload
);

/// <summary>
/// Backward-compatible serializer supporting both direct event DTOs and enveloped payloads.
/// </summary>
public static class IntegrationEventSerializer
{
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static string SerializePayload<T>(T payload) where T : class =>
        JsonSerializer.Serialize(payload);

    public static T Deserialize<T>(ReadOnlySpan<byte> body) where T : class
    {
        var json = Encoding.UTF8.GetString(body);
        return Deserialize<T>(json);
    }

    public static T Deserialize<T>(string json) where T : class
    {
        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind == JsonValueKind.Object &&
            document.RootElement.TryGetProperty("payload", out var payloadElement))
        {
            return payloadElement.Deserialize<T>(JsonOptions)
                ?? throw new JsonException($"Could not deserialize enveloped {typeof(T).Name}.");
        }

        if (document.RootElement.ValueKind == JsonValueKind.Object &&
            document.RootElement.TryGetProperty("Payload", out var pascalPayloadElement))
        {
            return pascalPayloadElement.Deserialize<T>(JsonOptions)
                ?? throw new JsonException($"Could not deserialize enveloped {typeof(T).Name}.");
        }

        return JsonSerializer.Deserialize<T>(json, JsonOptions)
            ?? throw new JsonException($"Could not deserialize {typeof(T).Name} integration event.");
    }

    public static string ResolveEventId(string? messageId, string routingKey, ReadOnlySpan<byte> body)
    {
        if (!string.IsNullOrWhiteSpace(messageId))
        {
            return messageId.Trim();
        }

        var hash = System.Security.Cryptography.SHA256.HashData(body);
        return $"{routingKey}:{Convert.ToHexString(hash)}";
    }
}
