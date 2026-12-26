using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;
using NET_Tutos.UnitTests.Helpers;
using Xunit;

namespace NET_Tutos.UnitTests.Services;

public class CurriculumExpansionTests
{
    [Fact]
    public void CurriculumExpansionSeeder_Has52UniqueBilingualTutorials()
    {
        var specs = CurriculumExpansionSeeder.GetAllSpecs();

        specs.Should().HaveCount(52);
        specs.Select(s => s.Slug).Distinct(StringComparer.OrdinalIgnoreCase).Should().HaveCount(52);
        specs.Select(s => s.TitleVi).Distinct(StringComparer.Ordinal).Should().HaveCount(52);
        specs.Select(s => s.TitleEn).Distinct(StringComparer.Ordinal).Should().HaveCount(52);

        foreach (var spec in specs)
        {
            spec.TitleVi.Should().NotBeNullOrWhiteSpace();
            spec.TitleEn.Should().NotBeNullOrWhiteSpace();
            spec.TitleEn.Should().NotBe(spec.TitleVi, $"'{spec.Slug}' must have distinct English title");
            spec.SummaryVi.Should().NotBeNullOrWhiteSpace();
            spec.SummaryEn.Should().NotBeNullOrWhiteSpace();
            spec.ContentMarkdownVi.Length.Should().BeGreaterThan(200, $"'{spec.Slug}' VI body must be substantive");
            spec.ContentMarkdownEn.Length.Should().BeGreaterThan(200, $"'{spec.Slug}' EN body must be substantive");
            spec.ContentMarkdownVi.Should().Contain("```", $"'{spec.Slug}' VI body should include code example");
            spec.ContentMarkdownEn.Should().Contain("```", $"'{spec.Slug}' EN body should include code example");
        }
    }

    [Fact]
    public async Task CurriculumExpansionSeeder_IsIdempotentAndIntegratesWithLocalizationHelper()
    {
        using var context = MockHelpers.CreateInMemoryDbContext();
        string[] categorySlugs =
        [
            "csharp-co-ban",
            "oop-csharp-nang-cao",
            "entity-framework-core",
            "aspnet-core-mvc-api",
            "microservices-distributed-systems"
        ];
        foreach (var slug in categorySlugs)
        {
            context.Categories.Add(new Category { Name = slug, Slug = slug });
        }
        await context.SaveChangesAsync();

        await CurriculumExpansionSeeder.SeedAsync(context);
        await CurriculumExpansionSeeder.SeedAsync(context);

        var tutorials = await context.Tutorials.ToListAsync();
        tutorials.Should().HaveCount(52);

        foreach (var tut in tutorials)
        {
            tut.GetTitle(isEn: true).Should().NotBe(tut.Title);
            tut.GetSummary(isEn: true).Should().NotBe(tut.Summary);
            tut.GetContentMarkdown(isEn: true).Should().NotBe(tut.ContentMarkdown);
        }
    }

    [Fact]
    public async Task CurriculumService_All101SyllabusLessonsResolveToMatchingTutorialSlug()
    {
        using var context = MockHelpers.CreateInMemoryDbContext();
        var service = new CurriculumService(context);

        var overview = await service.GetCurriculumOverviewAsync(null, null, null);
        var lessons = overview.Sections.SelectMany(s => s.Lessons).ToList();

        lessons.Should().HaveCount(101);
        lessons.Should().OnlyContain(l => !string.IsNullOrWhiteSpace(l.MatchingTutorialSlug));
    }
}
