using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Core.Models;
using NET_Tutos.Mobile.Core.Services;
using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

/// <summary>
/// Interactive bilingual (vi-VN / en-US) Speech-to-Text + Neural TTS voice interview training ViewModel.
/// </summary>
public partial class VoiceTrainingViewModel : BaseViewModel
{
    private readonly IApiService _apiService;
    private readonly ISpeechToTextService _speechToText;
    private readonly IAudioPlaybackService _audioPlayback;
    private CancellationTokenSource? _micCts;
    private int _currentCardIndex;
    private string _lastAppLanguage = string.Empty;

    public ObservableCollection<FlashcardItem> Questions { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentQuestionText))]
    [NotifyPropertyChangedFor(nameof(TopicBadgeText))]
    private FlashcardItem? currentQuestion;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LanguageButtonText))]
    [NotifyPropertyChangedFor(nameof(CurrentQuestionText))]
    private bool isEnglish;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RecordButtonText))]
    private bool isRecording;

    [ObservableProperty]
    private bool isEvaluating;

    [ObservableProperty]
    private string transcript = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FollowUpQuestionText))]
    private VoiceEvaluationResult? evaluation;

    [ObservableProperty]
    private bool hasEvaluation;

    [ObservableProperty]
    private string headerTitleText = string.Empty;

    [ObservableProperty]
    private string nextQuestionButtonText = string.Empty;

    [ObservableProperty]
    private string listenQuestionButtonText = string.Empty;

    [ObservableProperty]
    private string transcriptLabelText = string.Empty;

    [ObservableProperty]
    private string transcriptPlaceholderText = string.Empty;

    [ObservableProperty]
    private string listenFeedbackButtonText = string.Empty;

    [ObservableProperty]
    private string evaluateButtonText = string.Empty;

    public string LanguageButtonText => IsEnglish
        ? MobileLocalizationService.Shared.T("Ngôn ngữ: English (en-US)", "Language: English (en-US)")
        : MobileLocalizationService.Shared.T("Ngôn ngữ: Tiếng Việt (vi-VN)", "Language: Tiếng Việt (vi-VN)");

    public string RecordButtonText => IsRecording
        ? MobileLocalizationService.Shared.T("Đang nghe... (Nhấn để dừng)", "Listening... (Tap to stop)")
        : MobileLocalizationService.Shared.T("Nhấn để nói câu trả lời (STT)", "Tap to speak answer (STT)");

    public string TopicBadgeText => CurrentQuestion == null ? ".NET Core" : $"{CurrentQuestion.TopicName} • {CurrentQuestion.DifficultyText}";

    public string FollowUpQuestionText => string.IsNullOrWhiteSpace(Evaluation?.FollowUpQuestion)
        ? string.Empty
        : MobileLocalizationService.Shared.T(
            $"Câu hỏi tiếp theo: {Evaluation.FollowUpQuestion}",
            $"Follow-up question: {Evaluation.FollowUpQuestion}");

    public string CurrentQuestionText
    {
        get
        {
            if (CurrentQuestion != null)
            {
                return IsEnglish && !string.IsNullOrWhiteSpace(CurrentQuestion.QuestionEn)
                    ? CurrentQuestion.QuestionEn
                    : CurrentQuestion.QuestionVi;
            }

            return IsEnglish
                ? "Explain how async/await works internally in C# and why blocking with .Result causes deadlocks."
                : "Giải thích cơ chế bên dưới của async/await trong C# và tại sao dùng .Result có thể gây deadlock?";
        }
    }

    public VoiceTrainingViewModel(
        IApiService apiService,
        ISpeechToTextService speechToText,
        IAudioPlaybackService audioPlayback)
    {
        _apiService = apiService;
        _speechToText = speechToText;
        _audioPlayback = audioPlayback;
        isEnglish = MobileLocalizationService.IsCurrentEnglish;
        _lastAppLanguage = MobileLocalizationService.CurrentLanguage;
        RefreshLocalization();
    }

    public void RefreshLocalization()
    {
        var loc = MobileLocalizationService.Shared;
        var currentAppLang = MobileLocalizationService.CurrentLanguage;
        var appLangChanged = !string.Equals(_lastAppLanguage, currentAppLang, StringComparison.OrdinalIgnoreCase);

        if (appLangChanged)
        {
            _lastAppLanguage = currentAppLang;
            IsEnglish = MobileLocalizationService.IsCurrentEnglish;
        }

        Title = loc.T("Luyện Nói Phỏng Vấn AI", "AI Voice Interview Practice");
        HeaderTitleText = loc.T("Luyện Nói Phỏng Vấn", "Voice Interview Practice");
        NextQuestionButtonText = loc.T("Đổi câu →", "Next →");
        ListenQuestionButtonText = loc.T("Nghe câu hỏi (TTS)", "Play Question (TTS)");
        TranscriptLabelText = loc.T(
            "Bản ghi câu trả lời (Speech-to-Text hoặc nhập chỉnh sửa):",
            "Answer transcript (Speech-to-Text or type to edit):");
        TranscriptPlaceholderText = loc.T(
            "Ví dụ: async/await giúp non-blocking bằng cách compiler tạo State Machine...",
            "e.g., async/await enables non-blocking execution via a compiler-generated State Machine...");
        ListenFeedbackButtonText = loc.T("Nghe nhận xét (Neural TTS)", "Play Feedback (TTS)");
        EvaluateButtonText = loc.T("Chấm điểm câu trả lời (Atus AI)", "Evaluate Answer (Atus AI)");

        if (string.IsNullOrWhiteSpace(StatusMessage) || (appLangChanged && !IsRecording && !IsEvaluating && !HasEvaluation))
        {
            StatusMessage = loc.T(
                "Chọn ngôn ngữ, nghe câu hỏi rồi nhấn Micro để trả lời.",
                "Choose a language, listen to the question, then tap Mic to answer.");
        }

        OnPropertyChanged(nameof(LanguageButtonText));
        OnPropertyChanged(nameof(RecordButtonText));
        OnPropertyChanged(nameof(TopicBadgeText));
        OnPropertyChanged(nameof(CurrentQuestionText));
        OnPropertyChanged(nameof(FollowUpQuestionText));
    }

    [RelayCommand]
    public async Task LoadQuestionsAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var cards = await _apiService.GetFlashcardsAsync(limit: 30);
            Questions.Clear();
            foreach (var c in cards)
            {
                Questions.Add(c);
            }

            if (Questions.Count > 0)
            {
                _currentCardIndex = 0;
                CurrentQuestion = Questions[0];
            }
        }
        catch
        {
            StatusMessage = MobileLocalizationService.Shared.T(
                "Đang dùng câu hỏi luyện nói mặc định (Offline ready).",
                "Using default practice question (Offline ready).");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void ToggleLanguage()
    {
        IsEnglish = !IsEnglish;
        StatusMessage = IsEnglish
            ? "Switched voice training to English (en-US)."
            : "Đã chuyển sang luyện phỏng vấn Tiếng Việt (vi-VN).";
    }

    [RelayCommand]
    public void NextQuestion()
    {
        if (Questions.Count == 0) return;

        _currentCardIndex = (_currentCardIndex + 1) % Questions.Count;
        CurrentQuestion = Questions[_currentCardIndex];
        Transcript = string.Empty;
        Evaluation = null;
        HasEvaluation = false;
        StatusMessage = MobileLocalizationService.Shared.T(
            $"Câu hỏi {_currentCardIndex + 1}/{Questions.Count} sẵn sàng.",
            $"Question {_currentCardIndex + 1}/{Questions.Count} ready.");
    }

    [RelayCommand]
    public async Task SpeakQuestionAsync()
    {
        var lang = IsEnglish ? "en-US" : "vi-VN";
        StatusMessage = IsEnglish ? "Playing Neural TTS prompt..." : "Đang đọc câu hỏi bằng Neural TTS...";
        await _audioPlayback.SpeakAsync(CurrentQuestionText, lang);
        StatusMessage = MobileLocalizationService.Shared.T("Đã đọc xong câu hỏi.", "Finished reading question.");
    }

    [RelayCommand]
    public async Task ToggleRecordingAsync()
    {
        if (IsRecording)
        {
            _micCts?.Cancel();
            await _speechToText.StopAsync();
            IsRecording = false;
            StatusMessage = MobileLocalizationService.Shared.T("Đã dừng thu âm.", "Recording stopped.");
            return;
        }

        if (!_speechToText.IsSupported)
        {
            StatusMessage = MobileLocalizationService.Shared.T(
                "Thiết bị này chưa bật Google SpeechRecognizer; bạn có thể nhập hoặc dán câu trả lời bên dưới để chấm điểm.",
                "Speech recognition is not available on this device; type or paste your answer below to evaluate.");
            return;
        }

        _micCts?.Cancel();
        _micCts?.Dispose();
        _micCts = new CancellationTokenSource(TimeSpan.FromSeconds(25));

        IsRecording = true;
        var lang = IsEnglish ? "en-US" : "vi-VN";
        StatusMessage = IsEnglish ? "Listening (en-US)... speak clearly." : "Đang thu âm (vi-VN)... mời bạn trả lời.";

        try
        {
            var result = await _speechToText.RecognizeOnceAsync(lang, _micCts.Token);
            if (result.IsSuccess && !string.IsNullOrWhiteSpace(result.Transcript))
            {
                Transcript = string.IsNullOrWhiteSpace(Transcript)
                    ? result.Transcript
                    : $"{Transcript.Trim()} {result.Transcript.Trim()}";
                StatusMessage = MobileLocalizationService.Shared.T(
                    "Đã chuyển giọng nói thành văn bản! Nhấn 'Chấm điểm AI'.",
                    "Speech transcribed! Tap 'Evaluate Answer'.");
            }
            else
            {
                StatusMessage = result.ErrorMessage ?? MobileLocalizationService.Shared.T(
                    "Không nhận dạng được giọng nói.",
                    "Could not recognize speech.");
            }
        }
        finally
        {
            IsRecording = false;
        }
    }

    [RelayCommand]
    public async Task EvaluateAnswerAsync()
    {
        if (IsEvaluating) return;
        if (string.IsNullOrWhiteSpace(Transcript))
        {
            StatusMessage = MobileLocalizationService.Shared.T(
                "Hãy nói qua Micro hoặc nhập câu trả lời trước khi chấm điểm.",
                "Speak into the microphone or type an answer before evaluating.");
            return;
        }

        IsEvaluating = true;
        HasEvaluation = false;
        StatusMessage = MobileLocalizationService.Shared.T(
            "Atus AI đang chấm điểm bài trả lời phỏng vấn...",
            "Atus AI is evaluating your interview answer...");

        try
        {
            var req = new VoiceEvaluationRequest
            {
                FlashcardId = CurrentQuestion?.Id ?? 0,
                Question = CurrentQuestionText,
                Transcript = Transcript.Trim(),
                Topic = CurrentQuestion?.Topic ?? "CSharpCore",
                Difficulty = CurrentQuestion?.Difficulty ?? "Intermediate",
                Language = IsEnglish ? "en" : "vi"
            };

            var res = await _apiService.EvaluateVoiceAnswerAsync(req);
            Evaluation = res;
            HasEvaluation = res.IsSuccess;
            StatusMessage = res.IsOfflineEvaluation
                ? MobileLocalizationService.Shared.T(
                    $"Chấm điểm Offline hoàn tất: {res.OverallScore}/100",
                    $"Offline evaluation complete: {res.OverallScore}/100")
                : MobileLocalizationService.Shared.T(
                    $"Chấm điểm Server hoàn tất: {res.OverallScore}/100",
                    $"Server evaluation complete: {res.OverallScore}/100");
        }
        finally
        {
            IsEvaluating = false;
        }
    }

    [RelayCommand]
    public async Task SpeakFeedbackAsync()
    {
        if (Evaluation == null || string.IsNullOrWhiteSpace(Evaluation.SpokenSummary))
        {
            return;
        }

        await _audioPlayback.SpeakAsync(Evaluation.SpokenSummary, IsEnglish ? "en-US" : "vi-VN");
    }

    [RelayCommand]
    public async Task GoBackAsync()
    {
        _micCts?.Cancel();
        await _speechToText.StopAsync();
        await _audioPlayback.StopSpeakingAsync();
        await Shell.Current.GoToAsync("..");
    }
}
