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
}
