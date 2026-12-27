using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace NET_Tutos.IntegrationTests.Controllers;

public class MobileQuizLocalizationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public MobileQuizLocalizationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("tong-quan-he-sinh-thai-dotnet-cai-dat-moi-truong")]
    [InlineData("mang-trong-lap-trinh-csharp")]
    public async Task GetMobileTutorialDetail_EnglishCulture_ReturnsTranslatedQuizzes(string slug)
    {
        var viResponse = await _client.GetAsync($"/api/mobile/tutorials/{slug}?culture=vi");
        var enResponse = await _client.GetAsync($"/api/mobile/tutorials/{slug}?culture=en");

        viResponse.EnsureSuccessStatusCode();
        enResponse.EnsureSuccessStatusCode();

        using var viDoc = JsonDocument.Parse(await viResponse.Content.ReadAsStringAsync());
        using var enDoc = JsonDocument.Parse(await enResponse.Content.ReadAsStringAsync());

        var viQuizzes = viDoc.RootElement.GetProperty("quizzes");
        var enQuizzes = enDoc.RootElement.GetProperty("quizzes");

        viQuizzes.GetArrayLength().Should().BeGreaterThan(0);
        enQuizzes.GetArrayLength().Should().Be(viQuizzes.GetArrayLength());

        var viQuestion = viQuizzes[0].GetProperty("questionText").GetString();
        var enQuestion = enQuizzes[0].GetProperty("questionText").GetString();
        var viExplanation = viQuizzes[0].GetProperty("explanation").GetString();
        var enExplanation = enQuizzes[0].GetProperty("explanation").GetString();

        enQuestion.Should().NotBeNullOrWhiteSpace();
        enQuestion.Should().NotBe(viQuestion);
        enExplanation.Should().NotBeNullOrWhiteSpace();
        enExplanation.Should().NotBe(viExplanation);
    }

    [Fact]
    public async Task SqlSandboxEndpoints_Expose12ChallengesAndExecuteChallenge9()
    {
        var challengesRes = await _client.GetAsync("/api/sql/challenges");
        challengesRes.EnsureSuccessStatusCode();

        using var listDoc = JsonDocument.Parse(await challengesRes.Content.ReadAsStringAsync());
        listDoc.RootElement.GetArrayLength().Should().Be(12);

        var challenge9 = listDoc.RootElement.EnumerateArray()
            .First(c => c.GetProperty("id").GetInt32() == 9);
        var starterQuery = challenge9.GetProperty("starterQuery").GetString();

        var execRes = await _client.PostAsJsonAsync("/api/sql/execute", new
        {
            query = starterQuery,
            challengeId = 9
        });
        execRes.EnsureSuccessStatusCode();

        using var resultDoc = JsonDocument.Parse(await execRes.Content.ReadAsStringAsync());
        resultDoc.RootElement.GetProperty("isSuccess").GetBoolean().Should().BeTrue();
        resultDoc.RootElement.GetProperty("challengePassed").GetBoolean().Should().BeTrue();
    }

    [Fact]
    public async Task SubmitTutorialQuiz_RequiresAuth_GradesServerSide_AndAwardsXpIdempotently()
    {
        var detailRes = await _client.GetAsync("/api/mobile/tutorials/tong-quan-he-sinh-thai-dotnet-cai-dat-moi-truong?culture=en");
        detailRes.EnsureSuccessStatusCode();
        using var detailDoc = JsonDocument.Parse(await detailRes.Content.ReadAsStringAsync());
        int tutorialId = detailDoc.RootElement.GetProperty("id").GetInt32();
        var quizzes = detailDoc.RootElement.GetProperty("quizzes").EnumerateArray().ToList();
        quizzes.Should().NotBeEmpty();

        var correctAnswers = quizzes
            .Select(q => new
            {
                questionId = q.GetProperty("id").GetInt32(),
                selectedOption = q.GetProperty("correctOption").GetString()
            })
            .ToList();

        // 1. Unauthenticated request must return 401
        var unauthRes = await _client.PostAsJsonAsync(
            $"/api/mobile/tutorials/{tutorialId}/quiz/submit",
            new { answers = correctAnswers });
        unauthRes.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // 2. Register fresh learner account to obtain JWT token
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var registerRes = await _client.PostAsJsonAsync("/api/mobile/auth/register", new
        {
            username = $"quiz_{suffix}",
            email = $"quiz_{suffix}@nettutos.local",
            password = "StrongPassword1!",
            fullName = "Quiz Tester"
        });
        registerRes.EnsureSuccessStatusCode();
        using var authDoc = JsonDocument.Parse(await registerRes.Content.ReadAsStringAsync());
        var token = authDoc.RootElement.GetProperty("token").GetString();
        token.Should().NotBeNullOrWhiteSpace();

        using var authReq = new HttpRequestMessage(HttpMethod.Post, $"/api/mobile/tutorials/{tutorialId}/quiz/submit?culture=en")
        {
            Content = JsonContent.Create(new { answers = correctAnswers })
        };
        authReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var firstSubmit = await _client.SendAsync(authReq);
        firstSubmit.EnsureSuccessStatusCode();
        using var firstDoc = JsonDocument.Parse(await firstSubmit.Content.ReadAsStringAsync());
        firstDoc.RootElement.GetProperty("isSuccess").GetBoolean().Should().BeTrue();
        firstDoc.RootElement.GetProperty("isPassed").GetBoolean().Should().BeTrue();
        firstDoc.RootElement.GetProperty("xpEarned").GetInt32().Should().Be(10);
        firstDoc.RootElement.GetProperty("alreadyRewarded").GetBoolean().Should().BeFalse();
        int xpAfterFirst = firstDoc.RootElement.GetProperty("totalXp").GetInt32();

        // 3. Re-submitting passing answers must NOT award XP a second time
        using var replayReq = new HttpRequestMessage(HttpMethod.Post, $"/api/mobile/tutorials/{tutorialId}/quiz/submit?culture=en")
        {
            Content = JsonContent.Create(new { answers = correctAnswers })
        };
        replayReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var replaySubmit = await _client.SendAsync(replayReq);
        replaySubmit.EnsureSuccessStatusCode();
        using var replayDoc = JsonDocument.Parse(await replaySubmit.Content.ReadAsStringAsync());
        replayDoc.RootElement.GetProperty("isPassed").GetBoolean().Should().BeTrue();
        replayDoc.RootElement.GetProperty("alreadyRewarded").GetBoolean().Should().BeTrue();
        replayDoc.RootElement.GetProperty("xpEarned").GetInt32().Should().Be(0);
        replayDoc.RootElement.GetProperty("totalXp").GetInt32().Should().Be(xpAfterFirst);
    }
}
