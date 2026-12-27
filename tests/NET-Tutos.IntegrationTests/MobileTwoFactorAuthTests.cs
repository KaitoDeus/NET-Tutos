using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using NET_Tutos.Models.DTOs.Mobile;
using NET_Tutos.Models.Entities;
using Xunit;

namespace NET_Tutos.IntegrationTests;

public sealed class MobileTwoFactorAuthTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public MobileTwoFactorAuthTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_WithTwoFactorEnabled_RequiresTotpAndPreventsChallengeTokenReuse()
    {
        var email = $"mfa_{Guid.NewGuid():N}@example.com";
        const string password = "Password123!";
        string authenticatorKey;
        string recoveryCode;

        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "MFA Tester",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };
            var created = await userManager.CreateAsync(user, password);
            created.Succeeded.Should().BeTrue();

            await userManager.ResetAuthenticatorKeyAsync(user);
            authenticatorKey = (await userManager.GetAuthenticatorKeyAsync(user))!;
            await userManager.SetTwoFactorEnabledAsync(user, true);
            var codes = (await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 2))!.ToList();
            recoveryCode = codes.First();
        }

        // 1. Password login must NOT return a Bearer token when 2FA is enabled.
        var loginRes = await _client.PostAsJsonAsync("/api/mobile/auth/login?culture=en", new MobileLoginRequest
        {
            UsernameOrEmail = email,
            Password = password
        });
        loginRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginBody = (await loginRes.Content.ReadFromJsonAsync<MobileAuthResponse>())!;
        loginBody.IsSuccess.Should().BeFalse();
        loginBody.RequiresTwoFactor.Should().BeTrue();
        loginBody.Token.Should().BeNull();
        loginBody.TwoFactorToken.Should().NotBeNullOrWhiteSpace();

        // 2. Challenge token must NOT authenticate protected API routes.
        using var challengeReq = new HttpRequestMessage(HttpMethod.Get, "/api/mobile/auth/profile");
        challengeReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", loginBody.TwoFactorToken);
        var profileBlocked = await _client.SendAsync(challengeReq);
        profileBlocked.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // 3. Invalid TOTP code is rejected with 401.
        var badRes = await _client.PostAsJsonAsync("/api/mobile/auth/verify-2fa?culture=en", new MobileVerifyTwoFactorRequest
        {
            TwoFactorToken = loginBody.TwoFactorToken!,
            Code = "000000",
            IsRecoveryCode = false
        });
        badRes.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // 4. Valid RFC 6238 TOTP code returns a working Bearer token.
        var validTotp = ComputeTotp(authenticatorKey);
        var okRes = await _client.PostAsJsonAsync("/api/mobile/auth/verify-2fa?culture=en", new MobileVerifyTwoFactorRequest
        {
            TwoFactorToken = loginBody.TwoFactorToken!,
            Code = validTotp,
            IsRecoveryCode = false
        });
        okRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var okBody = (await okRes.Content.ReadFromJsonAsync<MobileAuthResponse>())!;
        okBody.IsSuccess.Should().BeTrue();
        okBody.Token.Should().NotBeNullOrWhiteSpace();

        using var authReq = new HttpRequestMessage(HttpMethod.Get, "/api/mobile/auth/profile");
        authReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", okBody.Token);
        var profileOk = await _client.SendAsync(authReq);
        profileOk.StatusCode.Should().Be(HttpStatusCode.OK);

        // 5. Recovery code works once and cannot be replayed.
        var recOk = await _client.PostAsJsonAsync("/api/mobile/auth/verify-2fa?culture=en", new MobileVerifyTwoFactorRequest
        {
            TwoFactorToken = loginBody.TwoFactorToken!,
            Code = recoveryCode,
            IsRecoveryCode = true
        });
        recOk.StatusCode.Should().Be(HttpStatusCode.OK);

        var recReplay = await _client.PostAsJsonAsync("/api/mobile/auth/verify-2fa?culture=en", new MobileVerifyTwoFactorRequest
        {
            TwoFactorToken = loginBody.TwoFactorToken!,
            Code = recoveryCode,
            IsRecoveryCode = true
        });
        recReplay.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ProjectsAndActivityApis_ReturnOkJson()
    {
        var projRes = await _client.GetAsync("/api/projects?culture=en");
        projRes.StatusCode.Should().Be(HttpStatusCode.OK);
        (await projRes.Content.ReadAsStringAsync()).Should().StartWith("[");

        var actRes = await _client.GetAsync("/api/activity?limit=5&culture=en");
        actRes.StatusCode.Should().Be(HttpStatusCode.OK);
        (await actRes.Content.ReadAsStringAsync()).Should().StartWith("[");
    }

    private static string ComputeTotp(string base32Key)
    {
        var key = Base32Decode(base32Key);
        var step = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        var stepBytes = BitConverter.GetBytes(step);
        if (BitConverter.IsLittleEndian) Array.Reverse(stepBytes);
        using var hmac = new HMACSHA1(key);
        var hash = hmac.ComputeHash(stepBytes);
        var offset = hash[^1] & 0x0F;
        var binary = ((hash[offset] & 0x7F) << 24)
            | ((hash[offset + 1] & 0xFF) << 16)
            | ((hash[offset + 2] & 0xFF) << 8)
            | (hash[offset + 3] & 0xFF);
        return (binary % 1_000_000).ToString("D6");
    }

    private static byte[] Base32Decode(string input)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var cleaned = input.Trim().Replace(" ", string.Empty).Replace("-", string.Empty).ToUpperInvariant();
        var output = new List<byte>();
        int bits = 0, value = 0;
        foreach (var ch in cleaned)
        {
            var idx = alphabet.IndexOf(ch);
            if (idx < 0) continue;
            value = (value << 5) | idx;
            bits += 5;
            if (bits >= 8)
            {
                output.Add((byte)((value >> (bits - 8)) & 0xFF));
                bits -= 8;
            }
        }
        return [.. output];
    }
}
