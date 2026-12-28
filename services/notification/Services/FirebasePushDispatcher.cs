using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.DTOs;
using JamesThew.NotificationService.Models;
using Microsoft.EntityFrameworkCore;

namespace JamesThew.NotificationService.Services;

/// <summary>Abstraction for sending mobile and web push notifications via Firebase Cloud Messaging.</summary>
public interface IFirebasePushDispatcher
{
    bool IsConfigured { get; }
    FirebaseWebPushConfigDto GetPublicWebConfig();
    Task DispatchAsync(IReadOnlyCollection<NotificationRecord> notifications, CancellationToken cancellationToken);
}

/// <summary>Result summary for a single FCM multicast attempt.</summary>
public sealed record FirebaseMulticastAttemptResult(
    IReadOnlyCollection<string> InvalidTokens,
    int SuccessCount,
    int FailureCount);

/// <summary>Thin transport seam so unit tests can verify batching and stale-token cleanup without live Google credentials.</summary>
public interface IFirebaseMessagingTransport
{
    bool IsAvailable { get; }
    Task<FirebaseMulticastAttemptResult> SendMulticastAsync(
        NotificationRecord notification,
        IReadOnlyList<string> tokens,
        CancellationToken cancellationToken);
}

/// <summary>Production FCM transport backed by FirebaseAdmin SDK.</summary>
public sealed class FirebaseAdminMessagingTransport : IFirebaseMessagingTransport
{
    private const string AppName = "JamesThewNotificationFcm";
    private readonly Lazy<FirebaseMessaging?> _messagingClient;
    private readonly string? _webLinkBaseUrl;
    private readonly ILogger<FirebaseAdminMessagingTransport> _logger;

    public FirebaseAdminMessagingTransport(
        IConfiguration configuration,
        ILogger<FirebaseAdminMessagingTransport> logger)
    {
        _logger = logger;
        _webLinkBaseUrl = configuration["Firebase:Web:LinkBaseUrl"];
        _messagingClient = new Lazy<FirebaseMessaging?>(() => InitializeMessaging(configuration));
    }

    public bool IsAvailable => _messagingClient.Value is not null;

    public async Task<FirebaseMulticastAttemptResult> SendMulticastAsync(
        NotificationRecord notification,
        IReadOnlyList<string> tokens,
        CancellationToken cancellationToken)
    {
        var client = _messagingClient.Value;
        if (client is null || tokens.Count == 0)
        {
            return new FirebaseMulticastAttemptResult([], 0, 0);
        }

        var messages = BuildMessages(notification, tokens, _webLinkBaseUrl);

        var batchResponse = await client.SendEachAsync(messages, cancellationToken);
        var invalidTokens = new List<string>();
        for (var i = 0; i < batchResponse.Responses.Count; i++)
        {
            var item = batchResponse.Responses[i];
            if (!item.IsSuccess)
            {
                _logger.LogWarning(
                    "FCM send failed for NotificationId {NotificationId}: code={ErrorCode}, message={ErrorMessage}",
                    notification.NotificationId,
                    item.Exception?.MessagingErrorCode,
                    item.Exception?.Message);
                if (IsUnregisteredError(item.Exception?.MessagingErrorCode))
                {
                    invalidTokens.Add(tokens[i]);
                }
            }
        }

        _logger.LogInformation(
            "FCM multicast finished for NotificationId {NotificationId} (UserId {UserId}): success={SuccessCount}, failure={FailureCount}",
            notification.NotificationId,
            notification.UserId,
            batchResponse.SuccessCount,
            batchResponse.FailureCount);

        return new FirebaseMulticastAttemptResult(invalidTokens, batchResponse.SuccessCount, batchResponse.FailureCount);
    }

