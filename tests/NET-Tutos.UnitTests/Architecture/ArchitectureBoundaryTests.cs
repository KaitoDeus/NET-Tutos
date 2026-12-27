using System.Xml.Linq;
using FluentAssertions;
using Xunit;

namespace NET_Tutos.UnitTests.Architecture;

/// <summary>
/// Enforces strict 4-layer Clean Architecture / DDD boundaries and observability asset parity.
/// </summary>
public sealed class ArchitectureBoundaryTests
{
    private static readonly string[] ForbiddenDomainPackages =
    [
        "Microsoft.EntityFrameworkCore",
        "Microsoft.AspNetCore",
        "Npgsql",
        "Microsoft.Data.Sqlite",
        "StackExchange.Redis",
        "Confluent.Kafka",
        "MassTransit"
    ];

    private static readonly string[] ForbiddenApplicationPackages =
    [
        "Microsoft.EntityFrameworkCore",
        "Microsoft.AspNetCore",
        "Npgsql",
        "Microsoft.Data.Sqlite",
        "StackExchange.Redis",
        "Confluent.Kafka"
    ];

    [Fact]
    public void DomainProjects_MustHaveNoInfrastructureDependencies()
    {
        var repoRoot = FindRepoRoot();
        var domainProjects = Directory.GetFiles(
            Path.Combine(repoRoot, "src", "Services"),
            "*.Domain.csproj",
            SearchOption.AllDirectories);

        domainProjects.Should().HaveCount(4);

        foreach (var projPath in domainProjects)
        {
            var doc = XDocument.Load(projPath);
            var pkgRefs = doc.Descendants("PackageReference")
                .Select(e => e.Attribute("Include")?.Value ?? string.Empty)
                .ToList();
            var projRefs = doc.Descendants("ProjectReference")
                .Select(e => e.Attribute("Include")?.Value ?? string.Empty)
                .ToList();

            foreach (var forbidden in ForbiddenDomainPackages)
            {
                pkgRefs.Should().NotContain(p => p.StartsWith(forbidden, StringComparison.OrdinalIgnoreCase),
                    $"{Path.GetFileName(projPath)} must not reference {forbidden}.");
            }

            projRefs.Should().NotContain(r =>
                r.Contains(".Application.", StringComparison.OrdinalIgnoreCase) ||
                r.Contains(".Infrastructure.", StringComparison.OrdinalIgnoreCase) ||
                r.Contains(".API.", StringComparison.OrdinalIgnoreCase),
                $"{Path.GetFileName(projPath)} must not depend on outer layers.");
        }
    }

    [Fact]
    public void ApplicationProjects_MustHaveNoPersistenceOrWebFrameworkDependencies()
    {
        var repoRoot = FindRepoRoot();
        var appProjects = Directory.GetFiles(
            Path.Combine(repoRoot, "src", "Services"),
            "*.Application.csproj",
            SearchOption.AllDirectories);

        appProjects.Should().HaveCount(4);

        foreach (var projPath in appProjects)
        {
            var doc = XDocument.Load(projPath);
            var pkgRefs = doc.Descendants("PackageReference")
                .Select(e => e.Attribute("Include")?.Value ?? string.Empty)
                .ToList();
            var projRefs = doc.Descendants("ProjectReference")
                .Select(e => e.Attribute("Include")?.Value ?? string.Empty)
                .ToList();

            foreach (var forbidden in ForbiddenApplicationPackages)
            {
                pkgRefs.Should().NotContain(p => p.StartsWith(forbidden, StringComparison.OrdinalIgnoreCase),
                    $"{Path.GetFileName(projPath)} must not reference {forbidden}.");
            }

            projRefs.Should().NotContain(r =>
                r.Contains(".Infrastructure.", StringComparison.OrdinalIgnoreCase) ||
                r.Contains(".API.", StringComparison.OrdinalIgnoreCase),
                $"{Path.GetFileName(projPath)} must not depend on Infrastructure or API layers.");
        }
    }

    [Fact]
    public void GrafanaDashboard_DockerAndHelmCopies_MustStayIdentical()
    {
        var repoRoot = FindRepoRoot();
        var dockerDash = File.ReadAllText(Path.Combine(repoRoot, "observability", "grafana", "dashboards", "nettutos-observability.json"))
            .Replace("\r\n", "\n").Trim();
        var helmDash = File.ReadAllText(Path.Combine(repoRoot, "deploy", "helm", "nettutos", "dashboards", "nettutos-observability.json"))
            .Replace("\r\n", "\n").Trim();

        helmDash.Should().Be(dockerDash,
            "Docker Compose and Helm Grafana dashboards must stay in sync.");
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "NET-Tutos.slnx")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new DirectoryNotFoundException("Could not locate NET-Tutos.slnx.");
    }
}
