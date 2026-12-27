using System.Text.Json;
using Microsoft.Extensions.Logging;
using NET_Tutos.BuildingBlocks.EventBus.Events;
using NET_Tutos.Gamification.Application.Common.Interfaces;
using NET_Tutos.Gamification.Application.Contracts;
using NET_Tutos.Gamification.Domain.Entities;

namespace NET_Tutos.Gamification.Application.Services;

public class GamificationService : IGamificationService
{
    private readonly IGamificationRepository _repository;
    private readonly ILogger<GamificationService> _logger;

    public GamificationService(IGamificationRepository repository, ILogger<GamificationService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<StreakDto> GetUserStreakAsync(string userId)
    {
        var streak = await _repository.GetStreakByUserIdAsync(userId);
        if (streak == null)
        {
            return new StreakDto
            {
                UserId = userId,
                CurrentStreak = 0,
                LongestStreak = 0,
                DaysToNextMilestone = 3,
                IsCheckedInToday = false
            };
        }

        var today = DateTime.UtcNow.Date;
        bool isCheckedInToday = streak.LastCheckInDate.HasValue && streak.LastCheckInDate.Value.Date == today;

        int daysToNext = CalculateDaysToNextMilestone(streak.CurrentStreak);

        return new StreakDto
        {
            UserId = userId,
            CurrentStreak = streak.CurrentStreak,
            LongestStreak = streak.LongestStreak,
            DaysToNextMilestone = daysToNext,
            IsCheckedInToday = isCheckedInToday,
            LastCheckInDate = streak.LastCheckInDate
        };
    }

    public async Task<CheckInResultDto> CheckInTodayAsync(string userId)
    {
        var today = DateTime.UtcNow.Date;
        var streak = await _repository.GetStreakByUserIdAsync(userId);

        if (streak == null)
        {
            streak = new UserStreak
            {
                UserId = userId,
                CurrentStreak = 1,
                LongestStreak = 1,
                LastCheckInDate = today,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _repository.AddStreak(streak);
        }
        else
        {
            if (streak.LastCheckInDate.HasValue && streak.LastCheckInDate.Value.Date == today)
            {
                return new CheckInResultDto
                {
                    IsSuccess = false,
                    Message = "Bạn đã điểm danh ngày hôm nay rồi. Hãy quay lại vào ngày mai!",
                    CurrentStreak = streak.CurrentStreak,
                    XpEarned = 0
                };
            }

            var yesterday = today.AddDays(-1);
            if (streak.LastCheckInDate.HasValue && streak.LastCheckInDate.Value.Date == yesterday)
            {
                streak.CurrentStreak += 1;
            }
            else
            {
                streak.CurrentStreak = 1;
            }

            if (streak.CurrentStreak > streak.LongestStreak)
            {
                streak.LongestStreak = streak.CurrentStreak;
            }

            streak.LastCheckInDate = today;
            streak.UpdatedAt = DateTime.UtcNow;
        }

        // Calculate XP earned: 10 base XP + streak bonus (min 40)
        int streakBonus = Math.Min(streak.CurrentStreak * 2, 40);
        int totalXpEarned = 10 + streakBonus;

        _repository.AddCheckIn(new DailyCheckIn
        {
            UserId = userId,
            CheckInDate = DateTime.UtcNow,
            XpEarned = totalXpEarned,
            StreakCountAtTime = streak.CurrentStreak
        });

        var progress = await AwardXpInternalAsync(userId, totalXpEarned);

        // Enqueue outbound integration events in the same database transaction.
        EnqueueOutboxEvent(new XpAwardedIntegrationEvent(
            userId,
            totalXpEarned,
            progress.TotalXp,
            progress.CurrentLevel,
            $"Daily Check-In (Streak {streak.CurrentStreak})"));

        if (streak.CurrentStreak is 3 or 7 or 14 or 30)
        {
            EnqueueOutboxEvent(new StreakMilestoneReachedIntegrationEvent(
                userId,
                streak.CurrentStreak));
        }

        // Check milestone badges
        var unlockedBadges = await CheckAndAwardMilestoneBadgesAsync(userId, streak.CurrentStreak);
        foreach (var badge in unlockedBadges)
        {
            EnqueueOutboxEvent(new BadgeUnlockedIntegrationEvent(
                userId,
                badge.Code,
                badge.Name));
        }

        await _repository.SaveChangesAsync();

        return new CheckInResultDto
        {
            IsSuccess = true,
            Message = $"Điểm danh thành công! Bạn nhận được +{totalXpEarned} XP (Chuỗi {streak.CurrentStreak} ngày).",
            CurrentStreak = streak.CurrentStreak,
            XpEarned = totalXpEarned,
            NewlyUnlockedBadges = unlockedBadges
        };
    }

    public async Task<UserProgressDto> AwardXpAsync(string userId, int xpAmount, string reason)
    {
        var progress = await AwardXpInternalAsync(userId, xpAmount);
        EnqueueOutboxEvent(new XpAwardedIntegrationEvent(
            userId,
            xpAmount,
            progress.TotalXp,
            progress.CurrentLevel,
            reason));
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Awarded {Amount} XP to User {UserId}. Reason: {Reason}", xpAmount, userId, reason);
        return progress;
    }

    private void EnqueueOutboxEvent<T>(T integrationEvent) where T : IntegrationEvent
    {
        _repository.AddOutboxMessage(new OutboxMessage
        {
            EventType = typeof(T).Name,
            PayloadJson = JsonSerializer.Serialize(integrationEvent),
            OccurredAtUtc = DateTime.UtcNow
        });
    }

    public async Task<List<BadgeDto>> GetBadgesAsync(string? userId = null)
    {
        var allBadges = await _repository.GetAllBadgesAsync();
        var userBadgeMap = new Dictionary<int, DateTime>();

        if (!string.IsNullOrEmpty(userId))
        {
            var userBadges = await _repository.GetUserBadgesAsync(userId);
            userBadgeMap = userBadges.ToDictionary(ub => ub.BadgeId, ub => ub.UnlockedAt);
        }

        return allBadges.Select(b => new BadgeDto
        {
            Id = b.Id,
            Code = b.Code,
            Name = b.Name,
            Description = b.Description,
            IconClass = b.IconClass,
            BadgeColor = b.BadgeColor,
            UnlockedAt = userBadgeMap.TryGetValue(b.Id, out var dt) ? dt : null
        }).ToList();
    }

    public async Task<List<LeaderboardEntryDto>> GetLeaderboardAsync(int top = 50)
    {
        var records = await _repository.GetTopXpRecordsAsync(top);
        var userIds = records.Select(r => r.UserId).ToList();
        var streaks = await _repository.GetStreakCountsByUserIdsAsync(userIds);

        int rank = 1;
        return records.Select(r => new LeaderboardEntryDto
        {
            Rank = rank++,
            UserId = r.UserId,
            TotalXp = r.TotalXp,
            CurrentLevel = r.CurrentLevel,
            CurrentStreak = streaks.TryGetValue(r.UserId, out var cur) ? cur : 0
        }).ToList();
    }

    private async Task<UserProgressDto> AwardXpInternalAsync(string userId, int xpAmount)
    {
        var record = await _repository.GetXpRecordByUserIdAsync(userId);
        if (record == null)
        {
            record = new UserXpRecord
            {
                UserId = userId,
                TotalXp = 0,
                CurrentLevel = 1,
                LastUpdated = DateTime.UtcNow
            };
            _repository.AddXpRecord(record);
        }

        record.TotalXp += xpAmount;
        record.CurrentLevel = (record.TotalXp / 100) + 1;
        record.LastUpdated = DateTime.UtcNow;

        int currentLevelFloorXp = (record.CurrentLevel - 1) * 100;
        int nextLevelXp = record.CurrentLevel * 100;
        int xpInCurrentLevel = record.TotalXp - currentLevelFloorXp;
        double progressPercent = Math.Clamp((double)xpInCurrentLevel / 100 * 100.0, 0, 100);

        return new UserProgressDto
        {
            UserId = userId,
            TotalXp = record.TotalXp,
            CurrentLevel = record.CurrentLevel,
            ProgressToNextLevelPercent = progressPercent,
            XpForNextLevel = nextLevelXp
        };
    }

    private async Task<List<BadgeDto>> CheckAndAwardMilestoneBadgesAsync(string userId, int streakDays)
    {
        var newlyUnlocked = new List<BadgeDto>();
        string? targetBadgeCode = streakDays switch
        {
            >= 30 => "streak-30",
            >= 14 => "streak-14",
            >= 7 => "streak-7",
            >= 3 => "streak-3",
            _ => null
        };

        if (targetBadgeCode == null) return newlyUnlocked;

        var badge = await _repository.GetBadgeByCodeAsync(targetBadgeCode);
        if (badge == null) return newlyUnlocked;

        bool alreadyHas = await _repository.HasUserBadgeAsync(userId, badge.Id);
        if (!alreadyHas)
        {
            _repository.AddUserBadge(new UserBadge
            {
                UserId = userId,
                BadgeId = badge.Id,
                UnlockedAt = DateTime.UtcNow
            });

            newlyUnlocked.Add(new BadgeDto
            {
                Id = badge.Id,
                Code = badge.Code,
                Name = badge.Name,
                Description = badge.Description,
                IconClass = badge.IconClass,
                BadgeColor = badge.BadgeColor,
                UnlockedAt = DateTime.UtcNow
            });
        }

        return newlyUnlocked;
    }

    private static int CalculateDaysToNextMilestone(int streak)
    {
        return streak switch
        {
            < 3 => 3 - streak,
            < 7 => 7 - streak,
            < 14 => 14 - streak,
            < 30 => 30 - streak,
            _ => 0
        };
    }
}
