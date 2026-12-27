using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using NET_Tutos.CodeRunner.Application.Contracts;
using Xunit;

namespace NET_Tutos.CodeRunner.Tests;

public sealed class CodeRunnerApiHostTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CodeRunnerApiHostTests(WebApplicationFactory<Program> factory)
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
    public async Task ExecuteAndEvaluateEndpoints_RunSafeCodeAndBlockUnsafeApis()
    {
        var exec = await _client.PostAsJsonAsync("/api/v1/runner/execute", new ExecuteScriptRequest
        {
            Code = "Console.WriteLine(21 * 2);",
            TimeoutMs = 4000
        });
        exec.StatusCode.Should().Be(HttpStatusCode.OK);
        (await exec.Content.ReadAsStringAsync()).Should().Contain("42");

        var blocked = await _client.PostAsJsonAsync("/api/v1/runner/execute", new ExecuteScriptRequest
        {
            Code = "System.IO.File.ReadAllText(\"/etc/passwd\");",
            TimeoutMs = 2000
        });
        blocked.StatusCode.Should().Be(HttpStatusCode.OK);
        var blockedBody = await blocked.Content.ReadAsStringAsync();
        blockedBody.Should().Contain("\"isSuccess\":false");

        var eval = await _client.PostAsJsonAsync("/api/v1/runner/evaluate", new EvaluateChallengeRequest
        {
            ChallengeId = 1,
            SolutionCode = "public class Solution { public static int Sum(int a, int b) => a + b; }",
            TestCases =
            [
                new EvaluateTestCaseDto { Id = 1, InputParameters = "2, 3", ExpectedOutput = "5", IsHidden = false }
            ]
        });
        eval.StatusCode.Should().Be(HttpStatusCode.OK);
        (await eval.Content.ReadAsStringAsync()).Should().Contain("\"allPassed\":true");
    }
}
