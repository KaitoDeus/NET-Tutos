import 'dart:convert';
import 'dart:io';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:net_tutos_mobile/core/services/api_client.dart';

void main() {
  const jsonHeaders = {'content-type': 'application/json; charset=utf-8'};
  late Directory tempDir;

  setUp(() async {
    tempDir = await Directory.systemTemp.createTemp('net_tutos_p42_');
  });

  tearDown(() async {
    try {
      if (await tempDir.exists()) {
        await tempDir.delete(recursive: true);
      }
    } catch (_) {}
  });

  test('submitTutorialQuiz rejects guests and posts answers with Bearer JWT when signed in', () async {
    String? seenAuth;
    String? seenPath;
    Map<String, dynamic>? seenBody;

    final client = MockClient((req) async {
      seenAuth = req.headers['Authorization'];
      seenPath = req.url.path;
      seenBody = jsonDecode(req.body) as Map<String, dynamic>;
      return http.Response(
        jsonEncode({
          'isSuccess': true,
          'message': 'Passed 2/2 (100%) — +10 XP awarded!',
          'score': 2,
          'totalQuestions': 2,
          'scorePercentage': 100.0,
          'isPassed': true,
          'alreadyRewarded': false,
          'xpEarned': 10,
          'totalXp': 60,
          'streakDays': 2,
          'results': [
            {
              'questionId': 11,
              'isCorrect': true,
              'selectedOption': 'B',
              'correctOption': 'B',
              'explanation': 'Exact match.',
            }
          ],
        }),
        200,
        headers: jsonHeaders,
      );
    });

    final api = NetTutosApiClient(
      httpClient: client,
      storageDirectory: tempDir,
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );

    final guestRes = await api.submitTutorialQuiz(5, {11: 'B'});
    expect(guestRes.isSuccess, false);
    expect(seenPath, isNull);

    api.currentToken = 'jwt-p42';
    final res = await api.submitTutorialQuiz(5, {11: 'B', 12: 'A'});
    expect(res.isSuccess, true);
    expect(res.isPassed, true);
    expect(res.xpEarned, 10);
    expect(res.totalXp, 60);
    expect(res.results.single.correctOption, 'B');
    expect(seenAuth, 'Bearer jwt-p42');
    expect(seenPath, '/api/mobile/tutorials/5/quiz/submit');
    expect((seenBody?['answers'] as List).length, 2);
  });

  test('SQL Sandbox schema and challenges fall back to cached data when offline', () async {
    var online = true;
    final client = MockClient((req) async {
      if (!online) return http.Response('offline', 503, headers: jsonHeaders);
      if (req.url.path.endsWith('/api/sql/schema')) {
        return http.Response(
          jsonEncode([
            {'tableName': 'Students', 'columns': ['Id', 'FullName']}
          ]),
          200,
          headers: jsonHeaders,
        );
      }
      return http.Response(
        jsonEncode([
          {
            'id': 1,
            'slug': 'c1',
            'titleVi': 'Thử thách 1',
            'titleEn': 'Challenge 1',
            'difficulty': 'Beginner',
            'promptVi': 'P',
            'promptEn': 'P',
            'hintVi': 'H',
            'hintEn': 'H',
            'starterQuery': 'SELECT 1;',
          }
        ]),
        200,
        headers: jsonHeaders,
      );
    });

    final api = NetTutosApiClient(
      httpClient: client,
      storageDirectory: tempDir,
      initialBaseUrl: 'http://127.0.0.1:5000/api/mobile',
      initialLanguage: 'en',
    );

    expect((await api.getSqlSchema()).single.tableName, 'Students');
    expect((await api.getSqlChallenges()).single.titleEn, 'Challenge 1');
    expect(api.lastCallUsedCache, false);

    online = false;
    final cachedSchema = await api.getSqlSchema();
    expect(cachedSchema.single.tableName, 'Students');
    expect(api.lastCallUsedCache, true);

    final cachedChallenges = await api.getSqlChallenges();
    expect(cachedChallenges.single.titleEn, 'Challenge 1');
    expect(api.lastCallUsedCache, true);
  });
}
