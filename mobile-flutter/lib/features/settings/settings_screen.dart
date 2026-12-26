import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/endpoints/mobile_endpoint_resolver.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

class SettingsScreen extends ConsumerStatefulWidget {
  const SettingsScreen({super.key});

  @override
  ConsumerState<SettingsScreen> createState() => _SettingsScreenState();
}

class _SettingsScreenState extends ConsumerState<SettingsScreen> {
  late final TextEditingController _urlController;
  bool _streakEnabled = false;
  TimeOfDay _streakTime = const TimeOfDay(hour: 20, minute: 0);

  bool _isSavingSchedule = false;
  bool _isSendingTest = false;
  bool _isTestingConnection = false;
  bool _isClearingCache = false;

  ApiConnectionCheckResult? _connectionResult;
  _StatusNotice? _status;

  @override
  void initState() {
    super.initState();
    final prefs = ref.read(sharedPrefsProvider);
    _urlController = TextEditingController(text: ref.read(serverUrlProvider));
    _streakEnabled = prefs.getBool(PrefKeys.streakEnabled) ?? false;
    _streakTime = TimeOfDay(
      hour: prefs.getInt(PrefKeys.streakHour) ?? 20,
      minute: prefs.getInt(PrefKeys.streakMinute) ?? 0,
    );
  }

  @override
  void dispose() {
    _urlController.dispose();
    super.dispose();
  }

  Color _indigoInk(BuildContext context) =>
      context.isDark ? const Color(0xFFB4A1F7) : AppTokens.primary;

  String _formatTime(TimeOfDay time) {
    final hh = time.hour.toString().padLeft(2, '0');
    final mm = time.minute.toString().padLeft(2, '0');
    return '$hh:$mm';
  }

  void _setStatus(String message, {bool isError = false, bool isWarning = false}) {
    if (!mounted) return;
    setState(() {
      _status = _StatusNotice(message: message, isError: isError, isWarning: isWarning);
    });
  }

  Future<void> _selectLanguage(String langCode) async {
    final current = ref.read(languageProvider);
    if (current == langCode) return;

    await ref.read(languageProvider.notifier).setLanguage(langCode);
    if (!mounted) return;
    ref.read(dataRefreshTickProvider.notifier).state++;

    if (_streakEnabled) {
      try {
        await ref
            .read(streakReminderServiceProvider)
            .scheduleDaily(_streakTime, isEnglish: langCode == 'en');
      } catch (_) {
        // Ignore platform scheduling failures during live language toggle.
      }
    }

    if (!mounted) return;
    final s = ref.read(stringsProvider);
    _setStatus(
      s.t(
        'Đã chuyển ngôn ngữ sang Tiếng Việt.',
        'Switched language to English.',
      ),
    );
  }

  Future<void> _pickReminderTime() async {
    final picked = await showTimePicker(
      context: context,
      initialTime: _streakTime,
    );
    if (picked != null && mounted) {
      setState(() => _streakTime = picked);
    }
  }

  Future<void> _saveStreakSchedule() async {
    if (_isSavingSchedule) return;
    setState(() => _isSavingSchedule = true);

    final prefs = ref.read(sharedPrefsProvider);
    final reminder = ref.read(streakReminderServiceProvider);
    final s = ref.read(stringsProvider);

    try {
      if (_streakEnabled) {
        final granted = await reminder.requestPermission();
        if (!granted) {
          await prefs.setBool(PrefKeys.streakEnabled, false);
          if (!mounted) return;
          setState(() => _streakEnabled = false);
          _setStatus(
            s.t(
              'Chưa được cấp quyền thông báo. Hãy bật quyền thông báo trong cài đặt thiết bị.',
              'Notification permission denied. Enable notifications in device settings.',
            ),
            isError: true,
          );
          return;
        }
        await reminder.scheduleDaily(_streakTime, isEnglish: s.isEn);
      } else {
        await reminder.cancelDaily();
      }

      await prefs.setBool(PrefKeys.streakEnabled, _streakEnabled);
      await prefs.setInt(PrefKeys.streakHour, _streakTime.hour);
      await prefs.setInt(PrefKeys.streakMinute, _streakTime.minute);

      if (!mounted) return;
      final formatted = _formatTime(_streakTime);
      _setStatus(
        _streakEnabled
            ? s.t(
                'Đã lưu lịch nhắc học hằng ngày lúc $formatted.',
                'Daily streak reminder saved for $formatted.',
              )
            : s.t(
                'Đã tắt thông báo nhắc học hằng ngày.',
                'Daily streak reminder disabled.',
              ),
      );
    } catch (e) {
      if (!mounted) return;
      _setStatus(
        s.t('Không thể lưu lịch thông báo: $e', 'Failed to save reminder schedule: $e'),
        isError: true,
      );
    } finally {
      if (mounted) {
        setState(() => _isSavingSchedule = false);
      }
    }
  }