    /// <summary>Builds validated FCM messages for Web and Android registration tokens.</summary>
    public static IReadOnlyList<Message> BuildMessages(
        NotificationRecord notification,
        IReadOnlyList<string> tokens,
        string? webLinkBaseUrl = null)
    {
        var targetUrl = string.IsNullOrWhiteSpace(notification.TargetUrl) ? "/" : notification.TargetUrl;
        var dataPayload = new Dictionary<string, string>
        {
            ["notificationId"] = notification.NotificationId.ToString(),
            ["title"] = notification.Title,
            ["message"] = notification.Message,
            ["targetUrl"] = targetUrl,
            ["createdAt"] = DateTime.SpecifyKind(notification.CreatedAt, DateTimeKind.Utc).ToString("O")
        };

        var httpsLink = ResolveHttpsWebLink(targetUrl, webLinkBaseUrl);
        var webpushConfig = new WebpushConfig
        {
            Headers = new Dictionary<string, string> { ["Urgency"] = "high" },
            FcmOptions = httpsLink is not null ? new WebpushFcmOptions { Link = httpsLink } : null
        };

        // Both Web (getToken) and Android (FirebaseMessaging.token) supply FCM registration tokens rather than FIDs.
#pragma warning disable CS0618
        return tokens.Select(token => new Message
        {
            Token = token,
            Notification = new FirebaseAdmin.Messaging.Notification
            {
                Title = notification.Title,
                Body = notification.Message
            },
            Data = dataPayload,
            Webpush = webpushConfig,
            Android = new AndroidConfig
            {
                Priority = Priority.High,
                Notification = new AndroidNotification
                {
                    ChannelId = "jamesthew_culinary_alerts",
                    Title = notification.Title,
                    Body = notification.Message,
                    Priority = NotificationPriority.HIGH,
                    DefaultSound = true,
                    Visibility = NotificationVisibility.PUBLIC,
                    Tag = notification.NotificationId.ToString()
                }
            }
        }).ToList();
#pragma warning restore CS0618
    }

    private static string? ResolveHttpsWebLink(string targetUrl, string? webLinkBaseUrl)
    {
        if (Uri.TryCreate(targetUrl, UriKind.Absolute, out var absoluteTarget) &&
            absoluteTarget.Scheme == Uri.UriSchemeHttps)
        {
            return absoluteTarget.ToString();
        }

        if (!string.IsNullOrWhiteSpace(webLinkBaseUrl) &&
            Uri.TryCreate(webLinkBaseUrl, UriKind.Absolute, out var baseUri) &&
            baseUri.Scheme == Uri.UriSchemeHttps &&
            targetUrl.StartsWith('/') &&
            !targetUrl.StartsWith("//", StringComparison.Ordinal))
        {
            return new Uri(baseUri, targetUrl).ToString();
        }

        return null;
    }

    private static bool IsUnregisteredError(MessagingErrorCode? errorCode) =>
        errorCode is MessagingErrorCode.Unregistered
            or MessagingErrorCode.InvalidArgument
            or MessagingErrorCode.SenderIdMismatch;

    private FirebaseMessaging? InitializeMessaging(IConfiguration configuration)
    {
        var credentialsJson = configuration["Firebase:CredentialsJson"];
        var credentialsPath = configuration["Firebase:CredentialsPath"];

        if (string.IsNullOrWhiteSpace(credentialsJson) && string.IsNullOrWhiteSpace(credentialsPath))
        {
            _logger.LogInformation("Firebase FCM credentials are not configured; push delivery is disabled.");
            return null;
        }

        try
        {
            var existingApp = FirebaseApp.GetInstance(AppName);
            if (existingApp is not null)
            {
                return FirebaseMessaging.GetMessaging(existingApp);
            }

            GoogleCredential credential;
            if (!string.IsNullOrWhiteSpace(credentialsJson))
            {
                credential = CredentialFactory.FromJson<ServiceAccountCredential>(credentialsJson).ToGoogleCredential();
            }
            else if (File.Exists(credentialsPath))
            {
                credential = CredentialFactory.FromFile<ServiceAccountCredential>(credentialsPath).ToGoogleCredential();
            }
            else
            {
                _logger.LogWarning("Configured Firebase credentials file was not found at {Path}; push delivery is disabled.", credentialsPath);
                return null;
            }

            var app = FirebaseApp.Create(new AppOptions { Credential = credential }, AppName);
            _logger.LogInformation("Firebase Cloud Messaging initialized successfully.");
            return FirebaseMessaging.GetMessaging(app);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize Firebase Admin SDK; push notifications will be skipped.");
            return null;
        }
    }
}

