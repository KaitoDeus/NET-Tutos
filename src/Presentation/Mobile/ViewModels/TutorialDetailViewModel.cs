using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class TutorialDetailViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IApiService _apiService;
    private bool _loadFailed;

    [ObservableProperty]
    private string slug = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPreviousTutorial))]
    [NotifyPropertyChangedFor(nameof(HasNextTutorial))]
    [NotifyPropertyChangedFor(nameof(ReadingTimeText))]
    private TutorialDetail? tutorial;

    public bool HasPreviousTutorial => Tutorial?.PreviousTutorial != null;
    public bool HasNextTutorial => Tutorial?.NextTutorial != null;

    public string ReadingTimeText => Tutorial == null
        ? string.Empty
        : MobileLocalizationService.Shared.T(
            $"~{Tutorial.EstimatedReadingMinutes} phút đọc",
            $"~{Tutorial.EstimatedReadingMinutes} min read");

    [ObservableProperty]
    private bool isCompleted;

    [ObservableProperty]
    private string completionButtonText = string.Empty;

    [ObservableProperty]
    private Color completionButtonColor = Color.FromArgb("#512bd4");

    [ObservableProperty]
    private string backButtonText = string.Empty;

    [ObservableProperty]
    private string progressBoxTitleText = string.Empty;

    [ObservableProperty]
    private string progressBoxDescText = string.Empty;

    [ObservableProperty]
    private string quizSectionTitleText = string.Empty;

    [ObservableProperty]
    private string correctAnswerPrefixText = string.Empty;

    [ObservableProperty]
    private string previousTutorialButtonText = string.Empty;

    [ObservableProperty]
    private string nextTutorialButtonText = string.Empty;

    public ObservableCollection<QuizItem> Quizzes { get; } = new();

    private bool IsEnglish => MobileLocalizationService.IsCurrentEnglish;

    public TutorialDetailViewModel(IApiService apiService)
    {
        _apiService = apiService;
        RefreshLocalization();
    }

    public void RefreshLocalization()
    {
        var loc = MobileLocalizationService.Shared;
        BackButtonText = loc.T("← Quay lại", "← Back");
        ProgressBoxTitleText = loc.T("Ghi Nhận Tiến Độ Học Tập", "Track Your Progress");
        ProgressBoxDescText = loc.T(
            "Hoàn thành bài đọc để nhận ngay +20 XP điểm kinh nghiệm và duy trì chuỗi Streak của bạn.",
            "Complete this lesson to earn +20 XP and keep your learning streak alive.");
        QuizSectionTitleText = loc.T("Trắc Nghiệm Ôn Tập Nhanh", "Quick Review Quiz");
        CorrectAnswerPrefixText = loc.T("Đáp án đúng:", "Correct answer:");
        PreviousTutorialButtonText = loc.T("← Bài trước", "← Previous");
        NextTutorialButtonText = loc.T("Bài tiếp theo →", "Next →");

        if (Tutorial == null)
        {
            Title = _loadFailed
                ? loc.T("Không thể tải bài học", "Unable to load tutorial")
                : loc.T("Chi tiết bài học", "Tutorial Detail");
        }

        UpdateCompletionState();
        OnPropertyChanged(nameof(ReadingTimeText));
        OnPropertyChanged(nameof(Tutorial));
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("slug", out var s) && s is string tutSlug)
        {
            Slug = tutSlug;
            LoadDetailCommand.Execute(null);
        }
    }

    [RelayCommand]
    public async Task LoadDetailAsync()
    {
        if (string.IsNullOrWhiteSpace(Slug) || IsBusy) return;
        IsBusy = true;

        try
        {
            Tutorial = await _apiService.GetTutorialDetailAsync(Slug);
            if (Tutorial != null)
            {
                _loadFailed = false;
                Title = Tutorial.Title;
                IsCompleted = Tutorial.IsCompleted;
                UpdateCompletionState();

                Quizzes.Clear();
                foreach (var q in Tutorial.Quizzes)
                {
                    Quizzes.Add(q);
                }
            }
            else
            {
                _loadFailed = true;
                Title = IsEnglish ? "Unable to load tutorial" : "Không thể tải bài học";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading tutorial detail: {ex.Message}");
            _loadFailed = true;
            Title = IsEnglish ? "Unable to load tutorial" : "Không thể tải bài học";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdateCompletionState()
    {
        if (IsCompleted)
        {
            CompletionButtonText = IsEnglish ? "✓ Completed (Tap to undo)" : "✓ Đã hoàn thành (Bấm để hủy)";
            CompletionButtonColor = Color.FromArgb("#10b981");
        }
        else
        {
            CompletionButtonText = IsEnglish ? "Mark as completed (+20 XP)" : "Đánh dấu đã hoàn thành (+20 XP)";
            CompletionButtonColor = Color.FromArgb("#512bd4");
        }
    }

    [RelayCommand]
    public async Task ToggleCompleteAsync()
    {
        if (Tutorial == null || IsBusy) return;

        if (!_apiService.IsAuthenticated)
        {
            await Shell.Current.DisplayAlertAsync(
                IsEnglish ? "Notice" : "Thông báo",
                IsEnglish
                    ? "Please sign in to save your progress and earn XP."
                    : "Vui lòng đăng nhập để lưu tiến độ và nhận điểm XP.",
                IsEnglish ? "OK" : "Đồng ý");
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _apiService.ToggleCompleteTutorialAsync(Tutorial.Id);
            if (result.IsSuccess)
            {
                IsCompleted = result.IsCompleted;
                Tutorial.IsCompleted = result.IsCompleted;
                UpdateCompletionState();

                await Shell.Current.DisplayAlertAsync(
                    IsCompleted
                        ? (IsEnglish ? "Success" : "Thành công")
                        : (IsEnglish ? "Notice" : "Thông báo"),
                    result.Message,
                    "OK");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync(IsEnglish ? "Error" : "Lỗi", result.Message, "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(IsEnglish ? "Error" : "Lỗi", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectQuizOption(Tuple<QuizItem, string>? param)
    {
        if (param == null) return;
        var quiz = param.Item1;
        var option = param.Item2;

        quiz.SelectedOption = option;
        quiz.IsAnswered = true;
    }

    [RelayCommand]
    public async Task NavigatePrevAsync()
    {
        if (Tutorial?.PreviousTutorial != null)
        {
            await Shell.Current.GoToAsync($"tutorialdetail?slug={Tutorial.PreviousTutorial.Slug}");
        }
    }

    [RelayCommand]
    public async Task NavigateNextAsync()
    {
        if (Tutorial?.NextTutorial != null)
        {
            await Shell.Current.GoToAsync($"tutorialdetail?slug={Tutorial.NextTutorial.Slug}");
        }
    }

    [RelayCommand]
    public async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
