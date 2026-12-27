using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.DTOs.Mobile;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/mobile")]
public class MobileTutorialsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILearningProgressService _progressService;
    private readonly IMobileAuthService _mobileAuthService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStreakService _streakService;
    private readonly ICurriculumService _curriculumService;

    public MobileTutorialsController(
        AppDbContext context,
        ILearningProgressService progressService,
        IMobileAuthService mobileAuthService,
        UserManager<ApplicationUser> userManager,
        IStreakService streakService,
        ICurriculumService curriculumService)
    {
        _context = context;
        _progressService = progressService;
        _mobileAuthService = mobileAuthService;
        _userManager = userManager;
        _streakService = streakService;
        _curriculumService = curriculumService;
    }

    private string? GetCurrentUserId()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return null;

        var token = authHeader.Substring("Bearer ".Length).Trim();
        var (isValid, userId) = _mobileAuthService.ValidateToken(token);
        return isValid ? userId : null;
    }

    private bool IsEnglishRequest()
    {
        if (Request.Query.TryGetValue("culture", out var queryCulture))
        {
            var raw = queryCulture.ToString().Trim();
            if (raw.StartsWith("en", StringComparison.OrdinalIgnoreCase)) return true;
            if (raw.StartsWith("vi", StringComparison.OrdinalIgnoreCase)) return false;
        }

        var acceptLanguage = Request.Headers.AcceptLanguage.FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(acceptLanguage))
        {
            var primary = acceptLanguage.Split(',')[0].Split(';')[0].Trim();
            if (primary.StartsWith("en", StringComparison.OrdinalIgnoreCase)) return true;
        }

        return false;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var isEn = IsEnglishRequest();
        var rawCategories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.OrderIndex)
            .Select(c => new
            {
                Category = c,
                TutorialCount = c.Tutorials.Count
            })
            .ToListAsync();

        var categories = rawCategories
            .Select(x => new MobileCategoryDto
            {
                Id = x.Category.Id,
                Name = x.Category.GetTitle(isEn),
                Slug = x.Category.Slug,
                Description = isEn ? x.Category.GetDesc(true) : (x.Category.Description ?? string.Empty),
                BadgeColor = x.Category.BadgeColor ?? "primary",
                IconClass = x.Category.IconClass ?? "bi-book",
                TutorialCount = x.TutorialCount
            })
            .ToList();

        return Ok(categories);
    }

    [HttpGet("tutorials")]
    public async Task<IActionResult> GetTutorials(
        [FromQuery] string? category, 
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var isEn = IsEnglishRequest();
        var safePage = page < 1 ? 1 : page;
        var safePageSize = pageSize < 1 ? 50 : pageSize;

        var query = _context.Tutorials.AsNoTracking().Include(t => t.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            var canonicalCategory = LocalizationHelper.GetCanonicalSlug(category.Trim());
            query = query.Where(t => t.Category != null &&
                (t.Category.Slug == category || t.Category.Slug == canonicalCategory || t.Category.Name == category));
        }

        var hasSearch = !string.IsNullOrWhiteSpace(search);
        if (hasSearch && !isEn)
        {
            var s = search!.Trim().ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(s) || (t.Summary != null && t.Summary.ToLower().Contains(s)));
        }

        var userId = GetCurrentUserId();
        var completedIds = new HashSet<int>();
        if (!string.IsNullOrEmpty(userId))
        {
            completedIds = (await _context.UserLessonProgresses
                .Where(p => p.UserId == userId && p.IsCompleted)
                .Select(p => p.TutorialId)
                .ToListAsync())
                .ToHashSet();
        }

        List<Tutorial> entities;
        if (hasSearch && isEn)
        {
            var keyword = search!.Trim();
            var candidates = await query
                .OrderBy(t => t.OrderIndex)
                .ToListAsync();

            entities = candidates
                .Where(t =>
                    t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (t.Summary?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    t.GetTitle(true).Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.GetSummary(true).Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .ToList();
        }
        else
        {
            entities = await query
                .OrderBy(t => t.OrderIndex)
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .ToListAsync();
        }

        var tutorials = entities
            .Select(t => new MobileTutorialSummaryDto
            {
                Id = t.Id,
                Title = t.GetTitle(isEn),
                Slug = t.Slug,
                Summary = t.GetSummary(isEn),
                EstimatedReadingMinutes = t.EstimatedReadingMinutes,
                Difficulty = t.Difficulty.ToString(),
                CategoryId = t.CategoryId,
                CategoryName = t.Category != null ? t.Category.GetTitle(isEn) : string.Empty,
                OrderIndex = t.OrderIndex,
                ViewCount = t.ViewCount,
                IsCompleted = completedIds.Contains(t.Id)
            })
            .ToList();

        return Ok(tutorials);
    }

    [HttpGet("tutorials/{slug}")]
    public async Task<IActionResult> GetTutorialDetail(string slug)
    {
        var isEn = IsEnglishRequest();
        var canonicalSlug = LocalizationHelper.GetCanonicalSlug(slug);

        var tutorial = await _context.Tutorials
            .Include(t => t.Category)
            .Include(t => t.QuizQuestions)
            .FirstOrDefaultAsync(t => t.Slug == slug || t.Slug == canonicalSlug || t.Id.ToString() == slug);

        if (tutorial == null)
        {
            return NotFound(new { message = isEn ? "Tutorial not found." : "Không tìm thấy bài học." });
        }

        // Increase view count
        tutorial.ViewCount++;
        await _context.SaveChangesAsync();

        var userId = GetCurrentUserId();
        bool isCompleted = false;
        if (!string.IsNullOrEmpty(userId))
        {
            isCompleted = await _context.UserLessonProgresses
                .AnyAsync(p => p.UserId == userId && p.TutorialId == tutorial.Id && p.IsCompleted);
        }

        // Previous and Next tutorials in same category or sequence
        var prevEntity = await _context.Tutorials
            .AsNoTracking()
            .Where(t => t.CategoryId == tutorial.CategoryId && t.OrderIndex < tutorial.OrderIndex)
            .OrderByDescending(t => t.OrderIndex)
            .FirstOrDefaultAsync();

        var nextEntity = await _context.Tutorials
            .AsNoTracking()
            .Where(t => t.CategoryId == tutorial.CategoryId && t.OrderIndex > tutorial.OrderIndex)
            .OrderBy(t => t.OrderIndex)
            .FirstOrDefaultAsync();

        var prevTutorial = prevEntity == null ? null : new MobileTutorialSummaryDto
        {
            Id = prevEntity.Id,
            Title = prevEntity.GetTitle(isEn),
            Slug = prevEntity.Slug,
            Summary = prevEntity.GetSummary(isEn),
            EstimatedReadingMinutes = prevEntity.EstimatedReadingMinutes,
            Difficulty = prevEntity.Difficulty.ToString(),
            CategoryId = prevEntity.CategoryId,
            OrderIndex = prevEntity.OrderIndex
        };

        var nextTutorial = nextEntity == null ? null : new MobileTutorialSummaryDto
        {
            Id = nextEntity.Id,
            Title = nextEntity.GetTitle(isEn),
            Slug = nextEntity.Slug,
            Summary = nextEntity.GetSummary(isEn),
            EstimatedReadingMinutes = nextEntity.EstimatedReadingMinutes,
            Difficulty = nextEntity.Difficulty.ToString(),
            CategoryId = nextEntity.CategoryId,
            OrderIndex = nextEntity.OrderIndex
        };

        var detailDto = new MobileTutorialDetailDto
        {
            Id = tutorial.Id,
            Title = tutorial.GetTitle(isEn),
            Slug = tutorial.Slug,
            Summary = tutorial.GetSummary(isEn),
            ContentMarkdown = tutorial.GetContentMarkdown(isEn),
            EstimatedReadingMinutes = tutorial.EstimatedReadingMinutes,
            Difficulty = tutorial.Difficulty.ToString(),
            CategoryId = tutorial.CategoryId,
            CategoryName = tutorial.Category?.GetTitle(isEn) ?? string.Empty,
            CategorySlug = tutorial.Category?.Slug ?? string.Empty,
            IsCompleted = isCompleted,
            CreatedAt = tutorial.CreatedAt,
            PreviousTutorial = prevTutorial,
            NextTutorial = nextTutorial,
            Quizzes = tutorial.QuizQuestions.Select(q => new MobileQuizQuestionDto
            {
                Id = q.Id,
                QuestionText = q.GetQuestionText(isEn),
                OptionA = q.GetOptionA(isEn),
                OptionB = q.GetOptionB(isEn),
                OptionC = q.GetOptionC(isEn),
                OptionD = q.GetOptionD(isEn),
                CorrectOption = q.CorrectOption,
                Explanation = q.GetExplanation(isEn)
            }).ToList()
        };

        return Ok(detailDto);
    }

    [HttpPost("tutorials/complete")]
    public async Task<IActionResult> ToggleCompleteTutorial([FromBody] MobileCompleteTutorialRequest request)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new MobileCompleteTutorialResponse
            {
                IsSuccess = false,
                Message = "Vui lòng đăng nhập để lưu tiến độ hoàn thành."
            });
        }

        bool alreadyCompleted = await _progressService.IsLessonCompletedAsync(userId, request.TutorialId);
        if (!alreadyCompleted)
        {
            var access = await _progressService.CheckTutorialAccessAsync(userId, request.TutorialId, bypassLocks: false);
            if (access != null && !access.IsUnlocked)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new MobileCompleteTutorialResponse
                {
                    IsSuccess = false,
                    Message = $"Bài học đang bị khóa. Hãy hoàn thành {access.BlockingStageTitleVi ?? "giai đoạn trước"} (còn {access.BlockingRemainingLessons} bài) để mở khóa."
                });
            }
        }

        var isCompleted = await _progressService.ToggleLessonCompletedAsync(userId, request.TutorialId);
        var user = await _userManager.FindByIdAsync(userId);

        return Ok(new MobileCompleteTutorialResponse
        {
            IsSuccess = true,
            IsCompleted = isCompleted,
            Message = isCompleted 
                ? "Chúc mừng! Bạn đã hoàn thành bài học và nhận được +20 XP!" 
                : "Đã hủy đánh dấu hoàn thành bài học.",
            XpEarned = isCompleted ? 20 : 0,
            TotalXp = user?.ExperiencePoints ?? 0,
            StreakDays = user?.CurrentStreak ?? 0
        });
    }

    [HttpPost("tutorials/{tutorialId:int}/quiz/submit")]
    public async Task<IActionResult> SubmitTutorialQuiz(int tutorialId, [FromBody] MobileQuizSubmitRequest? request)
    {
        var isEn = IsEnglishRequest();
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new MobileQuizSubmitResponse
            {
                IsSuccess = false,
                Message = isEn
                    ? "Please sign in to submit quiz answers and earn XP."
                    : "Vui lòng đăng nhập để nộp bài quiz và nhận XP."
            });
        }

        var tutorial = await _context.Tutorials
            .Include(t => t.QuizQuestions)
            .FirstOrDefaultAsync(t => t.Id == tutorialId);

        if (tutorial == null)
        {
            return NotFound(new MobileQuizSubmitResponse
            {
                IsSuccess = false,
                Message = isEn ? "Tutorial not found." : "Không tìm thấy bài học."
            });
        }

        if (tutorial.QuizQuestions.Count == 0)
        {
            return BadRequest(new MobileQuizSubmitResponse
            {
                IsSuccess = false,
                Message = isEn ? "This lesson has no quiz questions." : "Bài học này chưa có câu hỏi quiz."
            });
        }

        var submittedMap = (request?.Answers ?? new List<MobileQuizAnswerItem>())
            .Where(a => a.QuestionId > 0)
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => (g.Last().SelectedOption ?? string.Empty).Trim().ToUpperInvariant());

        int score = 0;
        var results = new List<MobileQuizQuestionResultDto>();
        foreach (var q in tutorial.QuizQuestions.OrderBy(x => x.Id))
        {
            var selected = submittedMap.TryGetValue(q.Id, out var val) ? val : string.Empty;
            var expected = (q.CorrectOption ?? string.Empty).Trim().ToUpperInvariant();
            var isCorrect = !string.IsNullOrEmpty(selected) && string.Equals(selected, expected, StringComparison.OrdinalIgnoreCase);
            if (isCorrect) score++;

            results.Add(new MobileQuizQuestionResultDto
            {
                QuestionId = q.Id,
                IsCorrect = isCorrect,
                SelectedOption = selected,
                CorrectOption = expected,
                Explanation = q.GetExplanation(isEn)
            });
        }

        int total = results.Count;
        double scorePct = total > 0 ? Math.Round(score * 100.0 / total, 1) : 0;
        bool isPassed = scorePct >= 60.0;

        string attemptKey = $"MobileQuiz:{tutorial.Id}";
        bool alreadyRewarded = await _context.QuizAttempts
            .AnyAsync(a => a.UserId == userId && a.ExamTitle == attemptKey && a.IsPassed);

        int xpEarned = 0;
        var user = await _userManager.FindByIdAsync(userId);
        if (isPassed && !alreadyRewarded && user != null)
        {
            xpEarned = 10;
            user.ExperiencePoints += xpEarned;
            await _userManager.UpdateAsync(user);
            await _streakService.RecordLearningActivityStreakAsync(userId);
        }

        _context.QuizAttempts.Add(new QuizAttempt
        {
            UserId = userId,
            CategoryId = tutorial.CategoryId,
            ExamTitle = attemptKey,
            TotalQuestions = total,
            CorrectAnswers = score,
            ScorePercentage = scorePct,
            IsPassed = isPassed,
            DurationSeconds = 0,
            StartedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        var refreshedUser = await _userManager.FindByIdAsync(userId);
        string message = isPassed
            ? (xpEarned > 0
                ? (isEn ? $"Passed {score}/{total} ({scorePct:0.#}%) — +{xpEarned} XP awarded!" : $"Đạt {score}/{total} ({scorePct:0.#}%) — đã cộng +{xpEarned} XP!")
                : (isEn ? $"Passed {score}/{total} ({scorePct:0.#}%). XP was already claimed earlier." : $"Đạt {score}/{total} ({scorePct:0.#}%). XP quiz đã được nhận trước đó."))
            : (isEn ? $"Scored {score}/{total} ({scorePct:0.#}%). Reach 60% to earn +10 XP." : $"Đạt {score}/{total} ({scorePct:0.#}%). Cần đạt 60% để nhận +10 XP.");

        return Ok(new MobileQuizSubmitResponse
        {
            IsSuccess = true,
            Message = message,
            Score = score,
            TotalQuestions = total,
            ScorePercentage = scorePct,
            IsPassed = isPassed,
            AlreadyRewarded = alreadyRewarded,
            XpEarned = xpEarned,
            TotalXp = refreshedUser?.ExperiencePoints ?? user?.ExperiencePoints ?? 0,
            StreakDays = refreshedUser?.CurrentStreak ?? user?.CurrentStreak ?? 0,
            Results = results
        });
    }

    [HttpGet("roadmap")]
    public async Task<IActionResult> GetRoadmap()
    {
        var isEn = IsEnglishRequest();
        var userId = GetCurrentUserId();
        var completedSlugs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrEmpty(userId))
        {
            completedSlugs = (await _context.UserLessonProgresses
                .Where(p => p.UserId == userId && p.IsCompleted && p.Tutorial != null)
                .Select(p => p.Tutorial!.Slug)
                .ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        var curriculum = await _curriculumService.GetCurriculumOverviewAsync(null, null, null);
        var result = new List<MobileRoadmapModuleDto>();

        foreach (var mod in curriculum.Sections)
        {
            var lessons = mod.Lessons.Select(l => new MobileTutorialSummaryDto
            {
                Id = l.LessonNumber,
                Title = l.GetTitle(isEn),
                Slug = l.MatchingTutorialSlug ?? l.Slug,
                Summary = l.GetSummary(isEn),
                EstimatedReadingMinutes = l.EstimatedMinutes,
                Difficulty = l.Difficulty.ToString(),
                OrderIndex = l.LessonNumber,
                IsCompleted = (!string.IsNullOrEmpty(l.MatchingTutorialSlug) && completedSlugs.Contains(l.MatchingTutorialSlug)) ||
                              (!string.IsNullOrEmpty(l.Slug) && completedSlugs.Contains(l.Slug))
            }).ToList();

            result.Add(new MobileRoadmapModuleDto
            {
                ModuleNumber = mod.SectionNumber,
                Title = mod.GetTitle(isEn),
                Description = mod.GetDescription(isEn),
                TotalLessons = lessons.Count,
                CompletedLessons = lessons.Count(l => l.IsCompleted),
                Lessons = lessons
            });
        }

        return Ok(result);
    }

    [HttpGet("streak")]
    public async Task<IActionResult> GetStreak()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Vui lòng đăng nhập để xem thông tin streak." });
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var today = DateTime.UtcNow.Date;
        var last7Days = new List<bool>();

        var checkIns = await _context.DailyCheckIns
            .Where(c => c.UserId == userId && c.CheckInDate >= today.AddDays(-6))
            .Select(c => c.CheckInDate.Date)
            .ToListAsync();

        var checkInSet = checkIns.ToHashSet();

        for (int i = 6; i >= 0; i--)
        {
            var d = today.AddDays(-i);
            last7Days.Add(checkInSet.Contains(d));
        }

        var streakDto = new MobileStreakSummaryDto
        {
            CurrentStreak = user.CurrentStreak,
            LongestStreak = user.LongestStreak,
            IsActiveToday = user.LastCheckInDate.HasValue && user.LastCheckInDate.Value.Date == today,
            LastActivityDate = user.LastCheckInDate,
            Last7DaysActive = last7Days
        };

        return Ok(streakDto);
    }
}
