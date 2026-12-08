using System.Net;
using System.Net.Mail;
using JamesThew.Shared.Contracts.Events;

namespace JamesThew.NotificationService.Services;

public interface IEmailDispatcher
{
    bool IsConfigured { get; }
    Task SendMembershipActivatedAsync(SubscriptionActivatedEvent message, CancellationToken cancellationToken);
    Task SendContestWinnerAsync(ContestWinnerAnnouncedEvent message, CancellationToken cancellationToken);
    Task SendChefRecipePublishedAsync(string recipientEmail, ChefRecipePublishedEvent message, CancellationToken cancellationToken);
    Task<bool> SendGenericNotificationAsync(string recipientEmail, string title, string message, string? targetUrl, CancellationToken cancellationToken);
}

/// <summary>Sends event-driven email when SMTP is configured; otherwise records the skipped delivery.</summary>
public sealed class EmailDispatcher(IConfiguration configuration, ILogger<EmailDispatcher> logger) : IEmailDispatcher
{
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(configuration["Smtp:Host"]) &&
        int.TryParse(configuration["Smtp:Port"], out _);

    public Task SendMembershipActivatedAsync(SubscriptionActivatedEvent message, CancellationToken cancellationToken) =>
        SendAsync(message.Email,
            "Your Chef James Thew membership is active",
            $"<p>Your {WebUtility.HtmlEncode(message.PlanType)} membership is active.</p><p>Amount: ${message.Amount:N2}</p>",
            cancellationToken);

    public Task SendContestWinnerAsync(ContestWinnerAnnouncedEvent message, CancellationToken cancellationToken) =>
        SendAsync(message.WinnerEmail,
            $"Congratulations: {message.ContestTitle}",
            $"<p>Congratulations, {WebUtility.HtmlEncode(message.WinnerName)}.</p><p>You won {WebUtility.HtmlEncode(message.ContestTitle)}.</p><p>{WebUtility.HtmlEncode(message.PrizeDetails)}</p>",
            cancellationToken);

    public Task SendChefRecipePublishedAsync(string recipientEmail, ChefRecipePublishedEvent message, CancellationToken cancellationToken) =>
        SendAsync(recipientEmail,
            $"New Recipe by {message.ChefName}: {message.Title}",
            $"<p><strong>{WebUtility.HtmlEncode(message.ChefName)}</strong> has just published a new {WebUtility.HtmlEncode(message.ContentType.ToLowerInvariant())} in <em>{WebUtility.HtmlEncode(message.CategoryName)}</em>:</p><p><strong>{WebUtility.HtmlEncode(message.Title)}</strong></p><p>Visit the portal at <code>/recipes/{message.RecipeId}</code> to explore the full recipe.</p>",
            cancellationToken);

    public Task<bool> SendGenericNotificationAsync(
        string recipientEmail,
        string title,
        string message,
        string? targetUrl,
        CancellationToken cancellationToken)
    {
        var safeTitle = WebUtility.HtmlEncode(title);
        var safeMessage = WebUtility.HtmlEncode(message).Replace("\n", "<br/>", StringComparison.Ordinal);
        var safeTarget = string.IsNullOrWhiteSpace(targetUrl) ? "/announcements" : WebUtility.HtmlEncode(targetUrl);
        var body = $"<h3>{safeTitle}</h3><p>{safeMessage}</p><p>View details in Chef James Thew Culinary Atelier: <code>{safeTarget}</code></p>";
        return SendAsync(recipientEmail, title, body, cancellationToken);
    }

    private async Task<bool> SendAsync(string recipient, string subject, string htmlBody, CancellationToken cancellationToken)
    {
        var host = configuration["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(recipient) || string.IsNullOrWhiteSpace(host) ||
            !int.TryParse(configuration["Smtp:Port"], out var port))
        {
            logger.LogInformation("SMTP is not configured; skipped {Subject} email to {Recipient}", subject, recipient);
            return false;
        }

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = configuration.GetValue("Smtp:EnableSsl", true),
            Timeout = 10000
        };

        var username = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];
        if (!string.IsNullOrWhiteSpace(username))
        {
            client.Credentials = new System.Net.NetworkCredential(username, password);
        }

        using var mail = new MailMessage
        {
            From = new MailAddress(
                configuration["Smtp:FromEmail"] ?? "concierge@jamesthew-culinary.com",
                configuration["Smtp:FromName"] ?? "Chef James Thew Culinary Atelier"),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        mail.To.Add(recipient);
        try
        {
            await client.SendMailAsync(mail, cancellationToken);
            logger.LogInformation("Dispatched {Subject} email to {Recipient}", subject, recipient);
            return true;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Could not deliver {Subject} email to {Recipient}", subject, recipient);
            return false;
        }
    }
}
