import 'dart:convert';
import 'dart:io';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:net_tutos_mobile/core/models/models.dart';
import 'package:net_tutos_mobile/core/providers.dart';
import 'package:net_tutos_mobile/core/services/api_client.dart';
import 'package:net_tutos_mobile/core/services/offline_tutorial_store.dart';
import 'package:net_tutos_mobile/core/theme/app_theme.dart';
import 'package:net_tutos_mobile/features/coding_challenges/coding_challenge_detail_screen.dart';
import 'package:net_tutos_mobile/features/coding_challenges/coding_challenges_screen.dart';
import 'package:shared_preferences/shared_preferences.dart';

class _TestSignedInAuth extends AuthNotifier {
  _TestSignedInAuth(super.api, UserProfile user) {
    state = AuthState(user: user, isAuthenticated: true);
  }

  UserProfile? get currentProfile => state.user;
}

void main() {
  test('OfflineTutorialStore persists coding challenges atomically and filters by difficulty', () async {
    final dir = await Directory.systemTemp.createTemp('nettutos_cc_store_');
    try {
      final store = OfflineTutorialStore(dir);
      await store.saveCodingChallenges(const [
        CodingChallengeSummary(
          id: 1,
          title: 'Two Sum',
          slug: 'two-sum',
          difficulty: 'Beginner',
          orderIndex: 1,
          xpReward: 20,
          totalTestCases: 4,
          hiddenTestCases: 2,
        ),
        CodingChallengeSummary(
          id: 2,
          title: 'LRU Cache',
          slug: 'lru-cache',
          difficulty: 'Advanced',
          orderIndex: 2,
          xpReward: 60,
          totalTestCases: 4,
          hiddenTestCases: 2,
        ),
      ]);

      final all = await store.loadCodingChallenges();
      expect(all.length, 2);
      final adv = await store.loadCodingChallenges(difficulty: 'Advanced');
      expect(adv.length, 1);
      expect(adv.first.slug, 'lru-cache');

      final file = File('${dir.path}${Platform.pathSeparator}coding_challenges.json');
      await file.writeAsString('{corrupt-json');
      expect(await store.loadCodingChallenges(), isEmpty);
    } finally {
      await dir.delete(recursive: true);
    }
  });

  testWidgets('CodingChallengesScreen loads list, filters offline cache fallback on failure', (tester) async {
    final dir = await tester.runAsync(() => Directory.systemTemp.createTemp('nettutos_cc_list_'));
    try {
      SharedPreferences.setMockInitialValues({
        PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
        PrefKeys.language: 'en',
      });
      final prefs = await SharedPreferences.getInstance();
      var offline = false;
      final client = MockClient((req) async {
        if (offline) {
          return http.Response('{"error":"down"}', 503);
        }
        return http.Response(
          jsonEncode([
            {
              'id': 1,
              'title': 'Sum Two Numbers',
              'slug': 'sum-two',
              'shortDescription': 'Add a and b.',
              'difficulty': 'Beginner',
              'orderIndex': 1,
              'xpReward': 25,
              'totalTestCases': 4,
              'hiddenTestCases': 2,
              'isPassed': true,
            },
          ]),
          200,
          headers: {'content-type': 'application/json; charset=utf-8'},
        );
      });
      final api = NetTutosApiClient(
        httpClient: client,
        storageDirectory: dir,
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
            theme: AppTheme.light(),
            home: const CodingChallengesScreen(),
          ),
        ),
      );
      for (var i = 0; i < 40; i++) {
        await tester.pump(const Duration(milliseconds: 50));
        await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 40)));
        if (find.text('Sum Two Numbers').evaluate().isNotEmpty) {
          break;
        }
      }
      await tester.pumpAndSettle();

      expect(find.text('Sum Two Numbers'), findsOneWidget);
      expect(find.text('Passed'), findsOneWidget);
      expect(find.text('4 tests (2 hidden)'), findsOneWidget);

      // Go offline and verify cached challenge stays available via API client fallback.
      offline = true;
      final res = await tester.runAsync(() => api.getCodingChallenges());
      expect(res?.length, 1);
      expect(api.lastCallUsedCache, isTrue);
    } finally {
      await tester.runAsync(() async {
        await Future<void>.delayed(const Duration(milliseconds: 80));
        try {
          if (await dir!.exists()) await dir.delete(recursive: true);
        } catch (_) {}
      });
    }
  });

  testWidgets('CodingChallengeDetailScreen submits solution, redacts hidden tests, and syncs XP', (tester) async {
    SharedPreferences.setMockInitialValues({
      PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
      PrefKeys.language: 'en',
    });
    final prefs = await SharedPreferences.getInstance();
    final container = ProviderContainer(
      overrides: [
        sharedPrefsProvider.overrideWithValue(prefs),
      ],
    );
    addTearDown(container.dispose);

    final client = MockClient((req) async {
      if (req.url.path == '/api/playground/challenges/1') {
        return http.Response(
          jsonEncode({
            'id': 1,
            'title': 'Sum Two Numbers',
            'slug': 'sum-two',
            'descriptionMarkdown': 'Return `a + b`.',
            'difficulty': 'Beginner',
            'orderIndex': 1,
            'initialCode': 'Console.WriteLine(5);',
            'xpReward': 25,
            'isPassed': false,
            'testCases': [
              {'id': 1, 'input': '2, 3', 'expectedOutput': '5', 'isHidden': false},
              {'id': 2, 'input': 'Hidden', 'expectedOutput': 'Hidden', 'isHidden': true},
            ],
          }),
          200,
          headers: {'content-type': 'application/json; charset=utf-8'},
        );
      }
      if (req.url.path == '/api/playground/submit') {
        return http.Response(
          jsonEncode({
            'allPassed': true,
            'passedTestsCount': 2,
            'totalTestsCount': 2,
            'xpEarned': 25,
            'totalUserXp': 125,
            'executionTimeMs': 31,
            'details': [
              {'testIndex': 1, 'input': '2, 3', 'expected': '5', 'actual': '5', 'passed': true, 'isHidden': false},
              {'testIndex': 2, 'input': 'Hidden', 'expected': 'Hidden', 'actual': 'Passed', 'passed': true, 'isHidden': true},
            ],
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
    const user = UserProfile(
      id: 'u-1',
      username: 'coder',
      email: 'coder@example.test',
      fullName: 'Coder',
      totalXp: 100,
      level: 2,
      streakDays: 3,
    );
    final authNotifier = _TestSignedInAuth(api, user);

    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
          authProvider.overrideWith((_) => authNotifier),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const CodingChallengeDetailScreen(challengeId: 1),
        ),
      ),
    );
    await tester.pumpAndSettle();

    expect(find.text('Sum Two Numbers'), findsOneWidget);
    expect(find.textContaining('1 hidden test cases'), findsOneWidget);

    final verticalScroll = find.byWidgetPredicate(
      (w) => w is Scrollable && w.axisDirection == AxisDirection.down,
    ).first;
    await tester.scrollUntilVisible(find.text('Submit'), 200, scrollable: verticalScroll);
    await tester.pumpAndSettle();
    await tester.tap(find.text('Submit'));
    await tester.pumpAndSettle();

    await tester.scrollUntilVisible(find.text('All Passed'), 200, scrollable: verticalScroll);
    await tester.pumpAndSettle();
    expect(find.text('All Passed'), findsOneWidget);
    expect(find.text('2/2'), findsOneWidget);
    expect(find.text('Hidden #2'), findsOneWidget);
    expect(authNotifier.currentProfile?.totalXp, 125);
  });
}
