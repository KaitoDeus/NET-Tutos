using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.Entities;
using NET_Tutos.Models.ViewModels;
using NET_Tutos.Services;
using Microsoft.AspNetCore.Mvc;

namespace NET_Tutos.Controllers;

public class QuizController : Controller
{
    private readonly ITutorialService _tutorialService;
    private readonly AppDbContext _context;

    public QuizController(ITutorialService tutorialService, AppDbContext context)
    {
        _tutorialService = tutorialService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _tutorialService.GetCategoriesWithTutorialsAsync();
        return View(categories);
    }

    public async Task<IActionResult> Take(int? tutorialId, DifficultyLevel? level)
    {
        List<QuizQuestion> questions;
        string topic = "Trắc nghiệm tổng hợp .NET";

        if (tutorialId.HasValue)
        {
            var tutorial = await _tutorialService.GetTutorialByIdAsync(tutorialId.Value);
            if (tutorial != null)
            {
                topic = tutorial.Title;
                questions = tutorial.QuizQuestions.ToList();
            }
            else
            {
                questions = await _tutorialService.GetRandomQuizQuestionsAsync(5, level);
            }
        }
        else
        {
            questions = await _tutorialService.GetRandomQuizQuestionsAsync(5, level);
            if (level.HasValue)
            {
                topic = level.Value switch
                {
                    DifficultyLevel.Beginner => "Trắc nghiệm .NET Cơ bản",
                    DifficultyLevel.Intermediate => "Trắc nghiệm .NET Trung cấp & OOP",
                    DifficultyLevel.Advanced => "Trắc nghiệm .NET Nâng cao & Web",
                    _ => topic
                };
            }
        }

        var viewModel = new QuizSubmissionViewModel
        {
            TutorialId = tutorialId,
            TopicTitle = topic,
            Questions = questions.Select(q => new QuizItemViewModel
            {
                QuestionId = q.Id,
                Question = q.Question,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(QuizSubmissionViewModel model)
    {
        int score = 0;
        var gradedQuestions = new List<QuizItemViewModel>();

        if (model.Questions != null && model.Questions.Count > 0)
        {
            var questionIds = model.Questions.Select(q => q.QuestionId).Distinct().ToList();
            var dbQuestions = await _context.QuizQuestions
                .AsNoTracking()
                .Where(q => questionIds.Contains(q.Id))
                .ToDictionaryAsync(q => q.Id);

            foreach (var submitted in model.Questions)
            {
                if (!dbQuestions.TryGetValue(submitted.QuestionId, out var dbQ))
                {
                    continue;
                }

                var isCorrect = !string.IsNullOrWhiteSpace(submitted.SelectedOption) &&
                                string.Equals(submitted.SelectedOption.Trim(), dbQ.CorrectOption?.Trim(), StringComparison.OrdinalIgnoreCase);
                if (isCorrect)
                {
                    score++;
                }

                gradedQuestions.Add(new QuizItemViewModel
                {
                    QuestionId = dbQ.Id,
                    Question = dbQ.Question,
                    OptionA = dbQ.OptionA,
                    OptionB = dbQ.OptionB,
                    OptionC = dbQ.OptionC,
                    OptionD = dbQ.OptionD,
                    SelectedOption = submitted.SelectedOption ?? string.Empty,
                    CorrectOption = dbQ.CorrectOption ?? string.Empty,
                    Explanation = dbQ.Explanation ?? string.Empty
                });
            }
        }

        model.Questions = gradedQuestions;
        model.Score = score;
        model.TotalQuestions = gradedQuestions.Count;
        model.IsSubmitted = true;

        return View("Take", model);
    }
}

