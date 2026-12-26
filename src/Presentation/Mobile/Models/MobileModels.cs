using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics;
using NET_Tutos.Mobile.Core.Services;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.Models;

public class UserProfile
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public int TotalXp { get; set; }
    public int Level { get; set; } = 1;
    public int StreakDays { get; set; }
    public int CompletedLessonsCount { get; set; }
}

public partial class CategoryItem : ObservableObject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BadgeColor { get; set; } = "primary";
    public string IconClass { get; set; } = "bi-book";
    public int TutorialCount { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ChipBgColor))]
    [NotifyPropertyChangedFor(nameof(ChipBorderColor))]
    [NotifyPropertyChangedFor(nameof(ChipTextColor))]
    private bool isSelected;

    public string CategoryCode => Slug switch
    {
        var s when s.Contains("co-ban") || s.Contains("basic") => "C#",
        var s when s.Contains("oop") || s.Contains("nang-cao") => "OOP",
        var s when s.Contains("entity") || s.Contains("database") || s.Contains("ef") => "EF",
        var s when s.Contains("aspnet") || s.Contains("web") || s.Contains("api") => "API",
        _ => ".NET"
    };

    public string GradientStart => Slug switch
    {
        var s when s.Contains("co-ban") || s.Contains("basic") => "#0284C7", // Sky blue
        var s when s.Contains("oop") || s.Contains("nang-cao") => "#7C3AED", // Violet
        var s when s.Contains("entity") || s.Contains("database") || s.Contains("ef") => "#059669", // Emerald
        var s when s.Contains("aspnet") || s.Contains("web") || s.Contains("api") => "#E11D48", // Rose
        _ => "#4F46E5"
    };

    public string GradientEnd => Slug switch
    {
        var s when s.Contains("co-ban") || s.Contains("basic") => "#06B6D4",
        var s when s.Contains("oop") || s.Contains("nang-cao") => "#A855F7",
        var s when s.Contains("entity") || s.Contains("database") || s.Contains("ef") => "#10B981",
        var s when s.Contains("aspnet") || s.Contains("web") || s.Contains("api") => "#F97316",
        _ => "#818CF8"
    };

    public Color ChipBgColor => IsSelected ? Color.FromArgb("#4F46E5") : Color.FromArgb("#1E293B");
    public Color ChipBorderColor => IsSelected ? Color.FromArgb("#818CF8") : Color.FromArgb("#334155");
    public Color ChipTextColor => IsSelected ? Colors.White : Color.FromArgb("#CBD5E1");
    public Color IconBgColor => Color.FromArgb(GradientStart);
    public string LessonCountDisplay => MobileTextFormatter.FormatLessonCount(TutorialCount, MobileLocalizationService.CurrentLanguage);
}

