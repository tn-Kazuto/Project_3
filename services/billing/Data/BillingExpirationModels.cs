namespace JamesThew.BillingService.Data;

public sealed class SubscriptionExpirationMarker
{
    public Guid SubscriptionId { get; set; }
    public int UserId { get; set; }
    public DateTime ExpiredAtUtc { get; set; }
    public DateTime ProcessedAtUtc { get; set; }
}

public sealed class BillingSubscriberContact
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; }
}
