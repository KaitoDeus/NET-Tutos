namespace NET_Tutos.Mobile.Services;

/// <summary>
/// Shared preference keys, Android channel identifiers, and localized copy for daily streak reminders.
/// </summary>
public static class StreakReminderPreferences
{
    public const string EnabledKey = "net_tutos_streak_notif_enabled";
    public const string HourKey = "net_tutos_streak_notif_hour";
    public const string MinuteKey = "net_tutos_streak_notif_min";

    public const int DefaultHour = 20;
    public const int DefaultMinute = 0;

    public const string ChannelId = "nettutos_streak_reminders";
    public const string ChannelName = "Daily Streak Reminders";
    public const string ChannelDescription = "Daily reminders to keep your .NET Tutos learning streak alive.";
    public const string ActionDailyReminder = "com.nettutos.mobile.ACTION_STREAK_REMINDER";

    public const int AlarmRequestCode = 3900;
    public const int DailyNotificationId = 3901;
    public const int TestNotificationId = 3902;
    public const int PostNotificationsRequestCode = 3903;

    public static TimeSpan ReadReminderTime()
    {
        var hour = Math.Clamp(Preferences.Default.Get(HourKey, DefaultHour), 0, 23);
        var minute = Math.Clamp(Preferences.Default.Get(MinuteKey, DefaultMinute), 0, 59);
        return new TimeSpan(hour, minute, 0);
    }

    public static void SaveState(bool enabled, TimeSpan time)
    {
        var hour = Math.Clamp(time.Hours, 0, 23);
        var minute = Math.Clamp(time.Minutes, 0, 59);
        Preferences.Default.Set(EnabledKey, enabled);
        Preferences.Default.Set(HourKey, hour);
        Preferences.Default.Set(MinuteKey, minute);
    }

    public static string GetDailyTitle(bool isEnglish) => isEnglish
        ? "Keep your .NET streak alive!"
        : "Đừng để mất chuỗi học .NET!";

    public static string GetDailyBody(bool isEnglish) => isEnglish
        ? "Spend 5 minutes on a lesson, flashcard, or SQL challenge today."
        : "Dành 5 phút ôn 1 bài học, flashcard hoặc thử thách SQL hôm nay nhé.";

    public static string GetTestTitle(bool isEnglish) => isEnglish
        ? ".NET Tutos • Test Reminder"
        : ".NET Tutos • Thông báo thử";

    public static string GetTestBody(bool isEnglish) => isEnglish
        ? "Daily streak reminders are configured and working on this device."
        : "Thông báo nhắc học giữ Streak đang hoạt động tốt trên thiết bị này.";
}

public interface IStreakReminderService
{
    bool IsEnabled { get; }
    TimeSpan ReminderTime { get; }

    Task<bool> EnsurePermissionAsync();
    Task ScheduleDailyAsync(TimeSpan time, bool isEnglish);
    Task CancelAsync();
    Task<bool> SendTestNotificationAsync(bool isEnglish);
}

/// <summary>
/// Fallback no-op implementation for non-Android targets.
/// </summary>
public sealed class NoOpStreakReminderService : IStreakReminderService
{
    public bool IsEnabled => Preferences.Default.Get(StreakReminderPreferences.EnabledKey, false);

    public TimeSpan ReminderTime => StreakReminderPreferences.ReadReminderTime();

    public Task<bool> EnsurePermissionAsync() => Task.FromResult(false);

    public Task ScheduleDailyAsync(TimeSpan time, bool isEnglish)
    {
        StreakReminderPreferences.SaveState(false, time);
        return Task.CompletedTask;
    }

    public Task CancelAsync()
    {
        Preferences.Default.Set(StreakReminderPreferences.EnabledKey, false);
        return Task.CompletedTask;
    }

    public Task<bool> SendTestNotificationAsync(bool isEnglish) => Task.FromResult(false);
}
