import 'dart:convert';
import 'dart:io';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:net_tutos_mobile/core/models/models.dart';
import 'package:net_tutos_mobile/core/providers.dart';
import 'package:net_tutos_mobile/core/services/api_client.dart';
import 'package:net_tutos_mobile/core/theme/app_theme.dart';
import 'package:net_tutos_mobile/features/atus_chat/atus_chat_screen.dart';
import 'package:net_tutos_mobile/features/auth/login_screen.dart';
import 'package:net_tutos_mobile/features/flashcards/flashcards_screen.dart';
import 'package:net_tutos_mobile/features/roadmap/roadmap_screen.dart';
import 'package:net_tutos_mobile/features/tutorials/tutorial_detail_screen.dart';
import 'package:shared_preferences/shared_preferences.dart';

class _TestAuthNotifier extends AuthNotifier {
  _TestAuthNotifier(NetTutosApiClient api, {required bool authenticated}) : super(api) {
    if (authenticated) {
      api.currentToken = 'test-jwt';
      state = const AuthState(
        isAuthenticated: true,
        user: UserProfile(
          id: 'u-1',
          username: 'dev',
          email: 'dev@nettutos.local',
          fullName: 'Dev Learner',
          totalXp: 120,
          level: 2,
          streakDays: 3,
        ),
      );
    }
  }
}

