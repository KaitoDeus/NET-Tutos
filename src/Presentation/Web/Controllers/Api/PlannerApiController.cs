using Microsoft.AspNetCore.Mvc;
using NET_Tutos.Models.ViewModels;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/mobile/planner")]
[Produces("application/json")]
public class PlannerApiController : ControllerBase
{
    private readonly IStudyPlannerService _plannerService;
    private readonly IMobileAuthService _mobileAuthService;

    public PlannerApiController(
        IStudyPlannerService plannerService,
        IMobileAuthService mobileAuthService)
    {
        _plannerService = plannerService;
        _mobileAuthService = mobileAuthService;
    }

    private string? GetBearerUserId()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return null;
        var token = authHeader.Substring("Bearer ".Length).Trim();
        var (isValid, userId) = _mobileAuthService.ValidateToken(token);
        return isValid ? userId : null;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = GetBearerUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Authentication required." });
        }

        var model = await _plannerService.GetDashboardAsync(userId);
        return Ok(model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreatePlan([FromBody] CreateStudyPlanRequest request)
    {
        var userId = GetBearerUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Authentication required." });
        }

        if (request == null)
        {
            return BadRequest(new { message = "Invalid study plan request." });
        }

        await _plannerService.CreatePlanAsync(userId, request);
        var model = await _plannerService.GetDashboardAsync(userId);
        return Ok(model);
    }

    [HttpPost("items/{itemId:int}/toggle")]
    public async Task<IActionResult> ToggleItem(int itemId)
    {
        var userId = GetBearerUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Authentication required." });
        }

        var result = await _plannerService.ToggleItemCompletionAsync(userId, itemId);
        return Ok(result);
    }

    [HttpPost("reschedule")]
    public async Task<IActionResult> Reschedule()
    {
        var userId = GetBearerUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Authentication required." });
        }

        await _plannerService.ReschedulePlanAsync(userId);
        var model = await _plannerService.GetDashboardAsync(userId);
        return Ok(model);
    }

    [HttpPost("reset")]
    public async Task<IActionResult> Reset()
    {
        var userId = GetBearerUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Authentication required." });
        }

        await _plannerService.ResetPlanAsync(userId);
        return Ok(new { success = true });
    }
}
