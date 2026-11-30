namespace JamesThew.Shared.Contracts.Events;

/// <summary>
/// Event emitted once a signed media upload is verified and persisted.
/// </summary>
public record MediaUploadedEvent(
    Guid TicketId,
    int UserId,
    string ResourceType,
    string Format,
    long UploadedBytes,
    string SecureUrl,
    DateTime CompletedAt
);
