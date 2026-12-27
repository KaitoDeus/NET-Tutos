import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../features/atus_chat/atus_chat_screen.dart';
import '../../features/auth/login_screen.dart';
import '../../features/certificates/certificates_screen.dart';
import '../../features/cheatsheet/cheatsheet_screen.dart';
import '../../features/code_playground/code_playground_screen.dart';
import '../../features/coding_challenges/coding_challenge_detail_screen.dart';
import '../../features/coding_challenges/coding_challenges_screen.dart';
import '../../features/exams/exam_session_screen.dart';
import '../../features/exams/exams_screen.dart';
import '../../features/flashcards/flashcards_screen.dart';
import '../../features/home/home_screen.dart';
import '../../features/leaderboard/leaderboard_screen.dart';
import '../../features/planner/study_planner_screen.dart';
import '../../features/roadmap/roadmap_screen.dart';
import '../../features/settings/settings_screen.dart';
import '../../features/shell/app_shell.dart';
import '../../features/sql_sandbox/sql_sandbox_screen.dart';
import '../../features/tutorials/tutorial_detail_screen.dart';
import '../../features/tutorials/tutorials_screen.dart';
import '../../features/voice_training/voice_training_screen.dart';

final _rootNavigatorKey = GlobalKey<NavigatorState>();

final appRouterProvider = Provider<GoRouter>((ref) {
  return GoRouter(
    navigatorKey: _rootNavigatorKey,
    initialLocation: '/home',
    routes: [
      StatefulShellRoute.indexedStack(
        builder: (context, state, navigationShell) => AppShell(navigationShell: navigationShell),
        branches: [
          StatefulShellBranch(
            routes: [
              GoRoute(path: '/home', builder: (_, __) => const HomeScreen()),
            ],
          ),
          StatefulShellBranch(
            routes: [
              GoRoute(path: '/lessons', builder: (_, __) => const TutorialsScreen()),
            ],
          ),
          StatefulShellBranch(
            routes: [
              GoRoute(path: '/roadmap', builder: (_, __) => const RoadmapScreen()),
            ],
          ),
          StatefulShellBranch(
            routes: [
              GoRoute(path: '/account', builder: (_, __) => const LoginScreen()),
            ],
          ),
        ],
      ),
      GoRoute(
        path: '/tutorial/:slug',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, state) => TutorialDetailScreen(
          slug: state.pathParameters['slug'] ?? '',
        ),
      ),
      GoRoute(
        path: '/settings',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const SettingsScreen(),
      ),
      GoRoute(
        path: '/flashcards',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const FlashcardsScreen(),
      ),
      GoRoute(
        path: '/atus-chat',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const AtusChatScreen(),
      ),
      GoRoute(
        path: '/voice-training',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const VoiceTrainingScreen(),
      ),
      GoRoute(
        path: '/sql-sandbox',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const SqlSandboxScreen(),
      ),
      GoRoute(
        path: '/code-playground',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const CodePlaygroundScreen(),
      ),
      GoRoute(
        path: '/leaderboard',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const LeaderboardScreen(),
      ),
      GoRoute(
        path: '/challenges',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const CodingChallengesScreen(),
      ),
      GoRoute(
        path: '/challenges/:id',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, state) => CodingChallengeDetailScreen(
          challengeId: int.tryParse(state.pathParameters['id'] ?? '') ?? 0,
        ),
      ),
      GoRoute(
        path: '/cheatsheet',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const CheatSheetScreen(),
      ),
      GoRoute(
        path: '/certificates',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const CertificatesScreen(),
      ),
      GoRoute(
        path: '/planner',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const StudyPlannerScreen(),
      ),
      GoRoute(
        path: '/exams',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, __) => const ExamsScreen(),
      ),
      GoRoute(
        path: '/exams/take',
        parentNavigatorKey: _rootNavigatorKey,
        builder: (_, state) => ExamSessionScreen(
          categoryId: int.tryParse(state.uri.queryParameters['categoryId'] ?? ''),
        ),
      ),
    ],
  );
});
