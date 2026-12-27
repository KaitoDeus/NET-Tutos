using FluentAssertions;
using NET_Tutos.CodeRunner.Domain.Exceptions;
using NET_Tutos.CodeRunner.Domain.Rules;
using NET_Tutos.CodeRunner.Domain.ValueObjects;
using Xunit;

namespace NET_Tutos.CodeRunner.Tests;

public sealed class CodeRunnerDomainBranchTests
{
    [Theory]
    [InlineData(null, "", 0)]
    [InlineData("   ", "   ", 0)]
    [InlineData("line1\nline2", "line1\nline2", 2)]
    [InlineData("a\r\nb\rc", "a\r\nb\rc", 3)]
    public void SourceCode_NormalizesNullAndCountsLines(string? raw, string expectedCode, int expectedLines)
    {
        var sc = SourceCode.Create(raw);
        sc.Code.Should().Be(expectedCode);
        sc.LineCount.Should().Be(expectedLines);
        sc.ToString().Should().Be(expectedCode);
        ((string)sc).Should().Be(expectedCode);
        ((SourceCode)expectedCode).Should().Be(sc);
        sc.Equals((object?)null).Should().BeFalse();
        sc!.Equals((object)42).Should().BeFalse();
        sc!.GetHashCode().Should().Be(new SourceCode(expectedCode).GetHashCode());
        (sc == new SourceCode(expectedCode)).Should().BeTrue();
        (sc != new SourceCode("other")).Should().BeTrue();
    }

    [Fact]
    public void SourceCode_ValidateConstraints_PassesSafeAndThrowsOnForbidden()
    {
        var safe = new SourceCode("Console.WriteLine(42);");
        safe.Invoking(s => s.ValidateConstraints()).Should().NotThrow();

        var dangerous = new SourceCode("system.io.file.ReadAllText(\"x\");");
        dangerous.Invoking(s => s.ValidateConstraints())
            .Should().Throw<ForbiddenSyntaxException>();
    }

    [Theory]
    [InlineData(10, 500)]
    [InlineData(5_000, 5_000)]
    [InlineData(99_000, 30_000)]
    public void ExecutionTimeout_ClampsAndConvertsToTimeSpan(int requestedMs, int expectedMs)
    {
        var timeout = new ExecutionTimeout(requestedMs);
        timeout.Duration.Should().Be(TimeSpan.FromMilliseconds(expectedMs));
        ((TimeSpan)timeout).Should().Be(TimeSpan.FromMilliseconds(expectedMs));
        timeout.ToString().Should().EndWith("s");
        timeout.Equals(new ExecutionTimeout(expectedMs)).Should().BeTrue();
        timeout.Equals((object?)null).Should().BeFalse();
        timeout!.GetHashCode().Should().Be(new ExecutionTimeout(expectedMs).GetHashCode());
    }

    [Fact]
    public void ExecutionTimeout_DefaultAndFromSeconds_ReturnExpectedDurations()
    {
        ExecutionTimeout.Default.Duration.Should().Be(TimeSpan.FromSeconds(5));
        ExecutionTimeout.FromSeconds(10).Duration.Should().Be(TimeSpan.FromSeconds(10));
    }

    [Theory]
    [InlineData(0, ExecutionConstraints.DefaultTimeoutMs)]
    [InlineData(-5, ExecutionConstraints.DefaultTimeoutMs)]
    [InlineData(50, ExecutionConstraints.MinTimeoutMs)]
    [InlineData(3_000, 3_000)]
    [InlineData(50_000, ExecutionConstraints.MaxTimeoutMs)]
    public void ExecutionConstraints_ClampTimeoutMs_CoversAllBounds(int requested, int expected)
    {
        ExecutionConstraints.ClampTimeoutMs(requested).Should().Be(expected);
    }

    [Fact]
    public void ExecutionConstraints_AndTimeoutException_WorkAsExpected()
    {
        ExecutionConstraints.ContainsForbiddenKeyword("Console.WriteLine(1);", out var none).Should().BeFalse();
        none.Should().BeNull();

        ExecutionConstraints.ContainsForbiddenKeyword("dllimport(\"kernel32\")", out var hit).Should().BeTrue();
        hit.Should().Be("DllImport");

        var ex = new ExecutionTimeoutException(TimeSpan.FromSeconds(3.5));
        ex.Limit.Should().Be(TimeSpan.FromSeconds(3.5));
        ex.Message.Should().Contain($"{3.5:F1}");

        // Cover ValueObject null equality and operator branches.
        SourceCode? nullA = null;
        SourceCode? nullB = null;
        var sample = new SourceCode("x");
        (nullA == nullB).Should().BeTrue();
        (nullA == sample).Should().BeFalse();
        (sample == nullA).Should().BeFalse();
        (sample != nullA).Should().BeTrue();
        sample.Equals((NET_Tutos.CodeRunner.Domain.Common.ValueObject?)null).Should().BeFalse();

        var forbiddenEx = new ForbiddenSyntaxException("System.IO.File");
        forbiddenEx.ForbiddenKeyword.Should().Be("System.IO.File");
        forbiddenEx.Message.Should().Contain("System.IO.File");
    }
}
