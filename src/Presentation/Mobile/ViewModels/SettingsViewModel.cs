using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class SettingsViewModel : BaseViewModel
{
    private readonly IThemeService _themeService;
    private readonly IApiService _apiService;
    private readonly IStreakReminderService _streakReminderService;
    private bool _suppressReminderToggle;

    private bool IsEnglish => MobileLocalizationService.IsCurrentEnglish;

    [ObservableProperty]
    private bool isSystemTheme;

    [ObservableProperty]
    private bool isLightTheme;

    [ObservableProperty]
    private bool isDarkTheme;

    [ObservableProperty]
    private string currentThemeSummary = string.Empty;

    [ObservableProperty]
    private bool fontSizeSmall;

    [ObservableProperty]
    private bool fontSizeNormal;

    [ObservableProperty]
    private bool fontSizeLarge;

    [ObservableProperty]
    private bool isVietnameseLanguage = true;

    [ObservableProperty]
    private bool isEnglishLanguage;

    [ObservableProperty]
    private string currentLanguageSummary = string.Empty;

    [ObservableProperty]
    private string serverUrl = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool hasStatusMessage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotTestingConnection))]
    private bool isTestingConnection;

    public bool IsNotTestingConnection => !IsTestingConnection;

    [ObservableProperty]
    private bool hasConnectionCheckResult;

    [ObservableProperty]
    private bool isConnectionOnline;

    [ObservableProperty]
    private string connectionCheckResultText = string.Empty;

    [ObservableProperty]
    private string backButtonText = "← Quay lại";

    [ObservableProperty]
    private string themeSectionHeader = "GIAO DIỆN & MÀU SẮC";

    [ObservableProperty]
    private string inUseBadgeText = "Đang dùng";

    [ObservableProperty]
    private string fontSectionHeader = "CỠ CHỮ ĐỌC BÀI HỌC";

    [ObservableProperty]
    private string languageSectionHeader = "NGÔN NGỮ / LANGUAGE";

    [ObservableProperty]
    private string apiSectionHeader = "KẾT NỐI MÁY CHỦ API";

    [ObservableProperty]
    private string apiAddressLabel = "Địa chỉ Backend API";

    [ObservableProperty]
    private string saveUrlButtonText = "Lưu địa chỉ";

    [ObservableProperty]
    private string defaultUrlButtonText = "Mặc định";

    [ObservableProperty]
    private string testConnectionButtonText = "Kiểm tra kết nối";

    [ObservableProperty]
    private string dataSectionHeader = "BỘ NHỚ & DỮ LIỆU";

    [ObservableProperty]
    private string cacheTitleText = "Bộ nhớ đệm ứng dụng";

    [ObservableProperty]
    private string cacheDescText = "Làm mới bộ nhớ tạm thời của các bài học và chuyên đề";

    [ObservableProperty]
    private string clearCacheButtonText = "Xóa Cache";

    [ObservableProperty]
    private string appVersionInfo = string.Empty;

    [ObservableProperty]
    private string appTaglineText = "Học lập trình C# 14 & ASP.NET Core 10 Thực Chiến";

    [ObservableProperty]
    private string themeSystemTitle = "Tự động theo hệ thống";

    [ObservableProperty]
    private string themeSystemDesc = "Thích ứng linh hoạt theo cài đặt sáng / tối của máy điện thoại";

    [ObservableProperty]
    private string themeLightTitle = "Chế độ Sáng (Light Mode)";

    [ObservableProperty]
    private string themeLightDesc = "Nền sáng tinh tươm, tương phản cao, tối ưu đọc bài ban ngày";

    [ObservableProperty]
    private string themeDarkTitle = "Chế độ Tối (Dark Mode)";

    [ObservableProperty]
    private string themeDarkDesc = "Nền đen chàm cao cấp, dịu mắt ban đêm, tiết kiệm pin OLED";

    [ObservableProperty]
    private string fontSmallLabel = "Nhỏ";

    [ObservableProperty]
    private string fontNormalLabel = "Chuẩn";

    [ObservableProperty]
    private string fontLargeLabel = "Lớn";

    [ObservableProperty]
    private string vietnameseSubtitle = "VI • Mặc định";

    [ObservableProperty]
    private string englishSubtitle = "EN • API song ngữ";

    [ObservableProperty]
    private bool isStreakReminderEnabled;

    [ObservableProperty]
    private TimeSpan streakReminderTime = new(StreakReminderPreferences.DefaultHour, StreakReminderPreferences.DefaultMinute, 0);

    [ObservableProperty]
    private string streakSectionHeader = "NHẮC HỌC GIỮ STREAK";

    [ObservableProperty]
    private string streakToggleTitle = "Nhắc học hằng ngày";

    [ObservableProperty]
    private string streakToggleDesc = "Gửi thông báo cục bộ mỗi ngày để duy trì chuỗi học tập";

    [ObservableProperty]
    private string streakTimeLabel = "Giờ nhắc hằng ngày";

    [ObservableProperty]
    private string streakSaveButtonText = "Lưu lịch nhắc";

    [ObservableProperty]
    private string streakTestButtonText = "Gửi thử thông báo";

    [ObservableProperty]
    private string streakStatusText = string.Empty;

    [ObservableProperty]
    private bool hasStreakStatus;

    public SettingsViewModel(
        IThemeService themeService,
        IApiService apiService,
        IStreakReminderService streakReminderService)
    {
        _themeService = themeService;
        _apiService = apiService;
        _streakReminderService = streakReminderService;

        LoadCurrentSettings();

        var weakSelf = new WeakReference<SettingsViewModel>(this);
        MobileLocalizationService.Shared.LanguageChanged += (_, _) =>
        {
            if (weakSelf.TryGetTarget(out var vm))
            {
                MainThread.BeginInvokeOnMainThread(vm.RefreshLocalizedState);
            }
        };
    }

    private void LoadCurrentSettings()
    {
        _suppressReminderToggle = true;
        try
        {
            IsStreakReminderEnabled = _streakReminderService.IsEnabled;
            StreakReminderTime = _streakReminderService.ReminderTime;
        }
        finally
        {
            _suppressReminderToggle = false;
        }

        UpdateLanguageState(_apiService.Language);
        UpdateThemeState(_themeService.CurrentTheme);
        UpdateFontSizeState(_themeService.ReaderFontSize);
        ServerUrl = _apiService.BaseUrl;
        ApplyLocalizedLabels();
    }

    private void RefreshLocalizedState()
    {
        UpdateLanguageState(MobileLocalizationService.CurrentLanguage);
        UpdateThemeState(_themeService.CurrentTheme);
        ApplyLocalizedLabels();
    }

    private static string GetSafeAppVersion()
    {
        try
        {
            var version = AppInfo.Current.VersionString;
            return string.IsNullOrWhiteSpace(version) ? "1.1.0" : version;
        }
        catch
        {
            return "1.1.0";
        }
    }

    private void ApplyLocalizedLabels()
    {
        var en = IsEnglish;
        var version = GetSafeAppVersion();

        Title = en ? "System Settings" : "Cài Đặt Hệ Thống";
        BackButtonText = en ? "← Back" : "← Quay lại";
        ThemeSectionHeader = en ? "APPEARANCE & THEME" : "GIAO DIỆN & MÀU SẮC";
        ThemeSystemTitle = en ? "Follow System" : "Tự động theo hệ thống";
        ThemeSystemDesc = en
            ? "Automatically adapt to your device light or dark mode"
            : "Thích ứng linh hoạt theo cài đặt sáng / tối của máy điện thoại";
        ThemeLightTitle = en ? "Light Mode" : "Chế độ Sáng (Light Mode)";
        ThemeLightDesc = en
            ? "Crisp bright surfaces with high contrast for daytime reading"
            : "Nền sáng tinh tươm, tương phản cao, tối ưu đọc bài ban ngày";
        ThemeDarkTitle = en ? "Dark Mode" : "Chế độ Tối (Dark Mode)";
        ThemeDarkDesc = en
            ? "Deep indigo dark surfaces for comfortable night reading"
            : "Nền đen chàm cao cấp, dịu mắt ban đêm, tiết kiệm pin OLED";
        InUseBadgeText = en ? "Active" : "Đang dùng";
        FontSectionHeader = en ? "READER FONT SIZE" : "CỠ CHỮ ĐỌC BÀI HỌC";
        FontSmallLabel = en ? "Small" : "Nhỏ";
        FontNormalLabel = en ? "Normal" : "Chuẩn";
        FontLargeLabel = en ? "Large" : "Lớn";
        LanguageSectionHeader = en ? "LANGUAGE / NGÔN NGỮ" : "NGÔN NGỮ / LANGUAGE";
        VietnameseSubtitle = en ? "VI • Default" : "VI • Mặc định";
        EnglishSubtitle = en ? "EN • Bilingual API" : "EN • API song ngữ";
        StreakSectionHeader = en ? "DAILY STREAK REMINDER" : "NHẮC HỌC GIỮ STREAK";
        StreakToggleTitle = en ? "Daily Study Reminder" : "Nhắc học hằng ngày";
        StreakToggleDesc = en
            ? "Schedule a local notification each day to protect your learning streak"
            : "Gửi thông báo cục bộ mỗi ngày để duy trì chuỗi học tập";
        StreakTimeLabel = en ? "Reminder Time" : "Giờ nhắc hằng ngày";
        StreakSaveButtonText = en ? "Save Schedule" : "Lưu lịch nhắc";
        StreakTestButtonText = en ? "Send Test Notification" : "Gửi thử thông báo";
        ApiSectionHeader = en ? "API SERVER CONNECTION" : "KẾT NỐI MÁY CHỦ API";
        ApiAddressLabel = en ? "Backend API Address" : "Địa chỉ Backend API";
        SaveUrlButtonText = en ? "Save Address" : "Lưu địa chỉ";
        DefaultUrlButtonText = en ? "Default" : "Mặc định";
        TestConnectionButtonText = IsTestingConnection
            ? (en ? "Testing..." : "Đang kiểm tra...")
            : (en ? "Test Connection" : "Kiểm tra kết nối");
        DataSectionHeader = en ? "STORAGE & CACHE" : "BỘ NHỚ & DỮ LIỆU";
        CacheTitleText = en ? "Application Cache" : "Bộ nhớ đệm ứng dụng";
        CacheDescText = en
            ? "Clear temporary TTS and transient cache files (keeps offline tutorials)"
            : "Làm mới bộ nhớ tạm thời (giữ lại bài học đã lưu ngoại tuyến)";
        ClearCacheButtonText = en ? "Clear Cache" : "Xóa Cache";
        AppVersionInfo = en
            ? $".NET 10 MAUI Client • Version {version}"
            : $".NET 10 MAUI Client • Phiên bản {version}";
        AppTaglineText = en
            ? "Hands-on C# 14 & ASP.NET Core 10 Learning"
            : "Học lập trình C# 14 & ASP.NET Core 10 Thực Chiến";
    }

    private void UpdateThemeState(ThemeMode mode)
    {
        IsSystemTheme = mode == ThemeMode.System;
        IsLightTheme = mode == ThemeMode.Light;
        IsDarkTheme = mode == ThemeMode.Dark;

        var en = IsEnglish;
        CurrentThemeSummary = mode switch
        {
            ThemeMode.Light => en
                ? "Using Light Mode"
                : "Đang sử dụng Giao diện Sáng (Light Mode)",
            ThemeMode.Dark => en
                ? "Using Dark Mode"
                : "Đang sử dụng Giao diện Tối (Dark Mode)",
            _ => en
                ? "Following device system appearance"
                : "Đang tự động theo cài đặt hệ thống của thiết bị"
        };
    }

    private void UpdateFontSizeState(int size)
    {
        FontSizeSmall = size <= 13;
        FontSizeNormal = size is > 13 and < 17;
        FontSizeLarge = size >= 17;
    }

    private void UpdateLanguageState(string language)
    {
        var isEn = string.Equals(language, "en", StringComparison.OrdinalIgnoreCase);
        IsEnglishLanguage = isEn;
        IsVietnameseLanguage = !isEn;
        CurrentLanguageSummary = isEn
            ? "Using English — tutorials and roadmap request ?culture=en"
            : "Đang sử dụng Tiếng Việt (mặc định)";
    }

    [RelayCommand]
    private void SelectTheme(string theme)
    {
        var mode = theme?.ToLowerInvariant() switch
        {
            "light" => ThemeMode.Light,
            "dark" => ThemeMode.Dark,
            _ => ThemeMode.System
        };

        _themeService.SetTheme(mode);
        UpdateThemeState(mode);

        var en = IsEnglish;
        ShowStatus(mode switch
        {
            ThemeMode.Light => en ? "Switched to Light Mode." : "Đã chuyển sang Giao diện Sáng.",
            ThemeMode.Dark => en ? "Switched to Dark Mode." : "Đã chuyển sang Giao diện Tối.",
            _ => en ? "Switched to System Default theme." : "Đã chuyển sang Chế độ Tự động theo Hệ thống."
        });
    }

    [RelayCommand]
    private void SelectFontSize(string size)
    {
        var targetSize = size?.ToLowerInvariant() switch
        {
            "small" => 13,
            "large" => 17,
            _ => 15
        };

        _themeService.SetReaderFontSize(targetSize);
        UpdateFontSizeState(targetSize);

        ShowStatus(IsEnglish
            ? $"Updated reader font size: {targetSize}sp."
            : $"Đã cập nhật cỡ chữ bài đọc: {targetSize}sp.");
    }

    [RelayCommand]
    private void SelectLanguage(string language)
    {
        var normalized = !string.IsNullOrWhiteSpace(language) && language.Trim().StartsWith("en", StringComparison.OrdinalIgnoreCase)
            ? "en"
            : "vi";

        _apiService.Language = normalized;
        MobileLocalizationService.Shared.SetLanguage(normalized);
        UpdateLanguageState(normalized);
        UpdateThemeState(_themeService.CurrentTheme);
        ApplyLocalizedLabels();

        if (IsStreakReminderEnabled)
        {
            _ = _streakReminderService.ScheduleDailyAsync(StreakReminderTime, normalized == "en");
        }

        ShowStatus(normalized == "en"
            ? "Language switched to English immediately."
            : "Đã chuyển sang Tiếng Việt ngay lập tức.");
    }

    partial void OnIsStreakReminderEnabledChanged(bool value)
    {
        if (_suppressReminderToggle)
        {
            return;
        }

        _ = ApplyStreakReminderToggleAsync(value);
    }

    private async Task ApplyStreakReminderToggleAsync(bool enable)
    {
        var en = IsEnglish;
        if (!enable)
        {
            await _streakReminderService.CancelAsync();
            ShowStreakStatus(en
                ? "Daily streak reminder turned off."
                : "Đã tắt nhắc học hằng ngày.");
            return;
        }

        var granted = await _streakReminderService.EnsurePermissionAsync();
        if (!granted)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _suppressReminderToggle = true;
                IsStreakReminderEnabled = false;
                _suppressReminderToggle = false;
                ShowStreakStatus(en
                    ? "Notification permission was denied or is unsupported on this device."
                    : "Chưa được cấp quyền thông báo (hoặc thiết bị không hỗ trợ).");
            });
            return;
        }

        await _streakReminderService.ScheduleDailyAsync(StreakReminderTime, en);
        MainThread.BeginInvokeOnMainThread(() =>
            ShowStreakStatus(en
                ? $"Daily reminder scheduled for {StreakReminderTime:hh\\:mm}."
                : $"Đã lên lịch nhắc học hằng ngày lúc {StreakReminderTime:hh\\:mm}."));
    }

    [RelayCommand]
    private async Task SaveStreakReminderAsync()
    {
        var en = IsEnglish;
        var granted = await _streakReminderService.EnsurePermissionAsync();
        if (!granted)
        {
            _suppressReminderToggle = true;
            IsStreakReminderEnabled = false;
            _suppressReminderToggle = false;
            ShowStreakStatus(en
                ? "Notification permission is required to schedule daily reminders."
                : "Cần cấp quyền thông báo để lên lịch nhắc học hằng ngày.");
            return;
        }

        await _streakReminderService.ScheduleDailyAsync(StreakReminderTime, en);
        _suppressReminderToggle = true;
        IsStreakReminderEnabled = true;
        _suppressReminderToggle = false;

        ShowStreakStatus(en
            ? $"Saved daily reminder at {StreakReminderTime:hh\\:mm}."
            : $"Đã lưu lịch nhắc học hằng ngày lúc {StreakReminderTime:hh\\:mm}.");
    }

    [RelayCommand]
    private async Task SendTestReminderAsync()
    {
        var en = IsEnglish;
        var sent = await _streakReminderService.SendTestNotificationAsync(en);
        ShowStreakStatus(sent
            ? (en
                ? "Test notification sent! Check your notification shade."
                : "Đã gửi thông báo thử! Kiểm tra thanh thông báo.")
            : (en
                ? "Could not send test notification (permission denied or unsupported platform)."
                : "Không thể gửi thông báo thử (chưa có quyền hoặc nền tảng không hỗ trợ)."));
    }

    private void ShowStreakStatus(string message)
    {
        StreakStatusText = message;
        HasStreakStatus = true;
        ShowStatus(message);
    }

    [RelayCommand]
    private void SaveServerUrl()
    {
        if (string.IsNullOrWhiteSpace(ServerUrl))
        {
            ShowStatus(IsEnglish ? "API address cannot be empty." : "Địa chỉ API không được để trống.");
            return;
        }

        try
        {
            _apiService.BaseUrl = ServerUrl.Trim();
            ShowStatus(IsEnglish ? "Saved new backend API address." : "Đã lưu địa chỉ API máy chủ mới.");
        }
        catch (Exception ex)
        {
            ShowStatus(IsEnglish
                ? $"Invalid API address: {ex.Message}"
                : $"Địa chỉ API không hợp lệ: {ex.Message}");
        }
    }

    [RelayCommand]
    private void ResetDefaultServerUrl()
    {
        const string defaultUrl = "http://10.0.2.2:5000/api/mobile";
        ServerUrl = defaultUrl;
        _apiService.BaseUrl = defaultUrl;
        HasConnectionCheckResult = false;
        ShowStatus(IsEnglish
            ? "Restored default server address (10.0.2.2:5000)."
            : "Đã khôi phục địa chỉ máy chủ mặc định (10.0.2.2:5000).");
    }

    [RelayCommand]
    private async Task TestConnectionAsync()
    {
        if (IsTestingConnection) return;

        IsTestingConnection = true;
        HasConnectionCheckResult = false;
        ApplyLocalizedLabels();

        try
        {
            var result = await _apiService.TestConnectionAsync(ServerUrl?.Trim());
            IsConnectionOnline = result.IsOnline;
            HasConnectionCheckResult = true;

            if (result.IsOnline)
            {
                ConnectionCheckResultText = IsEnglish
                    ? $"Connected ({result.CategoryCount} tracks • {result.ElapsedMs} ms)"
                    : $"Kết nối thành công ({result.CategoryCount} chuyên đề • {result.ElapsedMs} ms)";
                ShowStatus(ConnectionCheckResultText);
            }
            else
            {
                ConnectionCheckResultText = IsEnglish
                    ? $"Offline — unreachable ({result.ElapsedMs} ms)"
                    : $"Ngoại tuyến — không kết nối được ({result.ElapsedMs} ms)";
                ShowStatus(string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? ConnectionCheckResultText
                    : $"{ConnectionCheckResultText}: {result.ErrorMessage}");
            }
        }
        finally
        {
            IsTestingConnection = false;
            ApplyLocalizedLabels();
        }
    }

    [RelayCommand]
    private async Task ClearCacheAsync()
    {
        ShowStatus(IsEnglish ? "Clearing cache..." : "Đang dọn dẹp bộ nhớ đệm...");
        try
        {
            int removedFiles = await Task.Run(() =>
            {
                int count = 0;
                var cacheDir = FileSystem.CacheDirectory;
                if (Directory.Exists(cacheDir))
                {
                    foreach (var file in Directory.EnumerateFiles(cacheDir, "*", SearchOption.AllDirectories))
                    {
                        try
                        {
                            File.Delete(file);
                            count++;
                        }
                        catch
                        {
                            // Ignore transient locked files
                        }
                    }
                }
                return count;
            });

            ShowStatus(IsEnglish
                ? $"Cleared cache ({removedFiles} temporary files)."
                : $"Đã làm sạch bộ nhớ đệm ({removedFiles} tệp tạm).");
        }
        catch (Exception ex)
        {
            ShowStatus(IsEnglish
                ? $"Could not clear cache: {ex.Message}"
                : $"Không thể dọn bộ nhớ đệm: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private void ShowStatus(string message)
    {
        StatusMessage = message;
        HasStatusMessage = true;
    }
}
