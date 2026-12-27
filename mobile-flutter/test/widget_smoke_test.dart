import 'dart:io';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:net_tutos_mobile/core/providers.dart';
import 'package:net_tutos_mobile/core/services/api_client.dart';
import 'package:net_tutos_mobile/core/theme/app_theme.dart';
import 'package:net_tutos_mobile/features/home/home_screen.dart';
import 'package:net_tutos_mobile/features/settings/settings_screen.dart';
import 'package:net_tutos_mobile/features/sql_sandbox/sql_sandbox_screen.dart';
import 'package:shared_preferences/shared_preferences.dart';

void main() {
  late Directory tempDir;

  setUp(() async {
    tempDir = await Directory.systemTemp.createTemp('net_tutos_smoke_');
  });

  tearDown(() async {
    try {
      if (await tempDir.exists()) {
        await tempDir.delete(recursive: true);
      }
    } catch (_) {}
  });

  Future<SharedPreferences> fakePrefs({String lang = 'en', String theme = 'light'}) async {
    SharedPreferences.setMockInitialValues({
      PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
      PrefKeys.language: lang,
      PrefKeys.themeMode: theme,
    });
    return SharedPreferences.getInstance();
  }

  NetTutosApiClient mockApi() {
    const jsonHeaders = {'content-type': 'application/json; charset=utf-8'};
    final client = MockClient((req) async {
      final path = req.url.path;
      if (path.endsWith('/categories')) {
        return http.Response(
          '[{"id":1,"name":"C# Core","slug":"csharp-core","tutorialCount":5}]',
          200,
          headers: jsonHeaders,
        );
      }
      if (path.endsWith('/tutorials')) {
        return http.Response(
          '[{"id":1,"title":"Span & Memory","slug":"span-memory","summary":"Zero-allocation slicing","estimatedReadingMinutes":6,"difficulty":"Advanced","categoryId":1,"categoryName":"C# Core"}]',
          200,
          headers: jsonHeaders,
        );
      }
      if (path.endsWith('/api/sql/schema')) {
        return http.Response(
          '[{"tableName":"Users","columns":["Id","Name"]}]',
          200,
          headers: jsonHeaders,
        );
      }
      if (path.endsWith('/api/sql/challenges')) {
        return http.Response(
          '[{"id":1,"slug":"all-users","titleVi":"Lấy Users","titleEn":"Select Users","difficulty":"Beginner","promptVi":"Chọn tất cả","promptEn":"Select all users","hintVi":"SELECT *","hintEn":"SELECT *","starterQuery":"SELECT * FROM Users;"}]',
          200,
          headers: jsonHeaders,
        );
      }
      return http.Response('[]', 200, headers: jsonHeaders);
    });
    return NetTutosApiClient(
      httpClient: client,
      storageDirectory: tempDir,
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );
  }

  testWidgets('HomeScreen renders in Light mode without layout errors', (tester) async {
    final prefs = await fakePrefs(lang: 'en', theme: 'light');
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(mockApi()),
        ],
        child: MaterialApp(
          theme: AppTheme.light(),
          home: const HomeScreen(),
        ),
      ),
    );
    await tester.pumpAndSettle();
    expect(find.text('NET-Tutos'), findsOneWidget);
    expect(find.text('Quick Practice'), findsOneWidget);
    expect(find.text('SQL Sandbox'), findsOneWidget);
  });

  testWidgets('SettingsScreen renders in Dark mode with language and streak controls', (tester) async {
    final prefs = await fakePrefs(lang: 'vi', theme: 'dark');
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(mockApi()),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const SettingsScreen(),
        ),
      ),
    );
    await tester.pumpAndSettle();
    expect(find.text('Cài đặt'), findsOneWidget);
    expect(find.text('Tiếng Việt'), findsOneWidget);
    expect(find.text('English'), findsOneWidget);
  });

  testWidgets('SqlSandboxScreen renders challenges and schema in Dark mode', (tester) async {
    final prefs = await fakePrefs(lang: 'en', theme: 'dark');
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(mockApi()),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const SqlSandboxScreen(),
        ),
      ),
    );
    for (var i = 0; i < 40; i++) {
      await tester.pump(const Duration(milliseconds: 50));
      await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 40)));
      if (find.byType(CircularProgressIndicator).evaluate().isEmpty) {
        break;
      }
    }
    await tester.pumpAndSettle();
    expect(find.text('SQL Sandbox'), findsOneWidget);
    expect(find.text('Select Users'), findsOneWidget);
  });
}
