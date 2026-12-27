using Microsoft.AspNetCore.Mvc;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/cheatsheet")]
[Produces("application/json")]
public class CheatSheetApiController : ControllerBase
{
    private readonly ITutorialService _tutorialService;

    public CheatSheetApiController(ITutorialService tutorialService)
    {
        _tutorialService = tutorialService;
    }

    [HttpGet]
    public async Task<IActionResult> GetSnippets([FromQuery] string? category)
    {
        var snippets = await _tutorialService.GetCodeSnippetsAsync(category);
        var categories = snippets
            .Select(s => s.CategoryName)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        return Ok(new
        {
            categories,
            items = snippets.Select(s => new
            {
                s.Id,
                s.Title,
                category = s.CategoryName,
                s.Description,
                s.Code,
                s.Language
            }).ToList()
        });
    }
}
