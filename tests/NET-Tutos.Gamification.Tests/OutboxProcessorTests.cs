using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Gamification.Domain.Entities;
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

    private sealed class StubPublisher(Action<string> onPublish) : IOutboxMessagePublisher
    {
        public Task PublishAsync(string eventType, string payloadJson, CancellationToken cancellationToken = default)
        {
            onPublish(eventType);
            return Task.CompletedTask;
        }
    }
}
