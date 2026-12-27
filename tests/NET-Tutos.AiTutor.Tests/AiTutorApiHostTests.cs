using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using NET_Tutos.AiTutor.Application.Contracts;
using Xunit;

namespace NET_Tutos.AiTutor.Tests;

public sealed class AiTutorApiHostTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AiTutorApiHostTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthzMetricsAndStatus_ReturnExpectedPayloads()
    {
        var health = await _client.GetAsync("/healthz");
        health.StatusCode.Should().Be(HttpStatusCode.OK);
        (await health.Content.ReadAsStringAsync()).Should().Contain("Healthy");

        var status = await _client.GetAsync("/api/v1/aitutor/status");
        status.StatusCode.Should().Be(HttpStatusCode.OK);
        (await status.Content.ReadAsStringAsync()).Should().Contain("isAvailable");

        var metrics = await _client.GetAsync("/metrics");
        metrics.StatusCode.Should().Be(HttpStatusCode.OK);
        var metricsBody = await metrics.Content.ReadAsStringAsync();
        metricsBody.Should().Contain("nettutos_service_requests_total");
        metricsBody.Should().Contain("status=\"2xx\"");
        metricsBody.Should().Contain("nettutos_service_duration_ms_bucket");
        metricsBody.Should().NotContain("status=\"total\"");
    }

    [Fact]
    public async Task AnalysisEndpoints_ReturnOkAcrossAllRoutes()
    {
        var chat = await _client.PostAsJsonAsync("/api/v1/aitutor/chat", new AiChatRequestDto
        {
            Message = "Explain Span<T> vs Memory<T>",
            IsEnglish = true
        });
        chat.StatusCode.Should().Be(HttpStatusCode.OK);

        var explain = await _client.PostAsJsonAsync("/api/v1/aitutor/explain-error", new ExplainErrorRequestDto
        {
            ErrorMessage = "CS0103: The name 'x' does not exist in the current context",
            SourceCode = "Console.WriteLine(x);",
            IsEnglish = true
        });
        explain.StatusCode.Should().Be(HttpStatusCode.OK);

        var bigO = await _client.PostAsJsonAsync("/api/v1/aitutor/analyze-complexity", new AnalyzeComplexityRequestDto
        {
            SourceCode = "for (int i = 0; i < n; i++) Console.WriteLine(i);",
            IsEnglish = true
        });
        bigO.StatusCode.Should().Be(HttpStatusCode.OK);

        var diagnose = await _client.PostAsJsonAsync("/api/v1/aitutor/diagnose-failure", new DiagnoseTestFailureRequestDto
        {
            ChallengeId = 1,
            ChallengeTitle = "Sum",
            SourceCode = "int Sum(int a, int b) => a - b;",
            InputParameters = "2, 3",
            ExpectedOutput = "5",
            ActualOutput = "-1",
            IsEnglish = true
        });
        diagnose.StatusCode.Should().Be(HttpStatusCode.OK);

        var unitTest = await _client.PostAsJsonAsync("/api/v1/aitutor/generate-unit-test", new GenerateUnitTestRequestDto
        {
            SourceCode = "public int Add(int a, int b) => a + b;",
            MethodOrClassName = "Add",
            IsEnglish = true
        });
        unitTest.StatusCode.Should().Be(HttpStatusCode.OK);

        var review = await _client.PostAsJsonAsync("/api/v1/aitutor/review-code", new CodeReviewRequestDto
        {
            SourceCode = "var result = items.Where(x => x > 0).ToList();",
            IsEnglish = true
        });
        review.StatusCode.Should().Be(HttpStatusCode.OK);

        var hint = await _client.PostAsJsonAsync("/api/v1/aitutor/hint", new ChallengeHintRequestDto
        {
            ChallengeId = 6,
            ChallengeTitle = "Two Sum",
            CurrentCode = "int[] TwoSum(int[] nums, int target) => [];",
            HintLevel = 1,
            IsEnglish = true
        });
        hint.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task InterviewEndpoints_EvaluateFollowUpAndReportReturnOk()
    {
        var eval = await _client.PostAsJsonAsync("/api/v1/aitutor/interview/evaluate", new EvaluateInterviewRequestDto
        {
            FlashcardId = 1,
            Question = "Explain dependency injection lifetimes in ASP.NET Core.",
            CandidateAnswer = "Transient is created per request to the container, Scoped once per HTTP request, Singleton once per app lifetime.",
            Topic = "ASP.NET Core",
            Difficulty = "Middle",
            IsEnglish = true
        });
        eval.StatusCode.Should().Be(HttpStatusCode.OK);

        var followUp = await _client.PostAsJsonAsync("/api/v1/aitutor/interview/follow-up", new InterviewFollowUpRequestDto
        {
            FlashcardId = 1,
            OriginalQuestion = "DI lifetimes",
            FollowUpQuestion = "What is a captive dependency?",
            CandidateAnswer = "When a Singleton captures a Scoped service like DbContext.",
            IsEnglish = true
        });
        followUp.StatusCode.Should().Be(HttpStatusCode.OK);

        var report = await _client.PostAsJsonAsync("/api/v1/aitutor/interview/report", new InterviewReportRequestDto
        {
            TimeSpentSeconds = 180,
            IsEnglish = true,
            Items =
            [
                new InterviewReportItemDto
                {
                    FlashcardId = 1,
                    Question = "DI lifetimes",
                    Topic = "ASP.NET Core",
                    CandidateAnswer = "Transient, Scoped, Singleton.",
                    Score = 85
                }
            ]
        });
        report.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
