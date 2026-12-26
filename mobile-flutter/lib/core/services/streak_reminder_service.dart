import 'package:flutter/material.dart';
import 'package:flutter_local_notifications/flutter_local_notifications.dart';
import 'package:timezone/data/latest_all.dart' as tz_data;
import 'package:timezone/timezone.dart' as tz;

/// Manages Android local daily streak reminder notifications & immediate test alerts.
class StreakReminderService {
  StreakReminderService();

  static const String channelId = 'nettutos_streak_reminders';
  static const int dailyNotificationId = 4101;
  static const int testNotificationId = 4102;

  final FlutterLocalNotificationsPlugin _plugin = FlutterLocalNotificationsPlugin();
  bool _initialized = false;

  Future<void> initialize() async {
    if (_initialized) return;
    tz_data.initializeTimeZones();

    const androidSettings = AndroidInitializationSettings('@mipmap/ic_launcher');
    const iosSettings = DarwinInitializationSettings(
      requestAlertPermission: false,
      requestBadgePermission: false,
      requestSoundPermission: false,
    );
    const settings = InitializationSettings(android: androidSettings, iOS: iosSettings);
    await _plugin.initialize(settings);
    _initialized = true;
  }

  Future<bool> requestPermission() async {
    await initialize();
    final androidImpl =
        _plugin.resolvePlatformSpecificImplementation<AndroidFlutterLocalNotificationsPlugin>();
    if (androidImpl != null) {
      final granted = await androidImpl.requestNotificationsPermission();
      return granted ?? true;
    }
    return true;
  }

  Future<void> scheduleDaily(TimeOfDay time, {required bool isEnglish}) async {
    await initialize();
    final now = tz.TZDateTime.now(tz.local);
    var scheduled = tz.TZDateTime(tz.local, now.year, now.month, now.day, time.hour, time.minute);
    if (scheduled.isBefore(now)) {
      scheduled = scheduled.add(const Duration(days: 1));
    }

    final details = NotificationDetails(
      android: AndroidNotificationDetails(
        channelId,
        isEnglish ? 'Daily Streak Reminders' : 'Nhắc học giữ Streak hằng ngày',
        channelDescription: isEnglish
            ? 'Daily reminders to protect your NET-Tutos learning streak.'
            : 'Nhắc nhở hằng ngày giúp duy trì chuỗi học tập NET-Tutos.',
        importance: Importance.defaultImportance,
        priority: Priority.defaultPriority,
      ),
      iOS: const DarwinNotificationDetails(),
    );

    await _plugin.zonedSchedule(
      dailyNotificationId,
      isEnglish ? 'Keep your .NET streak alive' : 'Giữ vững chuỗi học .NET của bạn',
      isEnglish
          ? 'Spend 5 minutes on a lesson, quiz, or SQL challenge today.'
          : 'Dành 5 phút học 1 bài, làm quiz hoặc thử thách SQL hôm nay.',
      scheduled,
      details,
      uiLocalNotificationDateInterpretation:
          UILocalNotificationDateInterpretation.absoluteTime,
      androidScheduleMode: AndroidScheduleMode.inexactAllowWhileIdle,
      matchDateTimeComponents: DateTimeComponents.time,
    );
  }

  Future<void> cancelDaily() async {
    await initialize();
    await _plugin.cancel(dailyNotificationId);
  }

  Future<void> sendTestNotification({required bool isEnglish}) async {
    await initialize();
    final details = NotificationDetails(
      android: AndroidNotificationDetails(
        channelId,
        isEnglish ? 'Daily Streak Reminders' : 'Nhắc học giữ Streak hằng ngày',
        channelDescription: isEnglish
            ? 'Daily reminders to protect your NET-Tutos learning streak.'
            : 'Nhắc nhở hằng ngày giúp duy trì chuỗi học tập NET-Tutos.',
        importance: Importance.defaultImportance,
        priority: Priority.defaultPriority,
      ),
      iOS: const DarwinNotificationDetails(),
    );

    await _plugin.show(
      testNotificationId,
      isEnglish ? '.NET Tutos Streak Reminder' : 'Nhắc học .NET Tutos',
      isEnglish
          ? 'Daily streak reminders are configured and working on this device.'
          : 'Thông báo nhắc giữ Streak đã được cấu hình và hoạt động tốt.',
      details,
    );
  }
}