public class TutorialSummary
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public int EstimatedReadingMinutes { get; set; }
    public string Difficulty { get; set; } = "Beginner";
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public int ViewCount { get; set; }
    public bool IsCompleted { get; set; }

    public string ReadingTimeDisplay => MobileTextFormatter.FormatReadingMinutes(EstimatedReadingMinutes, MobileLocalizationService.CurrentLanguage);
    public string StatusBadge => MobileTextFormatter.FormatCompletedBadge(IsCompleted, MobileLocalizationService.CurrentLanguage);
    public string CompletedBadgeText => MobileTextFormatter.FormatCompletedBadge(IsCompleted, MobileLocalizationService.CurrentLanguage);
    public string ExploreCtaText => MobileTextFormatter.FormatExploreCta(MobileLocalizationService.CurrentLanguage);
    public bool IsNotCompleted => !IsCompleted;

    // Localized difficulty label
    public string DifficultyText => MobileTextFormatter.FormatDifficulty(Difficulty, MobileLocalizationService.CurrentLanguage);

    public Color DifficultyColor => Difficulty?.ToLower() switch
    {
        "beginner" => Color.FromArgb("#34D399"),
        "intermediate" => Color.FromArgb("#FBBF24"),
        "advanced" => Color.FromArgb("#FB7185"),
        _ => Color.FromArgb("#38BDF8")
    };

    public Color DifficultyBgColor => Difficulty?.ToLower() switch
    {
        "beginner" => Color.FromArgb("#064E3B"),
        "intermediate" => Color.FromArgb("#451A03"),
        "advanced" => Color.FromArgb("#4C0519"),
        _ => Color.FromArgb("#082F49")
    };

    public Color DifficultyBorderColor => Difficulty?.ToLower() switch
    {
        "beginner" => Color.FromArgb("#059669"),
        "intermediate" => Color.FromArgb("#D97706"),
        "advanced" => Color.FromArgb("#BE123C"),
        _ => Color.FromArgb("#0284C7")
    };

    // Category Color
    public Color CategoryAccentColor => (CategoryId % 4) switch
    {
        1 => Color.FromArgb("#38BDF8"),
        2 => Color.FromArgb("#C084FC"),
        3 => Color.FromArgb("#34D399"),
        0 => Color.FromArgb("#FB923C"),
        _ => Color.FromArgb("#818CF8")
    };

    public Color CategoryBgColor => (CategoryId % 4) switch
    {
        1 => Color.FromArgb("#0C4A6E"),
        2 => Color.FromArgb("#3B0764"),
        3 => Color.FromArgb("#064E3B"),
        0 => Color.FromArgb("#431407"),
        _ => Color.FromArgb("#1E1B4B")
    };

    public Color CategoryBorderColor => (CategoryId % 4) switch
    {
        1 => Color.FromArgb("#0284C7"),
        2 => Color.FromArgb("#7C3AED"),
        3 => Color.FromArgb("#059669"),
        0 => Color.FromArgb("#EA580C"),
        _ => Color.FromArgb("#4F46E5")
    };
}

public class TutorialDetail
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string ContentMarkdown { get; set; } = string.Empty;
    public int EstimatedReadingMinutes { get; set; }
    public string Difficulty { get; set; } = "Beginner";
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<QuizItem> Quizzes { get; set; } = new();
    public TutorialSummary? PreviousTutorial { get; set; }
    public TutorialSummary? NextTutorial { get; set; }

    public string DifficultyText => MobileTextFormatter.FormatDifficulty(Difficulty, MobileLocalizationService.CurrentLanguage);

    public Color DifficultyColor => Difficulty?.ToLower() switch
    {
        "beginner" => Color.FromArgb("#34D399"),
        "intermediate" => Color.FromArgb("#FBBF24"),
        "advanced" => Color.FromArgb("#FB7185"),
        _ => Color.FromArgb("#38BDF8")
    };

    public Color DifficultyBgColor => Difficulty?.ToLower() switch
    {
        "beginner" => Color.FromArgb("#064E3B"),
        "intermediate" => Color.FromArgb("#451A03"),
        "advanced" => Color.FromArgb("#4C0519"),
        _ => Color.FromArgb("#082F49")
    };

    public Color CategoryAccentColor => (CategoryId % 4) switch
    {
        1 => Color.FromArgb("#38BDF8"),
        2 => Color.FromArgb("#C084FC"),
        3 => Color.FromArgb("#34D399"),
        0 => Color.FromArgb("#FB923C"),
        _ => Color.FromArgb("#818CF8")
    };

    public Color CategoryBgColor => (CategoryId % 4) switch
    {
        1 => Color.FromArgb("#0C4A6E"),
        2 => Color.FromArgb("#3B0764"),
        3 => Color.FromArgb("#064E3B"),
        0 => Color.FromArgb("#431407"),
        _ => Color.FromArgb("#1E1B4B")
    };
}

