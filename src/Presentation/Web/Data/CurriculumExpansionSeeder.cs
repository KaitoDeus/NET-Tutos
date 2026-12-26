using Microsoft.EntityFrameworkCore;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

public sealed record ExpandedTutorialSpec(
    string CategorySlug,
    string Slug,
    int OrderIndex,
    DifficultyLevel Difficulty,
    int EstimatedReadingMinutes,
    string TitleVi,
    string TitleEn,
    string SummaryVi,
    string SummaryEn,
    string ContentMarkdownVi,
    string ContentMarkdownEn);

/// <summary>
/// Idempotently seeds 52 additional bilingual (.NET 10 / C# 14) interactive tutorials
/// so all 101 syllabus topics in CurriculumService resolve to a live tutorial in the DB.
/// </summary>
public static partial class CurriculumExpansionSeeder
{
    private static readonly Lazy<IReadOnlyList<ExpandedTutorialSpec>> AllSpecsLazy = new(() =>
        [.. GetPart1(), .. GetPart2(), .. GetPart3(), .. GetPart4(), .. GetPart5()]);

    private static readonly Lazy<Dictionary<string, ExpandedTutorialSpec>> SpecsBySlugLazy = new(() =>
        AllSpecsLazy.Value.ToDictionary(s => s.Slug, StringComparer.OrdinalIgnoreCase));

    public static IReadOnlyList<ExpandedTutorialSpec> GetAllSpecs() => AllSpecsLazy.Value;

    public static ExpandedTutorialSpec? FindBySlug(string? slug) =>
        !string.IsNullOrWhiteSpace(slug) && SpecsBySlugLazy.Value.TryGetValue(slug, out var spec)
            ? spec
            : null;

    public static async Task SeedAsync(AppDbContext context)
    {
        var categoriesBySlug = await context.Categories
            .ToDictionaryAsync(c => c.Slug, StringComparer.OrdinalIgnoreCase);
        var existingSlugs = (await context.Tutorials
            .Select(t => t.Slug)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var added = 0;
        foreach (var spec in GetAllSpecs())
        {
            if (existingSlugs.Contains(spec.Slug))
            {
                continue;
            }

            if (!categoriesBySlug.TryGetValue(spec.CategorySlug, out var category))
            {
                continue;
            }

            context.Tutorials.Add(new Tutorial
            {
                CategoryId = category.Id,
                Title = spec.TitleVi,
                Slug = spec.Slug,
                Summary = spec.SummaryVi,
                ContentMarkdown = spec.ContentMarkdownVi,
                EstimatedReadingMinutes = spec.EstimatedReadingMinutes,
                Difficulty = spec.Difficulty,
                OrderIndex = spec.OrderIndex,
                IsFeatured = false
            });
            existingSlugs.Add(spec.Slug);
            added++;
        }

        if (added > 0)
        {
            await context.SaveChangesAsync();
        }
    }
}
