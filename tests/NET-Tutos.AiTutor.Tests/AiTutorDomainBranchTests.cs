using FluentAssertions;
using NET_Tutos.AiTutor.Domain.Enums;
using NET_Tutos.AiTutor.Domain.Exceptions;
using NET_Tutos.AiTutor.Domain.Rules;
using NET_Tutos.AiTutor.Domain.ValueObjects;
using Xunit;

namespace NET_Tutos.AiTutor.Tests;

public sealed class AiTutorDomainBranchTests
{
    [Theory]
    [InlineData(-10, 1, false)]
    [InlineData(1, 1, false)]
    [InlineData(84, 84, false)]
    [InlineData(85, 85, true)]
    [InlineData(150, 100, true)]
    public void EfficiencyScore_ClampsAndEvaluatesOptimality(int raw, int expected, bool optimal)
    {
        var score = new EfficiencyScore(raw);
        score.Value.Should().Be(expected);
        score.IsOptimal.Should().Be(optimal);
        ((int)score).Should().Be(expected);
        score.Equals(new EfficiencyScore(expected)).Should().BeTrue();
        score.Equals(new EfficiencyScore(expected == 1 ? 2 : 1)).Should().BeFalse();
        score.Equals((object?)null).Should().BeFalse();
        score!.Equals((object)"not-a-score").Should().BeFalse();
        score!.GetHashCode().Should().Be(new EfficiencyScore(expected).GetHashCode());
        (score == new EfficiencyScore(expected)).Should().BeTrue();
        (score != new EfficiencyScore(expected)).Should().BeFalse();
    }

    [Theory]
    [InlineData(-1, 50, 50)]
    [InlineData(101, 50, 50)]
    [InlineData(50, -1, 50)]
    [InlineData(50, 101, 50)]
    [InlineData(50, 50, -1)]
    [InlineData(50, 50, 101)]
    public void InterviewRubricScore_ThrowsForOutOfRangeDimensions(int tech, int clarity, int depth)
    {
        var act = () => new InterviewRubricScore(tech, clarity, depth);
        act.Should().Throw<InvalidRubricScoreException>();
    }

    [Theory]
    [InlineData(90, 90, 90, InterviewReadinessTier.SeniorReady, "Senior")]
    [InlineData(75, 75, 75, InterviewReadinessTier.MiddleReady, "Middle")]
    [InlineData(55, 55, 55, InterviewReadinessTier.JuniorReady, "Junior")]
    [InlineData(30, 30, 30, InterviewReadinessTier.FoundationalStudyNeeded, "Fundamental")]
    public void InterviewRubricScore_MapsAllReadinessTiersAndRatings(int tech, int clarity, int depth, InterviewReadinessTier tier, string enFragment)
    {
        var rubric = new InterviewRubricScore(tech, clarity, depth);
        rubric.ReadinessTier.Should().Be(tier);
        rubric.GetPerformanceRating(isEnglish: true).Should().Contain(enFragment);
        rubric.GetPerformanceRating(isEnglish: false).Should().NotBeNullOrWhiteSpace();
        rubric.Equals(new InterviewRubricScore(tech, clarity, depth)).Should().BeTrue();
        rubric.Equals(null).Should().BeFalse();
    }

    [Theory]
    [InlineData("", ComplexityTier.Constant)]
    [InlineData("return a + b;", ComplexityTier.Constant)]
    [InlineData("for (int i = 0; i < n; i++) { sum += i; }", ComplexityTier.Linear)]
    [InlineData("var sorted = items.OrderBy(x => x).ToList();", ComplexityTier.LogLinear)]
    [InlineData("Array.Sort(arr);", ComplexityTier.LogLinear)]
    [InlineData("items.Sort((a, b) => a.CompareTo(b));", ComplexityTier.LogLinear)]
    [InlineData("for (int i = 0; i < n; i++) { for (int j = 0; j < n; j++) { c++; } }", ComplexityTier.Quadratic)]
    [InlineData("int Fib(int n) { return Fib(n - 1) + Fib(n - 2); }", ComplexityTier.Exponential)]
    public void AiAnalysisRules_DetectsAllComplexityTiers(string code, ComplexityTier expected)
    {
        AiAnalysisRules.DetectTimeComplexity(code).Should().Be(expected);
    }

    [Theory]
    [InlineData(ComplexityTier.Constant, "O(1)")]
    [InlineData(ComplexityTier.Logarithmic, "O(log N)")]
    [InlineData(ComplexityTier.Linear, "O(N)")]
    [InlineData(ComplexityTier.LogLinear, "O(N log N)")]
    [InlineData(ComplexityTier.Quadratic, "O(N²)")]
    [InlineData(ComplexityTier.Exponential, "O(2ⁿ)")]
    [InlineData((ComplexityTier)999, "O(N)")]
    public void AiAnalysisRules_FormatsAllBigONotations(ComplexityTier tier, string expectedFragment)
    {
        AiAnalysisRules.FormatBigONotation(tier).Should().Contain(expectedFragment);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("int x = 1;", false)]
    [InlineData("var d = new Dictionary<string, int>();", true)]
    [InlineData("var s = new HashSet<int>();", true)]
    [InlineData("var a = new int[10];", true)]
    [InlineData("var b = new string[4];", true)]
    [InlineData("var l = new List<int>();", true)]
    public void AiAnalysisRules_DetectsLinearSpaceAllocations(string code, bool expected)
    {
        AiAnalysisRules.HasLinearSpaceAllocation(code).Should().Be(expected);
    }

    [Fact]
    public void EmptySourceCodeException_CarriesDescriptiveMessage()
    {
        var ex = new EmptySourceCodeException();
        ex.Message.Should().Contain("null or whitespace");
    }
}