  Future<void> _sendTestNotification() async {
    if (_isSendingTest) return;
    setState(() => _isSendingTest = true);

    final reminder = ref.read(streakReminderServiceProvider);
    final s = ref.read(stringsProvider);

    try {
      final granted = await reminder.requestPermission();
      if (!granted) {
        if (!mounted) return;
        _setStatus(
          s.t(
            'Chưa được cấp quyền gửi thông báo trên thiết bị này.',
            'Notification permission is required to send a test alert.',
          ),
          isError: true,
        );
        return;
      }

      await reminder.sendTestNotification(isEnglish: s.isEn);
      if (!mounted) return;
      _setStatus(
        s.t(
          'Đã gửi thông báo thử nghiệm.',
          'Test notification sent.',
        ),
      );
    } catch (e) {
      if (!mounted) return;
      _setStatus(
        s.t('Không thể gửi thông báo thử nghiệm: $e', 'Failed to send test notification: $e'),
        isError: true,
      );
    } finally {
      if (mounted) {
        setState(() => _isSendingTest = false);
      }
    }
  }

  Future<void> _saveServerUrl() async {
    await ref.read(serverUrlProvider.notifier).setUrl(_urlController.text);
    if (!mounted) return;
    final normalized = ref.read(serverUrlProvider);
    _urlController.text = normalized;
    ref.read(dataRefreshTickProvider.notifier).state++;
    final s = ref.read(stringsProvider);
    _setStatus(
      s.t(
        'Đã lưu địa chỉ API: $normalized',
        'Saved API server URL: $normalized',
      ),
    );
  }

  Future<void> _resetServerUrl() async {
    const def = MobileEndpointResolver.defaultMobileApiBase;
    _urlController.text = def;
    await ref.read(serverUrlProvider.notifier).setUrl(def);
    if (!mounted) return;
    ref.read(dataRefreshTickProvider.notifier).state++;
    final s = ref.read(stringsProvider);
    _setStatus(
      s.t(
        'Đã đặt lại API về mặc định: $def',
        'Reset API server URL to default: $def',
      ),
    );
  }

  Future<void> _testConnection() async {
    if (_isTestingConnection) return;
    setState(() {
      _isTestingConnection = true;
      _connectionResult = null;
    });

    final api = ref.read(apiClientProvider);
    final s = ref.read(stringsProvider);
    final previousUrl = api.baseUrl;
    final candidate = _urlController.text.trim();

    if (candidate.isNotEmpty) {
      api.baseUrl = candidate;
    }

    try {
      final result = await api.testConnection();
      if (!mounted) return;
      setState(() => _connectionResult = result);
      if (result.isSuccess) {
        _setStatus(
          s.t(
            'Kết nối thành công (${result.elapsedMs} ms, ${result.categoryCount} danh mục).',
            'Connection OK (${result.elapsedMs} ms, ${result.categoryCount} categories).',
          ),
        );
      } else {
        _setStatus(
          s.t(
            'Kết nối thất bại (${result.elapsedMs} ms): ${result.errorMessage ?? 'Lỗi không xác định'}',
            'Connection failed (${result.elapsedMs} ms): ${result.errorMessage ?? 'Unknown error'}',
          ),
          isError: true,
        );
      }
    } finally {
      if (candidate.isNotEmpty && previousUrl != candidate) {
        api.baseUrl = previousUrl;
      }
      if (mounted) {
        setState(() => _isTestingConnection = false);
      }
    }
  }

