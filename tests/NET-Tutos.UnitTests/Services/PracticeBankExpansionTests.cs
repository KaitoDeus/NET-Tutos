using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;
using NET_Tutos.UnitTests.Helpers;
using Xunit;

namespace NET_Tutos.UnitTests.Services;

[Collection("RoslynExecution")]
public class PracticeBankExpansionTests
{
    [Fact]
    public async Task PracticeBankExpansionSeeder_IsIdempotentAndSolutionsPassRoslynJudge()
    {
        using var context = MockHelpers.CreateInMemoryDbContext();
        context.Categories.Add(new Category { Name = "DSA", Slug = "csharp-dsa-leetcode" });
        context.Tutorials.Add(new Tutorial { Title = "Seed", Slug = "dsa-big-o-complexity-va-net-collections-internals", CategoryId = 1 });
        await context.SaveChangesAsync();

        await PracticeBankExpansionSeeder.SeedAsync(context);
        await PracticeBankExpansionSeeder.SeedAsync(context);

        var challenges = await context.CodingChallenges.Include(c => c.TestCases).OrderBy(c => c.OrderIndex).ToListAsync();
        var quizzes = await context.QuizQuestions.ToListAsync();
        var flashcards = await context.InterviewFlashcards.ToListAsync();

        challenges.Should().HaveCount(9);
        challenges.Sum(c => c.TestCases.Count).Should().Be(36);
        quizzes.Should().HaveCount(15);
        flashcards.Should().HaveCount(10);

        var executor = new CodeExecutionService();
        foreach (var challenge in challenges)
        {
            var eval = await executor.EvaluateChallengeAsync(challenge, challenge.SolutionCode!);
            eval.CompileError.Should().BeNullOrEmpty($"challenge '{challenge.Slug}' solution must compile");
            var failedDetail = string.Join(" | ", eval.Details.Where(d => !d.Passed).Select(d => $"#{d.TestIndex}: exp='{d.Expected}' act='{d.Actual}' err='{d.Error}'"));
            eval.AllPassed.Should().BeTrue($"challenge '{challenge.Slug}' failed: {failedDetail}");
        }
    }
}
