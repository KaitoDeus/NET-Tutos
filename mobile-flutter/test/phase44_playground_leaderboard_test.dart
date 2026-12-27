import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:go_router/go_router.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:net_tutos_mobile/core/models/models.dart';
import 'package:net_tutos_mobile/core/providers.dart';
import 'package:net_tutos_mobile/core/services/api_client.dart';
import 'package:net_tutos_mobile/core/theme/app_theme.dart';
import 'package:net_tutos_mobile/features/auth/login_screen.dart';
import 'package:net_tutos_mobile/features/code_playground/code_playground_screen.dart';
import 'package:net_tutos_mobile/features/leaderboard/leaderboard_screen.dart';
import 'package:shared_preferences/shared_preferences.dart';

class _SignedInAuthNotifier extends AuthNotifier {
  _SignedInAuthNotifier(super.api, UserProfile user) {
    state = AuthState(user: user, isAuthenticated: true);
  }
}

Map<String, dynamic> _sampleLeaderboardJson() => {
      'currentUserRank': 2,
      'currentUserItem': {
        'rank': 2,
        'userId': 'u-2',
        'fullName': 'Minh Tran',
        'experiencePoints': 420,
        'completedLessonsCount': 6,
        'completedChallengesCount': 2,
        'currentStreak': 5,
        'badges': [
          {'badgeCode': 'NEWBIE', 'title': 'Tân Binh .NET'},
          {'badgeCode': 'SCHOLAR', 'title': 'Học Giả Chăm Chỉ'},
        ],
      },
      'topUsers': [
        {
          'rank': 1,
          'userId': 'u-1',
          'fullName': 'An Nguyen',
          'experiencePoints': 980,
          'completedLessonsCount': 14,
          'currentStreak': 12,
          'badges': [
            {'badgeCode': 'NEWBIE', 'title': 'Tân Binh .NET'},
          ],
        },
        {
          'rank': 2,
          'userId': 'u-2',
          'fullName': 'Minh Tran',
          'experiencePoints': 420,
          'completedLessonsCount': 6,
          'currentStreak': 5,
          'badges': [
            {'badgeCode': 'NEWBIE', 'title': 'Tân Binh .NET'},
            {'badgeCode': 'SCHOLAR', 'title': 'Học Giả Chăm Chỉ'},
          ],
        },
      ],
      'allBadges': [
        {'badgeCode': 'NEWBIE', 'title': 'Tân Binh .NET', 'conditionDescription': 'Hoàn thành 1 bài học'},
        {'badgeCode': 'SCHOLAR', 'title': 'Học Giả Chăm Chỉ', 'conditionDescription': 'Hoàn thành 5 bài học'},
        {'badgeCode': 'CODER', 'title': 'Thợ Săn Thuật Toán', 'conditionDescription': 'Vượt qua 1 thử thách'},
      ],
    };

