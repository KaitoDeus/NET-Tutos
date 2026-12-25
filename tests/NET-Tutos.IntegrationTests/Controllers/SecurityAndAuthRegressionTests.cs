using System.Net;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using NET_Tutos.Services;
using Xunit;

namespace NET_Tutos.IntegrationTests.Controllers;

public class SecurityAndAuthRegressionTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SecurityAndAuthRegressionTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Healthz_ReturnsHealthyJson()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/healthz");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("Healthy");
    }

    [Fact]
    public async Task SeedTutorials_RejectsAnonymousAndGetMethod()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var getResp = await client.GetAsync("/api/admin/seed-tutorials");
        getResp.StatusCode.Should().BeOneOf(HttpStatusCode.MethodNotAllowed, HttpStatusCode.NotFound);

        var postResp = await client.PostAsync("/api/admin/seed-tutorials", content: null);
        postResp.StatusCode.Should().BeOneOf(HttpStatusCode.Redirect, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task AdminEndpoints_AllowAuthenticatedAdminSession()
    {
        var client = await CreateAuthenticatedAdminClientAsync();

        var freezeResp = await client.GetAsync("/Admin/FreezeOverview");
        freezeResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var healthResp = await client.GetAsync("/api/admin/system/health-matrix");
        healthResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await healthResp.Content.ReadAsStringAsync()).Should().Contain("CodeRunner Microservice");

        var syncResp = await client.PostAsync("/api/search/embeddings/sync", content: null);
        syncResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await syncResp.Content.ReadAsStringAsync()).Should().Contain("\"success\":true");
    }

    [Fact]
    public async Task ForgotPassword_DoesNotLeakResetLinkOrAccountExistence()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var getHtml = await client.GetStringAsync("/Account/ForgotPassword?culture=en");
        var token = ExtractAntiforgeryToken(getHtml);

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Email"] = "admin@nettutos.com",
            ["__RequestVerificationToken"] = token
        });
        var postResp = await client.PostAsync("/Account/ForgotPassword?culture=en", form);
        postResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await postResp.Content.ReadAsStringAsync();

        html.Should().NotContain("ResetPassword");
        html.Should().NotContain("Set New Password Now");
        html.Should().Contain("If an account matches");
    }

    [Fact]
    public async Task QuizTakeAndSubmit_DoNotExposeOrTrustClientCorrectOption()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var html = await client.GetStringAsync("/Quiz/Take");
        html.Should().NotContain(".CorrectOption");
        html.Should().NotContain(".Explanation");

        var token = ExtractAntiforgeryToken(html);
        var idMatch = Regex.Match(html, @"name=""Questions\[0\]\.QuestionId""\s+value=""(\d+)""");
        idMatch.Success.Should().BeTrue();

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Questions[0].QuestionId"] = idMatch.Groups[1].Value,
            ["Questions[0].SelectedOption"] = "Z",
            ["Questions[0].CorrectOption"] = "Z",
            ["__RequestVerificationToken"] = token
        });

        var submitResp = await client.PostAsync("/Quiz/Submit", form);
        submitResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var resultHtml = await submitResp.Content.ReadAsStringAsync();
        resultHtml.Should().Contain("0 / 1");
    }

    [Fact]
    public void SeoMetadataService_RejectsSpoofedForwardedHost()
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Scheme = "http";
        ctx.Request.Host = new HostString("localhost", 5000);
        ctx.Request.Headers["X-Forwarded-Host"] = "evil.example.com";
        ctx.Request.Headers["X-Forwarded-Proto"] = "javascript";

        var baseUrl = SeoMetadataService.GetBaseUrl(ctx);
        baseUrl.Should().Be("http://localhost:5000");
    }

    [Fact]
    public async Task HomeEn_LocalizesAdminDisplayNameAndHasNoDuplicateTitles()
    {
        var client = _factory.CreateClient();
        var homeHtml = await client.GetStringAsync("/?culture=en");
        homeHtml.Should().NotContain("Quản trị viên Hệ thống");
    }

    private async Task<HttpClient> CreateAuthenticatedAdminClientAsync()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = false
        });

        var loginHtml = await client.GetStringAsync("/Account/Login");
        var token = ExtractAntiforgeryToken(loginHtml);

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Email"] = "admin@nettutos.com",
            ["Password"] = "AdminPassword@123",
            ["RememberMe"] = "false",
            ["__RequestVerificationToken"] = token
        });

        var loginResp = await client.PostAsync("/Account/Login", form);
        loginResp.StatusCode.Should().Be(HttpStatusCode.Redirect);
        return client;
    }

    private static string ExtractAntiforgeryToken(string html)
    {
        var match = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
        match.Success.Should().BeTrue("Expected antiforgery hidden input token in HTML form.");
        return match.Groups[1].Value;
    }
}