  Future<void> _clearTempCache() async {
    if (_isClearingCache) return;
    setState(() => _isClearingCache = true);

    final api = ref.read(apiClientProvider);
    final s = ref.read(stringsProvider);
    try {
      final removed = await api.clearTempCache();
      if (!mounted) return;
      _setStatus(
        s.t(
          'Đã xoá $removed tệp tạm. Các bài học ngoại tuyến vẫn được giữ nguyên.',
          'Cleared $removed temporary file(s). Offline tutorials are preserved.',
        ),
      );
    } catch (e) {
      if (!mounted) return;
      _setStatus(
        s.t('Không thể xoá bộ nhớ tạm: $e', 'Failed to clear cache: $e'),
        isError: true,
      );
    } finally {
      if (mounted) {
        setState(() => _isClearingCache = false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final themeMode = ref.watch(themeModeProvider);
    final fontSize = ref.watch(readerFontSizeProvider);
    final language = ref.watch(languageProvider);
    final indigoInk = _indigoInk(context);

    return Scaffold(
      backgroundColor: context.canvasColor,
      appBar: AppBar(
        leading: IconButton(
          icon: const Icon(Icons.arrow_back),
          tooltip: s.back,
          onPressed: () {
            if (context.canPop()) {
              context.pop();
            } else {
              context.go('/');
            }
          },
        ),
        title: Text(s.settings),
      ),
      body: ListView(
        padding: const EdgeInsets.fromLTRB(16, 16, 16, 32),
        children: [
          if (_status != null) ...[
            _buildStatusBanner(context, _status!),
            const SizedBox(height: 16),
          ],

          _SectionLabel(label: s.t('GIAO DIỆN', 'APPEARANCE')),
          const SizedBox(height: 8),
          _buildAppearanceOption(
            context,
            mode: ThemeMode.system,
            activeMode: themeMode,
            icon: Icons.brightness_auto_outlined,
            title: s.t('Theo hệ thống', 'System'),
            subtitle: s.t('Tự động đồng bộ theo thiết bị', 'Follow device theme'),
            indigoInk: indigoInk,
          ),
          const SizedBox(height: 8),
          _buildAppearanceOption(
            context,
            mode: ThemeMode.light,
            activeMode: themeMode,
            icon: Icons.light_mode_outlined,
            title: s.t('Sáng', 'Light'),
            subtitle: s.t('Nền Slate sáng, độ tương phản cao', 'High-contrast Slate surface'),
            indigoInk: indigoInk,
          ),
          const SizedBox(height: 8),
          _buildAppearanceOption(
            context,
            mode: ThemeMode.dark,
            activeMode: themeMode,
            icon: Icons.dark_mode_outlined,
            title: s.t('Tối', 'Dark'),
            subtitle: s.t('Nền Deep Zinc dịu mắt ban đêm', 'Deep Zinc dark surface'),
            indigoInk: indigoInk,
          ),

          const SizedBox(height: 22),
          _SectionLabel(label: s.t('CỠ CHỮ ĐỌC BÀI', 'READER FONT SIZE')),
          const SizedBox(height: 8),
          Row(
            children: [
              Expanded(
                child: _FontSizeOptionCard(
                  sizeLabel: '13sp',
                  title: s.t('Nhỏ', 'Small'),
                  selected: (fontSize - 13).abs() < 0.5,
                  indigoInk: indigoInk,
                  onTap: () => ref.read(readerFontSizeProvider.notifier).setSize(13),
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: _FontSizeOptionCard(
                  sizeLabel: '15sp',
                  title: s.t('Vừa', 'Normal'),
                  selected: (fontSize - 15).abs() < 0.5,
                  indigoInk: indigoInk,
                  onTap: () => ref.read(readerFontSizeProvider.notifier).setSize(15),
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: _FontSizeOptionCard(
                  sizeLabel: '17sp',
                  title: s.t('Lớn', 'Large'),
                  selected: (fontSize - 17).abs() < 0.5,
                  indigoInk: indigoInk,
                  onTap: () => ref.read(readerFontSizeProvider.notifier).setSize(17),
                ),
              ),
            ],
          ),

          const SizedBox(height: 22),
          _SectionLabel(label: s.t('NGÔN NGỮ', 'LANGUAGE')),
          const SizedBox(height: 8),
          Row(
            children: [
              Expanded(
                child: _LanguageOptionCard(
                  code: 'VI',
                  title: 'Tiếng Việt',
                  selected: language == 'vi',
                  indigoInk: indigoInk,
                  onTap: () => _selectLanguage('vi'),
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: _LanguageOptionCard(
                  code: 'EN',
                  title: 'English',
                  selected: language == 'en',
                  indigoInk: indigoInk,
                  onTap: () => _selectLanguage('en'),
                ),
              ),
            ],
          ),

          const SizedBox(height: 22),
          _SectionLabel(label: s.t('NHẮC HỌC GIỮ STREAK', 'DAILY STREAK REMINDER')),
          const SizedBox(height: 8),
          _buildStreakReminderCard(context, s),

          const SizedBox(height: 22),
          _SectionLabel(label: s.t('MÁY CHỦ BACKEND API', 'BACKEND API SERVER')),
          const SizedBox(height: 8),
          _buildServerCard(context, s),

          const SizedBox(height: 22),
          _SectionLabel(label: s.t('BỘ NHỚ ĐỆM & DỮ LIỆU', 'CACHE & DATA')),
          const SizedBox(height: 8),
          _buildCacheCard(context, s),

          const SizedBox(height: 28),
          Center(
            child: Text(
              'Flutter Client • v1.1.0',
              style: TextStyle(
                fontSize: 12,
                fontFamily: AppTokens.monoFontFamily,
                fontWeight: FontWeight.w500,
                color: context.textMuted,
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildStatusBanner(BuildContext context, _StatusNotice status) {
    final border = status.isError
        ? AppTokens.danger
        : (status.isWarning ? AppTokens.warning : AppTokens.success);
    final icon = status.isError
        ? Icons.error_outline
        : (status.isWarning ? Icons.warning_amber_outlined : Icons.check_circle_outline);

    return DevCard(
      borderColor: border,
      padding: const EdgeInsets.fromLTRB(12, 10, 6, 10),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.center,
        children: [
          Icon(icon, size: 18, color: border),
          const SizedBox(width: 10),
          Expanded(
            child: Text(
              status.message,
              style: TextStyle(
                fontSize: 13,
                fontWeight: FontWeight.w500,
                color: context.textPrimary,
                height: 1.4,
              ),
            ),
          ),
          IconButton(
            icon: Icon(Icons.close, size: 16, color: context.textMuted),
            visualDensity: VisualDensity.compact,
            onPressed: () => setState(() => _status = null),
          ),
        ],
      ),
    );
  }

  Widget _buildAppearanceOption(
    BuildContext context, {
    required ThemeMode mode,
    required ThemeMode activeMode,
    required IconData icon,
    required String title,
    required String subtitle,
    required Color indigoInk,
  }) {
    final selected = mode == activeMode;
    return DevCard(
      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 12),
      borderColor: selected ? AppTokens.primary : context.borderSubtle,
      color: selected ? context.primarySubtle : context.surfaceColor,
      onTap: () => ref.read(themeModeProvider.notifier).setTheme(mode),
      child: Row(
        children: [
          Container(
            width: 34,
            height: 34,
            decoration: BoxDecoration(
              color: selected ? context.surfaceColor : context.subtleColor,
              borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              border: Border.all(
                color: selected ? AppTokens.primary : context.borderSubtle,
                width: 1,
              ),
            ),
            child: Icon(
              icon,
              size: 18,
              color: selected ? indigoInk : context.textSecondary,
            ),
          ),
          const SizedBox(width: 12),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  title,
                  style: Theme.of(context).textTheme.titleSmall?.copyWith(fontSize: 14),
                ),
                const SizedBox(height: 1),
                Text(
                  subtitle,
                  style: TextStyle(fontSize: 12, color: context.textSecondary),
                ),
              ],
            ),
          ),
          if (selected) Icon(Icons.check, size: 20, color: indigoInk),
        ],
      ),
    );
  }

  Widget _buildStreakReminderCard(BuildContext context, AppStrings s) {
    return DevCard(
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SwitchListTile(
            contentPadding: EdgeInsets.zero,
            dense: true,
            title: Text(
              s.t('Bật nhắc học hằng ngày', 'Enable daily reminder'),
              style: Theme.of(context).textTheme.titleSmall?.copyWith(fontSize: 14),
            ),
            subtitle: Text(
              s.t(
                'Nhắc ngắn 5 phút mỗi ngày để giữ chuỗi học tập.',
                'A gentle daily nudge to protect your streak.',
              ),
              style: TextStyle(fontSize: 12, color: context.textSecondary),
            ),
            value: _streakEnabled,
            onChanged: (value) => setState(() => _streakEnabled = value),
          ),
          const SizedBox(height: 10),
          Divider(color: context.borderSubtle, height: 1),
          const SizedBox(height: 12),
          Text(
            s.t('Giờ nhắc', 'Reminder time'),
            style: TextStyle(
              fontSize: 12,
              fontWeight: FontWeight.w600,
              color: context.textSecondary,
            ),
          ),
          const SizedBox(height: 6),
          Material(
            color: context.subtleColor,
            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
            child: InkWell(
              borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              onTap: _pickReminderTime,
              child: Container(
                padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 11),
                decoration: BoxDecoration(
                  borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                  border: Border.all(color: context.borderSubtle, width: 1),
                ),
                child: Row(
                  children: [
                    Icon(Icons.schedule_outlined, size: 18, color: context.textSecondary),
                    const SizedBox(width: 10),
                    Text(
                      _formatTime(_streakTime),
                      style: TextStyle(
                        fontSize: 15,
                        fontFamily: AppTokens.monoFontFamily,
                        fontWeight: FontWeight.w700,
                        color: context.textPrimary,
                      ),
                    ),
                    const Spacer(),
                    Text(
                      s.t('Đổi giờ', 'Change'),
                      style: TextStyle(
                        fontSize: 13,
                        fontWeight: FontWeight.w600,
                        color: _indigoInk(context),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ),
          const SizedBox(height: 12),
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: [
              ElevatedButton.icon(
                onPressed: _isSavingSchedule ? null : _saveStreakSchedule,
                icon: _isSavingSchedule
                    ? const SizedBox(
                        width: 14,
                        height: 14,
                        child: CircularProgressIndicator(
                          strokeWidth: 2,
                          color: Colors.white,
                        ),
                      )
                    : const Icon(Icons.notifications_active_outlined, size: 16),
                label: Text(s.t('Lưu lịch', 'Save Schedule')),
              ),
              OutlinedButton.icon(
                onPressed: _isSendingTest ? null : _sendTestNotification,
                icon: _isSendingTest
                    ? SizedBox(
                        width: 14,
                        height: 14,
                        child: CircularProgressIndicator(
                          strokeWidth: 2,
                          color: context.textPrimary,
                        ),
                      )
                    : const Icon(Icons.send_outlined, size: 16),
                label: Text(s.t('Gửi thử thông báo', 'Send Test Notification')),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildServerCard(BuildContext context, AppStrings s) {
    final result = _connectionResult;

    return DevCard(
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            s.t('Base URL cho Mobile BFF', 'Mobile BFF Base URL'),
            style: TextStyle(
              fontSize: 12,
              fontWeight: FontWeight.w600,
              color: context.textSecondary,
            ),
          ),
          const SizedBox(height: 6),
          TextField(
            controller: _urlController,
            keyboardType: TextInputType.url,
            autocorrect: false,
            enableSuggestions: false,
            style: TextStyle(
              fontSize: 13,
              fontFamily: AppTokens.monoFontFamily,
              color: context.textPrimary,
            ),
            decoration: const InputDecoration(
              hintText: MobileEndpointResolver.defaultMobileApiBase,
            ),
          ),
          const SizedBox(height: 12),
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: [
              ElevatedButton.icon(
                onPressed: _saveServerUrl,
                icon: const Icon(Icons.save_outlined, size: 16),
                label: Text(s.save),
              ),
              OutlinedButton.icon(
                onPressed: _resetServerUrl,
                icon: const Icon(Icons.restart_alt, size: 16),
                label: Text(s.t('Đặt lại mặc định', 'Reset Default')),
              ),
              OutlinedButton.icon(
                onPressed: _isTestingConnection ? null : _testConnection,
                icon: _isTestingConnection
                    ? SizedBox(
                        width: 14,
                        height: 14,
                        child: CircularProgressIndicator(
                          strokeWidth: 2,
                          color: context.textPrimary,
                        ),
                      )
                    : const Icon(Icons.wifi_tethering, size: 16),
                label: Text(s.t('Kiểm tra kết nối', 'Test Connection')),
              ),
            ],
          ),
          if (result != null) ...[
            const SizedBox(height: 12),
            Container(
              width: double.infinity,
              padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
              decoration: BoxDecoration(
                color: context.subtleColor,
                borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                border: Border.all(
                  color: result.isSuccess ? AppTokens.success : AppTokens.danger,
                  width: 1,
                ),
              ),
              child: Row(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Padding(
                    padding: const EdgeInsets.only(top: 5),
                    child: Container(
                      width: 7,
                      height: 7,
                      decoration: BoxDecoration(
                        color: result.isSuccess ? AppTokens.success : AppTokens.danger,
                        shape: BoxShape.circle,
                      ),
                    ),
                  ),
                  const SizedBox(width: 8),
                  Expanded(
                    child: Text(
                      result.isSuccess
                          ? s.t(
                              'HTTP 200 • ${result.elapsedMs} ms • ${result.categoryCount} danh mục',
                              'HTTP 200 • ${result.elapsedMs} ms • ${result.categoryCount} categories',
                            )
                          : '${result.elapsedMs} ms • ${result.errorMessage ?? s.t('Không kết nối được', 'Connection failed')}',
                      style: TextStyle(
                        fontSize: 12,
                        fontFamily: AppTokens.monoFontFamily,
                        fontWeight: FontWeight.w600,
                        color: context.textPrimary,
                      ),
                    ),
                  ),
                ],
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildCacheCard(BuildContext context, AppStrings s) {
    return DevCard(
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            s.t(
              'Xoá tệp tạm thời (như âm thanh TTS đã đệm). Bài học ngoại tuyến đã tải vẫn được giữ nguyên.',
              'Removes temporary cached files (such as TTS audio). Offline tutorials remain intact.',
            ),
            style: TextStyle(
              fontSize: 13,
              color: context.textSecondary,
              height: 1.45,
            ),
          ),
          const SizedBox(height: 12),
          OutlinedButton.icon(
            onPressed: _isClearingCache ? null : _clearTempCache,
            icon: _isClearingCache
                ? SizedBox(
                    width: 14,
                    height: 14,
                    child: CircularProgressIndicator(
                      strokeWidth: 2,
                      color: context.textPrimary,
                    ),
                  )
                : const Icon(Icons.cleaning_services_outlined, size: 16),
            label: Text(s.t('Xoá bộ nhớ tạm', 'Clear Cache')),
          ),
        ],
      ),
    );
  }
}

class _SectionLabel extends StatelessWidget {
  const _SectionLabel({required this.label});

  final String label;

  @override
  Widget build(BuildContext context) {
    return Text(
      label,
      style: TextStyle(
        fontSize: 12,
        fontWeight: FontWeight.w600,
        letterSpacing: 0.45,
        color: context.textMuted,
      ),
    );
  }
}

class _FontSizeOptionCard extends StatelessWidget {
  const _FontSizeOptionCard({
    required this.sizeLabel,
    required this.title,
    required this.selected,
    required this.indigoInk,
    required this.onTap,
  });

  final String sizeLabel;
  final String title;
  final bool selected;
  final Color indigoInk;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    return DevCard(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 12),
      borderColor: selected ? AppTokens.primary : context.borderSubtle,
      color: selected ? context.primarySubtle : context.surfaceColor,
      onTap: onTap,
      child: Column(
        children: [
          Text(
            sizeLabel,
            style: TextStyle(
              fontSize: 15,
              fontFamily: AppTokens.monoFontFamily,
              fontWeight: FontWeight.w700,
              color: selected ? indigoInk : context.textPrimary,
            ),
          ),
          const SizedBox(height: 3),
          Text(
            title,
            maxLines: 1,
            overflow: TextOverflow.ellipsis,
            style: TextStyle(
              fontSize: 12,
              fontWeight: FontWeight.w500,
              color: selected ? indigoInk : context.textSecondary,
            ),
          ),
        ],
      ),
    );
  }
}

class _LanguageOptionCard extends StatelessWidget {
  const _LanguageOptionCard({
    required this.code,
    required this.title,
    required this.selected,
    required this.indigoInk,
    required this.onTap,
  });

  final String code;
  final String title;
  final bool selected;
  final Color indigoInk;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    return DevCard(
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 12),
      borderColor: selected ? AppTokens.primary : context.borderSubtle,
      color: selected ? context.primarySubtle : context.surfaceColor,
      onTap: onTap,
      child: Row(
        children: [
          Container(
            padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
            decoration: BoxDecoration(
              color: selected ? context.surfaceColor : context.subtleColor,
              borderRadius: BorderRadius.circular(AppTokens.radiusSm),
              border: Border.all(
                color: selected ? AppTokens.primary : context.borderSubtle,
                width: 1,
              ),
            ),
            child: Text(
              code,
              style: TextStyle(
                fontSize: 12,
                fontFamily: AppTokens.monoFontFamily,
                fontWeight: FontWeight.w700,
                color: selected ? indigoInk : context.textSecondary,
              ),
            ),
          ),
          const SizedBox(width: 8),
          Expanded(
            child: Text(
              title,
              maxLines: 1,
              overflow: TextOverflow.ellipsis,
              style: TextStyle(
                fontSize: 13.5,
                fontWeight: FontWeight.w600,
                color: context.textPrimary,
              ),
            ),
          ),
          if (selected) Icon(Icons.check, size: 17, color: indigoInk),
        ],
      ),
    );
  }
}

class _StatusNotice {
  const _StatusNotice({
    required this.message,
    this.isError = false,
    this.isWarning = false,
  });

  final String message;
  final bool isError;
  final bool isWarning;
}
