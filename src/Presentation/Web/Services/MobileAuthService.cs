using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Services;

public interface IMobileAuthService
{
    string GenerateToken(ApplicationUser user);
    (bool IsValid, string? UserId) ValidateToken(string token);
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

    private class TokenPayload
    {
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public long ExpiresAt { get; set; }
    }

    public string GenerateToken(ApplicationUser user)
    {
        var payload = new TokenPayload
        {
            UserId = user.Id,
            Username = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(30).ToUnixTimeSeconds()
        };

        var json = JsonSerializer.Serialize(payload);
        var payloadBytes = Encoding.UTF8.GetBytes(json);
        var payloadBase64 = Convert.ToBase64String(payloadBytes);

        using var hmac = new HMACSHA256(_secretKey);
        var signatureBytes = hmac.ComputeHash(payloadBytes);
        var signatureBase64 = Convert.ToBase64String(signatureBytes);

        return $"{payloadBase64}.{signatureBase64}";
    }

    public (bool IsValid, string? UserId) ValidateToken(string token)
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
