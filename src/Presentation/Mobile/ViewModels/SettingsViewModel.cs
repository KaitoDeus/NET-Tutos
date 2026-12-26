using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class SettingsViewModel : BaseViewModel
{
    private readonly IThemeService _themeService;
    private readonly IApiService _apiService;

    private bool IsEnglish => string.Equals(_apiService.Language, "en", StringComparison.OrdinalIgnoreCase);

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

    public SettingsViewModel(IThemeService themeService, IApiService apiService)
    {
        _themeService = themeService;
        _apiService = apiService;

        LoadCurrentSettings();
    }

    private void LoadCurrentSettings()
    {
        UpdateLanguageState(_apiService.Language);
        UpdateThemeState(_themeService.CurrentTheme);
        UpdateFontSizeState(_themeService.ReaderFontSize);
        ServerUrl = _apiService.BaseUrl;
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
        InUseBadgeText = en ? "Active" : "Đang dùng";
        FontSectionHeader = en ? "READER FONT SIZE" : "CỠ CHỮ ĐỌC BÀI HỌC";
        LanguageSectionHeader = en ? "LANGUAGE / NGÔN NGỮ" : "NGÔN NGỮ / LANGUAGE";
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
        UpdateLanguageState(normalized);
        UpdateThemeState(_themeService.CurrentTheme);
        ApplyLocalizedLabels();

        ShowStatus(normalized == "en"
            ? "Language switched to English. Return to Home to refresh."
            : "Đã chuyển sang Tiếng Việt. Quay lại Trang chủ để làm mới.");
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
