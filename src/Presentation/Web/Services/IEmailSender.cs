namespace NET_Tutos.Services;

/// <summary>
/// Abstraction for out-of-band transactional emails (e.g., password reset links).
/// Returns false when email transport is unconfigured so callers never leak tokens.
/// </summary>
public interface IEmailSender
{
    bool IsConfigured { get; }
    Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);
}
