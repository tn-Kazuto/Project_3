namespace JamesThew.Shared.Contracts.Constants;

/// <summary>
/// Các hằng số chuẩn hóa toàn hệ thống theo SRS và rules.md
/// </summary>
public static class AppConstants
{
    public static class Roles
    {
        public const string Admin = "ADMIN";
        public const string Chef = "CHEF";
        public const string Member = "MEMBER";
        public const string Guest = "GUEST";
    }

    public static class RoleGroups
    {
        /// <summary>Roles permitted to author and manage their own culinary recipes and media.</summary>
        public const string ContentCreators = "ADMIN,CHEF,MEMBER";

        /// <summary>Roles permitted to author and manage culinary tips (Chef accounts focus exclusively on recipes).</summary>
        public const string TipCreators = "ADMIN,MEMBER";

        /// <summary>All authenticated roles with full access to member-only culinary repertoire.</summary>
        public const string FullRepertoireAccess = "ADMIN,CHEF,MEMBER";

        /// <summary>All authenticated roles with personal profile and account billing history access.</summary>
        public const string AuthenticatedUsers = "ADMIN,CHEF,MEMBER";

        /// <summary>Editorial roles whose published recipes broadcast VIP alerts.</summary>
        public const string EditorialChefs = "ADMIN,CHEF";
    }

    public static class Plans
    {
        public const string Monthly = "MONTHLY";
        public const string Annual = "ANNUAL";
        public const string Yearly = "YEARLY";

        public const decimal MonthlyPrice = 10.00m;
        public const decimal AnnualPrice = 100.00m;

        public const int MonthlyDurationDays = 30;
        public const int AnnualDurationDays = 365;
    }

    public static class ContentTypes
    {
        public const string Article = "Article";
        public const string Video = "Video";
        public const string Talkshow = "Talkshow";
        public const string Liveshow = "Liveshow";
    }

    public static class ContestTypes
    {
        public const string Recipe = "RECIPE";
        public const string Tip = "TIP";
    }

    public static class GatewayHeaders
    {
        public const string UserId = "X-User-Id";
        public const string UserRole = "X-User-Role";
        public const string UserEmail = "X-User-Email";
        public const string SubscriptionActive = "X-Subscription-Active";
    }

    public static class RabbitMq
    {
        public const string EventsExchange = "jamesthew.events";
        public const string ChefRecipePubSubExchange = "jamesthew.chef.recipe.pubsub";
        public const string VipWebNotificationQueue = "jamesthew.vip.web-notif.queue";
        public const string VipEmailNotificationQueue = "jamesthew.vip.email-notif.queue";
        public const string ChefRecipeAuditQueue = "jamesthew.chef.audit.queue";
    }
}

