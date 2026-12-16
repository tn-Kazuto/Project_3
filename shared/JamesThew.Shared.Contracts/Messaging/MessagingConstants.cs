namespace JamesThew.Shared.Contracts.Messaging;

/// <summary>
/// Centralized RabbitMQ topology constants, routing keys, and delivery headers.
/// </summary>
public static class MessagingConstants
{
    public const string ExchangeName = "jamesthew.events";
    public const int DefaultSchemaVersion = 1;
    public const int MaxRetryAttempts = 3;

    public static class Headers
    {
        public const string RetryCount = "x-retry-count";
        public const string SchemaVersion = "x-schema-version";
        public const string EventType = "x-event-type";
        public const string Producer = "x-producer";
    }

    public static class RoutingKeys
    {
        public const string SubscriptionActivated = "subscription.activated";
        public const string SubscriptionExpired = "subscription.expired";
        public const string RecipePublished = "recipe.published";
        public const string TipPublished = "tip.published";
        public const string ContestCreated = "contest.created";
        public const string ContestAnnounced = "contest.announced";
        public const string ContestVoteCasted = "contest.vote.casted";
        public const string FeedbackSubmitted = "feedback.submitted";
        public const string FeedbackDeleted = "feedback.deleted";
        public const string RecipeShared = "recipe.shared";
        public const string MediaUploaded = "media.uploaded";
    }

    public static class Queues
    {
        public const string NotificationQueue = "jamesthew.notification.queue";
        public const string NotificationDeadLetterExchange = "jamesthew.notification.dead";
        public const string NotificationDeadLetterQueue = "jamesthew.notification.dead.queue";

        public const string BackendSubscriptionQueue = "jamesthew.subscription.queue";
        public const string BackendContestQueue = "jamesthew.contest.queue";
        public const string BackendDeadLetterExchange = "jamesthew.backend.dead";
        public const string BackendDeadLetterQueue = "jamesthew.backend.dead.queue";

        public const string CatalogSyncQueue = "jamesthew.catalog.sync.queue";
        public const string CatalogSyncDeadLetterExchange = "jamesthew.catalog.dead";
        public const string CatalogSyncDeadLetterQueue = "jamesthew.catalog.dead.queue";
    }
}