public partial class QuizItem : ObservableObject
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public string CorrectOption { get; set; } = "A";
    public string Explanation { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCorrect))]
    private string _selectedOption = string.Empty;

    [ObservableProperty]
    private bool _isAnswered;

    public bool IsCorrect => string.Equals(SelectedOption, CorrectOption, StringComparison.OrdinalIgnoreCase);

    [RelayCommand]
    private void SelectOption(string option)
    {
        if (string.IsNullOrWhiteSpace(option)) return;
        SelectedOption = option;
        IsAnswered = true;
    }
}

public class RoadmapModule
{
    public int ModuleNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TotalLessons { get; set; }
    public int CompletedLessons { get; set; }
    public List<TutorialSummary> Lessons { get; set; } = new();

    public double ProgressPercent => TotalLessons > 0 ? (double)CompletedLessons / TotalLessons : 0;
    public string ProgressText => MobileTextFormatter.FormatProgress(CompletedLessons, TotalLessons, MobileLocalizationService.CurrentLanguage);

    public Color ModuleAccentColor => (ModuleNumber % 4) switch
    {
        1 => Color.FromArgb("#38BDF8"),
        2 => Color.FromArgb("#A78BFA"),
        3 => Color.FromArgb("#34D399"),
        0 => Color.FromArgb("#FB923C"),
        _ => Color.FromArgb("#818CF8")
    };

    public Color ModuleBgColor => (ModuleNumber % 4) switch
    {
        1 => Color.FromArgb("#0C4A6E"),
        2 => Color.FromArgb("#3B0764"),
        3 => Color.FromArgb("#064E3B"),
        0 => Color.FromArgb("#431407"),
        _ => Color.FromArgb("#1E1B4B")
    };

    public string ModuleTag => $"M{ModuleNumber}";
}

public class AuthResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public UserProfile? User { get; set; }
}

public class CompleteLessonResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int XpEarned { get; set; }
    public int TotalXp { get; set; }
    public int StreakDays { get; set; }
}

public class StreakInfo
{
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public bool IsActiveToday { get; set; }
    public DateTime? LastActivityDate { get; set; }
    public List<bool> Last7DaysActive { get; set; } = new();
}

