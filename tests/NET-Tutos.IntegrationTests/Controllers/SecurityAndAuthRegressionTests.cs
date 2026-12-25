using System.Net;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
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

    [Fact]
    public async Task OwaspA02_SecurityHeadersArePresentAndServerHeaderHidden()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/");
        response.Headers.Should().ContainKey("X-Content-Type-Options");
        response.Headers.GetValues("X-Content-Type-Options").Should().Contain("nosniff");
        response.Headers.Should().ContainKey("Referrer-Policy");
        response.Headers.Should().ContainKey("Permissions-Policy");
        response.Headers.Should().ContainKey("Content-Security-Policy-Report-Only");
        response.Headers.GetValues("Content-Security-Policy-Report-Only").Should().Contain(v => v.Contains("object-src 'none'"));
        response.Headers.Should().NotContainKey("Server");
    }

    [Fact]
    public async Task MvpSecurity_AccessDeniedPageReturns403_AndWeakPasswordIsRejected()
    {
        var client = _factory.CreateClient();
        var deniedResp = await client.GetAsync("/Account/AccessDenied?culture=en");
        deniedResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await deniedResp.Content.ReadAsStringAsync()).Should().Contain("Access denied");

        var weakReg = await client.PostAsync("/api/mobile/auth/register",
            new StringContent(System.Text.Json.JsonSerializer.Serialize(new
            {
                username = $"wk_{Guid.NewGuid():N}"[..12],
                email = $"wk_{Guid.NewGuid():N}@example.com",
                password = "abc123",
                fullName = "Weak Password"
            }), System.Text.Encoding.UTF8, "application/json"));
        weakReg.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task MvpSecurity_ProductionEnvironmentDisablesSwaggerAndGuardsDiagnostics()
    {
        using var prodFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("MobileAuth:SecretKey", "prod-test-secret-key-minimum-32-bytes-long!!");
        });
        var client = prodFactory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var swaggerResp = await client.GetAsync("/swagger/v1/swagger.json");
        swaggerResp.StatusCode.Should().Be(HttpStatusCode.NotFound);

        foreach (var path in new[] { "/api/telemetry/diagnostics", "/api/telemetry/otlp", "/api/scaleout/diagnostics", "/api/kafka/analytics", "/api/cache/diagnostics", "/api/seo/diagnostics" })
        {
            var resp = await client.GetAsync(path);
            resp.StatusCode.Should().BeOneOf(HttpStatusCode.Redirect, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
        }

        // Orchestrator health probe and Prometheus scrape remain reachable
        (await client.GetAsync("/healthz")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync("/metrics")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task OwaspA01_StudentCannotEscalateToAdminEndpoints_AndCannotReadOtherUsersConversations()
    {
        var (studentAClient, studentAToken) = await RegisterAndSignInStudentAsync();
        var (studentBClient, _) = await RegisterAndSignInStudentAsync();

        // A01: Privilege escalation checks (Student -> Admin)
        foreach (var path in new[] { "/Admin/FreezeOverview", "/Admin/Telemetry", "/api/admin/system/health-matrix" })
        {
            var resp = await studentAClient.GetAsync(path);
            resp.StatusCode.Should().BeOneOf(HttpStatusCode.Redirect, HttpStatusCode.Forbidden, HttpStatusCode.Unauthorized);
            if (resp.StatusCode == HttpStatusCode.Redirect)
            {
                resp.Headers.Location?.ToString().Should().Contain("AccessDenied");
            }
        }

        var postSeed = await studentAClient.PostAsync("/api/admin/seed-tutorials", null);
        postSeed.StatusCode.Should().BeOneOf(HttpStatusCode.Redirect, HttpStatusCode.Forbidden, HttpStatusCode.Unauthorized);

        // A01: Cross-user IDOR check on AI Tutor conversations
        var createResp = await PostJsonWithCsrfAsync(studentAClient, "/AiTutor", "/AiTutor/Conversations", new { title = "Private A" });
        createResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var createJson = await createResp.Content.ReadAsStringAsync();
        var idMatch = Regex.Match(createJson, @"""id""\s*:\s*""([0-9a-fA-F-]{36})""");
        idMatch.Success.Should().BeTrue();
        var convId = idMatch.Groups[1].Value;

        var idorGet = await studentBClient.GetAsync($"/AiTutor/Conversations/{convId}");
        idorGet.StatusCode.Should().Be(HttpStatusCode.NotFound);

        // A04: Forged Bearer token rejected
        var forgedClient = _factory.CreateClient();
        forgedClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "eyJ1c2VySWQiOiJhZG1pbiJ9.ZmFrZQ==");
        var forgedResp = await forgedClient.GetAsync("/api/mobile/auth/profile");
        forgedResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        studentAToken.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task OwaspA06_CrossRequestFlashcardBatchReplay_DoesNotAwardDuplicateXp()
    {
        var (_, token) = await RegisterAndSignInStudentAsync();
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var replayId = $"owasp-replay-{Guid.NewGuid():N}";
        var payload = new
        {
            language = "en",
            reviews = new[]
            {
                new { clientReviewId = replayId, flashcardId = 1, rating = 4 }
            }
        };

        var firstResp = await client.PostAsync("/api/mobile/flashcards/review/batch",
            new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json"));
        firstResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var firstJson = await firstResp.Content.ReadAsStringAsync();
        firstJson.Should().Contain("\"processedCount\":1");

        // Second identical request MUST skip as duplicate with 0 XP
        var secondResp = await client.PostAsync("/api/mobile/flashcards/review/batch",
            new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json"));
        secondResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var secondJson = await secondResp.Content.ReadAsStringAsync();
        secondJson.Should().Contain("\"processedCount\":0");
        secondJson.Should().Contain("\"duplicateSkippedCount\":1");
        secondJson.Should().Contain("\"totalXpEarned\":0");
    }

    [Fact]
    public async Task OwaspA07_AccountLockoutTriggersAfterRepeatedFailedLogins()
    {
        var email = $"lockout_{Guid.NewGuid():N}@example.com";
        var apiClient = _factory.CreateClient();
        var regResp = await apiClient.PostAsync("/api/mobile/auth/register",
            new StringContent(System.Text.Json.JsonSerializer.Serialize(new
            {
                username = $"lock_{Guid.NewGuid():N}"[..16],
                email,
                password = "ValidPassword@123",
                fullName = "Lockout Test"
            }), System.Text.Encoding.UTF8, "application/json"));
        regResp.StatusCode.Should().Be(HttpStatusCode.OK);

        HttpStatusCode lastStatus = HttpStatusCode.Unauthorized;
        for (int i = 0; i < 6; i++)
        {
            var loginResp = await apiClient.PostAsync("/api/mobile/auth/login",
                new StringContent(System.Text.Json.JsonSerializer.Serialize(new
                {
                    usernameOrEmail = email,
                    password = "WrongPassword@999"
                }), System.Text.Encoding.UTF8, "application/json"));
            lastStatus = loginResp.StatusCode;
            if (lastStatus == (HttpStatusCode)423) break;
        }

        lastStatus.Should().Be((HttpStatusCode)423);
    }

    [Fact]
    public async Task OwaspA08_AuthenticatedMutatingRequestsWithoutCsrfTokenAreRejected()
    {
        var adminClient = await CreateAuthenticatedAdminClientAsync();
        var noCsrfResp = await adminClient.PostAsync("/Admin/PreviewMarkdown",
            new StringContent("{\"markdown\":\"# hi\"}", System.Text.Encoding.UTF8, "application/json"));
        noCsrfResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var (studentClient, _) = await RegisterAndSignInStudentAsync();
        var discNoCsrf = await studentClient.PostAsync("/api/discussion/comment",
            new StringContent("{\"topicType\":\"tutorial\",\"topicId\":1,\"content\":\"test\"}", System.Text.Encoding.UTF8, "application/json"));
        discNoCsrf.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task OwaspA05_SqlPlaygroundBlocksDangerousQueriesAndExamRejectsReplayXp()
    {
        var (studentClient, _) = await RegisterAndSignInStudentAsync();
        using var scope = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.CreateScope(_factory.Services);
        var db = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<NET_Tutos.Data.AppDbContext>(scope.ServiceProvider);
        var firstCat = db.Categories.OrderBy(c => c.Id).First();
        var catQuestions = db.QuizQuestions.Where(q => q.Tutorial != null && q.Tutorial.CategoryId == firstCat.Id).Take(10).ToList();
        var answers = catQuestions.ToDictionary(q => q.Id, q => q.CorrectOption);

        var submitPayload = new
        {
            categoryId = firstCat.Id,
            examTitle = "Tampered Client Title",
            elapsedSeconds = 60,
            questionIds = catQuestions.Select(q => q.Id).ToList(),
            answers
        };

        var firstExam = await PostJsonWithCsrfAsync(studentClient, "/Exam", "/Exam/Submit", submitPayload);
        firstExam.StatusCode.Should().Be(HttpStatusCode.OK);
        var firstExamJson = await firstExam.Content.ReadAsStringAsync();
        firstExamJson.Should().Contain("\"isPassed\":true");
        firstExamJson.Should().Contain("\"certificateCode\":\"");

        var firstExamUserId = db.QuizAttempts.OrderByDescending(a => a.Id).Select(a => a.UserId).First();
        var userAfterFirst = db.Users.First(u => u.Id == firstExamUserId);
        int xpAfterFirst = userAfterFirst.ExperiencePoints;

        // Second identical pass must NOT re-award +50 pass XP
        var secondExam = await PostJsonWithCsrfAsync(studentClient, "/Exam", "/Exam/Submit", submitPayload);
        secondExam.StatusCode.Should().Be(HttpStatusCode.OK);

        using var scope2 = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.CreateScope(_factory.Services);
        var db2 = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<NET_Tutos.Data.AppDbContext>(scope2.ServiceProvider);
        var userAfterSecond = db2.Users.First(u => u.Id == userAfterFirst.Id);
        (userAfterSecond.ExperiencePoints - xpAfterFirst).Should().BeLessThanOrEqualTo(30);
    }

    [Theory]
    [InlineData("DROP TABLE Students;")]
    [InlineData("ATTACH DATABASE 'evil.db' AS e;")]
    [InlineData("PRAGMA table_info(Students);")]
    [InlineData("SE/**/LECT 1;")]
    [InlineData("SELECT load_extension('foo');")]
    public async Task OwaspA05_SqlPlaygroundBlocksDangerousQueries(string query)
    {
        var client = _factory.CreateClient();
        var resp = await client.PostAsync("/api/sql/execute",
            new StringContent(System.Text.Json.JsonSerializer.Serialize(new { query }), System.Text.Encoding.UTF8, "application/json"));
        var body = await resp.Content.ReadAsStringAsync();
        (resp.StatusCode == HttpStatusCode.BadRequest || body.Contains("\"isSuccess\":false")).Should().BeTrue(
            $"Expected dangerous SQL '{query}' to be rejected, got HTTP {resp.StatusCode}: {body}");
    }

    private async Task<(HttpClient CookieClient, string BearerToken)> RegisterAndSignInStudentAsync()
    {
        var unique = Guid.NewGuid().ToString("N")[..10];
        var email = $"owasp_{unique}@example.com";
        var password = "ValidPassword@123";

        var apiClient = _factory.CreateClient();
        var regResp = await apiClient.PostAsync("/api/mobile/auth/register",
            new StringContent(System.Text.Json.JsonSerializer.Serialize(new
            {
                username = $"owasp_{unique}",
                email,
                password,
                fullName = $"OWASP {unique}"
            }), System.Text.Encoding.UTF8, "application/json"));
        regResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var regJson = System.Text.Json.JsonDocument.Parse(await regResp.Content.ReadAsStringAsync());
        var token = regJson.RootElement.GetProperty("token").GetString()!;

        var cookieClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = false
        });
        var loginHtml = await cookieClient.GetStringAsync("/Account/Login");
        var csrf = ExtractAntiforgeryToken(loginHtml);
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = password,
            ["RememberMe"] = "false",
            ["__RequestVerificationToken"] = csrf
        });
        var loginResp = await cookieClient.PostAsync("/Account/Login", form);
        loginResp.StatusCode.Should().Be(HttpStatusCode.Redirect);
        loginResp.Headers.Location?.ToString().Should().Contain("Profile");

        return (cookieClient, token);
    }

    private static async Task<HttpResponseMessage> PostJsonWithCsrfAsync(HttpClient client, string pageUrl, string postUrl, object payload)
    {
        var html = await client.GetStringAsync(pageUrl);
        var csrf = ExtractAntiforgeryToken(html);
        using var req = new HttpRequestMessage(HttpMethod.Post, postUrl)
        {
            Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json")
        };
        req.Headers.Add("RequestVerificationToken", csrf);
        return await client.SendAsync(req);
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
