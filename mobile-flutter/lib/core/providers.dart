import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'endpoints/mobile_endpoint_resolver.dart';
import 'i18n/app_strings.dart';
import 'models/models.dart';
import 'services/api_client.dart';
import 'services/streak_reminder_service.dart';

abstract final class PrefKeys {
  static const String baseUrl = 'net_tutos_mobile_base_url';
  static const String language = 'net_tutos_mobile_lang';
  static const String themeMode = 'net_tutos_mobile_theme';
  static const String readerFontSize = 'net_tutos_mobile_font_size';
  static const String streakEnabled = 'net_tutos_streak_notif_enabled';
  static const String streakHour = 'net_tutos_streak_notif_hour';
  static const String streakMinute = 'net_tutos_streak_notif_min';
  static const String playgroundDraftCode = 'net_tutos_playground_draft_code';
  static const String playgroundDraftTemplate = 'net_tutos_playground_draft_tpl';
}

final sharedPrefsProvider = Provider<SharedPreferences>((ref) {
  throw UnimplementedError('Override sharedPrefsProvider in main()');
});

final apiClientProvider = Provider<NetTutosApiClient>((ref) {
  final prefs = ref.watch(sharedPrefsProvider);
  final client = NetTutosApiClient(
    initialBaseUrl: prefs.getString(PrefKeys.baseUrl) ?? MobileEndpointResolver.defaultMobileApiBase,
    initialLanguage: AppStrings.normalizeLanguage(prefs.getString(PrefKeys.language)),
  );
  return client;
});

final streakReminderServiceProvider = Provider<StreakReminderService>((ref) => StreakReminderService());

class LanguageNotifier extends StateNotifier<String> {
  LanguageNotifier(this._prefs, this._api)
      : super(AppStrings.normalizeLanguage(_prefs.getString(PrefKeys.language)));

  final SharedPreferences _prefs;
  final NetTutosApiClient _api;

  Future<void> setLanguage(String lang) async {
    final normalized = AppStrings.normalizeLanguage(lang);
    state = normalized;
    _api.language = normalized;
    await _prefs.setString(PrefKeys.language, normalized);
  }
}

final languageProvider = StateNotifierProvider<LanguageNotifier, String>((ref) {
  return LanguageNotifier(ref.watch(sharedPrefsProvider), ref.watch(apiClientProvider));
});

final stringsProvider = Provider<AppStrings>((ref) => AppStrings(ref.watch(languageProvider)));

class ThemeModeNotifier extends StateNotifier<ThemeMode> {
  ThemeModeNotifier(this._prefs) : super(_load(_prefs));
  final SharedPreferences _prefs;

  static ThemeMode _load(SharedPreferences prefs) => switch (prefs.getString(PrefKeys.themeMode)) {
        'light' => ThemeMode.light,
        'dark' => ThemeMode.dark,
        _ => ThemeMode.system,
      };

  Future<void> setTheme(ThemeMode mode) async {
    state = mode;
    await _prefs.setString(PrefKeys.themeMode, mode.name);
  }
}

final themeModeProvider = StateNotifierProvider<ThemeModeNotifier, ThemeMode>((ref) {
  return ThemeModeNotifier(ref.watch(sharedPrefsProvider));
});

class ReaderFontSizeNotifier extends StateNotifier<double> {
  ReaderFontSizeNotifier(this._prefs) : super(_prefs.getDouble(PrefKeys.readerFontSize) ?? 15);
  final SharedPreferences _prefs;

  Future<void> setSize(double size) async {
    state = size.clamp(13, 17);
    await _prefs.setDouble(PrefKeys.readerFontSize, state);
  }
}

final readerFontSizeProvider = StateNotifierProvider<ReaderFontSizeNotifier, double>((ref) {
  return ReaderFontSizeNotifier(ref.watch(sharedPrefsProvider));
});

class ServerUrlNotifier extends StateNotifier<String> {
  ServerUrlNotifier(this._prefs, this._api)
      : super(_prefs.getString(PrefKeys.baseUrl) ?? MobileEndpointResolver.defaultMobileApiBase);
  final SharedPreferences _prefs;
  final NetTutosApiClient _api;

  Future<void> setUrl(String url) async {
    final trimmed = url.trim().isEmpty ? MobileEndpointResolver.defaultMobileApiBase : url.trim();
    state = trimmed;
    _api.baseUrl = trimmed;
    await _prefs.setString(PrefKeys.baseUrl, trimmed);
  }
}

final serverUrlProvider = StateNotifierProvider<ServerUrlNotifier, String>((ref) {
  return ServerUrlNotifier(ref.watch(sharedPrefsProvider), ref.watch(apiClientProvider));
});

class AuthState {
  const AuthState({this.user, this.isAuthenticated = false, this.streak});
  final UserProfile? user;
  final bool isAuthenticated;
  final StreakInfo? streak;
}

class AuthNotifier extends StateNotifier<AuthState> {
  AuthNotifier(this._api) : super(const AuthState());
  final NetTutosApiClient _api;

  Future<void> hydrate() async {
    await _api.hydrateToken();
    if (!_api.isAuthenticated) {
      state = const AuthState();
      return;
    }
    final profile = await _api.getProfile();
    final streak = await _api.getStreak();
    state = AuthState(user: profile, isAuthenticated: profile != null || _api.isAuthenticated, streak: streak);
  }

  Future<AuthResult> login(String usernameOrEmail, String password) async {
    final res = await _api.login(usernameOrEmail, password);
    if (res.isSuccess) {
      final streak = await _api.getStreak();
      state = AuthState(user: res.user ?? _api.currentUser, isAuthenticated: true, streak: streak);
    }
    return res;
  }

  Future<AuthResult> register(String username, String email, String password, String fullName) async {
    final res = await _api.register(username, email, password, fullName);
    if (res.isSuccess) {
      state = AuthState(user: res.user ?? _api.currentUser, isAuthenticated: true);
    }
    return res;
  }

  void syncUserStats({int? totalXp, int? streakDays}) {
    final user = state.user;
    if (user == null) return;
    state = AuthState(
      user: user.copyWith(totalXp: totalXp, streakDays: streakDays),
      isAuthenticated: state.isAuthenticated,
      streak: state.streak,
    );
  }

  Future<void> refreshProfile() async {
    if (!_api.isAuthenticated) return;
    final profile = await _api.getProfile();
    final streak = await _api.getStreak();
    if (profile != null) {
      state = AuthState(user: profile, isAuthenticated: true, streak: streak);
    }
  }

  Future<void> logout() async {
    await _api.logout();
    state = const AuthState();
  }
}

final authProvider = StateNotifierProvider<AuthNotifier, AuthState>((ref) {
  return AuthNotifier(ref.watch(apiClientProvider));
});

/// Bumps whenever user changes server URL or language so data-driven screens auto-refresh.
final dataRefreshTickProvider = StateProvider<int>((ref) => 0);

/// Selected category slug passed from Home "Learning Tracks" into Lessons tab.
final selectedTutorialCategoryProvider = StateProvider<String?>((ref) => null);
