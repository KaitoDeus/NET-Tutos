using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    private readonly IApiService _apiService;

    private bool IsEnglish => MobileLocalizationService.IsCurrentEnglish;

    [ObservableProperty]
    private UserProfile? user;

    [ObservableProperty]
    private StreakInfo? streak;

    [ObservableProperty]
    private string greetingText = "Chào mừng bạn!";

    [ObservableProperty]
    private string streakBadgeText = "0 ngày";

    [ObservableProperty]
    private string streakStatusText = "Đăng nhập để theo dõi chuỗi học tập (Streak)";

    [ObservableProperty]
    private bool isStreakActiveToday;

    [ObservableProperty]
    private bool hasConnectionError;

    [ObservableProperty]
    private bool isUsingOfflineCache;

    [ObservableProperty]
    private string connectionErrorMessage = string.Empty;

    [ObservableProperty]
    private bool showEmptyState;

    [ObservableProperty]
    private string settingsButtonText = "Cài đặt";

    [ObservableProperty]
    private string heroSubtitleText = "Lộ trình học tập .NET 10 chuẩn mực & thực chiến";

    [ObservableProperty]
    private string xpLabelText = "ĐIỂM XP";

    [ObservableProperty]
    private string levelLabelText = "CẤP ĐỘ";

    [ObservableProperty]
    private string completedLabelText = "ĐÃ HỌC";

    [ObservableProperty]
    private string flashcardsTitleText = "Thẻ Ôn Tập Phỏng Vấn";

    [ObservableProperty]
    private string flashcardsBadgeText = "MỚI";

    [ObservableProperty]
    private string flashcardsDescText = "Ôn 50+ câu hỏi phỏng vấn C# & .NET theo phương pháp Spaced Repetition";

    [ObservableProperty]
    private string flashcardsCtaText = "Luyện ngay →";

    [ObservableProperty]
    private string atusDescText = "Chat SSE thời gian thực & giải đáp C#/.NET 10";

    [ObservableProperty]
    private string voiceTitleText = "Luyện Nói Voice AI";

    [ObservableProperty]
    private string voiceDescText = "Speech-to-Text & Neural TTS song ngữ VI/EN";

    [ObservableProperty]
    private string sqlSandboxTitleText = "SQL Sandbox";

    [ObservableProperty]
    private string sqlSandboxDescText = "Thực hành SQLite an toàn & 12 thử thách truy vấn";

    [ObservableProperty]
    private string sqlSandboxCtaText = "Mở ngay →";

    [ObservableProperty]
    private string categoriesSectionTitle = "Chuyên Đề Lập Trình";

    [ObservableProperty]
    private string seeAllText = "Xem tất cả →";

    [ObservableProperty]
    private string recentTutorialsTitle = "Bài Học Mới Nhất";

    [ObservableProperty]
    private string retryButtonText = "Thử lại";

    [ObservableProperty]
    private string emptyTutorialsText = "Chưa có bài học khả dụng. Vui lòng kết nối máy chủ và bấm Thử lại.";

    public ObservableCollection<CategoryItem> Categories { get; } = new();
    public ObservableCollection<TutorialSummary> RecentTutorials { get; } = new();

    public HomeViewModel(IApiService apiService)
    {
        _apiService = apiService;
        ApplyLocalizedLabels();
        UpdateGreetingAndStreak();

        var weakSelf = new WeakReference<HomeViewModel>(this);
        MobileLocalizationService.Shared.LanguageChanged += (_, _) =>
        {
            if (weakSelf.TryGetTarget(out var vm))
            {
                MainThread.BeginInvokeOnMainThread(vm.OnLanguageChanged);
            }
        };
    }

    private void OnLanguageChanged()
    {
        ApplyLocalizedLabels();
        UpdateGreetingAndStreak();
        RefreshLocalizedCollections();
    }

    private void RefreshLocalizedCollections()
    {
        var categorySnapshot = Categories.ToList();
        Categories.Clear();
        foreach (var cat in categorySnapshot)
        {
            Categories.Add(cat);
        }

        var tutorialSnapshot = RecentTutorials.ToList();
        RecentTutorials.Clear();
        foreach (var tut in tutorialSnapshot)
        {
            RecentTutorials.Add(tut);
        }
    }

    private void ApplyLocalizedLabels()
    {
        var en = IsEnglish;
        Title = en ? "Home" : "Trang chủ";
        SettingsButtonText = en ? "Settings" : "Cài đặt";
        HeroSubtitleText = en
            ? "Practical .NET 10 learning roadmap & hands-on mastery"
            : "Lộ trình học tập .NET 10 chuẩn mực & thực chiến";
        XpLabelText = en ? "XP POINTS" : "ĐIỂM XP";
        LevelLabelText = en ? "LEVEL" : "CẤP ĐỘ";
        CompletedLabelText = en ? "COMPLETED" : "ĐÃ HỌC";
        FlashcardsTitleText = en ? "Interview Flashcards" : "Thẻ Ôn Tập Phỏng Vấn";
        FlashcardsBadgeText = en ? "NEW" : "MỚI";
        FlashcardsDescText = en
            ? "Practice 50+ C# & .NET interview questions with Spaced Repetition"
            : "Ôn 50+ câu hỏi phỏng vấn C# & .NET theo phương pháp Spaced Repetition";
        FlashcardsCtaText = en ? "Practice →" : "Luyện ngay →";
        AtusDescText = en
            ? "Real-time SSE chat & C#/.NET 10 Q&A"
            : "Chat SSE thời gian thực & giải đáp C#/.NET 10";
        VoiceTitleText = en ? "Voice AI Practice" : "Luyện Nói Voice AI";
        VoiceDescText = en
            ? "Bilingual VI/EN Speech-to-Text & Neural TTS"
            : "Speech-to-Text & Neural TTS song ngữ VI/EN";
        SqlSandboxTitleText = "SQL Sandbox";
        SqlSandboxDescText = en
            ? "Hands-on read-only SQLite & 12 query challenges"
            : "Thực hành SQLite an toàn & 12 thử thách truy vấn";
        SqlSandboxCtaText = en ? "Open →" : "Mở ngay →";
        CategoriesSectionTitle = en ? "Learning Tracks" : "Chuyên Đề Lập Trình";
        SeeAllText = en ? "See all →" : "Xem tất cả →";
        RecentTutorialsTitle = en ? "Latest Tutorials" : "Bài Học Mới Nhất";
        RetryButtonText = en ? "Retry" : "Thử lại";
        EmptyTutorialsText = en
            ? "No tutorials available offline yet. Connect to the server and tap Retry."
            : "Chưa có bài học khả dụng. Vui lòng kết nối máy chủ và bấm Thử lại.";
    }

    private void UpdateGreetingAndStreak()
    {
        var en = IsEnglish;
        if (_apiService.IsAuthenticated && User != null)
        {
            GreetingText = en ? $"Hello, {User.FullName}!" : $"Chào, {User.FullName}!";
            StreakBadgeText = en ? $"{User.StreakDays}d" : $"{User.StreakDays} ngày";

            if (Streak != null)
            {
                IsStreakActiveToday = Streak.IsActiveToday;
                StreakStatusText = Streak.IsActiveToday
                    ? (en
                        ? $"Checked in today • Best {Streak.LongestStreak} days"
                        : $"Đã điểm danh hôm nay • Kỷ lục {Streak.LongestStreak} ngày")
                    : (en
                        ? $"Not checked in today • Best {Streak.LongestStreak} days"
                        : $"Chưa điểm danh hôm nay • Kỷ lục {Streak.LongestStreak} ngày");
            }
            else
            {
                IsStreakActiveToday = false;
                StreakStatusText = en
                    ? $"Current streak: {User.StreakDays} days"
                    : $"Chuỗi học tập (Streak): {User.StreakDays} ngày liên tiếp";
            }
        }
        else
        {
            GreetingText = en ? "Welcome to .NET Tutos!" : "Chào mừng đến với .NET Tutos!";
            StreakBadgeText = en ? "Guest" : "Khách";
            IsStreakActiveToday = false;
            StreakStatusText = en
                ? "Sign in to check in and track your learning streak"
                : "Đăng nhập để điểm danh và giữ chuỗi học tập (Streak)";
        }
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            ApplyLocalizedLabels();

            // Load user profile & streak
            if (_apiService.IsAuthenticated)
            {
                User = await _apiService.GetProfileAsync() ?? _apiService.CurrentUser;
                Streak = await _apiService.GetStreakAsync();
            }
            else
            {
                User = null;
                Streak = null;
            }

            UpdateGreetingAndStreak();

            bool anyError = false;
            bool anyCache = false;

            // Load categories
            var categories = await _apiService.GetCategoriesAsync();
            if (!string.IsNullOrEmpty(_apiService.LastErrorMessage)) anyError = true;
            if (_apiService.LastCallUsedCache) anyCache = true;

            Categories.Clear();
            foreach (var cat in categories.Take(6))
            {
                Categories.Add(cat);
            }

            // Load recent tutorials
            var tutorials = await _apiService.GetTutorialsAsync(pageSize: 8);
            if (!string.IsNullOrEmpty(_apiService.LastErrorMessage)) anyError = true;
            if (_apiService.LastCallUsedCache) anyCache = true;

            RecentTutorials.Clear();
            foreach (var tut in tutorials)
            {
                RecentTutorials.Add(tut);
            }

            if (anyError)
            {
                IsUsingOfflineCache = anyCache && (Categories.Count > 0 || RecentTutorials.Count > 0);
                HasConnectionError = true;
                ConnectionErrorMessage = IsUsingOfflineCache
                    ? (IsEnglish
                        ? "Offline mode — showing saved tutorials."
                        : "Đang ngoại tuyến — hiển thị dữ liệu đã lưu.")
                    : (IsEnglish
                        ? "Cannot reach the backend server. Check Settings or retry."
                        : "Không thể kết nối máy chủ API. Kiểm tra Cài đặt hoặc thử lại.");
            }
            else
            {
                HasConnectionError = false;
                IsUsingOfflineCache = false;
                ConnectionErrorMessage = string.Empty;
            }

            ShowEmptyState = HasConnectionError && Categories.Count == 0 && RecentTutorials.Count == 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading home data: {ex.Message}");
            HasConnectionError = true;
            IsUsingOfflineCache = false;
            ConnectionErrorMessage = IsEnglish
                ? "Unable to load home content. Please retry."
                : "Không thể tải dữ liệu trang chủ. Vui lòng thử lại.";
            ShowEmptyState = Categories.Count == 0 && RecentTutorials.Count == 0;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task OpenTutorialAsync(TutorialSummary? tutorial)
    {
        if (tutorial == null) return;
        await Shell.Current.GoToAsync($"tutorialdetail?slug={tutorial.Slug}");
    }

    [RelayCommand]
    public async Task OpenCategoryAsync(CategoryItem? category)
    {
        if (category == null) return;
        await Shell.Current.GoToAsync($"//tutorials?category={category.Slug}");
    }

    [RelayCommand]
    public async Task OpenAllCategoriesAsync()
    {
        await Shell.Current.GoToAsync("//tutorials");
    }

    [RelayCommand]
    public async Task OpenSettingsAsync()
    {
        await Shell.Current.GoToAsync("settings");
    }

    [RelayCommand]
    public async Task OpenFlashcardsAsync()
    {
        await Shell.Current.GoToAsync("flashcards");
    }

    [RelayCommand]
    public async Task OpenAtusChatAsync()
    {
        await Shell.Current.GoToAsync("atuschat");
    }

    [RelayCommand]
    public async Task OpenVoiceTrainingAsync()
    {
        await Shell.Current.GoToAsync("voicetraining");
    }

    [RelayCommand]
    public async Task OpenSqlSandboxAsync()
    {
        await Shell.Current.GoToAsync("sqlsandbox");
    }
}
