using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Services;

public interface IMobileAuthService
{
    string GenerateToken(ApplicationUser user);
    (bool IsValid, string? UserId) ValidateToken(string token);
    string GenerateTwoFactorChallengeToken(ApplicationUser user);
    (bool IsValid, string? UserId) ValidateTwoFactorChallengeToken(string token);
}

public class MobileAuthService : IMobileAuthService
{
    private static readonly byte[] EphemeralDevKey = RandomNumberGenerator.GetBytes(32);
    private readonly byte[] _secretKey;

    public MobileAuthService(IConfiguration configuration, IHostEnvironment environment)
    {
        var secret = configuration["MobileAuth:SecretKey"];
        if (!string.IsNullOrWhiteSpace(secret))
        {
            _secretKey = Encoding.UTF8.GetBytes(secret);
        }
        else if (environment.IsDevelopment() || environment.IsEnvironment("Testing"))
        {
            _secretKey = EphemeralDevKey;
        }
        else
        {
            throw new InvalidOperationException("MobileAuth:SecretKey must be configured outside Development/Testing environments.");
        }
    }

    private const string AccessPurpose = "access";
    private const string TwoFactorPurpose = "2fa_challenge";

    private class TokenPayload
    {
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Purpose { get; set; } = AccessPurpose;
        public long ExpiresAt { get; set; }
    }

    public string GenerateToken(ApplicationUser user)
        => IssueSignedToken(user, AccessPurpose, TimeSpan.FromDays(30));

    public string GenerateTwoFactorChallengeToken(ApplicationUser user)
        => IssueSignedToken(user, TwoFactorPurpose, TimeSpan.FromMinutes(5));

    public (bool IsValid, string? UserId) ValidateToken(string token)
        => ValidateSignedToken(token, expectedPurpose: AccessPurpose, allowMissingPurpose: true);

    public (bool IsValid, string? UserId) ValidateTwoFactorChallengeToken(string token)
        => ValidateSignedToken(token, expectedPurpose: TwoFactorPurpose, allowMissingPurpose: false);

    private string IssueSignedToken(ApplicationUser user, string purpose, TimeSpan lifetime)
    {
        var payload = new TokenPayload
        {
            UserId = user.Id,
            Username = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Purpose = purpose,
            ExpiresAt = DateTimeOffset.UtcNow.Add(lifetime).ToUnixTimeSeconds()
        };

        var json = JsonSerializer.Serialize(payload);
        var payloadBytes = Encoding.UTF8.GetBytes(json);
        var payloadBase64 = Convert.ToBase64String(payloadBytes);

        using var hmac = new HMACSHA256(_secretKey);
        var signatureBytes = hmac.ComputeHash(payloadBytes);
        var signatureBase64 = Convert.ToBase64String(signatureBytes);

        return $"{payloadBase64}.{signatureBase64}";
    }

    private (bool IsValid, string? UserId) ValidateSignedToken(string token, string expectedPurpose, bool allowMissingPurpose)
    {
        if (string.IsNullOrWhiteSpace(token))
            return (false, null);

        var parts = token.Split('.');
        if (parts.Length != 2)
            return (false, null);

        try
        {
            var payloadBytes = Convert.FromBase64String(parts[0]);
            var signatureBytes = Convert.FromBase64String(parts[1]);

            using var hmac = new HMACSHA256(_secretKey);
            var computedSignature = hmac.ComputeHash(payloadBytes);

            if (!CryptographicOperations.FixedTimeEquals(computedSignature, signatureBytes))
                return (false, null);

            var json = Encoding.UTF8.GetString(payloadBytes);
            var payload = JsonSerializer.Deserialize<TokenPayload>(json);

            if (payload == null || string.IsNullOrEmpty(payload.UserId))
                return (false, null);

            var actualPurpose = string.IsNullOrEmpty(payload.Purpose) && allowMissingPurpose
                ? AccessPurpose
                : payload.Purpose;
            if (!string.Equals(actualPurpose, expectedPurpose, StringComparison.Ordinal))
                return (false, null);

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (payload.ExpiresAt < now)
                return (false, null); // Expired

            return (true, payload.UserId);
        }
        catch
        {
            return (false, null);
        }
    }
}

/// <summary>
/// Shared extension helpers for extracting Mobile Bearer tokens on API controllers.
/// </summary>
public static class MobileAuthHeaderExtensions
{
    public static string? GetBearerUserId(this IMobileAuthService mobileAuthService, HttpRequest request)
    {
        var authHeader = request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) ||
            !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var token = authHeader["Bearer ".Length..].Trim();
        var (isValid, userId) = mobileAuthService.ValidateToken(token);
        return isValid ? userId : null;
    }
}
