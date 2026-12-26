using Microsoft.EntityFrameworkCore;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

public sealed record ExpandedQuizSpec(
    string TutorialSlug,
    DifficultyLevel Difficulty,
    string QuestionVi,
    string OptionAVi,
    string OptionBVi,
    string OptionCVi,
    string OptionDVi,
    string CorrectOption,
    string ExplanationVi,
    string QuestionEn,
    string OptionAEn,
    string OptionBEn,
    string OptionCEn,
    string OptionDEn,
    string ExplanationEn);

/// <summary>
/// Idempotently seeds 52 bilingual (VI/EN) quiz questions — one for each tutorial
/// introduced in CurriculumExpansionSeeder.
/// </summary>
public static partial class CurriculumQuizExpansionSeeder
{
    private static readonly Lazy<IReadOnlyList<ExpandedQuizSpec>> AllSpecsLazy = new(() =>
        [.. GetQuizPart1(), .. GetQuizPart2()]);

    private static readonly Lazy<Dictionary<string, ExpandedQuizSpec>> SpecsByQuestionViLazy = new(() =>
        AllSpecsLazy.Value
            .GroupBy(s => s.QuestionVi.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase));

    public static IReadOnlyList<ExpandedQuizSpec> GetAllSpecs() => AllSpecsLazy.Value;

    public static ExpandedQuizSpec? FindByQuestionVi(string? questionText) =>
        !string.IsNullOrWhiteSpace(questionText) &&
        SpecsByQuestionViLazy.Value.TryGetValue(questionText.Trim(), out var spec)
            ? spec
            : null;

    public static async Task SeedAsync(AppDbContext context)
    {
        var tutorialIdsBySlug = await context.Tutorials
            .Select(t => new { t.Id, t.Slug })
            .ToDictionaryAsync(t => t.Slug, t => t.Id, StringComparer.OrdinalIgnoreCase);

        var existingKeys = (await context.QuizQuestions
            .Where(q => q.TutorialId.HasValue)
            .Select(q => new { q.TutorialId, q.Question })
            .ToListAsync())
            .Select(x => $"{x.TutorialId}|{x.Question.Trim()}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var added = 0;
        foreach (var spec in GetAllSpecs())
        {
            if (!tutorialIdsBySlug.TryGetValue(spec.TutorialSlug, out var tutorialId))
            {
                continue;
            }

            var dedupKey = $"{tutorialId}|{spec.QuestionVi.Trim()}";
            if (existingKeys.Contains(dedupKey))
            {
                continue;
            }

            context.QuizQuestions.Add(new QuizQuestion
            {
                TutorialId = tutorialId,
                Question = spec.QuestionVi,
                OptionA = spec.OptionAVi,
                OptionB = spec.OptionBVi,
                OptionC = spec.OptionCVi,
                OptionD = spec.OptionDVi,
                CorrectOption = spec.CorrectOption,
                Explanation = spec.ExplanationVi,
                Difficulty = spec.Difficulty
            });
            existingKeys.Add(dedupKey);
            added++;
        }

        if (added > 0)
        {
            await context.SaveChangesAsync();
        }
    }
}