public partial class FlashcardItem : ObservableObject
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string TopicName { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string QuestionVi { get; set; } = string.Empty;
    public string QuestionEn { get; set; } = string.Empty;
    public string AnswerMarkdownVi { get; set; } = string.Empty;
    public string AnswerMarkdownEn { get; set; } = string.Empty;
    public string InterviewTipVi { get; set; } = string.Empty;
    public string InterviewTipEn { get; set; } = string.Empty;
    public int OrderIndex { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BoxLevelText))]
    [NotifyPropertyChangedFor(nameof(BoxBadgeBgColor))]
    [NotifyPropertyChangedFor(nameof(BoxBadgeTextColor))]
    private int boxLevel = 1;

    [ObservableProperty]
    private bool isMastered;

    [ObservableProperty]
    private int reviewCount;

    public DateTime? NextReviewDate { get; set; }

    [ObservableProperty]
    private bool isDue = true;

    public string DueStatusText => MobileTextFormatter.FormatDueStatus(IsDue, NextReviewDate, MobileLocalizationService.CurrentLanguage);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsQuestionSide))]
    private bool isAnswerRevealed;

    public bool IsQuestionSide => !IsAnswerRevealed;

    public string BoxLevelText => MobileTextFormatter.FormatBoxLevel(BoxLevel, MobileLocalizationService.CurrentLanguage);

    public Color BoxBadgeBgColor => BoxLevel switch
    {
        1 => Color.FromArgb("#450A0A"),
        2 => Color.FromArgb("#451A03"),
        3 => Color.FromArgb("#422006"),
        4 => Color.FromArgb("#064E3B"),
        5 => Color.FromArgb("#14532D"),
        _ => Color.FromArgb("#1E1B4B")
    };

    public Color BoxBadgeTextColor => BoxLevel switch
    {
        1 => Color.FromArgb("#FCA5A5"),
        2 => Color.FromArgb("#FDBA74"),
        3 => Color.FromArgb("#FCD34D"),
        4 => Color.FromArgb("#6EE7B7"),
        5 => Color.FromArgb("#86EFAC"),
        _ => Color.FromArgb("#A5B4FC")
    };

    public Color TopicAccentColor => Topic switch
    {
        "CSharpCore" => Color.FromArgb("#38BDF8"),
        "OopDesignPatterns" => Color.FromArgb("#A78BFA"),
        "AsyncConcurrency" => Color.FromArgb("#FBBF24"),
        "EfCoreDatabase" => Color.FromArgb("#34D399"),
        "AspNetCoreWebAPI" => Color.FromArgb("#FB7185"),
        "ArchitectureCloud" => Color.FromArgb("#818CF8"),
        _ => Color.FromArgb("#6366F1")
    };

    public Color TopicBgColor => Topic switch
    {
        "CSharpCore" => Color.FromArgb("#0C4A6E"),
        "OopDesignPatterns" => Color.FromArgb("#3B0764"),
        "AsyncConcurrency" => Color.FromArgb("#451A03"),
        "EfCoreDatabase" => Color.FromArgb("#064E3B"),
        "AspNetCoreWebAPI" => Color.FromArgb("#4C0519"),
        "ArchitectureCloud" => Color.FromArgb("#1E1B4B"),
        _ => Color.FromArgb("#1E1B4B")
    };

    public string DifficultyText => MobileTextFormatter.FormatDifficulty(Difficulty, MobileLocalizationService.CurrentLanguage);

    public Color DifficultyColor => Difficulty?.ToLower() switch
    {
        "beginner" => Color.FromArgb("#34D399"),
        "intermediate" => Color.FromArgb("#FBBF24"),
        "advanced" => Color.FromArgb("#FB7185"),
        _ => Color.FromArgb("#38BDF8")
    };

    public Color DifficultyBgColor => Difficulty?.ToLower() switch
    {
        "beginner" => Color.FromArgb("#064E3B"),
        "intermediate" => Color.FromArgb("#451A03"),
        "advanced" => Color.FromArgb("#4C0519"),
        _ => Color.FromArgb("#082F49")
    };
}

public partial class FlashcardTopicItem : ObservableObject
{
    public string Topic { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ColorClass { get; set; } = string.Empty;
    public int TotalCards { get; set; }
    public int MasteredCards { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ChipBgColor))]
    [NotifyPropertyChangedFor(nameof(ChipBorderColor))]
    [NotifyPropertyChangedFor(nameof(ChipTextColor))]
    private bool isSelected;

    public Color TopicColor => Color.FromArgb(!string.IsNullOrEmpty(ColorClass) ? ColorClass : "#6366F1");
    public Color ChipBgColor => IsSelected ? Color.FromArgb("#4F46E5") : Color.FromArgb("#1E293B");
    public Color ChipBorderColor => IsSelected ? Color.FromArgb("#818CF8") : Color.FromArgb("#334155");
    public Color ChipTextColor => IsSelected ? Colors.White : Color.FromArgb("#CBD5E1");
}

public class FlashcardReviewResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public int NewBoxLevel { get; set; }
    public int XpEarned { get; set; }
    public int TotalXp { get; set; }
    public int StreakDays { get; set; }
    public bool IsMastered { get; set; }
    public DateTime? NextReviewDate { get; set; }
    public bool QueuedOffline { get; set; }
}

public class AtusChatMessageItem : ObservableObject
{
    public string Role { get; set; } = "user";
    public bool IsUser => string.Equals(Role, "user", StringComparison.OrdinalIgnoreCase);
    public bool IsAssistant => !IsUser;

    private string content = string.Empty;
    public string Content
    {
        get => content;
        set => SetProperty(ref content, value);
    }