void main() {
  testWidgets('CodePlaygroundScreen localizes in VI, persists draft, and Reset clears it', (tester) async {
    SharedPreferences.setMockInitialValues({
      PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
      PrefKeys.language: 'vi',
      PrefKeys.themeMode: 'light',
    });
    final prefs = await SharedPreferences.getInstance();
    final api = NetTutosApiClient(
      httpClient: MockClient((_) async => http.Response('{}', 200)),
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'vi',
    );

    Widget buildApp() => ProviderScope(
          overrides: [
            sharedPrefsProvider.overrideWithValue(prefs),
            apiClientProvider.overrideWithValue(api),
          ],
          child: MaterialApp(
            theme: AppTheme.light(),
            home: const CodePlaygroundScreen(),
          ),
        );

    await tester.pumpWidget(buildApp());
    await tester.pumpAndSettle();

    expect(find.text('Thực hành C#'), findsOneWidget);
    expect(find.text('Chạy mã C#'), findsOneWidget);

    await tester.enterText(find.byType(TextField), 'Console.WriteLine("Saved Draft!");');
    await tester.pump(const Duration(milliseconds: 450));
    expect(find.text('Đã lưu nháp'), findsOneWidget);
    expect(prefs.getString(PrefKeys.playgroundDraftCode), 'Console.WriteLine("Saved Draft!");');

    // Remount and verify draft is restored
    await tester.pumpWidget(const SizedBox.shrink());
    await tester.pumpWidget(buildApp());
    await tester.pumpAndSettle();
    expect(find.text('Console.WriteLine("Saved Draft!");'), findsOneWidget);

    await tester.tap(find.text('Đặt lại'));
    await tester.pumpAndSettle();
    expect(prefs.getString(PrefKeys.playgroundDraftCode), isNull);
    expect(find.textContaining('Hello from .NET 10!'), findsOneWidget);
  });

  testWidgets('CodePlaygroundScreen shows inline Ask Atus on error and Review & Big-O on success', (tester) async {
    SharedPreferences.setMockInitialValues({
      PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
      PrefKeys.language: 'en',
      PrefKeys.themeMode: 'dark',
    });
    final prefs = await SharedPreferences.getInstance();

    var shouldFailRun = true;
    final seenPaths = <String>[];
    final client = MockClient((req) async {
      seenPaths.add(req.url.path);
      if (req.url.path == '/Playground/Execute') {
        if (shouldFailRun) {
          return http.Response(
            jsonEncode({
              'isSuccess': false,
              'error': "(1,19): error CS0103: The name 'foo' does not exist in the current context",
              'executionTimeMs': 18,
              'isTimeout': false,
            }),
            200,
            headers: {'content-type': 'application/json; charset=utf-8'},
          );
        }
        return http.Response(
          jsonEncode({
            'isSuccess': true,
            'output': 'Sum = 15\n',
            'executionTimeMs': 24,
            'isTimeout': false,
          }),
          200,
          headers: {'content-type': 'application/json; charset=utf-8'},
        );
      }
      if (req.url.path == '/api/aitutor/explain-error') {
        return http.Response(
          jsonEncode({
            'success': true,
            'errorCode': 'CS0103',
            'lineNumber': 1,
            'errorTitle': "Name 'foo' does not exist",
            'explanation': 'Declare foo before referencing it.',
            'howToFix': 'Add var foo = 0; before Console.WriteLine.',
            'suggestedFixCode': 'var foo = 0;\nConsole.WriteLine(foo);',
            'proTip': 'C# is case-sensitive.',
          }),
          200,
          headers: {'content-type': 'application/json; charset=utf-8'},
        );
      }
      if (req.url.path == '/api/aitutor/chat') {
        return http.Response(
          jsonEncode({
            'success': true,
            'responseMarkdown': 'Time complexity is **O(N)** and space complexity is **O(1)**.',
            'modelUsed': 'OfflineEngine+RAG',
          }),
          200,
          headers: {'content-type': 'application/json; charset=utf-8'},
        );
      }
      return http.Response('{}', 404);
    });

    final api = NetTutosApiClient(
      httpClient: client,
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );

    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const CodePlaygroundScreen(),
        ),
      ),
    );
    await tester.pumpAndSettle();

    final verticalScroll = find.byWidgetPredicate(
      (w) => w is Scrollable && w.axisDirection == AxisDirection.down,
    ).first;

    // Error path -> Explain Error
    await tester.tap(find.text('Run C# Code'));
    await tester.pumpAndSettle();
    await tester.scrollUntilVisible(find.text('Ask Atus: Explain Error'), 200, scrollable: verticalScroll);
    await tester.pumpAndSettle();
    expect(find.text('Ask Atus: Explain Error'), findsOneWidget);
    await tester.tap(find.text('Ask Atus: Explain Error'));
    await tester.pumpAndSettle();
    await tester.scrollUntilVisible(find.text('Atus • CS0103'), 200, scrollable: verticalScroll);
    await tester.pumpAndSettle();
    expect(seenPaths, contains('/api/aitutor/explain-error'));
    expect(find.text('Atus • CS0103'), findsOneWidget);
    expect(find.text("Name 'foo' does not exist"), findsOneWidget);

    // Success path -> Review & Big-O
    shouldFailRun = false;
    await tester.drag(verticalScroll, const Offset(0, 800));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Run C# Code'));
    await tester.pumpAndSettle();
    await tester.scrollUntilVisible(find.text('Atus: Review & Big-O'), 200, scrollable: verticalScroll);
    await tester.pumpAndSettle();
    expect(find.text('Atus: Review & Big-O'), findsOneWidget);
    await tester.tap(find.text('Atus: Review & Big-O'));
    await tester.pumpAndSettle();
    await tester.scrollUntilVisible(find.text('Atus • Review'), 200, scrollable: verticalScroll);
    await tester.pumpAndSettle();
    expect(seenPaths, contains('/api/aitutor/chat'));
    expect(find.text('Atus • Review'), findsOneWidget);
    expect(find.textContaining('O(N)'), findsOneWidget);
  });

  testWidgets('LeaderboardScreen renders rank card and supports offline retry', (tester) async {
    SharedPreferences.setMockInitialValues({
      PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
      PrefKeys.language: 'en',
    });
    final prefs = await SharedPreferences.getInstance();

    var offline = true;
    final client = MockClient((req) async {
      if (offline) {
        return http.Response('{"error":"down"}', 503);
      }
      return http.Response(
        jsonEncode(_sampleLeaderboardJson()),
        200,
        headers: {'content-type': 'application/json; charset=utf-8'},
      );
    });
    final api = NetTutosApiClient(
      httpClient: client,
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );
    const user = UserProfile(
      id: 'u-2',
      username: 'minhtran',
      email: 'minh@example.test',
      fullName: 'Minh Tran',
      totalXp: 420,
      level: 5,
      streakDays: 5,
    );

    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
          authProvider.overrideWith((_) => _SignedInAuthNotifier(api, user)),
        ],
        child: MaterialApp(
          theme: AppTheme.light(),
          home: const LeaderboardScreen(),
        ),
      ),
    );
    await tester.pumpAndSettle();

    expect(find.text('Retry'), findsOneWidget);

    offline = false;
    await tester.tap(find.text('Retry'));
    await tester.pumpAndSettle();

    expect(find.text('Your Rank • #2'), findsOneWidget);
    expect(find.text('An Nguyen'), findsOneWidget);
    expect(find.text('980 XP'), findsOneWidget);
    expect(find.text('Minh Tran (You)'), findsOneWidget);
  });

  testWidgets('LoginScreen signed-in view renders localized VI/EN badges and opens /leaderboard', (tester) async {
    SharedPreferences.setMockInitialValues({
      PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
      PrefKeys.language: 'en',
    });
    final prefs = await SharedPreferences.getInstance();

    final client = MockClient((req) async {
      return http.Response(
        jsonEncode(_sampleLeaderboardJson()),
        200,
        headers: {'content-type': 'application/json; charset=utf-8'},
      );
    });
    final api = NetTutosApiClient(
      httpClient: client,
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );
    const user = UserProfile(
      id: 'u-2',
      username: 'minhtran',
      email: 'minh@example.test',
      fullName: 'Minh Tran',
      totalXp: 420,
      level: 5,
      streakDays: 5,
    );

    final router = GoRouter(
      initialLocation: '/account',
      routes: [
        GoRoute(path: '/account', builder: (_, __) => const LoginScreen()),
        GoRoute(path: '/leaderboard', builder: (_, __) => const LeaderboardScreen()),
      ],
    );

    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
          authProvider.overrideWith((_) => _SignedInAuthNotifier(api, user)),
        ],
        child: MaterialApp.router(
          theme: AppTheme.dark(),
          routerConfig: router,
        ),
      ),
    );
    await tester.pumpAndSettle();

    expect(find.text('2/3'), findsOneWidget);
    expect(find.text('.NET Newbie'), findsOneWidget);
    expect(find.text('Diligent Scholar'), findsOneWidget);
    expect(find.text('Algorithm Hunter'), findsOneWidget);
    expect(find.text('Earned'), findsNWidgets(2));
    expect(find.text('Locked'), findsOneWidget);

    await tester.tap(find.text('Leaderboard'));
    await tester.pumpAndSettle();
    expect(find.text('Your Rank • #2'), findsOneWidget);
  });
}
