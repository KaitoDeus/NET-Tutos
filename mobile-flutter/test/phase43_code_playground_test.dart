import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:net_tutos_mobile/core/providers.dart';
import 'package:net_tutos_mobile/core/services/api_client.dart';
import 'package:net_tutos_mobile/core/theme/app_theme.dart';
import 'package:net_tutos_mobile/features/code_playground/code_playground_screen.dart';
import 'package:shared_preferences/shared_preferences.dart';

void main() {
  testWidgets('CodePlaygroundScreen runs C# template and renders Roslyn output', (tester) async {
    SharedPreferences.setMockInitialValues({
      PrefKeys.baseUrl: 'http://127.0.0.1:5000/api/mobile',
      PrefKeys.language: 'en',
      PrefKeys.themeMode: 'dark',
    });
    final prefs = await SharedPreferences.getInstance();

    String? seenPath;
    String? seenCode;
    final client = MockClient((req) async {
      seenPath = req.url.path;
      final body = jsonDecode(req.body) as Map<String, dynamic>;
      seenCode = body['code']?.toString();
      return http.Response(
        jsonEncode({
          'isSuccess': true,
          'output': 'Hello from .NET 10!\nSum = 15\n',
          'executionTimeMs': 42,
          'isTimeout': false,
        }),
        200,
        headers: {'content-type': 'application/json; charset=utf-8'},
      );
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

    expect(find.text('C# Playground'), findsOneWidget);
    expect(find.text('Roslyn'), findsOneWidget);

    await tester.tap(find.text('Run C# Code'));
    await tester.pumpAndSettle();

    expect(seenPath, '/Playground/Execute');
    expect(seenCode, contains('Hello from .NET 10!'));
    expect(find.textContaining('Sum = 15'), findsOneWidget);
    expect(find.text('42 ms'), findsOneWidget);
  });
}