/// <summary>Dispatches FCM push notifications in batches of 500 tokens and prunes expired device tokens.</summary>
public sealed class FirebasePushDispatcher(
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    IFirebaseMessagingTransport transport,
    ILogger<FirebasePushDispatcher> logger) : IFirebasePushDispatcher
{
    private const int MaxMulticastBatchSize = 500;

    public bool IsConfigured => transport.IsAvailable;

    public FirebaseWebPushConfigDto GetPublicWebConfig()
    {
        var apiKey = configuration["Firebase:Web:ApiKey"] ?? string.Empty;
        var authDomain = configuration["Firebase:Web:AuthDomain"] ?? string.Empty;
        var projectId = configuration["Firebase:Web:ProjectId"] ?? string.Empty;
        var storageBucket = configuration["Firebase:Web:StorageBucket"] ?? string.Empty;
        var messagingSenderId = configuration["Firebase:Web:MessagingSenderId"] ?? string.Empty;
        var appId = configuration["Firebase:Web:AppId"] ?? string.Empty;
        var vapidKey = configuration["Firebase:Web:VapidKey"] ?? string.Empty;

        var enabled = !string.IsNullOrWhiteSpace(apiKey)
            && !string.IsNullOrWhiteSpace(projectId)
            && !string.IsNullOrWhiteSpace(messagingSenderId)
            && !string.IsNullOrWhiteSpace(appId)
            && !string.IsNullOrWhiteSpace(vapidKey);

        return new FirebaseWebPushConfigDto
        {
            Enabled = enabled,
            ApiKey = apiKey,
            AuthDomain = authDomain,
            ProjectId = projectId,
            StorageBucket = storageBucket,
            MessagingSenderId = messagingSenderId,
            AppId = appId,
            VapidKey = vapidKey
        };
    }

    public async Task DispatchAsync(IReadOnlyCollection<NotificationRecord> notifications, CancellationToken cancellationToken)
    {
        if (notifications.Count == 0 || !transport.IsAvailable)
        {
            return;
        }

        var userIds = notifications.Select(item => item.UserId).Distinct().ToArray();
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();

        var userTokens = await dbContext.DeviceTokens.AsNoTracking()
            .Where(device => userIds.Contains(device.UserId))
            .Select(device => new { device.UserId, device.Token })
            .ToListAsync(cancellationToken);

        if (userTokens.Count == 0)
        {
            return;
        }

        var tokensByUser = userTokens.ToLookup(item => item.UserId, item => item.Token);
        var invalidTokens = new HashSet<string>(StringComparer.Ordinal);

        foreach (var notification in notifications)
        {
            var recipients = tokensByUser[notification.UserId].Distinct().ToArray();
            if (recipients.Length == 0)
            {
                continue;
            }

            foreach (var chunk in recipients.Chunk(MaxMulticastBatchSize))
            {
                try
                {
                    var result = await transport.SendMulticastAsync(notification, chunk, cancellationToken);
                    foreach (var staleToken in result.InvalidTokens)
                    {
                        invalidTokens.Add(staleToken);
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex,
                        "Failed dispatching FCM push for NotificationId {NotificationId} to UserId {UserId}.",
                        notification.NotificationId,
                        notification.UserId);
                }
            }
        }

        if (invalidTokens.Count > 0)
        {
            await RemoveInvalidTokensAsync(dbContext, invalidTokens, cancellationToken);
        }
    }

    private async Task RemoveInvalidTokensAsync(
        NotificationDbContext dbContext,
        IReadOnlyCollection<string> invalidTokens,
        CancellationToken cancellationToken)
    {
        var staleRecords = await dbContext.DeviceTokens
            .Where(device => invalidTokens.Contains(device.Token))
            .ToListAsync(cancellationToken);

        if (staleRecords.Count == 0)
        {
            return;
        }

        dbContext.DeviceTokens.RemoveRange(staleRecords);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Removed {Count} unregistered or invalid FCM device tokens.", staleRecords.Count);
    }
}
