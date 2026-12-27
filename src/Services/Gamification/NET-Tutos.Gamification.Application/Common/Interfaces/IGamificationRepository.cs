using NET_Tutos.Gamification.Domain.Entities;

namespace NET_Tutos.Gamification.Application.Common.Interfaces;

/// <summary>
/// Persistence port for Gamification aggregate operations, keeping the Application layer free of EF Core.
/// </summary>
public interface IGamificationRepository
{
    Task<UserStreak?> GetStreakByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    void AddStreak(UserStreak streak);
    void AddCheckIn(DailyCheckIn checkIn);

    Task<UserXpRecord?> GetXpRecordByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    void AddXpRecord(UserXpRecord record);
    Task<List<UserXpRecord>> GetTopXpRecordsAsync(int top, CancellationToken cancellationToken = default);
    Task<Dictionary<string, int>> GetStreakCountsByUserIdsAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken = default);

    Task<List<Badge>> GetAllBadgesAsync(CancellationToken cancellationToken = default);
    Task<Badge?> GetBadgeByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<List<UserBadge>> GetUserBadgesAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> HasUserBadgeAsync(string userId, int badgeId, CancellationToken cancellationToken = default);
    void AddUserBadge(UserBadge userBadge);
    void AddOutboxMessage(OutboxMessage message);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
