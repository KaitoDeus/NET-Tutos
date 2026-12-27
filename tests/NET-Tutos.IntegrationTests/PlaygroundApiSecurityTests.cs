using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NET_Tutos.Data;
using Xunit;

namespace NET_Tutos.IntegrationTests;

public class PlaygroundApiSecurityTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public PlaygroundApiSecurityTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetChallenges_ReturnsSeededChallengesWithoutSolutionCode()
    {
        var response = await _client.GetAsync("/api/playground/challenges");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var raw = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(raw);
        var arr = doc.RootElement;
        arr.ValueKind.Should().Be(JsonValueKind.Array);
        arr.GetArrayLength().Should().BeGreaterThanOrEqualTo(14);

        foreach (var item in arr.EnumerateArray())
        {
            item.TryGetProperty("solutionCode", out _).Should().BeFalse();
            item.TryGetProperty("SolutionCode", out _).Should().BeFalse();
            item.TryGetProperty("totalTestCases", out _).Should().BeTrue();
            item.TryGetProperty("hiddenTestCases", out _).Should().BeTrue();
        }
    }

    [Fact]
    public async Task GetChallengeDetail_RedactsHiddenTestCaseData()
    {
        int challengeId;
        string secretInput;
        string secretExpected;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var tc = await db.CodeTestCases
                .AsNoTracking()
                .FirstAsync(t => t.IsHidden);
            challengeId = tc.CodingChallengeId;
            secretInput = tc.InputParameters;
            secretExpected = tc.ExpectedOutput;
        }

        var response = await _client.GetAsync($"/api/playground/challenges/{challengeId}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var raw = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(raw);
        var testCases = doc.RootElement.GetProperty("testCases");
        testCases.GetArrayLength().Should().BeGreaterThan(0);

        foreach (var tc in testCases.EnumerateArray())
        {
            if (tc.GetProperty("isHidden").GetBoolean())
            {
                tc.GetProperty("input").GetString().Should().Be("Hidden");
                tc.GetProperty("expectedOutput").GetString().Should().Be("Hidden");
                tc.GetProperty("explanation").ValueKind.Should().Be(JsonValueKind.Null);
                if (!string.IsNullOrWhiteSpace(secretInput) && secretInput.Length > 3)
                {
                    tc.GetProperty("input").GetString().Should().NotBe(secretInput);
                }
                if (!string.IsNullOrWhiteSpace(secretExpected) && secretExpected.Length > 3)
                {
                    tc.GetProperty("expectedOutput").GetString().Should().NotBe(secretExpected);
                }
            }
        }
    }

    [Fact]
    public async Task SubmitChallenge_WithBearerJwt_AwardsXpOnceAndRedactsHiddenDetails()
    {
        int challengeId;
        string solutionCode;
        int xpReward;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var challenge = await db.CodingChallenges
                .Include(c => c.TestCases)
                .AsNoTracking()
                .OrderBy(c => c.OrderIndex)
                .FirstAsync(c => c.TestCases.Any(t => t.IsHidden) && !string.IsNullOrWhiteSpace(c.SolutionCode));
            challengeId = challenge.Id;
            solutionCode = challenge.SolutionCode!;
            xpReward = challenge.XpReward;
        }

        var username = $"judge_{Guid.NewGuid():N}".Substring(0, 16);
        var regResponse = await _client.PostAsJsonAsync("/api/mobile/auth/register", new
        {
            username,
            email = $"{username}@example.test",
            password = "StrongPassword123!",
            fullName = "Judge Security Tester"
        });
        regResponse.EnsureSuccessStatusCode();

        using var regDoc = JsonDocument.Parse(await regResponse.Content.ReadAsStringAsync());
        var token = regDoc.RootElement.GetProperty("token").GetString()!;

        // First failing attempt must be persisted and never leak hidden expected outputs.
        using (var failReq = new HttpRequestMessage(HttpMethod.Post, "/api/playground/submit"))
        {
            failReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            failReq.Content = JsonContent.Create(new { challengeId, code = "Console.WriteLine(\"wrong\");" });
            var failRes = await _client.SendAsync(failReq);
            failRes.StatusCode.Should().Be(HttpStatusCode.OK);
            using var failDoc = JsonDocument.Parse(await failRes.Content.ReadAsStringAsync());
            failDoc.RootElement.GetProperty("allPassed").GetBoolean().Should().BeFalse();
            foreach (var d in failDoc.RootElement.GetProperty("details").EnumerateArray())
            {
                if (d.GetProperty("isHidden").GetBoolean())
                {
                    d.GetProperty("input").GetString().Should().Be("Hidden");
                    d.GetProperty("expected").GetString().Should().Be("Hidden");
                }
            }
        }

        // First passing attempt awards XpReward (plus optional first-day streak check-in bonus).
        int firstPassTotalXp;
        using (var passReq1 = new HttpRequestMessage(HttpMethod.Post, "/api/playground/submit"))
        {
            passReq1.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            passReq1.Content = JsonContent.Create(new { challengeId, code = solutionCode });
            var passRes1 = await _client.SendAsync(passReq1);
            passRes1.StatusCode.Should().Be(HttpStatusCode.OK);
            using var passDoc1 = JsonDocument.Parse(await passRes1.Content.ReadAsStringAsync());
            passDoc1.RootElement.GetProperty("allPassed").GetBoolean().Should().BeTrue();
            passDoc1.RootElement.GetProperty("xpEarned").GetInt32().Should().Be(xpReward);
            firstPassTotalXp = passDoc1.RootElement.GetProperty("totalUserXp").GetInt32();
            firstPassTotalXp.Should().BeGreaterThanOrEqualTo(xpReward);
        }

        // Repeat passing attempt is idempotent (+0 XP, totalUserXp unchanged).
        using (var passReq2 = new HttpRequestMessage(HttpMethod.Post, "/api/playground/submit"))
        {
            passReq2.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            passReq2.Content = JsonContent.Create(new { challengeId, code = solutionCode });
            var passRes2 = await _client.SendAsync(passReq2);
            passRes2.StatusCode.Should().Be(HttpStatusCode.OK);
            using var passDoc2 = JsonDocument.Parse(await passRes2.Content.ReadAsStringAsync());
            passDoc2.RootElement.GetProperty("allPassed").GetBoolean().Should().BeTrue();
            passDoc2.RootElement.GetProperty("xpEarned").GetInt32().Should().Be(0);
            passDoc2.RootElement.GetProperty("totalUserXp").GetInt32().Should().Be(firstPassTotalXp);
        }

        // Confirm all 3 submissions (1 fail + 2 pass) were persisted.
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userId = await db.Users.Where(u => u.UserName == username).Select(u => u.Id).FirstAsync();
            var subs = await db.CodeSubmissions
                .Where(s => s.UserId == userId && s.CodingChallengeId == challengeId)
                .ToListAsync();
            subs.Should().HaveCount(3);
            subs.Count(s => !s.IsPassed).Should().Be(1);
            subs.Count(s => s.IsPassed).Should().Be(2);
        }
    }
}