    private bool isStreaming;
    public bool IsStreaming
    {
        get => isStreaming;
        set => SetProperty(ref isStreaming, value);
    }

    public string RoleLabel => MobileTextFormatter.FormatRoleLabel(IsUser, MobileLocalizationService.CurrentLanguage);
    public Color BubbleBgColor => IsUser ? Color.FromArgb("#4F46E5") : Color.FromArgb("#1E293B");
    public Color BubbleTextColor => Colors.White;
}

public class SqlTableSchemaItem
{
    public string TableName { get; set; } = string.Empty;
    public List<string> Columns { get; set; } = new();

    public string ColumnsSummary => string.Join("  •  ", Columns);
}

public partial class SqlChallengeItem : ObservableObject
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string TitleVi { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string Difficulty { get; set; } = "Beginner";
    public string PromptVi { get; set; } = string.Empty;
    public string PromptEn { get; set; } = string.Empty;
    public string HintVi { get; set; } = string.Empty;
    public string HintEn { get; set; } = string.Empty;
    public string StarterQuery { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ChipBgColor))]
    [NotifyPropertyChangedFor(nameof(ChipBorderColor))]
    [NotifyPropertyChangedFor(nameof(ChipTextColor))]
    private bool isSelected;

    public string ChipLabel => $"#{Id}";
    public string DisplayTitle => MobileTextFormatter.T(MobileLocalizationService.CurrentLanguage, TitleVi, TitleEn);
    public string DisplayPrompt => MobileTextFormatter.T(MobileLocalizationService.CurrentLanguage, PromptVi, PromptEn);
    public string DisplayHint => MobileTextFormatter.T(MobileLocalizationService.CurrentLanguage, HintVi, HintEn);
    public string DifficultyText => MobileTextFormatter.FormatDifficulty(Difficulty, MobileLocalizationService.CurrentLanguage);

    public Color ChipBgColor => IsSelected ? Color.FromArgb("#4F46E5") : Color.FromArgb("#1E293B");
    public Color ChipBorderColor => IsSelected ? Color.FromArgb("#818CF8") : Color.FromArgb("#334155");
    public Color ChipTextColor => IsSelected ? Colors.White : Color.FromArgb("#CBD5E1");

    public Color DifficultyColor => Difficulty?.ToLowerInvariant() switch
    {
        "beginner" => Color.FromArgb("#34D399"),
        "intermediate" => Color.FromArgb("#FBBF24"),
        "advanced" => Color.FromArgb("#FB7185"),
        _ => Color.FromArgb("#38BDF8")
    };

    public Color DifficultyBgColor => Difficulty?.ToLowerInvariant() switch
    {
        "beginner" => Color.FromArgb("#064E3B"),
        "intermediate" => Color.FromArgb("#451A03"),
        "advanced" => Color.FromArgb("#4C0519"),
        _ => Color.FromArgb("#082F49")
    };

    public Color DifficultyBorderColor => Difficulty?.ToLowerInvariant() switch
    {
        "beginner" => Color.FromArgb("#059669"),
        "intermediate" => Color.FromArgb("#D97706"),
        "advanced" => Color.FromArgb("#BE123C"),
        _ => Color.FromArgb("#0284C7")
    };

    public void RefreshLocalizedProperties()
    {
        OnPropertyChanged(nameof(DisplayTitle));
        OnPropertyChanged(nameof(DisplayPrompt));
        OnPropertyChanged(nameof(DisplayHint));
        OnPropertyChanged(nameof(DifficultyText));
    }
}

public class SqlExecutionResult
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }
    public List<string> Columns { get; set; } = new();
    public List<List<string>> Rows { get; set; } = new();
    public int RowCount { get; set; }
    public bool Truncated { get; set; }
    public long ExecutionTimeMs { get; set; }
    public bool? ChallengePassed { get; set; }
    public string? ChallengeMessage { get; set; }
}
