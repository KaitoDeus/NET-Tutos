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

public class Phase46And47ApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public Phase46And47ApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> RegisterAndGetTokenAsync(string prefix)
    {
        var username = $"{prefix}_{Guid.NewGuid():N}".Substring(0, 18);
        var res = await _client.PostAsJsonAsync("/api/mobile/auth/register", new
        {
            username,
            email = $"{username}@example.test",
            password = "StrongPassword123!",
            fullName = "Phase 46/47 Tester"
        });
        res.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("token").GetString()!;
    }

    [Fact]
    public async Task CheatSheetAndQuizCount_ExposeSeededContent()
    {
        var csRes = await _client.GetAsync("/api/cheatsheet");
        csRes.StatusCode.Should().Be(HttpStatusCode.OK);
        using var csDoc = JsonDocument.Parse(await csRes.Content.ReadAsStringAsync());
        csDoc.RootElement.TryGetProperty("items", out var items).Should().BeTrue();
        items.ValueKind.Should().Be(JsonValueKind.Array);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var quizCount = await db.QuizQuestions.CountAsync();
        quizCount.Should().BeGreaterThanOrEqualTo(161);
    }

    [Fact]
    public async Task CertificatesEndpoints_EnforceAuthAndReturnNotFoundOnUnknownCode()
    {
        var unauth = await _client.GetAsync("/api/certificates/mine");
        unauth.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var verifyMissing = await _client.GetAsync("/api/certificates/verify/DOES-NOT-EXIST");
        verifyMissing.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var token = await RegisterAndGetTokenAsync("cert");
        using var req = new HttpRequestMessage(HttpMethod.Get, "/api/certificates/mine");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var mine = await _client.SendAsync(req);
        mine.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task PlannerAndExamsEndpoints_WorkWithBearerJwt()
    {
        var unauthPlanner = await _client.GetAsync("/api/mobile/planner");
        unauthPlanner.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var token = await RegisterAndGetTokenAsync("plan");

        using (var createReq = new HttpRequestMessage(HttpMethod.Post, "/api/mobile/planner/create"))
        {
            createReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            createReq.Content = JsonContent.Create(new
            {
                title = "CI Test Plan",
                targetMinutesPerDay = 30,
                selectedDays = new[] { 1, 2, 3, 4, 5 }
            });
            var createRes = await _client.SendAsync(createReq);
            createRes.StatusCode.Should().Be(HttpStatusCode.OK);
            using var doc = JsonDocument.Parse(await createRes.Content.ReadAsStringAsync());
            doc.RootElement.GetProperty("hasActivePlan").GetBoolean().Should().BeTrue();
        }

        using (var examsReq = new HttpRequestMessage(HttpMethod.Get, "/api/mobile/exams?culture=en"))
        {
            examsReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var examsRes = await _client.SendAsync(examsReq);
            examsRes.StatusCode.Should().Be(HttpStatusCode.OK);
            using var doc = JsonDocument.Parse(await examsRes.Content.ReadAsStringAsync());
            doc.RootElement.GetProperty("availableExams").GetArrayLength().Should().BeGreaterThan(0);
        }
    }
}
