using System.Collections.ObjectModel;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Core.Models;
using NET_Tutos.Mobile.Core.Services;
using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

/// <summary>
/// ViewModel for real-time SSE Atus AI streaming chat, language switching, and Neural TTS reply playback.
/// </summary>
public partial class AtusChatViewModel : BaseViewModel
{
    private readonly IApiService _apiService;
    private readonly IAudioPlaybackService _audioPlayback;
    private CancellationTokenSource? _streamCts;
    private Guid? _activeConversationId;
    private string _lastAppLanguage = string.Empty;

    public ObservableCollection<AtusChatMessageItem> Messages { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSendMessage))]
    private string draftMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSendMessage))]
    [NotifyPropertyChangedFor(nameof(IsNotStreaming))]
    private bool isStreaming;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LanguageToggleText))]
    private bool isEnglish;

    [ObservableProperty]
    private string statusBanner = string.Empty;

    [ObservableProperty]
    private string conversationTitle = string.Empty;

    [ObservableProperty]
    private string newChatButtonText = string.Empty;

    [ObservableProperty]
    private string quickPromptAsyncLabel = string.Empty;

    [ObservableProperty]
    private string quickPromptAsyncCommandText = string.Empty;

    [ObservableProperty]
    private string quickPromptEfCoreLabel = string.Empty;

    [ObservableProperty]
    private string quickPromptEfCoreCommandText = string.Empty;

    [ObservableProperty]
    private string speakReplyButtonText = string.Empty;

    [ObservableProperty]
    private string stopStreamingButtonText = string.Empty;

    [ObservableProperty]
    private string inputPlaceholderText = string.Empty;

    [ObservableProperty]
    private string sendButtonText = string.Empty;

    public bool IsNotStreaming => !IsStreaming;
    public bool CanSendMessage => !IsStreaming && !string.IsNullOrWhiteSpace(DraftMessage);
    public string LanguageToggleText => IsEnglish ? "EN" : "VI";

    public AtusChatViewModel(IApiService apiService, IAudioPlaybackService audioPlayback)
    {
        _apiService = apiService;
        _audioPlayback = audioPlayback;
        isEnglish = MobileLocalizationService.IsCurrentEnglish;
        _lastAppLanguage = MobileLocalizationService.CurrentLanguage;
        RefreshLocalization();
        SeedWelcomeMessage();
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

            // Update the initial welcome bubble when no conversation has been started yet.
            if (Messages.Count == 1 && !_activeConversationId.HasValue && Messages[0].IsAssistant && !Messages[0].IsStreaming)
            {
                Messages[0].Content = GetWelcomeMessage(IsEnglish);
            }
        }

        Title = loc.T("Atus AI Tutor", "Atus AI Tutor");
        NewChatButtonText = loc.T("Mới", "New");
        QuickPromptAsyncLabel = loc.T("Giải thích async/await", "Explain async/await");
        QuickPromptAsyncCommandText = loc.T(
            "Giải thích cơ chế async/await và State Machine trong C#",
            "Explain how async/await and its State Machine work in C#");
        QuickPromptEfCoreLabel = loc.T("Tối ưu EF Core LINQ", "Optimize EF Core LINQ");
        QuickPromptEfCoreCommandText = loc.T(
            "Cách dùng AsNoTracking và tránh lỗi N+1 trong EF Core",
            "How to use AsNoTracking and avoid N+1 queries in EF Core");
        SpeakReplyButtonText = loc.T("Đọc AI (Neural TTS)", "Read Aloud (TTS)");
        StopStreamingButtonText = loc.T("Dừng streaming phản hồi", "Stop streaming");
        InputPlaceholderText = loc.T(
            "Hỏi Atus AI về C# 14, EF Core, Docker...",
            "Ask Atus AI about C# 14, EF Core, Docker...");
        SendButtonText = loc.T("Gửi", "Send");

        if (string.IsNullOrWhiteSpace(ConversationTitle) || (appLangChanged && !_activeConversationId.HasValue))
        {
            ConversationTitle = loc.T("Trò chuyện cùng Atus AI", "Chat with Atus AI");
        }

        if (string.IsNullOrWhiteSpace(StatusBanner) || (appLangChanged && !IsStreaming))
        {
            StatusBanner = loc.T("Atus AI SSE Streaming sẵn sàng", "Atus AI SSE Streaming ready");
        }
    }

    private static string GetWelcomeMessage(bool english) => english
        ? "Hi! I'm **Atus AI**. Ask me anything about C# 14, ASP.NET Core, EF Core, async/await, or interview prep — answers stream live word-by-word."
        : "Xin chào! Mình là **Atus AI**. Hãy hỏi bất kỳ chủ đề nào về C# 14, ASP.NET Core, EF Core, async/await hoặc ôn phỏng vấn — câu trả lời sẽ stream trực tiếp!";

    private void SeedWelcomeMessage()
    {
        if (Messages.Count > 0) return;

        Messages.Add(new AtusChatMessageItem
        {
            Role = "model",
            Content = GetWelcomeMessage(IsEnglish)
        });
    }

    [RelayCommand]
    public async Task InitializeAsync()
    {
        if (!_apiService.IsAuthenticated)
        {
            StatusBanner = MobileLocalizationService.Shared.T(
                "Chế độ Khách (streaming tức thì) • Đăng nhập để lưu lịch sử",
                "Guest mode (live streaming) • Sign in to save history");
            return;
        }

        try
        {
            var conversations = await _apiService.GetAtusConversationsAsync(IsEnglish ? "en" : "vi");
            var latest = conversations.FirstOrDefault();
            if (latest == null)
            {
                StatusBanner = MobileLocalizationService.Shared.T(
                    "Đã đồng bộ tài khoản • Bắt đầu hội thoại mới",
                    "Account synced • Start a new conversation");
                return;
            }

            var detail = await _apiService.GetAtusConversationAsync(latest.Id);
            if (detail != null && detail.Messages.Count > 0)
            {
                _activeConversationId = detail.Id;
                ConversationTitle = string.IsNullOrWhiteSpace(detail.Title)
                    ? MobileLocalizationService.Shared.T("Hội thoại Atus", "Atus Conversation")
                    : detail.Title;
                Messages.Clear();
                foreach (var msg in detail.Messages)
                {
                    Messages.Add(new AtusChatMessageItem
                    {
                        Role = msg.Role,
                        Content = msg.Content
                    });
                }
                StatusBanner = MobileLocalizationService.Shared.T(
                    $"Đã tải lịch sử đồng bộ ({detail.Messages.Count} tin nhắn)",
                    $"Loaded synced history ({detail.Messages.Count} messages)");
            }
        }
        catch
        {
            StatusBanner = MobileLocalizationService.Shared.T(
                "Streaming trực tiếp cùng Atus AI",
                "Live streaming with Atus AI");
        }
    }

    [RelayCommand]
    public void ToggleLanguage()
    {
        IsEnglish = !IsEnglish;
        StatusBanner = IsEnglish
            ? "Language switched to English (en-US)"
            : "Đã chuyển ngôn ngữ sang Tiếng Việt (vi-VN)";
    }

    [RelayCommand]
    public void StartNewConversation()
    {
        _streamCts?.Cancel();
        _activeConversationId = null;
        ConversationTitle = IsEnglish ? "New Atus Session" : "Hội thoại Atus mới";
        Messages.Clear();
        SeedWelcomeMessage();
    }

    [RelayCommand]
    public async Task SendQuickPromptAsync(string prompt)
    {
        DraftMessage = prompt;
        await SendMessageAsync();
    }

    [RelayCommand]
    public async Task SendMessageAsync()
    {
        if (IsStreaming || string.IsNullOrWhiteSpace(DraftMessage))
        {
            return;
        }

        var prompt = DraftMessage.Trim();
        DraftMessage = string.Empty;

        Messages.Add(new AtusChatMessageItem
        {
            Role = "user",
            Content = prompt
        });

        var assistantBubble = new AtusChatMessageItem
        {
            Role = "model",
            Content = IsEnglish ? "Thinking..." : "Atus đang suy nghĩ...",
            IsStreaming = true
        };
        Messages.Add(assistantBubble);

        _streamCts?.Cancel();
        _streamCts?.Dispose();
        _streamCts = new CancellationTokenSource();
        var ct = _streamCts.Token;

        IsStreaming = true;
        StatusBanner = IsEnglish ? "Streaming live response..." : "Đang nhận phản hồi SSE từ Atus...";
        var accumulated = new StringBuilder();
        bool receivedChunk = false;

        try
        {
            await foreach (var evt in _apiService.StreamAtusChatAsync(
                prompt,
                _activeConversationId,
                IsEnglish ? "en" : "vi",
                ct))
            {
                if (ct.IsCancellationRequested) break;

                switch (evt.Type)
                {
                    case AtusStreamEventType.Init:
                        if (evt.ConversationId != Guid.Empty)
                        {
                            _activeConversationId = evt.ConversationId;
                        }
                        break;

                    case AtusStreamEventType.Chunk:
                        receivedChunk = true;
                        accumulated.Append(evt.Text);
                        var snapshot = accumulated.ToString();
                        MainThread.BeginInvokeOnMainThread(() => assistantBubble.Content = snapshot);
                        break;

                    case AtusStreamEventType.Done:
                        if (!string.IsNullOrWhiteSpace(evt.Title))
                        {
                            ConversationTitle = evt.Title;
                        }
                        StatusBanner = evt.Persisted
                            ? MobileLocalizationService.Shared.T("Đã lưu vào lịch sử đám mây", "Saved to cloud history")
                            : MobileLocalizationService.Shared.T("Hoàn tất streaming", "Streaming complete");
                        break;

                    case AtusStreamEventType.Error:
                        if (!receivedChunk)
                        {
                            assistantBubble.Content = evt.Message;
                        }
                        StatusBanner = evt.Message;
                        break;
                }
            }

            if (!receivedChunk && string.IsNullOrWhiteSpace(assistantBubble.Content))
            {
                assistantBubble.Content = IsEnglish
                    ? "No response received from Atus. Check server connection in Settings."
                    : "Chưa nhận được phản hồi từ Atus. Kiểm tra URL máy chủ trong Cài đặt.";
            }
        }
        catch (OperationCanceledException)
        {
            StatusBanner = IsEnglish ? "Streaming stopped." : "Đã dừng streaming.";
        }
        catch (Exception ex)
        {
            assistantBubble.Content = IsEnglish
                ? $"Connection error: {ex.Message}"
                : $"Lỗi kết nối streaming: {ex.Message}";
            StatusBanner = MobileLocalizationService.Shared.T("Mất kết nối máy chủ", "Lost connection to server");
        }
        finally
        {
            assistantBubble.IsStreaming = false;
            IsStreaming = false;
        }
    }

    [RelayCommand]
    public void CancelStreaming()
    {
        _streamCts?.Cancel();
    }

    [RelayCommand]
    public async Task SpeakLatestReplyAsync()
    {
        var lastAssistant = Messages.LastOrDefault(m => m.IsAssistant && !string.IsNullOrWhiteSpace(m.Content));
        if (lastAssistant == null) return;

        await _audioPlayback.SpeakAsync(lastAssistant.Content, IsEnglish ? "en-US" : "vi-VN");
    }

    [RelayCommand]
    public async Task GoBackAsync()
    {
        _streamCts?.Cancel();
        await _audioPlayback.StopSpeakingAsync();
        await Shell.Current.GoToAsync("..");
    }
}
