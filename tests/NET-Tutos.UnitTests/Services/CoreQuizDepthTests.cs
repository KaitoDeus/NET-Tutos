using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;
using NET_Tutos.UnitTests.Helpers;
using Xunit;

namespace NET_Tutos.UnitTests.Services;

public class CoreQuizDepthTests
{
    [Fact]
    public void CoreQuizDepthSeeder_Has20DistinctValidBilingualQuestions()
    {
        var specs = CoreQuizDepthSeeder.GetAllSpecs();
        specs.Should().HaveCount(20);
        specs.Select(s => s.TutorialSlug).Distinct(StringComparer.OrdinalIgnoreCase).Should().HaveCount(20);
        specs.Select(s => s.QuestionVi).Distinct(StringComparer.Ordinal).Should().HaveCount(20);
        specs.Select(s => s.QuestionEn).Distinct(StringComparer.Ordinal).Should().HaveCount(20);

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
    public async Task CoreQuizDepthSeeder_IsIdempotentAndTranslatesViaQuizTranslations()
    {
        using var context = MockHelpers.CreateInMemoryDbContext();
        var cat = new Category { Name = "Core", Slug = "core" };
        context.Categories.Add(cat);
        await context.SaveChangesAsync();

        foreach (var spec in CoreQuizDepthSeeder.GetAllSpecs())
        {
            context.Tutorials.Add(new Tutorial
            {
                CategoryId = cat.Id,
                Title = spec.TutorialSlug,
                Slug = spec.TutorialSlug,
                Summary = "summary",
                ContentMarkdown = "# content"
            });
        }
        await context.SaveChangesAsync();

        await CoreQuizDepthSeeder.SeedAsync(context);
        await CoreQuizDepthSeeder.SeedAsync(context);

        var quizzes = await context.QuizQuestions.ToListAsync();
        quizzes.Should().HaveCount(20);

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
