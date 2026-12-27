using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NET_Tutos.Data;
using Xunit;

namespace NET_Tutos.IntegrationTests;

public sealed class AppDbContextMigrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AppDbContextMigrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void AppDbContext_ContainsCompiledPostgreSqlInitialCreateMigration()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var migrations = typeof(AppDbContext).Assembly
            .GetTypes()
            .Where(t => typeof(Microsoft.EntityFrameworkCore.Migrations.Migration).IsAssignableFrom(t) && !t.IsAbstract)
            .Select(t => t.Name)
            .ToList();

        migrations.Should().Contain("InitialCreate");
        db.Database.ProviderName.Should().Contain("Sqlite");
        db.Categories.Count().Should().BeGreaterThan(0);
    }
}
