using Microsoft.EntityFrameworkCore;
using NET_Tutos.Gamification.Application.Common.Interfaces;
using NET_Tutos.Gamification.Domain.Entities;
using NET_Tutos.Gamification.Infrastructure.Data;

namespace NET_Tutos.Gamification.Infrastructure.Persistence;

public sealed class EfGamificationRepository : IGamificationRepository
{
    private readonly GamificationDbContext _context;

    public EfGamificationRepository(GamificationDbContext context)
    {
        _context = context;
    }

    public Task<UserStreak?> GetStreakByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        => _context.Streaks.FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

    public void AddStreak(UserStreak streak)
        => _context.Streaks.Add(streak);

    public void AddCheckIn(DailyCheckIn checkIn)
        => _context.CheckIns.Add(checkIn);

    public Task<UserXpRecord?> GetXpRecordByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        => _context.XpRecords.FirstOrDefaultAsync(r => r.UserId == userId, cancellationToken);

    public void AddXpRecord(UserXpRecord record)
        => _context.XpRecords.Add(record);

    public Task<List<UserXpRecord>> GetTopXpRecordsAsync(int top, CancellationToken cancellationToken = default)
        => _context.XpRecords
            .AsNoTracking()
            .OrderByDescending(r => r.TotalXp)
            .Take(top)
            .ToListAsync(cancellationToken);

    public Task<Dictionary<string, int>> GetStreakCountsByUserIdsAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken = default)
        => _context.Streaks
            .AsNoTracking()
            .Where(s => userIds.Contains(s.UserId))
            .ToDictionaryAsync(s => s.UserId, s => s.CurrentStreak, cancellationToken);

    public Task<List<Badge>> GetAllBadgesAsync(CancellationToken cancellationToken = default)
        => _context.Badges.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Badge?> GetBadgeByCodeAsync(string code, CancellationToken cancellationToken = default)
        => _context.Badges.FirstOrDefaultAsync(b => b.Code == code, cancellationToken);

    public Task<List<UserBadge>> GetUserBadgesAsync(string userId, CancellationToken cancellationToken = default)
        => _context.UserBadges
            .AsNoTracking()
            .Where(ub => ub.UserId == userId)
            .ToListAsync(cancellationToken);

    public Task<bool> HasUserBadgeAsync(string userId, int badgeId, CancellationToken cancellationToken = default)
        => _context.UserBadges.AnyAsync(ub => ub.UserId == userId && ub.BadgeId == badgeId, cancellationToken);

    public void AddUserBadge(UserBadge userBadge)
        => _context.UserBadges.Add(userBadge);

    public void AddOutboxMessage(OutboxMessage message)
        => _context.OutboxMessages.Add(message);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
