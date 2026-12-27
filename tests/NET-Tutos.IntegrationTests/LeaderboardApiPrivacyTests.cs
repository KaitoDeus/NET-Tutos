using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace NET_Tutos.IntegrationTests;

public class LeaderboardApiPrivacyTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public LeaderboardApiPrivacyTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetLeaderboard_Unauthenticated_ReturnsSanitizedPayloadWithoutEmails()
    {
        var response = await _client.GetAsync("/api/leaderboard?limit=10");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var raw = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(raw);
        var root = doc.RootElement;

        root.TryGetProperty("topUsers", out var topUsers).Should().BeTrue();
        topUsers.ValueKind.Should().Be(JsonValueKind.Array);
        root.TryGetProperty("allBadges", out var allBadges).Should().BeTrue();
        allBadges.GetArrayLength().Should().Be(10);

        foreach (var user in topUsers.EnumerateArray())
        {
            user.TryGetProperty("email", out _).Should().BeFalse();
            user.TryGetProperty("Email", out _).Should().BeFalse();
            user.TryGetProperty("rank", out _).Should().BeTrue();
            user.TryGetProperty("fullName", out _).Should().BeTrue();
            user.TryGetProperty("experiencePoints", out _).Should().BeTrue();
        }
    }

    [Fact]
    public async Task GetLeaderboard_WithBearerToken_PopulatesCurrentUserWithoutLeakingEmail()
    {
        var username = $"lbuser_{Guid.NewGuid():N}".Substring(0, 18);
        var email = $"{username}@example.test";
        var regResponse = await _client.PostAsJsonAsync("/api/mobile/auth/register", new
        {
            username,
            email,
            password = "StrongPassword123!",
            fullName = "Leaderboard Privacy Tester"
        });
        regResponse.EnsureSuccessStatusCode();

        using var regDoc = JsonDocument.Parse(await regResponse.Content.ReadAsStringAsync());
        var token = regDoc.RootElement.GetProperty("token").GetString();
        token.Should().NotBeNullOrWhiteSpace();

        using var req = new HttpRequestMessage(HttpMethod.Get, "/api/leaderboard?limit=5");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.SendAsync(req);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var raw = await response.Content.ReadAsStringAsync();
        raw.Should().NotContain(email);

        using var doc = JsonDocument.Parse(raw);
        var root = doc.RootElement;
        root.GetProperty("currentUserRank").GetInt32().Should().BeGreaterThanOrEqualTo(1);
        var current = root.GetProperty("currentUserItem");
        current.TryGetProperty("email", out _).Should().BeFalse();
        current.TryGetProperty("Email", out _).Should().BeFalse();
        current.GetProperty("fullName").GetString().Should().Be("Leaderboard Privacy Tester");
    }
}
