using FluentAssertions;
using NET_Tutos.Mobile.Core.Services;
using Xunit;

namespace NET_Tutos.Mobile.Tests;

public class MobileLocalizationTests
{
    [Fact]
    public void FormatLessonCount_SwitchesCorrectlyBetweenViAndEn()
    {
        MobileTextFormatter.FormatLessonCount(1, "vi").Should().Be("1 bài học");
        MobileTextFormatter.FormatLessonCount(6, "vi").Should().Be("6 bài học");
        MobileTextFormatter.FormatLessonCount(1, "en").Should().Be("1 lesson");
        MobileTextFormatter.FormatLessonCount(12, "en").Should().Be("12 lessons");
    }

    [Fact]
    public void FormatReadingMinutesAndBadges_SwitchCorrectly()
    {
        MobileTextFormatter.FormatReadingMinutes(9, "vi").Should().Be("9 phút đọc");
        MobileTextFormatter.FormatReadingMinutes(9, "en").Should().Be("9 min read");

        MobileTextFormatter.FormatCompletedBadge(true, "vi").Should().Be("✓ Đã học");
        MobileTextFormatter.FormatCompletedBadge(true, "en").Should().Be("✓ Completed");
        MobileTextFormatter.FormatCompletedBadge(false, "en").Should().BeEmpty();

        MobileTextFormatter.FormatExploreCta("vi").Should().Be("Khám phá →");
        MobileTextFormatter.FormatExploreCta("en").Should().Be("Explore →");
    }

    [Theory]
    [InlineData("Beginner", "vi", "Cơ bản")]
    [InlineData("Intermediate", "vi", "Trung cấp")]
    [InlineData("Advanced", "vi", "Nâng cao")]
    [InlineData("Beginner", "en", "Beginner")]
    [InlineData("Intermediate", "en", "Intermediate")]
    [InlineData("Advanced", "en", "Advanced")]
    public void FormatDifficulty_ReturnsExpectedLabel(string difficulty, string lang, string expected)
    {
        MobileTextFormatter.FormatDifficulty(difficulty, lang).Should().Be(expected);
    }

    [Fact]
    public void FormatBoxProgressDueAndRole_SwitchCorrectly()
    {
        MobileTextFormatter.FormatProgress(3, 10, "vi").Should().Be("3/10 bài (30%)");
        MobileTextFormatter.FormatProgress(3, 10, "en").Should().Be("3/10 lessons (30%)");

        MobileTextFormatter.FormatBoxLevel(1, "vi").Should().Be("Hộp 1 (Mới học)");
        MobileTextFormatter.FormatBoxLevel(5, "en").Should().Be("Box 5 (Mastered)");

        MobileTextFormatter.FormatDueStatus(true, null, "vi").Should().Be("Đến hạn ôn");
        MobileTextFormatter.FormatDueStatus(true, null, "en").Should().Be("Due for review");
        MobileTextFormatter.FormatDueStatus(false, null, "en").Should().Be("Scheduled");

        MobileTextFormatter.FormatRoleLabel(true, "vi").Should().Be("Bạn");
        MobileTextFormatter.FormatRoleLabel(true, "en").Should().Be("You");
        MobileTextFormatter.FormatRoleLabel(false, "en").Should().Be("Atus AI");
    }

    [Fact]
    public void NormalizeLanguage_DefaultsUnknownToVietnamese()
    {
        MobileTextFormatter.NormalizeLanguage("en").Should().Be("en");
        MobileTextFormatter.NormalizeLanguage("EN").Should().Be("en");
        MobileTextFormatter.NormalizeLanguage("vi").Should().Be("vi");
        MobileTextFormatter.NormalizeLanguage(null).Should().Be("vi");
        MobileTextFormatter.NormalizeLanguage("fr").Should().Be("vi");
    }
}
