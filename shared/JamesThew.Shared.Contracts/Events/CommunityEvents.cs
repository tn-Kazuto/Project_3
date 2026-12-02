namespace JamesThew.Shared.Contracts.Events;

/// <summary>
/// Event emitted when a new recipe feedback or general site review is stored.
/// </summary>
public record FeedbackSubmittedEvent(
    int FeedbackId,
    int? RecipeId,
    int? UserId,
    string SenderName,
    int? Rating,
    DateTime SubmittedAt
);

/// <summary>
/// Event emitted when an admin removes a feedback record.
/// </summary>
public record FeedbackDeletedEvent(
    int FeedbackId,
    int? RecipeId,
    DateTime DeletedAt
);

/// <summary>
/// Event emitted when a user shares a recipe on social media or copies a share link.
/// </summary>
public record RecipeSharedEvent(
    int RecipeId,
    int? UserId,
    string Channel,
    int TotalShares,
    DateTime SharedAt
);
