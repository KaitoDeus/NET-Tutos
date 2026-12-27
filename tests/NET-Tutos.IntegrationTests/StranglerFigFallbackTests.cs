using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Xunit;

namespace NET_Tutos.IntegrationTests;

/// <summary>
/// Verifies Strangler Fig resilience when downstream microservices are unreachable.
/// </summary>
public sealed class StranglerFigFallbackTests : IClassFixture<StranglerFigFallbackTests.CatalogOfflineFactory>
{
    private readonly HttpClient _client;

    public StranglerFigFallbackTests(CatalogOfflineFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TutorialsAndRoadmap_ServeHttp200ViaLocalFallback_WhenCatalogIsUnreachable()
    {
        var tutorials = await _client.GetAsync("/api/mobile/tutorials?culture=en");
        tutorials.StatusCode.Should().Be(HttpStatusCode.OK);
        (await tutorials.Content.ReadAsStringAsync()).Should().Contain("title");

        var roadmap = await _client.GetAsync("/api/mobile/roadmap?culture=en");
        roadmap.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    public sealed class CatalogOfflineFactory : CustomWebApplicationFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseSetting("Services:Catalog:Url", "http://127.0.0.1:1");
        }
    }
}
