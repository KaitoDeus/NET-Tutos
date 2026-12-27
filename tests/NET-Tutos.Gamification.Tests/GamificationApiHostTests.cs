using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace NET_Tutos.Gamification.Tests;

public sealed class GamificationApiHostTests : IClassFixture<GamificationApiHostTests.HostFactory>
{
    private readonly HttpClient _client;

    public GamificationApiHostTests(HostFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthzAndMetrics_ReturnHealthyAndPrometheusHistograms()
    {
        var health = await _client.GetAsync("/healthz");
        health.StatusCode.Should().Be(HttpStatusCode.OK);
        (await health.Content.ReadAsStringAsync()).Should().Contain("Healthy");

        var metrics = await _client.GetAsync("/metrics");
        metrics.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await metrics.Content.ReadAsStringAsync();
        body.Should().Contain("nettutos_service_requests_total");
        body.Should().Contain("status=\"2xx\"");
        body.Should().Contain("nettutos_service_duration_ms_bucket");
        body.Should().NotContain("status=\"total\"");
    }

    [Fact]
    public async Task GamificationEndpoints_HandleStreakCheckInBadgesAndLeaderboard()
    {
        var userId = $"host-test-{Guid.NewGuid():N}";

        var initialStreak = await _client.GetAsync($"/api/v1/gamification/streak/{userId}");
        initialStreak.StatusCode.Should().Be(HttpStatusCode.OK);

        var checkIn = await _client.PostAsJsonAsync("/api/v1/gamification/streak/check-in", userId);
        checkIn.StatusCode.Should().Be(HttpStatusCode.OK);
        (await checkIn.Content.ReadAsStringAsync()).Should().Contain("true");

        var badges = await _client.GetAsync($"/api/v1/gamification/badges?userId={userId}");
        badges.StatusCode.Should().Be(HttpStatusCode.OK);
        (await badges.Content.ReadAsStringAsync()).Should().Contain("streak-3");

        var leaderboard = await _client.GetAsync("/api/v1/gamification/leaderboard?top=10");
        leaderboard.StatusCode.Should().Be(HttpStatusCode.OK);
        (await leaderboard.Content.ReadAsStringAsync()).Should().Contain(userId);
    }

    public sealed class HostFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, cfg) =>
            {
                cfg.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:PostgreSqlConnection"] = string.Empty,
                    ["ConnectionStrings:gamification-db"] = string.Empty,
                    ["UseInMemoryBus"] = "true"
                });
            });
        }
    }
}
