using FluentAssertions;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NET_Tutos.BuildingBlocks.EventBus.Events;
using NET_Tutos.Gamification.Application.Services;
using NET_Tutos.Gamification.Domain.Entities;
using NET_Tutos.Gamification.Infrastructure.Consumers;
using NET_Tutos.Gamification.Infrastructure.Data;
using NET_Tutos.Gamification.Infrastructure.Persistence;
using Xunit;

namespace NET_Tutos.Gamification.Tests;

public sealed class OutboxProcessorTests
{
    private static GamificationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<GamificationDbContext>()
            .UseInMemoryDatabase($"OutboxTest_{Guid.NewGuid():N}")
            .Options;
        return new GamificationDbContext(opts);
    }

    [Fact]
    public async Task ProcessPendingBatchAsync_DispatchesMessagesAndMarksProcessedIdempotently()
    {
        using var db = CreateDb();
        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "StreakMilestoneReached",
            PayloadJson = GamificationOutboxProcessor.SerializePayload(new { userId = "u1", streak = 7 })
        });
        await db.SaveChangesAsync();

        var sent = new List<string>();
        var pub = new StubPublisher(type => sent.Add(type));

        var firstRun = await GamificationOutboxProcessor.ProcessPendingBatchAsync(db, pub);
        var secondRun = await GamificationOutboxProcessor.ProcessPendingBatchAsync(db, pub);

        firstRun.Should().Be(1);
        secondRun.Should().Be(0);
        sent.Should().ContainSingle().Which.Should().Be("StreakMilestoneReached");
        (await db.OutboxMessages.SingleAsync()).ProcessedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task ProcessPendingBatchAsync_TracksRetriesAndStopsAtMaxRetries()
    {
        using var db = CreateDb();
        var msg = new OutboxMessage
        {
            EventType = "ChallengeSolved",
            PayloadJson = "{}",
            RetryCount = GamificationOutboxProcessor.MaxRetries - 1
        };
        db.OutboxMessages.Add(msg);
        await db.SaveChangesAsync();

        var failing = new StubPublisher(_ => throw new InvalidOperationException("broker down"));

        var dispatched = await GamificationOutboxProcessor.ProcessPendingBatchAsync(db, failing);
        dispatched.Should().Be(0);

        var reloaded = await db.OutboxMessages.SingleAsync();
        reloaded.ProcessedAtUtc.Should().BeNull();
        reloaded.RetryCount.Should().Be(GamificationOutboxProcessor.MaxRetries);
        reloaded.LastError.Should().Contain("broker down");

        // Subsequent poll must skip messages exhausted past MaxRetries.
        var skipped = await GamificationOutboxProcessor.ProcessPendingBatchAsync(db, new StubPublisher(_ => { }));
        skipped.Should().Be(0);
    }

    [Fact]
    public async Task CheckInTodayAsync_OnThreeDayMilestone_EnqueuesXpStreakAndBadgeOutboxEvents()
    {
        using var db = CreateDb();
        db.Database.EnsureCreated();
        db.Streaks.Add(new UserStreak
        {
            UserId = "u-milestone",
            CurrentStreak = 2,
            LongestStreak = 2,
            LastCheckInDate = DateTime.UtcNow.Date.AddDays(-1)
        });
        await db.SaveChangesAsync();

        var service = new GamificationService(new EfGamificationRepository(db), NullLogger<GamificationService>.Instance);
        var result = await service.CheckInTodayAsync("u-milestone");

        result.IsSuccess.Should().BeTrue();
        result.CurrentStreak.Should().Be(3);

        var outboxTypes = await db.OutboxMessages
            .OrderBy(m => m.OccurredAtUtc)
            .Select(m => m.EventType)
            .ToListAsync();

        outboxTypes.Should().BeEquivalentTo([
            nameof(XpAwardedIntegrationEvent),
            nameof(StreakMilestoneReachedIntegrationEvent),
            nameof(BadgeUnlockedIntegrationEvent)
        ]);
    }

    [Fact]
    public async Task AwardXpAndChallengeConsumer_EnqueueTypedOutboxEvents()
    {
        using var db = CreateDb();
        db.Database.EnsureCreated();
        var service = new GamificationService(new EfGamificationRepository(db), NullLogger<GamificationService>.Instance);

        await service.AwardXpAsync("u-xp", 40, "Quiz Passed");

        var consumer = new ChallengeSolvedConsumer(service, db, NullLogger<ChallengeSolvedConsumer>.Instance);
        var consumeCtx = new Mock<ConsumeContext<ChallengeSolvedIntegrationEvent>>();
        consumeCtx.Setup(c => c.Message).Returns(new ChallengeSolvedIntegrationEvent("u-solver", 1, "Binary Search", 30, 80));
        await consumer.Consume(consumeCtx.Object);

        var eventTypes = await db.OutboxMessages.Select(m => m.EventType).ToListAsync();
        eventTypes.Should().Contain(nameof(XpAwardedIntegrationEvent));
        eventTypes.Should().Contain(nameof(BadgeUnlockedIntegrationEvent));
        eventTypes.Count(e => e == nameof(XpAwardedIntegrationEvent)).Should().Be(2);
    }

    [Fact]
    public async Task MassTransitOutboxMessagePublisher_DispatchesTypedEventsAndRejectsUnknownType()
    {
        var publishEndpoint = new Mock<IPublishEndpoint>();
        var publisher = new MassTransitOutboxMessagePublisher(
            publishEndpoint.Object,
            NullLogger<MassTransitOutboxMessagePublisher>.Instance);

        await publisher.PublishAsync(
            nameof(XpAwardedIntegrationEvent),
            GamificationOutboxProcessor.SerializePayload(new XpAwardedIntegrationEvent("u1", 20, 120, 2, "Test")));
        await publisher.PublishAsync(
            nameof(StreakMilestoneReachedIntegrationEvent),
            GamificationOutboxProcessor.SerializePayload(new StreakMilestoneReachedIntegrationEvent("u1", 7)));
        await publisher.PublishAsync(
            nameof(BadgeUnlockedIntegrationEvent),
            GamificationOutboxProcessor.SerializePayload(new BadgeUnlockedIntegrationEvent("u1", "streak-7", "Warrior")));

        publishEndpoint.Verify(
            p => p.Publish(It.IsAny<object>(), typeof(XpAwardedIntegrationEvent), It.IsAny<CancellationToken>()),
            Times.Once);
        publishEndpoint.Verify(
            p => p.Publish(It.IsAny<object>(), typeof(StreakMilestoneReachedIntegrationEvent), It.IsAny<CancellationToken>()),
            Times.Once);
        publishEndpoint.Verify(
            p => p.Publish(It.IsAny<object>(), typeof(BadgeUnlockedIntegrationEvent), It.IsAny<CancellationToken>()),
            Times.Once);

        var act = async () => await publisher.PublishAsync("UnknownLegacyEvent", "{}");
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*UnknownLegacyEvent*");
    }

    private sealed class StubPublisher(Action<string> onPublish) : IOutboxMessagePublisher
    {
        public Task PublishAsync(string eventType, string payloadJson, CancellationToken cancellationToken = default)
        {
            onPublish(eventType);
            return Task.CompletedTask;
        }
    }
}
