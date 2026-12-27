import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:net_tutos_mobile/core/models/models.dart';
import 'package:net_tutos_mobile/core/providers.dart';
import 'package:net_tutos_mobile/core/services/api_client.dart';
import 'package:net_tutos_mobile/core/theme/app_theme.dart';
import 'package:net_tutos_mobile/features/certificates/certificates_screen.dart';
import 'package:net_tutos_mobile/features/cheatsheet/cheatsheet_screen.dart';
import 'package:net_tutos_mobile/features/exams/exams_screen.dart';
import 'package:net_tutos_mobile/features/planner/study_planner_screen.dart';
import 'package:shared_preferences/shared_preferences.dart';

class _SignedIn extends AuthNotifier {
  _SignedIn(super.api, UserProfile user) {
    state = AuthState(user: user, isAuthenticated: true);
  }
}

void main() {
  const user = UserProfile(
    id: 'u-1',
    username: 'learner',
    email: 'learner@example.test',
    fullName: 'Learner',
    totalXp: 100,
    level: 2,
    streakDays: 3,
  );

  testWidgets('CheatSheetScreen lists snippets and filters cleanly', (tester) async {
    SharedPreferences.setMockInitialValues({PrefKeys.language: 'en'});
    final prefs = await SharedPreferences.getInstance();
    final api = NetTutosApiClient(
      httpClient: MockClient((_) async => http.Response(
            jsonEncode({
              'categories': ['LINQ'],
              'items': [
                {
                  'id': 1,
                  'title': 'Where + Select',
                  'category': 'LINQ',
                  'description': 'Filter and project.',
                  'code': 'items.Where(x => x > 0).ToList();',
                  'language': 'csharp',
                }
              ],
            }),
            200,
            headers: {'content-type': 'application/json; charset=utf-8'},
          )),
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );

    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
        ],
        child: MaterialApp(theme: AppTheme.dark(), home: const CheatSheetScreen()),
      ),
    );
    await tester.pumpAndSettle();
    expect(find.text('Where + Select'), findsOneWidget);
    expect(find.textContaining('items.Where'), findsOneWidget);
  });

  testWidgets('CertificatesScreen verifies a certificate code', (tester) async {
    SharedPreferences.setMockInitialValues({PrefKeys.language: 'en'});
    final prefs = await SharedPreferences.getInstance();
    final api = NetTutosApiClient(
      httpClient: MockClient((req) async {
        if (req.url.path.contains('/api/certificates/verify/')) {
          return http.Response(
            jsonEncode({
              'isFound': true,
              'certificate': {
                'certificateCode': 'NT-CERT-2026-XYZ',
                'courseTitle': '.NET 10 Backend',
                'studentFullName': 'Learner',
                'finalScore': 95,
              },
            }),
            200,
            headers: {'content-type': 'application/json; charset=utf-8'},
          );
        }
        return http.Response('[]', 200);
      }),
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );

    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
          authProvider.overrideWith((_) => _SignedIn(api, user)),
        ],
        child: MaterialApp(theme: AppTheme.light(), home: const CertificatesScreen()),
      ),
    );
    await tester.pumpAndSettle();
    await tester.enterText(find.byType(TextField), 'NT-CERT-2026-XYZ');
    await tester.tap(find.text('Verify Code'));
    await tester.pumpAndSettle();
    expect(find.widgetWithText(DotBadge, 'NT-CERT-2026-XYZ'), findsOneWidget);
    expect(find.text('.NET 10 Backend'), findsOneWidget);
  });

  testWidgets('StudyPlannerScreen and ExamsScreen render signed-in states cleanly', (tester) async {
    SharedPreferences.setMockInitialValues({PrefKeys.language: 'en'});
    final prefs = await SharedPreferences.getInstance();
    final api = NetTutosApiClient(
      httpClient: MockClient((req) async {
        if (req.url.path.endsWith('/api/mobile/planner')) {
          return http.Response(
            jsonEncode({
              'hasActivePlan': true,
              'title': 'Daily .NET 10 Plan',
              'targetMinutesPerDay': 30,
              'daysRemaining': 45,
              'totalLessons': 101,
              'completedLessons': 10,
              'progressPercentage': 10,
              'todayLessons': [
                {
                  'id': 1,
                  'lessonNumber': 1,
                  'lessonTitleEn': 'Intro to .NET 10',
                  'sectionTitleEn': 'Core',
                  'estimatedMinutes': 20,
                  'isCompleted': false,
                }
              ],
              'overdueLessons': [],
            }),
            200,
            headers: {'content-type': 'application/json; charset=utf-8'},
          );
        }
        return http.Response(
          jsonEncode({
            'availableExams': [
              {
                'categoryId': 1,
                'title': 'C# Core Certification',
                'description': 'Timed 15-question assessment.',
                'questionCount': 15,
                'durationMinutes': 15,
                'passingScorePercent': 80,
                'hasPassed': false,
              }
            ],
          }),
          200,
          headers: {'content-type': 'application/json; charset=utf-8'},
        );
      }),
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );
    api.currentToken = 'jwt-token';

    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
          authProvider.overrideWith((_) => _SignedIn(api, user)),
        ],
        child: MaterialApp(theme: AppTheme.dark(), home: const StudyPlannerScreen()),
      ),
    );
    await tester.pumpAndSettle();
    expect(find.text('Daily .NET 10 Plan'), findsOneWidget);
    expect(find.text('Intro to .NET 10'), findsOneWidget);

    await tester.pumpWidget(
      ProviderScope(
        overrides: [
          sharedPrefsProvider.overrideWithValue(prefs),
          apiClientProvider.overrideWithValue(api),
          authProvider.overrideWith((_) => _SignedIn(api, user)),
        ],
        child: MaterialApp(theme: AppTheme.light(), home: const ExamsScreen()),
      ),
    );
    await tester.pumpAndSettle();
    expect(find.text('C# Core Certification'), findsOneWidget);
    expect(find.text('Start Exam'), findsOneWidget);
  });
}
