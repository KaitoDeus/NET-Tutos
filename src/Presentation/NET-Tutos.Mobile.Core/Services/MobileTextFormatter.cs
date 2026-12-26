namespace NET_Tutos.Mobile.Core.Services;

/// <summary>
/// Pure localization formatting helpers shared by Mobile UI models and unit tests.
/// </summary>
public static class MobileTextFormatter
{
    public static bool IsEnglish(string? language) =>
        string.Equals(language?.Trim(), "en", StringComparison.OrdinalIgnoreCase);

    public static string NormalizeLanguage(string? language) =>
        IsEnglish(language) ? "en" : "vi";

    public static string T(string? language, string vi, string en) =>
        IsEnglish(language) ? en : vi;

    public static string FormatLessonCount(int count, string? language) =>
        IsEnglish(language)
            ? (count == 1 ? "1 lesson" : $"{count} lessons")
            : $"{count} bài học";

    public static string FormatReadingMinutes(int minutes, string? language) =>
        IsEnglish(language)
            ? $"{minutes} min read"
            : $"{minutes} phút đọc";

    public static string FormatCompletedBadge(bool isCompleted, string? language)
    {
        if (!isCompleted) return string.Empty;
        return IsEnglish(language) ? "✓ Completed" : "✓ Đã học";
    }

    public static string FormatExploreCta(string? language) =>
        IsEnglish(language) ? "Explore →" : "Khám phá →";

    public static string FormatDifficulty(string? difficulty, string? language)
    {
        var key = difficulty?.Trim().ToLowerInvariant() ?? "beginner";
        if (IsEnglish(language))
        {
            return key switch
            {
                "beginner" => "Beginner",
                "intermediate" => "Intermediate",
                "advanced" => "Advanced",
                _ => string.IsNullOrWhiteSpace(difficulty) ? "Beginner" : difficulty
            };
        }

        return key switch
        {
            "beginner" => "Cơ bản",
            "intermediate" => "Trung cấp",
            "advanced" => "Nâng cao",
            _ => string.IsNullOrWhiteSpace(difficulty) ? "Cơ bản" : difficulty
        };
    }

    public static string FormatProgress(int completed, int total, string? language)
    {
        var pct = total > 0 ? (int)Math.Round((double)completed / total * 100) : 0;
        return IsEnglish(language)
            ? $"{completed}/{total} lessons ({pct}%)"
            : $"{completed}/{total} bài ({pct}%)";
    }

    public static string FormatDueStatus(bool isDue, DateTime? nextReviewDate, string? language)
    {
        if (isDue)
        {
            return IsEnglish(language) ? "Due for review" : "Đến hạn ôn";
        }

        if (nextReviewDate.HasValue)
        {
            var dateStr = nextReviewDate.Value.ToLocalTime().ToString("dd/MM");
            return IsEnglish(language) ? $"Next: {dateStr}" : $"Ôn lại: {dateStr}";
        }

        return IsEnglish(language) ? "Scheduled" : "Đã lên lịch";
    }

    public static string FormatBoxLevel(int boxLevel, string? language)
    {
        if (IsEnglish(language))
        {
            return boxLevel switch
            {
                1 => "Box 1 (New)",
                2 => "Box 2 (3-day)",
                3 => "Box 3 (7-day)",
                4 => "Box 4 (16-day)",
                5 => "Box 5 (Mastered)",
                _ => $"Box {boxLevel}"
            };
        }

        return boxLevel switch
        {
            1 => "Hộp 1 (Mới học)",
            2 => "Hộp 2 (Ôn 3 ngày)",
            3 => "Hộp 3 (Ôn 7 ngày)",
            4 => "Hộp 4 (Ôn 16 ngày)",
            5 => "Hộp 5 (Thành thạo)",
            _ => $"Hộp {boxLevel}"
        };
    }

    public static string FormatRoleLabel(bool isUser, string? language)
    {
        if (!isUser) return "Atus AI";
        return IsEnglish(language) ? "You" : "Bạn";
    }
}