void main() {
  const jsonHeaders = {'content-type': 'application/json; charset=utf-8'};
  late Directory tempDir;

  setUp(() async {
    tempDir = await Directory.systemTemp.createTemp('net_tutos_p41_');
    final messenger = TestDefaultBinaryMessengerBinding.instance.defaultBinaryMessenger;
    for (final ch in ['xyz.luan/audioplayers', 'xyz.luan/audioplayers.global']) {
      messenger.setMockMethodCallHandler(MethodChannel(ch), (_) async => null);
    }
    for (final ch in [
      'xyz.luan/audioplayers.global/events',
      'xyz.luan/audioplayers/events',
      'xyz.luan/audioplayers/events/flashcards_tts',
      'xyz.luan/audioplayers/events/atus_chat_tts',
    ]) {
      messenger.setMockStreamHandler(
        EventChannel(ch),
        MockStreamHandler.inline(onListen: (_, __) {}, onCancel: (_) {}),
      );
    }
  });

  tearDown(() async {
    try {
      if (await tempDir.exists()) {
        await tempDir.delete(recursive: true);
      }
    } catch (_) {}
  });

  Future<SharedPreferences> fakePrefs({String lang = 'en', String theme = 'dark'}) async {
    SharedPreferences.setMockInitialValues({
      PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
      PrefKeys.language: lang,
      PrefKeys.themeMode: theme,
    });
    return SharedPreferences.getInstance();
  }

  NetTutosApiClient mockApi({String lang = 'en', bool useCacheForRoadmap = false}) {
    final client = MockClient((req) async {
      final path = req.url.path;
      if (path.endsWith('/tutorials/channels-demo')) {
        return http.Response(
          jsonEncode({
            'id': 1,
            'title': 'Channels Demo',
            'slug': 'channels-demo',
            'summary': 'Async producer-consumer queues.',
            'contentMarkdown': '## Intro\n\n```csharp\nvar ch = Channel.CreateUnbounded<int>();\n```\n\n> Keep backpressure bounded.',
            'estimatedReadingMinutes': 6,
            'difficulty': 'Advanced',
            'categoryName': 'Concurrency',
            'quizzes': [
              {
                'id': 7,
                'questionText': 'Which option drops oldest items?',
                'optionA': 'Wait',
                'optionB': 'DropOldest',
                'optionC': 'DropWrite',
                'optionD': 'None',
                'correctOption': 'B',
                'explanation': 'BoundedChannelFullMode.DropOldest evicts the oldest item.',
              }
            ],
            'nextTutorial': {
              'id': 2,
              'title': 'Span Basics',
              'slug': 'span-basics',
            },
          }),
          200,
          headers: jsonHeaders,
        );
      }
      if (path.endsWith('/roadmap')) {
        if (useCacheForRoadmap) return http.Response('[]', 503, headers: jsonHeaders);
        return http.Response(
          jsonEncode([
            {
              'moduleNumber': 1,
              'title': 'C# Foundations',
              'description': 'Core language fundamentals',
              'totalLessons': 2,
              'completedLessons': 1,
              'lessons': [
                {'id': 1, 'title': 'Variables', 'slug': 'vars', 'isCompleted': true},
                {'id': 2, 'title': 'LINQ', 'slug': 'linq', 'isCompleted': false},
              ],
            }
          ]),
          200,
          headers: jsonHeaders,
        );
      }
      if (path.endsWith('/flashcards/topics')) {
        return http.Response(
          jsonEncode([
            {'topic': 'csharp', 'name': 'C# Core', 'totalCards': 1, 'masteredCards': 0}
          ]),
          200,
          headers: jsonHeaders,
        );
      }
      if (path.endsWith('/flashcards')) {
        return http.Response(
          jsonEncode([
            {
              'id': 1,
              'slug': 'value-vs-ref',
              'topic': 'csharp',
              'topicName': 'C# Core',
              'difficulty': 'Beginner',
              'questionVi': 'Phân biệt Value & Reference?',
              'questionEn': 'Value vs Reference types?',
              'answerMarkdownVi': 'Stack vs Heap.',
              'answerMarkdownEn': 'Structs copy by value; classes copy references.',
              'interviewTipEn': 'Mention boxing cost.',
            }
          ]),
          200,
          headers: jsonHeaders,
        );
      }
      if (path.endsWith('/atus/conversations')) {
        return http.Response(
          jsonEncode([
            {
              'id': 'conv-1',
              'title': 'Async Deadlock Thread',
              'messageCount': 2,
              'updatedAt': '2026-12-26T10:00:00Z',
            }
          ]),
          200,
          headers: jsonHeaders,
        );
      }
      if (path.endsWith('/atus/conversations/conv-1')) {
        return http.Response(
          jsonEncode({
            'id': 'conv-1',
            'title': 'Async Deadlock Thread',
            'messages': [
              {'role': 'user', 'content': 'Explain .Result deadlock'},
              {'role': 'model', 'content': 'Avoid blocking synchronization contexts.'},
            ],
          }),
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
      initialLanguage: lang,
    );
  }

  Future<void> pumpLoaded(WidgetTester tester) async {
    for (var i = 0; i < 40; i++) {
      await tester.pump(const Duration(milliseconds: 50));
      await tester.runAsync(() => Future<void>.delayed(const Duration(milliseconds: 40)));
      if (find.byType(CircularProgressIndicator).evaluate().isEmpty) {
        break;
      }
    }
    await tester.pump(const Duration(milliseconds: 100));
    await tester.pumpAndSettle();
  }

  testWidgets('TutorialDetailScreen renders Markdown blockquote, code block, and grades quiz', (tester) async {
    final prefs = await fakePrefs(lang: 'en', theme: 'dark');
    final api = mockApi(lang: 'en');
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const TutorialDetailScreen(slug: 'channels-demo'),
        ),
      ),
    );
    await pumpLoaded(tester);

    expect(find.text('Channels Demo'), findsOneWidget);
    expect(find.text('Concurrency'), findsWidgets);
    expect(find.text('Which option drops oldest items?'), findsOneWidget);

    await tester.ensureVisible(find.text('DropOldest'));
    await tester.tap(find.text('DropOldest'));
    await tester.pumpAndSettle();

    await tester.ensureVisible(find.text('Check Answer'));
    await tester.tap(find.text('Check Answer'));
    await tester.pumpAndSettle();

    expect(find.textContaining('DropOldest evicts the oldest item'), findsOneWidget);
  });

  testWidgets('FlashcardsScreen flips card to reveal answer and renders 4 Leitner rating buttons', (tester) async {
    final prefs = await fakePrefs(lang: 'en', theme: 'dark');
    final api = mockApi(lang: 'en');
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const FlashcardsScreen(),
        ),
      ),
    );
    await pumpLoaded(tester);

    expect(find.text('Value vs Reference types?'), findsOneWidget);
    expect(find.text('Again'), findsOneWidget);
    expect(find.text('Hard'), findsOneWidget);
    expect(find.text('Good'), findsOneWidget);
    expect(find.text('Mastered'), findsOneWidget);

    await tester.tap(find.text('Value vs Reference types?'));
    await tester.pumpAndSettle();
    expect(find.textContaining('Structs copy by value'), findsOneWidget);
    expect(find.textContaining('Mention boxing cost'), findsOneWidget);
  });

  testWidgets('RoadmapScreen shows module progress and toggles expansion cleanly', (tester) async {
    final prefs = await fakePrefs(lang: 'en', theme: 'dark');
    final api = mockApi(lang: 'en');
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const RoadmapScreen(),
        ),
      ),
    );
    await pumpLoaded(tester);

    expect(find.text('Overall Progress'), findsOneWidget);
    expect(find.text('C# Foundations'), findsOneWidget);
    expect(find.text('Variables'), findsOneWidget);

    await tester.tap(find.text('C# Foundations'));
    await tester.pumpAndSettle();
    expect(find.text('Variables'), findsNothing);
  });

  testWidgets('AtusChatScreen loads saved conversation messages from History sheet', (tester) async {
    final prefs = await fakePrefs(lang: 'en', theme: 'dark');
    final api = mockApi(lang: 'en');
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
          authProvider.overrideWith((ref) => _TestAuthNotifier(api, authenticated: true)),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const AtusChatScreen(),
        ),
      ),
    );
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 200));

    await tester.tap(find.byTooltip('History'));
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 400));
    expect(find.text('Async Deadlock Thread'), findsOneWidget);
    expect(find.textContaining('2 msgs'), findsOneWidget);

    await tester.tap(find.text('Async Deadlock Thread'));
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 400));
    expect(find.text('Explain .Result deadlock'), findsOneWidget);
    expect(find.textContaining('Avoid blocking synchronization contexts'), findsOneWidget);
  });

  testWidgets('LoginScreen toggles Sign In and Register forms in Dark mode', (tester) async {
    final prefs = await fakePrefs(lang: 'en', theme: 'dark');
    final api = mockApi(lang: 'en');
    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
        ],
        child: MaterialApp(
          theme: AppTheme.dark(),
          home: const LoginScreen(),
        ),
      ),
    );
    await tester.pumpAndSettle();

    expect(find.text('Sign In'), findsWidgets);
    await tester.tap(find.text('Register').first);
    await tester.pumpAndSettle();
    expect(find.text('Full Name'), findsWidgets);
  });
}
