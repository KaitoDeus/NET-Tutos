using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Core.Services;
using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class FlashcardsViewModel : BaseViewModel
{
    private readonly IApiService _apiService;
    private readonly IAudioPlaybackService _audioPlayback;

    [ObservableProperty]
    private ObservableCollection<FlashcardTopicItem> topics = new();

    [ObservableProperty]
    private ObservableCollection<FlashcardItem> cards = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ProgressText))]
    [NotifyPropertyChangedFor(nameof(ProgressFraction))]
    [NotifyPropertyChangedFor(nameof(CanGoPrevious))]
    [NotifyPropertyChangedFor(nameof(CanGoNext))]
    private int currentIndex = 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentQuestionPrimary))]
    [NotifyPropertyChangedFor(nameof(CurrentQuestionSecondary))]
    [NotifyPropertyChangedFor(nameof(HasQuestionSecondary))]
    [NotifyPropertyChangedFor(nameof(CurrentAnswerMarkdown))]
    [NotifyPropertyChangedFor(nameof(CurrentInterviewTip))]
    private FlashcardItem? currentCard;

    [ObservableProperty]
    private string? selectedTopic;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DueFilterButtonText))]
    private bool dueOnly;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPendingSync))]
    [NotifyPropertyChangedFor(nameof(SyncButtonText))]
    private int pendingSyncCount;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool hasStatusMessage;

    [ObservableProperty]
    private bool hasCards;

    [ObservableProperty]
    private bool isEmpty;

    [ObservableProperty]
    private string backButtonText = string.Empty;

    [ObservableProperty]
    private string headerTitleText = string.Empty;

    [ObservableProperty]
    private string speakButtonText = string.Empty;

    [ObservableProperty]
    private string emptyMessageText = string.Empty;

    [ObservableProperty]
    private string reloadAllButtonText = string.Empty;

    [ObservableProperty]
    private string questionBadgeText = string.Empty;

    [ObservableProperty]
    private string tapToRevealText = string.Empty;

    [ObservableProperty]
    private string answerBadgeText = string.Empty;

    [ObservableProperty]
    private string interviewTipLabelText = string.Empty;

    [ObservableProperty]
    private string tapToFlipBackText = string.Empty;

    [ObservableProperty]
    private string ratingPromptText = string.Empty;

    [ObservableProperty]
    private string rateAgainText = string.Empty;

    [ObservableProperty]
    private string rateHardText = string.Empty;

    [ObservableProperty]
    private string rateGoodText = string.Empty;

    [ObservableProperty]
    private string rateMasteredText = string.Empty;

    [ObservableProperty]
    private string previousButtonText = string.Empty;

    [ObservableProperty]
    private string nextButtonText = string.Empty;

    public bool IsEnglish => MobileLocalizationService.IsCurrentEnglish;
    public bool HasPendingSync => PendingSyncCount > 0;

    public string DueFilterButtonText => DueOnly
        ? MobileLocalizationService.Shared.T("Chỉ thẻ đến hạn: BẬT", "Due only: ON")
        : MobileLocalizationService.Shared.T("Chỉ thẻ đến hạn: TẮT", "Due only: OFF");

    public string SyncButtonText => MobileLocalizationService.Shared.T(
        $"Đồng bộ ({PendingSyncCount})",
        $"Sync ({PendingSyncCount})");

    public string ProgressText => Cards.Count > 0
        ? MobileLocalizationService.Shared.T(
            $"Thẻ {CurrentIndex + 1} / {Cards.Count}",
            $"Card {CurrentIndex + 1} / {Cards.Count}")
        : "0 / 0";

    public string CurrentQuestionPrimary
    {
        get
        {
            if (CurrentCard == null) return string.Empty;
            return IsEnglish && !string.IsNullOrWhiteSpace(CurrentCard.QuestionEn)
                ? CurrentCard.QuestionEn
                : CurrentCard.QuestionVi;
        }
    }

    public string CurrentQuestionSecondary
    {
        get
        {
            if (CurrentCard == null) return string.Empty;
            if (IsEnglish)
            {
                return string.IsNullOrWhiteSpace(CurrentCard.QuestionEn)
                    ? string.Empty
                    : CurrentCard.QuestionVi;
            }

            return string.IsNullOrWhiteSpace(CurrentCard.QuestionEn)
                ? string.Empty
                : CurrentCard.QuestionEn;
        }
    }

    public bool HasQuestionSecondary => !string.IsNullOrWhiteSpace(CurrentQuestionSecondary);

    public string CurrentAnswerMarkdown
    {
        get
        {
            if (CurrentCard == null) return string.Empty;
            return IsEnglish && !string.IsNullOrWhiteSpace(CurrentCard.AnswerMarkdownEn)
                ? CurrentCard.AnswerMarkdownEn
                : CurrentCard.AnswerMarkdownVi;
        }
    }

    public string CurrentInterviewTip
    {
        get
        {
            if (CurrentCard == null) return string.Empty;
            return IsEnglish && !string.IsNullOrWhiteSpace(CurrentCard.InterviewTipEn)
                ? CurrentCard.InterviewTipEn
                : CurrentCard.InterviewTipVi;
        }
    }

    public double ProgressFraction => Cards.Count > 0
        ? (double)(CurrentIndex + 1) / Cards.Count
        : 0;

    public bool CanGoPrevious => CurrentIndex > 0;
    public bool CanGoNext => CurrentIndex < Cards.Count - 1;

    public FlashcardsViewModel(IApiService apiService, IAudioPlaybackService audioPlayback)
    {
        _apiService = apiService;
        _audioPlayback = audioPlayback;
        RefreshLocalization();
    }

    public void RefreshLocalization()
    {
        var loc = MobileLocalizationService.Shared;
        Title = loc.T("Thẻ Ôn Tập Phỏng Vấn", "Interview Flashcards");
        BackButtonText = loc.T("← Quay lại", "← Back");
        HeaderTitleText = loc.T("Thẻ Phỏng Vấn .NET", ".NET Interview Flashcards");
        SpeakButtonText = loc.T("Nghe TTS", "Play TTS");
        EmptyMessageText = loc.T("Không có thẻ câu hỏi nào trong chủ đề này.", "No flashcards found in this topic.");
        ReloadAllButtonText = loc.T("Tải lại tất cả", "Reload all");
        QuestionBadgeText = loc.T("CÂU HỎI PHỎNG VẤN", "INTERVIEW QUESTION");
        TapToRevealText = loc.T("Chạm vào thẻ để xem đáp án chuẩn Senior", "Tap card to reveal senior-level answer");
        AnswerBadgeText = loc.T("ĐÁP ÁN CHUẨN SENIOR", "SENIOR-LEVEL ANSWER");
        InterviewTipLabelText = loc.T("Mẹo phỏng vấn từ Tech Lead:", "Tech Lead interview tip:");
        TapToFlipBackText = loc.T("Chạm vào thẻ để lật lại câu hỏi", "Tap card to flip back to question");
        RatingPromptText = loc.T("Đánh giá mức độ ghi nhớ:", "Rate your recall:");
        RateAgainText = loc.T("Chưa nhớ", "Again");
        RateHardText = loc.T("Hơi khó", "Hard");
        RateGoodText = loc.T("Nhớ tốt", "Good");
        RateMasteredText = loc.T("Thành thạo", "Mastered");
        PreviousButtonText = loc.T("← Thẻ trước", "← Previous");
        NextButtonText = loc.T("Thẻ tiếp theo →", "Next →");

        if (Topics.Count > 0 && string.IsNullOrEmpty(Topics[0].Topic))
        {
            Topics[0].Name = loc.T("Tất cả chủ đề", "All topics");
        }

        OnPropertyChanged(nameof(IsEnglish));
        OnPropertyChanged(nameof(DueFilterButtonText));
        OnPropertyChanged(nameof(SyncButtonText));
        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(CurrentQuestionPrimary));
        OnPropertyChanged(nameof(CurrentQuestionSecondary));
        OnPropertyChanged(nameof(HasQuestionSecondary));
        OnPropertyChanged(nameof(CurrentAnswerMarkdown));
        OnPropertyChanged(nameof(CurrentInterviewTip));
        OnPropertyChanged(nameof(CurrentCard));
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            HasStatusMessage = false;

            // 1. Load Topics
            var topicList = await _apiService.GetFlashcardTopicsAsync();
            Topics.Clear();

            // All topic chip
            var allChip = new FlashcardTopicItem
            {
                Topic = string.Empty,
                Name = MobileLocalizationService.Shared.T("Tất cả chủ đề", "All topics"),
                ColorClass = "#6366F1",
                IsSelected = string.IsNullOrEmpty(SelectedTopic)
            };
            Topics.Add(allChip);

            foreach (var t in topicList)
            {
                t.IsSelected = t.Topic == SelectedTopic;
                Topics.Add(t);
            }

            // 2. Load Cards (falls back cleanly to offline cached deck)
            var cardList = await _apiService.GetFlashcardsAsync(SelectedTopic, dueOnly: DueOnly);
            Cards.Clear();
            foreach (var c in cardList)
            {
                Cards.Add(c);
            }

            PendingSyncCount = await _apiService.GetPendingOfflineReviewCountAsync();
            if (PendingSyncCount > 0 && _apiService.IsAuthenticated)
            {
                var syncResult = await _apiService.SyncOfflineReviewsAsync();
                PendingSyncCount = syncResult.RemainingCount;
                if (syncResult.IsSuccess && syncResult.SyncedCount > 0)
                {
                    ShowStatus(syncResult.Message);
                }
            }

            HasCards = Cards.Count > 0;
            IsEmpty = !HasCards;

            if (HasCards)
            {
                CurrentIndex = 0;
                CurrentCard = Cards[0];
                CurrentCard.IsAnswerRevealed = false;
            }
            else
            {
                CurrentCard = null;
            }
        }
        catch (Exception ex)
        {
            ShowStatus(MobileLocalizationService.Shared.T(
                $"Không thể tải danh sách thẻ: {ex.Message}",
                $"Unable to load flashcards: {ex.Message}"));
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task SelectTopicAsync(string? topic)
    {
        SelectedTopic = topic;
        foreach (var t in Topics)
        {
            t.IsSelected = (string.IsNullOrEmpty(topic) && string.IsNullOrEmpty(t.Topic)) || (t.Topic == topic);
        }

        await LoadCardsForSelectedTopicAsync();
    }

    private async Task LoadCardsForSelectedTopicAsync()
    {
        try
        {
            IsBusy = true;
            var cardList = await _apiService.GetFlashcardsAsync(SelectedTopic, dueOnly: DueOnly);
            Cards.Clear();
            foreach (var c in cardList)
            {
                Cards.Add(c);
            }

            HasCards = Cards.Count > 0;
            IsEmpty = !HasCards;

            if (HasCards)
            {
                CurrentIndex = 0;
                CurrentCard = Cards[0];
                CurrentCard.IsAnswerRevealed = false;
            }
            else
            {
                CurrentCard = null;
            }
        }
        catch (Exception ex)
        {
            ShowStatus(MobileLocalizationService.Shared.T(
                $"Lỗi lọc chủ đề: {ex.Message}",
                $"Failed to filter topic: {ex.Message}"));
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void FlipCard()
    {
        if (CurrentCard != null)
        {
            CurrentCard.IsAnswerRevealed = !CurrentCard.IsAnswerRevealed;
        }
    }

    [RelayCommand]
    public void PreviousCard()
    {
        if (CanGoPrevious)
        {
            CurrentIndex--;
            CurrentCard = Cards[CurrentIndex];
            CurrentCard.IsAnswerRevealed = false;
            HasStatusMessage = false;
        }
    }

    [RelayCommand]
    public void NextCard()
    {
        if (CanGoNext)
        {
            CurrentIndex++;
            CurrentCard = Cards[CurrentIndex];
            CurrentCard.IsAnswerRevealed = false;
            HasStatusMessage = false;
        }
    }

    [RelayCommand]
    public async Task ReviewCardAsync(string ratingStr)
    {
        if (CurrentCard == null || !int.TryParse(ratingStr, out var rating)) return;

        var card = CurrentCard;

        // Optimistic UI updates
        switch (rating)
        {
            case 1: // Again
                card.BoxLevel = 1;
                break;
            case 2: // Hard
                card.BoxLevel = Math.Max(1, card.BoxLevel);
                break;
            case 3: // Good
                card.BoxLevel = Math.Min(5, card.BoxLevel + 1);
                break;
            case 4: // Mastered
                card.BoxLevel = 5;
                card.IsMastered = true;
                break;
        }

        try
        {
            var result = await _apiService.ReviewFlashcardAsync(card.Id, rating);
            PendingSyncCount = await _apiService.GetPendingOfflineReviewCountAsync();
            if (result.IsSuccess)
            {
                card.BoxLevel = result.NewBoxLevel;
                card.IsMastered = result.IsMastered;
                card.NextReviewDate = result.NextReviewDate;
                card.IsDue = false;
                ShowStatus(result.QueuedOffline
                    ? result.Message
                    : MobileLocalizationService.Shared.T(
                        $"+{result.XpEarned} XP! Đã ghi nhận vào {card.BoxLevelText}",
                        $"+{result.XpEarned} XP! Recorded in {card.BoxLevelText}"));
            }
        }
        catch
        {
            // Silent error; optimistic UI preserved
        }

        // Auto advance after 400ms if not last card
        await Task.Delay(400);
        if (CanGoNext)
        {
            NextCard();
        }
    }

    [RelayCommand]
    public async Task ToggleDueOnlyAsync()
    {
        DueOnly = !DueOnly;
        await LoadCardsForSelectedTopicAsync();
    }

    [RelayCommand]
    public async Task SyncOfflineReviewsAsync()
    {
        var syncResult = await _apiService.SyncOfflineReviewsAsync();
        PendingSyncCount = syncResult.RemainingCount;
        ShowStatus(syncResult.Message);
        if (syncResult.IsSuccess && syncResult.SyncedCount > 0)
        {
            await LoadCardsForSelectedTopicAsync();
        }
    }

    [RelayCommand]
    public async Task SpeakCurrentCardAsync()
    {
        if (CurrentCard == null) return;
        var text = CurrentCard.IsAnswerRevealed
            ? $"{CurrentAnswerMarkdown} {CurrentInterviewTip}"
            : CurrentQuestionPrimary;

        await _audioPlayback.SpeakAsync(text, IsEnglish ? "en-US" : "vi-VN");
    }

    [RelayCommand]
    public async Task GoBackAsync()
    {
        await _audioPlayback.StopSpeakingAsync();
        await Shell.Current.GoToAsync("..");
    }

    private void ShowStatus(string msg)
    {
        StatusMessage = msg;
        HasStatusMessage = true;
    }
}
