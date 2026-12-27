using System.Text.Json;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NET_Tutos.BuildingBlocks.EventBus.Events;
using NET_Tutos.Gamification.Infrastructure.Data;

namespace NET_Tutos.Gamification.Infrastructure.Persistence;

public interface IOutboxMessagePublisher
{
    Task PublishAsync(string eventType, string payloadJson, CancellationToken cancellationToken = default);
}

public sealed class LoggingOutboxMessagePublisher : IOutboxMessagePublisher
{
    private readonly ILogger<LoggingOutboxMessagePublisher> _logger;

    public LoggingOutboxMessagePublisher(ILogger<LoggingOutboxMessagePublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(string eventType, string payloadJson, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Outbox dispatched event {EventType} ({Length} bytes).", eventType, payloadJson.Length);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Publishes persisted Outbox events as typed MassTransit integration events via IPublishEndpoint.
/// </summary>
public sealed class MassTransitOutboxMessagePublisher : IOutboxMessagePublisher
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<MassTransitOutboxMessagePublisher> _logger;

    public MassTransitOutboxMessagePublisher(
        IPublishEndpoint publishEndpoint,
        ILogger<MassTransitOutboxMessagePublisher> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task PublishAsync(string eventType, string payloadJson, CancellationToken cancellationToken = default)
    {
        object message = eventType switch
        {
            nameof(XpAwardedIntegrationEvent) =>
                JsonSerializer.Deserialize<XpAwardedIntegrationEvent>(payloadJson)
                ?? throw new InvalidOperationException($"Failed to deserialize {eventType} payload."),
            nameof(StreakMilestoneReachedIntegrationEvent) =>
                JsonSerializer.Deserialize<StreakMilestoneReachedIntegrationEvent>(payloadJson)
                ?? throw new InvalidOperationException($"Failed to deserialize {eventType} payload."),
            nameof(BadgeUnlockedIntegrationEvent) =>
                JsonSerializer.Deserialize<BadgeUnlockedIntegrationEvent>(payloadJson)
                ?? throw new InvalidOperationException($"Failed to deserialize {eventType} payload."),
            _ => throw new InvalidOperationException($"Unsupported outbox event type '{eventType}'.")
        };

        await _publishEndpoint.Publish(message, message.GetType(), cancellationToken);
        _logger.LogInformation("Outbox published {EventType} to MassTransit bus.", eventType);
    }
}

/// <summary>
/// Background worker draining pending Transactional Outbox messages with retry bounding.
/// </summary>
public sealed class GamificationOutboxProcessor : BackgroundService
{
    public const int MaxRetries = 5;
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(15);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<GamificationOutboxProcessor> _logger;

    public GamificationOutboxProcessor(
        IServiceScopeFactory scopeFactory,
        ILogger<GamificationOutboxProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public static async Task<int> ProcessPendingBatchAsync(
        GamificationDbContext dbContext,
        IOutboxMessagePublisher publisher,
        int batchSize = 20,
        CancellationToken cancellationToken = default)
    {
        var pending = await dbContext.OutboxMessages
            .Where(m => m.ProcessedAtUtc == null && m.RetryCount < MaxRetries)
            .OrderBy(m => m.OccurredAtUtc)
            .Take(Math.Clamp(batchSize, 1, 100))
            .ToListAsync(cancellationToken);

        int dispatched = 0;
        foreach (var msg in pending)
        {
            try
            {
                await publisher.PublishAsync(msg.EventType, msg.PayloadJson, cancellationToken);
                msg.ProcessedAtUtc = DateTime.UtcNow;
                msg.LastError = null;
                dispatched++;
            }
            catch (Exception ex)
            {
                msg.RetryCount++;
                msg.LastError = ex.Message.Length > 500 ? ex.Message[..500] : ex.Message;
            }
        }

        if (pending.Count > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return dispatched;
    }

    public static string SerializePayload<T>(T payload)
        => JsonSerializer.Serialize(payload);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<GamificationDbContext>();
                var publisher = scope.ServiceProvider.GetRequiredService<IOutboxMessagePublisher>();
                await ProcessPendingBatchAsync(db, publisher, cancellationToken: stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "Outbox poll cycle failed; retrying on next interval.");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }
    }
}
