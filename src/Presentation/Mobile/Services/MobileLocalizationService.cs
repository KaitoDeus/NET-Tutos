using CommunityToolkit.Mvvm.ComponentModel;
using NET_Tutos.Mobile.Core.Services;

namespace NET_Tutos.Mobile.Services;

/// <summary>
/// Lightweight runtime VI/EN localization service with instant UI refresh (no restart required).
/// </summary>
public partial class MobileLocalizationService : ObservableObject
{
    public const string LanguagePreferenceKey = "net_tutos_mobile_lang";

    private static string _currentLanguage = Preferences.Default.Get(LanguagePreferenceKey, "vi");

    public static string CurrentLanguage
    {
        get => _currentLanguage;
        private set => _currentLanguage = MobileTextFormatter.NormalizeLanguage(value);
    }

    public static bool IsCurrentEnglish => MobileTextFormatter.IsEnglish(CurrentLanguage);

    public static MobileLocalizationService Shared { get; } = new();

    public event EventHandler? LanguageChanged;

    public string Language => CurrentLanguage;
    public bool IsEnglish => MobileTextFormatter.IsEnglish(CurrentLanguage);

    public MobileLocalizationService()
    {
        // Keep static backing field synchronized when resolved via DI.
        CurrentLanguage = Preferences.Default.Get(LanguagePreferenceKey, "vi");
    }

    public string T(string vi, string en) => MobileTextFormatter.T(CurrentLanguage, vi, en);

    public void SetLanguage(string? language)
    {
        var normalized = MobileTextFormatter.NormalizeLanguage(language);
        var changed = !string.Equals(CurrentLanguage, normalized, StringComparison.OrdinalIgnoreCase);

        CurrentLanguage = normalized;
        Preferences.Default.Set(LanguagePreferenceKey, normalized);

        if (changed)
        {
            OnPropertyChanged(nameof(Language));
            OnPropertyChanged(nameof(IsEnglish));
            OnPropertyChanged(string.Empty);
            LanguageChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void SyncFromPreference(string? language) => SetLanguage(language);
}
