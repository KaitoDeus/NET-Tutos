using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;
using NET_Tutos.UnitTests.Helpers;
using Xunit;

namespace NET_Tutos.UnitTests.Services;

public class DeepDomainQuizTests
{
    [Fact]
    public void DeepDomainQuizSeeder_Has40DistinctValidBilingualQuestions()
    {
        var specs = DeepDomainQuizSeeder.GetAllSpecs();
        specs.Should().HaveCount(40);
        specs.Select(s => s.QuestionVi).Distinct(StringComparer.Ordinal).Should().HaveCount(40);
        specs.Select(s => s.QuestionEn).Distinct(StringComparer.Ordinal).Should().HaveCount(40);

        string[] validOptions = ["A", "B", "C", "D"];
        foreach (var spec in specs)
        {
            validOptions.Should().Contain(spec.CorrectOption);
            spec.QuestionEn.Should().NotBe(spec.QuestionVi);
            spec.ExplanationEn.Should().NotBeNullOrWhiteSpace();
            spec.ExplanationVi.Should().NotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public async Task DeepDomainQuizSeeder_IsIdempotentAndTranslatesViaQuizTranslations()
    {
        using var context = MockHelpers.CreateInMemoryDbContext();
        var cat = new Category { Name = "Advanced", Slug = "advanced" };
        context.Categories.Add(cat);
        await context.SaveChangesAsync();

        foreach (var slug in DeepDomainQuizSeeder.GetAllSpecs().Select(s => s.TutorialSlug).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            context.Tutorials.Add(new Tutorial
            {
                CategoryId = cat.Id,
                Title = slug,
                Slug = slug,
                Summary = "summary",
                ContentMarkdown = "# content"
            });
        }
        await context.SaveChangesAsync();

        await DeepDomainQuizSeeder.SeedAsync(context);
        await DeepDomainQuizSeeder.SeedAsync(context);

        var quizzes = await context.QuizQuestions.ToListAsync();
        quizzes.Should().HaveCount(40);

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
