namespace JamesThew.CatalogService.Models;

public sealed class CatalogOutboxMessage
{
    public Guid OutboxMessageId { get; set; }
    public string RoutingKey { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
    public int AttemptCount { get; set; }
    public string? LastError { get; set; }
}

public sealed class CatalogProcessedEvent
{
    public string EventId { get; set; } = string.Empty;
    public string RoutingKey { get; set; } = string.Empty;
    public DateTime ProcessedAtUtc { get; set; }
}

public sealed class UserEntitlementProjection
{
    public int UserId { get; set; }
    public string PlanType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime EndDateUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
