namespace NET_Tutos.Gamification.Domain.Entities;

/// <summary>
/// Persists outbound integration events atomically alongside domain state changes
/// to support reliable at-least-once delivery via the Transactional Outbox pattern.
/// </summary>
public class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EventType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; set; }
    public int RetryCount { get; set; }
    public string? LastError { get; set; }
}
