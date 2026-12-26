import 'dart:convert';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:net_tutos_mobile/core/models/models.dart';
import 'package:net_tutos_mobile/core/services/api_client.dart';

void main() {
  const jsonHeaders = {'content-type': 'application/json; charset=utf-8'};

  group('AtusConversationDetail DTO', () {
    test('parses conversation summary metadata and detail messages with codeSnippet', () {
      final summary = AtusConversationSummary.fromJson({
        'id': '11111111-1111-1111-1111-111111111111',
        'title': 'Async Deadlock',
        'updatedAt': '2026-12-26T10:00:00Z',
        'messageCount': 4,
        'timeGroup': 'Today',
      });
      expect(summary.messageCount, 4);
      expect(summary.timeGroup, 'Today');

      final detail = AtusConversationDetail.fromJson({
        'id': '11111111-1111-1111-1111-111111111111',
        'title': 'Async Deadlock',
        'isPinned': true,
        'messages': [
          {
            'role': 'user',
            'content': 'Why does .Result deadlock?',
            'codeSnippet': 'var x = FooAsync().Result;',
            'createdAt': '2026-12-26T09:59:00Z',
          },
          {
            'role': 'model',
            'content': 'Use `await` instead of `.Result`.',
            'codeSnippet': 'var x = await FooAsync();',
          },
        ],
      });

      expect(detail.isPinned, true);
      expect(detail.messages.length, 2);
      expect(detail.messages[0].isUser, true);
      expect(detail.messages[0].content, contains('```csharp\nvar x = FooAsync().Result;\n```'));
      expect(detail.messages[1].isUser, false);
      expect(detail.messages[1].content, contains('Use `await` instead'));
    });

    test('does not duplicate codeSnippet if content already includes it', () {
      final msg = AtusChatMessage.fromJson({
        'role': 'user',
        'content': 'Check `var x = 1;` please.',
        'codeSnippet': 'var x = 1;',
      });
      expect(RegExp(r'var x = 1;').allMatches(msg.content).length, 1);
    });
  });

  group('NetTutosApiClient.getAtusConversationDetail', () {
    test('returns null when unauthenticated and fetches detail with bearer token when signed in', () async {
      String? seenAuth;
      String? seenPath;

      final client = MockClient((req) async {
        seenAuth = req.headers['Authorization'];
        seenPath = req.url.path;
        return http.Response(
          jsonEncode({
            'id': '22222222-2222-2222-2222-222222222222',
            'title': 'EF Core N+1',
            'messages': [
              {'role': 'user', 'content': 'Fix N+1'},
              {'role': 'model', 'content': 'Use `.Include(...)`.'},
            ],
          }),
          200,
          headers: jsonHeaders,
        );
      });

      final api = NetTutosApiClient(
        httpClient: client,
        initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
        initialLanguage: 'en',
      );

      expect(await api.getAtusConversationDetail('22222222-2222-2222-2222-222222222222'), isNull);
      expect(seenPath, isNull);

      api.currentToken = 'jwt-test-token';
      final detail = await api.getAtusConversationDetail('22222222-2222-2222-2222-222222222222');
      expect(detail, isNotNull);
      expect(detail!.title, 'EF Core N+1');
      expect(detail.messages.length, 2);
      expect(seenAuth, 'Bearer jwt-test-token');
      expect(seenPath, '/api/mobile/atus/conversations/22222222-2222-2222-2222-222222222222');
    });
  });
}
