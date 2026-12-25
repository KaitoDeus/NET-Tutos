using System.Net;
using System.Net.Mail;

namespace NET_Tutos.Services;

/// <summary>
/// Config-driven SMTP email sender that degrades cleanly to a no-op logger when SMTP is unconfigured.
/// </summary>
public sealed class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    private string? Host => _configuration["Email:SmtpHost"];
    private string? FromAddress => _configuration["Email:FromAddress"];

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(FromAddress);

    public async Task<bool> SendEmailAsync(
        string toEmail,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured)
        {
            _logger.LogInformation("SMTP email sender is not configured; skipping outbound email ({Subject}).", subject);
            return false;
        }

        int port = _configuration.GetValue("Email:SmtpPort", 587);
        bool useSsl = _configuration.GetValue("Email:UseSsl", true);
        string? username = _configuration["Email:Username"];
        string? password = _configuration["Email:Password"];

        using var message = new MailMessage
        {
            From = new MailAddress(FromAddress!),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(new MailAddress(toEmail));

        using var client = new SmtpClient(Host!, port)
        {
            EnableSsl = useSsl
        };

        if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
        {
            client.Credentials = new NetworkCredential(username, password);
        }

        try
        {
            await client.SendMailAsync(message, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to dispatch SMTP email ({Subject}).", subject);
            return false;
        }
    }
}
