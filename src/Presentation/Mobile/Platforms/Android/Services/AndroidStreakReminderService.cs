using Android.App;
using Android.Content;
using Android.Content.PM;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using NET_Tutos.Mobile.Receivers;

namespace NET_Tutos.Mobile.Services;

/// <summary>
/// Android local notification and AlarmManager scheduler for daily learning streak reminders.
/// </summary>
public sealed class AndroidStreakReminderService : IStreakReminderService
{
    public bool IsEnabled => Preferences.Default.Get(StreakReminderPreferences.EnabledKey, false);

    public TimeSpan ReminderTime => StreakReminderPreferences.ReadReminderTime();

    public async Task<bool> EnsurePermissionAsync()
    {
        var context = global::Android.App.Application.Context;
        EnsureNotificationChannel(context);

        if (!OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            return NotificationManagerCompat.From(context).AreNotificationsEnabled();
        }

        if (ContextCompat.CheckSelfPermission(context, global::Android.Manifest.Permission.PostNotifications) == Permission.Granted)
        {
            return true;
        }

        try
        {
            var status = await MainThread.InvokeOnMainThreadAsync(
                () => Permissions.RequestAsync<Permissions.PostNotifications>()).ConfigureAwait(false);
            if (status == PermissionStatus.Granted)
            {
                return true;
            }
        }
        catch
        {
            // Fallback to direct ActivityCompat request when MAUI permission helper is unavailable.
            var activity = Platform.CurrentActivity;
            if (activity != null)
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                    ActivityCompat.RequestPermissions(
                        activity,
                        new[] { global::Android.Manifest.Permission.PostNotifications },
                        StreakReminderPreferences.PostNotificationsRequestCode)).ConfigureAwait(false);
            }
        }

        return ContextCompat.CheckSelfPermission(context, global::Android.Manifest.Permission.PostNotifications) == Permission.Granted;
    }

    public Task ScheduleDailyAsync(TimeSpan time, bool isEnglish)
    {
        var context = global::Android.App.Application.Context;
        EnsureNotificationChannel(context);
        StreakReminderPreferences.SaveState(true, time);
        ScheduleAlarm(context, time);
        return Task.CompletedTask;
    }

    public Task CancelAsync()
    {
        var context = global::Android.App.Application.Context;
        Preferences.Default.Set(StreakReminderPreferences.EnabledKey, false);
        CancelAlarm(context);
        return Task.CompletedTask;
    }

    public async Task<bool> SendTestNotificationAsync(bool isEnglish)
    {
        var granted = await EnsurePermissionAsync().ConfigureAwait(false);
        if (!granted)
        {
            return false;
        }

        var context = global::Android.App.Application.Context;
        return ShowNotification(
            context,
            StreakReminderPreferences.TestNotificationId,
            StreakReminderPreferences.GetTestTitle(isEnglish),
            StreakReminderPreferences.GetTestBody(isEnglish));
    }

    internal static void EnsureNotificationChannel(Context context)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            return;
        }

        var manager = context.GetSystemService(Context.NotificationService) as NotificationManager;
        if (manager == null)
        {
            return;
        }

        if (manager.GetNotificationChannel(StreakReminderPreferences.ChannelId) != null)
        {
            return;
        }

        var channel = new NotificationChannel(
            StreakReminderPreferences.ChannelId,
            StreakReminderPreferences.ChannelName,
            NotificationImportance.Default)
        {
            Description = StreakReminderPreferences.ChannelDescription
        };

        manager.CreateNotificationChannel(channel);
    }

    internal static void ScheduleAlarm(Context context, TimeSpan time)
    {
        var alarmManager = context.GetSystemService(Context.AlarmService) as AlarmManager;
        if (alarmManager == null)
        {
            return;
        }

        var intent = new Intent(context, typeof(StreakReminderReceiver));
        intent.SetAction(StreakReminderPreferences.ActionDailyReminder);

        var flags = PendingIntentFlags.UpdateCurrent;
        if (OperatingSystem.IsAndroidVersionAtLeast(23))
        {
            flags |= PendingIntentFlags.Immutable;
        }

        var pendingIntent = PendingIntent.GetBroadcast(
            context,
            StreakReminderPreferences.AlarmRequestCode,
            intent,
            flags);

        if (pendingIntent == null)
        {
            return;
        }

        var hour = Math.Clamp(time.Hours, 0, 23);
        var minute = Math.Clamp(time.Minutes, 0, 59);
        var now = DateTime.Now;
        var nextTrigger = new DateTime(now.Year, now.Month, now.Day, hour, minute, 0, DateTimeKind.Local);
        if (nextTrigger <= now)
        {
            nextTrigger = nextTrigger.AddDays(1);
        }

        var triggerAtMillis = new DateTimeOffset(nextTrigger).ToUnixTimeMilliseconds();
        alarmManager.SetInexactRepeating(
            AlarmType.RtcWakeup,
            triggerAtMillis,
            AlarmManager.IntervalDay,
            pendingIntent);
    }

    internal static void CancelAlarm(Context context)
    {
        var alarmManager = context.GetSystemService(Context.AlarmService) as AlarmManager;
        if (alarmManager == null)
        {
            return;
        }

        var intent = new Intent(context, typeof(StreakReminderReceiver));
        intent.SetAction(StreakReminderPreferences.ActionDailyReminder);

        var flags = PendingIntentFlags.NoCreate;
        if (OperatingSystem.IsAndroidVersionAtLeast(23))
        {
            flags |= PendingIntentFlags.Immutable;
        }

        var pendingIntent = PendingIntent.GetBroadcast(
            context,
            StreakReminderPreferences.AlarmRequestCode,
            intent,
            flags);

        if (pendingIntent != null)
        {
            alarmManager.Cancel(pendingIntent);
            pendingIntent.Cancel();
        }
    }

    internal static bool ShowNotification(Context context, int notificationId, string title, string body)
    {
        EnsureNotificationChannel(context);

        if (OperatingSystem.IsAndroidVersionAtLeast(33) &&
            ContextCompat.CheckSelfPermission(context, global::Android.Manifest.Permission.PostNotifications) != Permission.Granted)
        {
            return false;
        }

        var compatManager = NotificationManagerCompat.From(context);
        if (!compatManager.AreNotificationsEnabled())
        {
            return false;
        }

        var openIntent = new Intent(context, typeof(MainActivity));
        openIntent.SetFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop | ActivityFlags.SingleTop);

        var tapFlags = PendingIntentFlags.UpdateCurrent;
        if (OperatingSystem.IsAndroidVersionAtLeast(23))
        {
            tapFlags |= PendingIntentFlags.Immutable;
        }

        var tapPendingIntent = PendingIntent.GetActivity(context, notificationId, openIntent, tapFlags);

        var builder = new NotificationCompat.Builder(context, StreakReminderPreferences.ChannelId)
            .SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo)
            .SetContentTitle(title)
            .SetContentText(body)
            .SetStyle(new NotificationCompat.BigTextStyle().BigText(body))
            .SetPriority(NotificationCompat.PriorityDefault)
            .SetAutoCancel(true);

        if (tapPendingIntent != null)
        {
            builder.SetContentIntent(tapPendingIntent);
        }

        try
        {
            compatManager.Notify(notificationId, builder.Build());
            return true;
        }
        catch
        {
            return false;
        }
    }
}
