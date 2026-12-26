using Android.App;
using Android.Content;
using NET_Tutos.Mobile.Core.Services;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.Receivers;

/// <summary>
/// Receives daily streak alarm broadcasts and device boot completions to reschedule reminders.
/// </summary>
[BroadcastReceiver(Enabled = true, Exported = false)]
[IntentFilter(new[] { Intent.ActionBootCompleted })]
public sealed class StreakReminderReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context == null)
        {
            return;
        }

        try
        {
            var isEnabled = Preferences.Default.Get(StreakReminderPreferences.EnabledKey, false);
            if (!isEnabled)
            {
                return;
            }

            if (string.Equals(intent?.Action, Intent.ActionBootCompleted, StringComparison.Ordinal))
            {
                var reminderTime = StreakReminderPreferences.ReadReminderTime();
                AndroidStreakReminderService.ScheduleAlarm(context, reminderTime);
                return;
            }

            var language = Preferences.Default.Get(MobileLocalizationService.LanguagePreferenceKey, "vi");
            var isEnglish = MobileTextFormatter.IsEnglish(language);

            AndroidStreakReminderService.ShowNotification(
                context,
                StreakReminderPreferences.DailyNotificationId,
                StreakReminderPreferences.GetDailyTitle(isEnglish),
                StreakReminderPreferences.GetDailyBody(isEnglish));
        }
        catch
        {
            // Swallow receiver exceptions so the system never crashes the process on background wakeup.
        }
    }
}
