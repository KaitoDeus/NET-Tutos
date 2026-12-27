using Microsoft.AspNetCore.Mvc;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/projects")]
public sealed class ProjectsApiController : ControllerBase
{
    private readonly ICapstoneProjectService _projectService;
    private readonly IMobileAuthService _mobileAuthService;

    public ProjectsApiController(
        ICapstoneProjectService projectService,
        IMobileAuthService mobileAuthService)
    {
        _projectService = projectService;
        _mobileAuthService = mobileAuthService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProjects([FromQuery] int? categoryId = null, [FromQuery] DifficultyLevel? level = null)
    {
        bool isEn = HttpContext.IsEnglish();
        var userId = _mobileAuthService.GetBearerUserId(Request);
        var model = await _projectService.GetProjectsListAsync(categoryId, level, userId, isEn);

        return Ok(model.Projects.Select(p => new
        {
            p.Id,
            p.Title,
            p.Slug,
            p.ShortDescription,
            p.TechStack,
            level = p.Level.ToString(),
            p.EstimatedHours,
            p.RewardXp,
            p.CategoryId,
            p.CategoryName,
            p.CategoryBadgeColor,
            p.TotalSubmissions,
            userSubmissionStatus = p.UserSubmissionStatus?.ToString(),
            p.UserSubmissionScore
        }));
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetProjectDetails(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest();

        bool isEn = HttpContext.IsEnglish();
        var userId = _mobileAuthService.GetBearerUserId(Request);
        var canonicalSlug = LocalizationHelper.GetCanonicalSlug(slug);
        var model = await _projectService.GetProjectDetailsAsync(canonicalSlug, userId, isEn)
            ?? await _projectService.GetProjectDetailsAsync(slug, userId, isEn);

        if (model?.Project == null)
            return NotFound();

        return Ok(new
        {
            model.Project.Id,
            model.Project.Title,
            model.Project.Slug,
            model.Project.ShortDescription,
            fullContentMarkdown = model.Project.GetFullContentMarkdown(isEn),
            requirementsMarkdown = model.Project.GetRequirementsMarkdown(isEn),
            model.Project.TechStack,
            level = model.Project.Level.ToString(),
            model.Project.EstimatedHours,
            model.Project.RewardXp,
            categoryName = model.Project.Category?.GetTitle(isEn) ?? (isEn ? "General" : "Chung"),
            hasSubmitted = model.UserSubmission != null,
            userSubmissionStatus = model.UserSubmission?.Status.ToString(),
            userSubmissionScore = model.UserSubmission?.Score
        });
    }
}
