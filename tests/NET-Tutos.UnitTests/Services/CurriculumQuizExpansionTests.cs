using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;
using NET_Tutos.UnitTests.Helpers;
using Xunit;

namespace NET_Tutos.UnitTests.Services;

public class CurriculumQuizExpansionTests
{
    [Fact]
    public void CurriculumQuizExpansionSeeder_CoversAll52ExpandedTutorialsWithValidBilingualSpecs()
    {
        var expandedSlugs = CurriculumExpansionSeeder.GetAllSpecs()
            .Select(s => s.Slug)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var quizSpecs = CurriculumQuizExpansionSeeder.GetAllSpecs();

        quizSpecs.Should().HaveCount(52);
        quizSpecs.Select(q => q.TutorialSlug).Distinct(StringComparer.OrdinalIgnoreCase).Should().BeEquivalentTo(expandedSlugs);
        quizSpecs.Select(q => q.QuestionVi).Distinct(StringComparer.Ordinal).Should().HaveCount(52);
        quizSpecs.Select(q => q.QuestionEn).Distinct(StringComparer.Ordinal).Should().HaveCount(52);

        string[] validOptions = ["A", "B", "C", "D"];
        foreach (var q in quizSpecs)
        {
            validOptions.Should().Contain(q.CorrectOption, $"invalid CorrectOption for '{q.TutorialSlug}'");
            q.QuestionEn.Should().NotBe(q.QuestionVi);
            q.OptionAVi.Should().NotBeNullOrWhiteSpace();
            q.OptionBVi.Should().NotBeNullOrWhiteSpace();
            q.OptionCVi.Should().NotBeNullOrWhiteSpace();
            q.OptionDVi.Should().NotBeNullOrWhiteSpace();
            q.OptionAEn.Should().NotBeNullOrWhiteSpace();
            q.OptionBEn.Should().NotBeNullOrWhiteSpace();
            q.OptionCEn.Should().NotBeNullOrWhiteSpace();
            q.OptionDEn.Should().NotBeNullOrWhiteSpace();
            q.ExplanationVi.Should().NotBeNullOrWhiteSpace();
            q.ExplanationEn.Should().NotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public async Task CurriculumQuizExpansionSeeder_IsIdempotentAndIntegratesWithQuizTranslations()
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
        await CurriculumQuizExpansionSeeder.SeedAsync(context);
        await CurriculumQuizExpansionSeeder.SeedAsync(context);

        var quizzes = await context.QuizQuestions.ToListAsync();
        quizzes.Should().HaveCount(52);

        foreach (var q in quizzes)
        {
            q.GetQuestionText(isEn: true).Should().NotBe(q.Question);
            q.GetExplanation(isEn: true).Should().NotBe(q.Explanation);
            q.GetOptionA(isEn: true).Should().NotBeNullOrWhiteSpace();
            q.GetOptionB(isEn: true).Should().NotBeNullOrWhiteSpace();
            q.GetOptionC(isEn: true).Should().NotBeNullOrWhiteSpace();
            q.GetOptionD(isEn: true).Should().NotBeNullOrWhiteSpace();
        }
    }
}
