using Microsoft.AspNetCore.Mvc;
using NET_Tutos.Models.ViewModels;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/leaderboard")]
[Produces("application/json")]
public class LeaderboardApiController : ControllerBase
{
    private readonly ILeaderboardService _leaderboardService;
    private readonly IMobileAuthService _mobileAuthService;

    public LeaderboardApiController(
        ILeaderboardService leaderboardService,
        IMobileAuthService mobileAuthService)
    {
        _leaderboardService = leaderboardService;
        _mobileAuthService = mobileAuthService;
    }

    [HttpGet]
    public async Task<IActionResult> GetLeaderboard([FromQuery] int limit = 50)
    {
        string? currentUserId = null;
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader.Substring("Bearer ".Length).Trim();
            var (isValid, userId) = _mobileAuthService.ValidateToken(token);
            if (isValid) currentUserId = userId;
        }

        var clampedLimit = Math.Clamp(limit, 1, 100);
        var result = await _leaderboardService.GetLeaderboardAsync(currentUserId, clampedLimit);

        // Redact email addresses from the public API payload while keeping MVC Razor views intact.
        return Ok(new
        {
            topUsers = result.TopUsers.Select(MapUser).ToList(),
            allBadges = result.AllBadges,
            currentUserRank = result.CurrentUserRank,
            currentUserItem = result.CurrentUserItem != null ? MapUser(result.CurrentUserItem) : null
        });
    }

    private static object MapUser(LeaderboardUserItem u) => new
    {
        u.Rank,
        u.UserId,
        u.FullName,
        u.AvatarUrl,
        u.ExperiencePoints,
        u.CompletedLessonsCount,
        u.CompletedChallengesCount,
        u.CertificatesCount,
        u.HelpfulCommentsCount,
        u.CurrentStreak,
        u.LongestStreak,
        u.Badges
    };
}
