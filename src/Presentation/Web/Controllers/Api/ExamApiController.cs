using Microsoft.AspNetCore.Mvc;
using NET_Tutos.Models.ViewModels;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/mobile/exams")]
[Produces("application/json")]
public class ExamApiController : ControllerBase
{
    private readonly IExamService _examService;
    private readonly IStreakService _streakService;
    private readonly IMobileAuthService _mobileAuthService;

    public ExamApiController(
        IExamService examService,
        IStreakService streakService,
        IMobileAuthService mobileAuthService)
    {
        _examService = examService;
        _streakService = streakService;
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
    public async Task<IActionResult> ListExams()
    {
        var userId = GetBearerUserId();
        var vm = await _examService.GetExamListAsync(userId);
        var isEn = Request.Headers.AcceptLanguage.ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase)
            || Request.Query["culture"].ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase);

        return Ok(new
        {
            availableExams = vm.AvailableExams.Select(e => new
            {
                e.CategoryId,
                title = e.GetTitle(isEn),
                description = e.GetDescription(isEn),
                e.BadgeColor,
                e.QuestionCount,
                e.DurationMinutes,
                e.PassingScorePercent,
                e.HasPassed,
                e.BestScore,
                certificateCode = e.Certificate?.CertificateCode
            }).ToList(),
            recentAttempts = vm.RecentAttempts.Select(a => new
            {
                a.Id,
                a.ExamTitle,
                a.ScorePercentage,
                a.TotalQuestions,
                a.CorrectAnswers,
                a.IsPassed,
                a.CompletedAt
            }).ToList()
        });
    }

    [HttpGet("take")]
    public async Task<IActionResult> StartExam([FromQuery] int? categoryId)
    {
        var userId = GetBearerUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Authentication required." });
        }

        var session = await _examService.StartExamSessionAsync(userId, categoryId);
        if (session == null || !session.Questions.Any())
        {
            return NotFound(new { message = "Not enough questions for this exam." });
        }

        var isEn = Request.Headers.AcceptLanguage.ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase)
            || Request.Query["culture"].ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase);

        return Ok(new
        {
            session.CategoryId,
            examTitle = session.GetTitle(isEn),
            rawExamTitle = session.ExamTitle,
            session.DurationMinutes,
            questions = session.Questions.Select(q => new
            {
                q.Id,
                question = q.GetQuestionText(isEn),
                optionA = q.GetOptionA(isEn),
                optionB = q.GetOptionB(isEn),
                optionC = q.GetOptionC(isEn),
                optionD = q.GetOptionD(isEn),
                q.CodeSnippet
            }).ToList()
        });
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitExam([FromBody] ExamSubmissionViewModel model)
    {
        var userId = GetBearerUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Authentication required." });
        }

        if (model == null || model.QuestionIds == null || model.QuestionIds.Count == 0)
        {
            return BadRequest(new { message = "Invalid exam submission." });
        }

        model.Answers ??= new();
        var hostUrl = $"{Request.Scheme}://{Request.Host}";
        var result = await _examService.EvaluateExamAsync(userId, model, hostUrl);

        if (result.IsPassed)
        {
            try
            {
                await _streakService.RecordLearningActivityStreakAsync(userId);
            }
            catch
            {
                // Non-fatal streak update.
            }
        }

        var isEn = Request.Headers.AcceptLanguage.ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase)
            || Request.Query["culture"].ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase);

        return Ok(new
        {
            result.AttemptId,
            examTitle = result.GetTitle(isEn),
            result.TotalQuestions,
            result.CorrectAnswers,
            result.ScorePercentage,
            result.IsPassed,
            result.DurationSeconds,
            certificateCode = result.Certificate?.CertificateCode,
            verifyUrl = result.Certificate != null ? $"{hostUrl}/verify-certificate/{result.Certificate.CertificateCode}" : null,
            pdfUrl = result.Certificate != null ? $"{hostUrl}/Certificate/DownloadPdf/{result.Certificate.CertificateCode}" : null,
            questionResults = result.QuestionResults.Select(q => new
            {
                q.Id,
                question = q.GetQuestionText(isEn),
                q.SelectedOption,
                q.CorrectOption,
                q.IsCorrect,
                explanation = q.GetExplanation(isEn)
            }).ToList()
        });
    }
}
