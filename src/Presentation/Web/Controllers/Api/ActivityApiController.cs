using Microsoft.AspNetCore.Mvc;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/activity")]
public sealed class ActivityApiController : ControllerBase
{
    private readonly IActivityFeedService _activityFeedService;

    public ActivityApiController(IActivityFeedService activityFeedService)
    {
        _activityFeedService = activityFeedService;
    }

    [HttpGet]
    public async Task<IActionResult> GetRecent([FromQuery] int limit = 20, [FromQuery] string? filter = null)
    {
        bool isEn = HttpContext.IsEnglish();
        var clampedLimit = Math.Clamp(limit, 1, 50);
        var model = await _activityFeedService.GetActivitiesPagedAsync(page: 1, pageSize: clampedLimit, filter);

        return Ok(model.Activities.Select(a => new
        {
            a.Id,
            type = a.Type.ToString(),
            userDisplayName = LocalizationHelper.GetDisplayName(a.UserDisplayName, isEn),
            title = a.GetActivityTitle(isEn),
            description = a.GetActivityDescription(isEn),
            a.TargetUrl,
            a.XpEarned,
            a.BadgeCode,
            timeAgo = a.GetActivityTimeAgo(isEn),
            a.CreatedAt,
            a.IconClass,
            a.TypeBadgeColor
        }));
    }
}
