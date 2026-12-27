using FluentAssertions;
using NET_Tutos.Gamification.Domain.Entities;
using NET_Tutos.Gamification.Domain.Events;
using NET_Tutos.Gamification.Domain.Exceptions;
using NET_Tutos.Gamification.Domain.ValueObjects;
using Xunit;

namespace NET_Tutos.Gamification.Tests;

public sealed class GamificationDomainBranchTests
{
    [Theory]
    [InlineData(-3, 0, false)]
    [InlineData(0, 0, false)]
    [InlineData(1, 1, false)]
    [InlineData(3, 3, true)]
    [InlineData(7, 7, true)]
    [InlineData(14, 14, true)]
    [InlineData(30, 30, true)]
    [InlineData(60, 60, true)]
    [InlineData(100, 100, true)]
    [InlineData(365, 365, true)]
    [InlineData(10, 10, false)]
    public void StreakCount_ClampsAndEvaluatesMilestones(int raw, int expected, bool isMilestone)
    {
        var count = new StreakCount(raw);
        count.Days.Should().Be(expected);
        count.IsMilestone().Should().Be(isMilestone);
        count.ToString().Should().Be($"{expected} Days");
        ((int)count).Should().Be(expected);
        ((StreakCount)expected).Should().Be(count);
        count.Equals(new StreakCount(expected)).Should().BeTrue();
        count.Equals((object?)null).Should().BeFalse();
        count!.Equals((object)"streak").Should().BeFalse();
        count!.GetHashCode().Should().Be(new StreakCount(expected).GetHashCode());
        (count == new StreakCount(expected)).Should().BeTrue();
        (count != new StreakCount(expected + 1)).Should().BeTrue();
    }

    [Fact]
    public void StreakCount_ZeroIncrementReset_WorkProperly()
    {
        StreakCount.Zero.Days.Should().Be(0);
        StreakCount.Zero.Increment().Days.Should().Be(1);
        new StreakCount(12).Reset().Days.Should().Be(1);
    }

    [Fact]
    public void XpValue_CoversArithmeticGuardsAndValueEquality()
    {
        var act = () => new XpValue(-1);
        act.Should().Throw<NegativeXpValueException>();

        var zero = XpValue.Zero;
        var a = XpValue.Create(25);
        var b = (XpValue)75;
        var sum = a + b;

        zero.Value.Should().Be(0);
        sum.Value.Should().Be(100);
        ((int)sum).Should().Be(100);
        sum.ToString().Should().Be("100 XP");
        sum.Equals(new XpValue(100)).Should().BeTrue();
        sum.Equals(a).Should().BeFalse();
        sum.Equals((object?)null).Should().BeFalse();
        sum!.GetHashCode().Should().Be(new XpValue(100).GetHashCode());
    }

    [Fact]
    public void DomainExceptionsEventsAndOutboxEntity_PreserveProperties()
    {
        var claimedAt = new DateTime(2026, 12, 28, 0, 0, 0, DateTimeKind.Utc);
        var ex = new StreakAlreadyClaimedException("u-1", claimedAt);
        ex.UserId.Should().Be("u-1");
        ex.ClaimedDate.Should().Be(claimedAt);
        ex.Message.Should().Contain("2026-12-28");

        var badgeEvt = new BadgeUnlockedDomainEvent("u-1", "streak-3", "Starter", claimedAt);
        badgeEvt.BadgeCode.Should().Be("streak-3");

        var streakEvt = new StreakMilestoneReachedDomainEvent("u-1", 7, claimedAt);
        streakEvt.StreakDays.Should().Be(7);

        var outbox = new OutboxMessage { EventType = "TestEvent", PayloadJson = "{}" };
        outbox.Id.Should().NotBe(Guid.Empty);
        outbox.RetryCount.Should().Be(0);
        outbox.ProcessedAtUtc.Should().BeNull();

        // Cover ValueObject null equality and operator branches.
        StreakCount? nullA = null;
        StreakCount? nullB = null;
        var active = new StreakCount(5);
        (nullA == nullB).Should().BeTrue();
        (nullA == active).Should().BeFalse();
        (active == nullA).Should().BeFalse();
        active.Equals((NET_Tutos.Gamification.Domain.Common.ValueObject?)null).Should().BeFalse();
    }
}
