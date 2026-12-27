import 'dart:async';
import 'dart:convert';
import 'dart:io';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:http/http.dart' as http;
import 'package:path_provider/path_provider.dart';
import '../endpoints/mobile_endpoint_resolver.dart';
import '../models/models.dart';
import 'atus_sse_parser.dart';
import 'offline_flashcard_store.dart';
import 'offline_tutorial_store.dart';
import 'tts_cache_service.dart';

/// Unified API client covering all verified NET-Tutos Mobile BFF & SQL Sandbox endpoints.
class NetTutosApiClient {
  NetTutosApiClient({
    http.Client? httpClient,
    FlutterSecureStorage? secureStorage,
    Directory? storageDirectory,
    required String initialBaseUrl,
    required String initialLanguage,
  })  : _client = httpClient ?? http.Client(),
        _secureStorage = secureStorage ?? const FlutterSecureStorage(),
        _overrideStorageDirectory = storageDirectory,
        baseUrl = initialBaseUrl,
        language = initialLanguage;

  static const String _tokenStorageKey = 'net_tutos_mobile_token';

  final http.Client _client;
  final FlutterSecureStorage _secureStorage;
  final Directory? _overrideStorageDirectory;

  String baseUrl;
  String language;
  String? currentToken;
  UserProfile? currentUser;

  bool lastCallUsedCache = false;
  String? lastErrorMessage;

  OfflineTutorialStore? _tutorialStoreVi;
  OfflineTutorialStore? _tutorialStoreEn;
  OfflineTutorialStore? _sqlStore;
  OfflineFlashcardStore? _flashcardStore;
  TtsCacheService? _ttsCache;

  bool get isAuthenticated => currentToken != null && currentToken!.isNotEmpty;

  Future<void> hydrateToken() async {
    try {
      currentToken = await _secureStorage.read(key: _tokenStorageKey);
    } catch (_) {
      currentToken = null;
    }
  }

  Future<void> _setToken(String? token) async {
    currentToken = token;
    try {
      if (token == null || token.isEmpty) {
        await _secureStorage.delete(key: _tokenStorageKey);
      } else {
        await _secureStorage.write(key: _tokenStorageKey, value: token);
      }
    } catch (_) {
      // Ignore secure storage issues in headless test environments.
    }
  }

  Future<void> logout() async {
    await _setToken(null);
    currentUser = null;
  }

  Map<String, String> _headers({bool json = false}) => {
        if (json) 'Content-Type': 'application/json',
        'Accept-Language': language,
        if (isAuthenticated) 'Authorization': 'Bearer $currentToken',
      };

  Future<Directory> _resolveAppDir() async =>
      _overrideStorageDirectory ?? await getApplicationDocumentsDirectory();

  Future<OfflineTutorialStore> _tutorialStore() async {
    final appDir = await _resolveAppDir();
    if (language == 'en') {
      return _tutorialStoreEn ??=
          OfflineTutorialStore(Directory('${appDir.path}${Platform.pathSeparator}offline_tutorials_en'));
    }
    return _tutorialStoreVi ??=
        OfflineTutorialStore(Directory('${appDir.path}${Platform.pathSeparator}offline_tutorials'));
  }

  Future<OfflineTutorialStore> _getSqlStore() async {
    if (_sqlStore != null) return _sqlStore!;
    final appDir = await _resolveAppDir();
    return _sqlStore =
        OfflineTutorialStore(Directory('${appDir.path}${Platform.pathSeparator}offline_sql'));
  }

  Future<OfflineFlashcardStore> getFlashcardStore() async {
    if (_flashcardStore != null) return _flashcardStore!;
    final appDir = await _resolveAppDir();
    return _flashcardStore =
        OfflineFlashcardStore(Directory('${appDir.path}${Platform.pathSeparator}offline_flashcards'));
  }

  Future<TtsCacheService> getTtsCache() async {
    if (_ttsCache != null) return _ttsCache!;
    final cacheDir = _overrideStorageDirectory ?? await getTemporaryDirectory();
    return _ttsCache = TtsCacheService(
      client: _client,
      cacheDirectory: Directory('${cacheDir.path}${Platform.pathSeparator}neural_tts'),
      baseUrlProvider: () => baseUrl,
    );
  }

  Future<ApiConnectionCheckResult> testConnection() async {
    final sw = Stopwatch()..start();
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'categories', {'culture': language});
      final response = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 5));
      sw.stop();
      if (response.statusCode < 200 || response.statusCode >= 300) {
        return ApiConnectionCheckResult(
          isSuccess: false,
          elapsedMs: sw.elapsedMilliseconds,
          errorMessage: 'HTTP ${response.statusCode}',
        );
      }
      final list = jsonDecode(response.body);
      return ApiConnectionCheckResult(
        isSuccess: true,
        elapsedMs: sw.elapsedMilliseconds,
        categoryCount: list is List ? list.length : 0,
      );
    } catch (e) {
      sw.stop();
      return ApiConnectionCheckResult(
        isSuccess: false,
        elapsedMs: sw.elapsedMilliseconds,
        errorMessage: e.toString(),
      );
    }
  }

  Future<AuthResult> login(String usernameOrEmail, String password) async {
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'auth/login');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({'usernameOrEmail': usernameOrEmail, 'password': password}),
          )
          .timeout(const Duration(seconds: 20));
      final body = jsonDecode(res.body) as Map<String, dynamic>;
      final auth = AuthResult.fromJson(body);
      if (auth.isSuccess && auth.token != null && auth.token!.isNotEmpty) {
        await _setToken(auth.token);
        currentUser = auth.user;
      }
      return auth;
    } catch (e) {
      return AuthResult(isSuccess: false, message: e.toString());
    }
  }

  Future<AuthResult> register(String username, String email, String password, String fullName) async {
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'auth/register');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'username': username,
              'email': email,
              'password': password,
              'fullName': fullName,
            }),
          )
          .timeout(const Duration(seconds: 20));
      final body = jsonDecode(res.body) as Map<String, dynamic>;
      final auth = AuthResult.fromJson(body);
      if (auth.isSuccess && auth.token != null && auth.token!.isNotEmpty) {
        await _setToken(auth.token);
        currentUser = auth.user;
      }
      return auth;
    } catch (e) {
      return AuthResult(isSuccess: false, message: e.toString());
    }
  }

  Future<UserProfile?> getProfile() async {
    if (!isAuthenticated) return null;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'auth/profile');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode < 200 || res.statusCode >= 300) return null;
      final profile = UserProfile.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      currentUser = profile;
      return profile;
    } catch (_) {
      return currentUser;
    }
  }

  Future<StreakInfo?> getStreak() async {
    if (!isAuthenticated) return null;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'streak');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode < 200 || res.statusCode >= 300) return null;
      return StreakInfo.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
    } catch (_) {
      return null;
    }
  }

  Future<List<CategoryItem>> getCategories() async {
    lastCallUsedCache = false;
    lastErrorMessage = null;
    final store = await _tutorialStore();
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'categories', {'culture': language});
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final items = (jsonDecode(res.body) as List<dynamic>)
            .whereType<Map<String, dynamic>>()
            .map(CategoryItem.fromJson)
            .toList();
        await store.saveCategories(items);
        return items;
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }

    final cached = await store.loadCategories();
    if (cached.isNotEmpty) lastCallUsedCache = true;
    return cached;
  }

  Future<List<TutorialSummary>> getTutorials({
    String? category,
    String? search,
    int page = 1,
    int pageSize = 120,
  }) async {
    lastCallUsedCache = false;
    lastErrorMessage = null;
    final store = await _tutorialStore();
    final query = <String, String>{
      'culture': language,
      if (category != null && category.trim().isNotEmpty) 'category': category.trim(),
      if (search != null && search.trim().isNotEmpty) 'search': search.trim(),
      if (page > 1) 'page': '$page',
      'pageSize': '$pageSize',
    };
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'tutorials', query);
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 15));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final items = (jsonDecode(res.body) as List<dynamic>)
            .whereType<Map<String, dynamic>>()
            .map(TutorialSummary.fromJson)
            .toList();
        await store.saveTutorials(items, mergeWithExisting: true);
        return items;
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }

    final cached = await store.loadTutorials(category: category, search: search);
    if (cached.isNotEmpty) lastCallUsedCache = true;
    return cached;
  }

  Future<TutorialDetail?> getTutorialDetail(String slug) async {
    lastCallUsedCache = false;
    lastErrorMessage = null;
    final store = await _tutorialStore();
    try {
      final uri = MobileEndpointResolver.buildApiUri(
        baseUrl,
        'tutorials/${Uri.encodeComponent(slug)}',
        {'culture': language},
      );
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 15));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final detail = TutorialDetail.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
        await store.saveTutorialDetail(detail);
        return detail;
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }

    final cached = await store.loadTutorialDetail(slug);
    if (cached != null) lastCallUsedCache = true;
    return cached;
  }

  Future<CompleteLessonResult> toggleCompleteTutorial(int tutorialId) async {
    if (!isAuthenticated) {
      return CompleteLessonResult(
        isSuccess: false,
        message: language == 'en'
            ? 'Please sign in to save your lesson progress.'
            : 'Vui lòng đăng nhập để lưu tiến độ bài học.',
      );
    }
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'tutorials/complete');
      final res = await _client
          .post(uri, headers: _headers(json: true), body: jsonEncode({'tutorialId': tutorialId}))
          .timeout(const Duration(seconds: 15));
      final parsed = CompleteLessonResult.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      if (parsed.isSuccess && currentUser != null) {
        currentUser = currentUser!.copyWith(totalXp: parsed.totalXp, streakDays: parsed.streakDays);
      }
      return parsed;
    } catch (e) {
      return CompleteLessonResult(isSuccess: false, message: e.toString());
    }
  }

  Future<QuizSubmitResult> submitTutorialQuiz(int tutorialId, Map<int, String> answers) async {
    if (!isAuthenticated) {
      return QuizSubmitResult(
        isSuccess: false,
        message: language == 'en'
            ? 'Sign in to submit quizzes and earn +10 XP.'
            : 'Đăng nhập để nộp quiz lên máy chủ và nhận +10 XP.',
      );
    }
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'tutorials/$tutorialId/quiz/submit');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'answers': answers.entries
                  .map((e) => {'questionId': e.key, 'selectedOption': e.value})
                  .toList(),
            }),
          )
          .timeout(const Duration(seconds: 15));
      final parsed = QuizSubmitResult.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      if (parsed.isSuccess && currentUser != null) {
        currentUser = currentUser!.copyWith(totalXp: parsed.totalXp, streakDays: parsed.streakDays);
      }
      return parsed;
    } catch (e) {
      return QuizSubmitResult(isSuccess: false, message: e.toString());
    }
  }

  Future<List<RoadmapModule>> getRoadmap() async {
    lastCallUsedCache = false;
    lastErrorMessage = null;
    final store = await _tutorialStore();
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'roadmap', {'culture': language});
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 15));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final items = (jsonDecode(res.body) as List<dynamic>)
            .whereType<Map<String, dynamic>>()
            .map(RoadmapModule.fromJson)
            .toList();
        await store.saveRoadmap(items);
        return items;
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }

    final cached = await store.loadRoadmap();
    if (cached.isNotEmpty) lastCallUsedCache = true;
    return cached;
  }

  Future<List<FlashcardTopicItem>> getFlashcardTopics() async {
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'flashcards/topics');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode < 200 || res.statusCode >= 300) return [];
      return (jsonDecode(res.body) as List<dynamic>)
          .whereType<Map<String, dynamic>>()
          .map(FlashcardTopicItem.fromJson)
          .toList();
    } catch (_) {
      return [];
    }
  }

  Future<List<FlashcardItem>> getFlashcards({
    String? topic,
    bool dueOnly = false,
    int limit = 60,
  }) async {
    final store = await getFlashcardStore();
    try {
      final query = <String, String>{
        if (topic != null && topic.trim().isNotEmpty) 'topic': topic.trim(),
        if (dueOnly) 'dueOnly': 'true',
        'limit': '$limit',
      };
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'flashcards', query);
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 15));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final items = (jsonDecode(res.body) as List<dynamic>)
            .whereType<Map<String, dynamic>>()
            .map(FlashcardItem.fromJson)
            .toList();
        if (items.isNotEmpty) {
          await store.saveDeck(items);
          return await store.loadDeck(topic: topic, dueOnly: dueOnly);
        }
      }
    } catch (_) {
      // Fall back to offline Leitner deck below.
    }
    return store.loadDeck(topic: topic, dueOnly: dueOnly);
  }

  Future<FlashcardReviewResult> reviewFlashcard(int flashcardId, int rating) async {
    if (isAuthenticated) {
      try {
        final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'flashcards/review');
        final res = await _client
            .post(uri, headers: _headers(json: true), body: jsonEncode({'flashcardId': flashcardId, 'rating': rating}))
            .timeout(const Duration(seconds: 12));
        if (res.statusCode >= 200 && res.statusCode < 300) {
          final parsed = FlashcardReviewResult.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
          if (parsed.isSuccess && currentUser != null) {
            currentUser = currentUser!.copyWith(totalXp: parsed.totalXp, streakDays: parsed.streakDays);
          }
          return parsed;
        }
      } catch (_) {
        // Queue locally when offline.
      }
    }

    final store = await getFlashcardStore();
    final outcome = await store.enqueueOfflineReview(flashcardId, rating);
    return FlashcardReviewResult(
      isSuccess: true,
      queuedOffline: true,
      newBoxLevel: outcome.newBoxLevel,
      xpEarned: outcome.xpEarned,
      isMastered: outcome.isMastered,
      nextReviewDate: outcome.nextReviewUtc,
      message: language == 'en'
          ? 'Saved offline (+${outcome.xpEarned} XP pending, next in ${outcome.intervalDays}d)'
          : 'Đã lưu offline (+${outcome.xpEarned} XP dự kiến, ôn sau ${outcome.intervalDays} ngày)',
    );
  }

  Future<int> getPendingOfflineReviewCount() async => (await getFlashcardStore()).getPendingReviewCount();

  Future<OfflineSyncFlushResult> syncOfflineReviews() async {
    final store = await getFlashcardStore();
    if (!isAuthenticated) {
      final pending = await store.getPendingReviewCount();
      return OfflineSyncFlushResult(
        attempted: false,
        isSuccess: false,
        remainingCount: pending,
        message: language == 'en'
            ? 'Sign in to sync $pending pending review(s).'
            : 'Vui lòng đăng nhập để đồng bộ $pending lượt ôn.',
      );
    }

    final result = await store.flushPendingReviews((batch, lang) async {
      try {
        final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'flashcards/review/batch');
        final res = await _client
            .post(
              uri,
              headers: _headers(json: true),
              body: jsonEncode({
                'language': lang,
                'reviews': batch.map((r) => r.toJson()).toList(),
              }),
            )
            .timeout(const Duration(seconds: 20));
        if (res.statusCode < 200 || res.statusCode >= 300) return null;
        return BatchFlashcardReviewResponse.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      } catch (_) {
        return null;
      }
    }, language: language);

    if (result.isSuccess && result.syncedCount > 0 && currentUser != null) {
      currentUser = currentUser!.copyWith(totalXp: result.totalXp, streakDays: result.streakDays);
    }
    return result;
  }

  Stream<AtusStreamEvent> streamAtusChat(String message, {String? conversationId}) async* {
    final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'atus/chat/stream');
    final request = http.Request('POST', uri)
      ..headers.addAll(_headers(json: true))
      ..body = jsonEncode({
        if (conversationId != null && conversationId.isNotEmpty) 'conversationId': conversationId,
        'message': message,
        'language': language,
        'currentPage': 'mobile-flutter',
      });

    final response = await _client.send(request).timeout(const Duration(seconds: 45));
    if (response.statusCode < 200 || response.statusCode >= 300) {
      yield AtusStreamEvent(
        type: AtusStreamEventType.error,
        message: 'HTTP ${response.statusCode}',
      );
      return;
    }

    final lines = response.stream.transform(utf8.decoder).transform(const LineSplitter());
    yield* AtusSseParser.parseLineStream(lines);
  }

  Future<List<AtusConversationSummary>> getAtusConversations() async {
    if (!isAuthenticated) return [];
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'atus/conversations', {'lang': language});
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode < 200 || res.statusCode >= 300) return [];
      return (jsonDecode(res.body) as List<dynamic>)
          .whereType<Map<String, dynamic>>()
          .map(AtusConversationSummary.fromJson)
          .toList();
    } catch (_) {
      return [];
    }
  }

  Future<AtusConversationDetail?> getAtusConversationDetail(String conversationId) async {
    if (!isAuthenticated || conversationId.trim().isEmpty) return null;
    lastErrorMessage = null;
    try {
      final uri = MobileEndpointResolver.buildApiUri(
        baseUrl,
        'atus/conversations/${Uri.encodeComponent(conversationId.trim())}',
      );
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 15));
      if (res.statusCode < 200 || res.statusCode >= 300) {
        lastErrorMessage = 'HTTP ${res.statusCode}';
        return null;
      }
      final decoded = jsonDecode(res.body);
      if (decoded is! Map<String, dynamic>) return null;
      return AtusConversationDetail.fromJson(decoded);
    } catch (e) {
      lastErrorMessage = e.toString();
      return null;
    }
  }

  Future<VoiceEvaluationResult> evaluateVoiceAnswer({
    required int flashcardId,
    required String question,
    required String transcript,
    String topic = '',
    String difficulty = '',
  }) async {
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'atus/voice-evaluate');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'flashcardId': flashcardId,
              'question': question,
              'transcript': transcript,
              'topic': topic,
              'difficulty': difficulty,
              'language': language,
            }),
          )
          .timeout(const Duration(seconds: 30));
      if (res.statusCode < 200 || res.statusCode >= 300) {
        return const VoiceEvaluationResult(isSuccess: false);
      }
      return VoiceEvaluationResult.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
    } catch (_) {
      return const VoiceEvaluationResult(isSuccess: false);
    }
  }

  Future<List<SqlTableSchemaItem>> getSqlSchema() async {
    lastCallUsedCache = false;
    lastErrorMessage = null;
    final store = await _getSqlStore();
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/sql/schema');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final items = (jsonDecode(res.body) as List<dynamic>)
            .whereType<Map<String, dynamic>>()
            .map(SqlTableSchemaItem.fromJson)
            .toList();
        await store.saveSqlSchema(items);
        return items;
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }

    final cached = await store.loadSqlSchema();
    if (cached.isNotEmpty) lastCallUsedCache = true;
    return cached;
  }

  Future<List<SqlChallengeItem>> getSqlChallenges() async {
    lastCallUsedCache = false;
    lastErrorMessage = null;
    final store = await _getSqlStore();
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/sql/challenges');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final items = (jsonDecode(res.body) as List<dynamic>)
            .whereType<Map<String, dynamic>>()
            .map(SqlChallengeItem.fromJson)
            .toList();
        await store.saveSqlChallenges(items);
        return items;
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }

    final cached = await store.loadSqlChallenges();
    if (cached.isNotEmpty) lastCallUsedCache = true;
    return cached;
  }

  Future<SqlExecutionResult> executeSql(String query, {int? challengeId}) async {
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/sql/execute');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'query': query,
              if (challengeId != null) 'challengeId': challengeId,
            }),
          )
          .timeout(const Duration(seconds: 15));
      return SqlExecutionResult.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
    } catch (e) {
      return SqlExecutionResult(isSuccess: false, error: e.toString());
    }
  }

  Future<CodeExecutionResult> executeCSharpCode(String code) async {
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'Playground/Execute');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({'code': code}),
          )
          .timeout(const Duration(seconds: 20));
      return CodeExecutionResult.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
    } catch (e) {
      return CodeExecutionResult(isSuccess: false, error: e.toString());
    }
  }

  Future<AiExplainErrorResult> explainCodeError({
    required String errorMessage,
    required String sourceCode,
  }) async {
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/aitutor/explain-error');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'errorMessage': errorMessage,
              'sourceCode': sourceCode,
            }),
          )
          .timeout(const Duration(seconds: 20));
      final body = jsonDecode(res.body) as Map<String, dynamic>;
      if (res.statusCode < 200 || res.statusCode >= 300) {
        return AiExplainErrorResult(
          success: false,
          errorTitle: 'HTTP ${res.statusCode}',
          explanation: '${body['message'] ?? res.body}',
        );
      }
      return AiExplainErrorResult.fromJson(body);
    } catch (e) {
      return AiExplainErrorResult(success: false, errorTitle: 'Network error', explanation: e.toString());
    }
  }

  Future<AiChatResult> askAiTutor({
    required String message,
    String? codeContext,
    String? errorContext,
  }) async {
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/aitutor/chat');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'message': message,
              if (codeContext != null && codeContext.isNotEmpty) 'codeContext': codeContext,
              if (errorContext != null && errorContext.isNotEmpty) 'errorContext': errorContext,
            }),
          )
          .timeout(const Duration(seconds: 25));
      final body = jsonDecode(res.body) as Map<String, dynamic>;
      if (res.statusCode < 200 || res.statusCode >= 300) {
        return AiChatResult(
          success: false,
          responseMarkdown: '${body['message'] ?? 'HTTP ${res.statusCode}'}',
        );
      }
      return AiChatResult.fromJson(body);
    } catch (e) {
      return AiChatResult(success: false, responseMarkdown: e.toString());
    }
  }

  Future<LeaderboardResponse?> getLeaderboard({int limit = 50}) async {
    lastErrorMessage = null;
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/leaderboard', {'limit': '$limit'});
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return LeaderboardResponse.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
      return null;
    } catch (e) {
      lastErrorMessage = e.toString();
      return null;
    }
  }

  Future<List<CodingChallengeSummary>> getCodingChallenges({String? difficulty}) async {
    lastCallUsedCache = false;
    lastErrorMessage = null;
    final store = await _getSqlStore();
    try {
      final query = <String, String>{
        if (difficulty != null && difficulty.trim().isNotEmpty) 'difficulty': difficulty.trim(),
      };
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/playground/challenges', query);
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final items = (jsonDecode(res.body) as List<dynamic>)
            .whereType<Map<String, dynamic>>()
            .map(CodingChallengeSummary.fromJson)
            .toList();
        if (difficulty == null || difficulty.trim().isEmpty) {
          await store.saveCodingChallenges(items);
        }
        return items;
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }

    final cached = await store.loadCodingChallenges(difficulty: difficulty);
    if (cached.isNotEmpty) lastCallUsedCache = true;
    return cached;
  }

  Future<CodingChallengeDetail?> getCodingChallengeDetail(int id) async {
    lastErrorMessage = null;
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/playground/challenges/$id');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return CodingChallengeDetail.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
      return null;
    } catch (e) {
      lastErrorMessage = e.toString();
      return null;
    }
  }

  Future<ChallengeSubmissionResult> submitCodingChallenge({
    required int challengeId,
    required String code,
  }) async {
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/playground/submit');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'challengeId': challengeId,
              'code': code,
            }),
          )
          .timeout(const Duration(seconds: 30));
      final body = jsonDecode(res.body) as Map<String, dynamic>;
      return ChallengeSubmissionResult.fromJson(body);
    } catch (e) {
      return ChallengeSubmissionResult(compileError: e.toString());
    }
  }

  Future<CheatSheetResponse?> getCheatSheet({String? category}) async {
    lastErrorMessage = null;
    try {
      final query = <String, String>{
        if (category != null && category.trim().isNotEmpty) 'category': category.trim(),
      };
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/cheatsheet', query);
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return CheatSheetResponse.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
      return null;
    } catch (e) {
      lastErrorMessage = e.toString();
      return null;
    }
  }

  Future<CertificateRecord?> verifyCertificate(String code) async {
    lastErrorMessage = null;
    try {
      final clean = Uri.encodeComponent(code.trim());
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/certificates/verify/$clean');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final json = jsonDecode(res.body) as Map<String, dynamic>;
        if (json['certificate'] is Map<String, dynamic>) {
          return CertificateRecord.fromJson(json['certificate'] as Map<String, dynamic>);
        }
      }
      lastErrorMessage = res.statusCode == 404 ? 'NOT_FOUND' : 'HTTP ${res.statusCode}';
      return null;
    } catch (e) {
      lastErrorMessage = e.toString();
      return null;
    }
  }

  Future<List<CertificateRecord>> getMyCertificates() async {
    if (!isAuthenticated) return const [];
    try {
      final uri = MobileEndpointResolver.buildRootUri(baseUrl, 'api/certificates/mine');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return (jsonDecode(res.body) as List<dynamic>)
            .whereType<Map<String, dynamic>>()
            .map(CertificateRecord.fromJson)
            .toList();
      }
    } catch (_) {}
    return const [];
  }

  Future<StudyPlannerDashboard?> getStudyPlanner() async {
    lastErrorMessage = null;
    if (!isAuthenticated) return null;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'planner');
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return StudyPlannerDashboard.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
      return null;
    } catch (e) {
      lastErrorMessage = e.toString();
      return null;
    }
  }

  Future<StudyPlannerDashboard?> createStudyPlan({
    required String title,
    int targetMinutesPerDay = 30,
  }) async {
    if (!isAuthenticated) return null;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'planner/create');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'title': title,
              'targetMinutesPerDay': targetMinutesPerDay,
              'selectedDays': [1, 2, 3, 4, 5],
            }),
          )
          .timeout(const Duration(seconds: 15));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return StudyPlannerDashboard.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      }
    } catch (e) {
      lastErrorMessage = e.toString();
    }
    return null;
  }

  Future<bool> toggleStudyPlanItem(int itemId) async {
    if (!isAuthenticated) return false;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'planner/items/$itemId/toggle');
      final res = await _client.post(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      return res.statusCode >= 200 && res.statusCode < 300;
    } catch (_) {
      return false;
    }
  }

  Future<StudyPlannerDashboard?> rescheduleStudyPlan() async {
    if (!isAuthenticated) return null;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'planner/reschedule');
      final res = await _client.post(uri, headers: _headers()).timeout(const Duration(seconds: 15));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return StudyPlannerDashboard.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      }
    } catch (_) {}
    return null;
  }

  Future<bool> resetStudyPlan() async {
    if (!isAuthenticated) return false;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'planner/reset');
      final res = await _client.post(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      return res.statusCode >= 200 && res.statusCode < 300;
    } catch (_) {
      return false;
    }
  }

  Future<List<ExamTopicSummary>> getExamTopics() async {
    lastErrorMessage = null;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'exams', {'culture': language});
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 12));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        final json = jsonDecode(res.body) as Map<String, dynamic>;
        return (json['availableExams'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(ExamTopicSummary.fromJson)
            .toList();
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }
    return const [];
  }

  Future<ExamSessionData?> startExamSession({int? categoryId}) async {
    lastErrorMessage = null;
    if (!isAuthenticated) return null;
    try {
      final query = <String, String>{
        'culture': language,
        if (categoryId != null) 'categoryId': '$categoryId',
      };
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'exams/take', query);
      final res = await _client.get(uri, headers: _headers()).timeout(const Duration(seconds: 15));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return ExamSessionData.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }
    return null;
  }

  Future<ExamSubmitResult?> submitExam({
    int? categoryId,
    required String examTitle,
    required int elapsedSeconds,
    required List<int> questionIds,
    required Map<int, String> answers,
  }) async {
    lastErrorMessage = null;
    if (!isAuthenticated) return null;
    try {
      final uri = MobileEndpointResolver.buildApiUri(baseUrl, 'exams/submit');
      final res = await _client
          .post(
            uri,
            headers: _headers(json: true),
            body: jsonEncode({
              'categoryId': categoryId,
              'examTitle': examTitle,
              'elapsedSeconds': elapsedSeconds,
              'questionIds': questionIds,
              'answers': answers.map((k, v) => MapEntry('$k', v)),
            }),
          )
          .timeout(const Duration(seconds: 20));
      if (res.statusCode >= 200 && res.statusCode < 300) {
        return ExamSubmitResult.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      }
      lastErrorMessage = 'HTTP ${res.statusCode}';
    } catch (e) {
      lastErrorMessage = e.toString();
    }
    return null;
  }

  Future<int> clearTempCache() async {
    var removed = 0;
    try {
      final tempDir = await getTemporaryDirectory();
      if (await tempDir.exists()) {
        await for (final entity in tempDir.list(recursive: true)) {
          if (entity is File) {
            try {
              await entity.delete();
              removed++;
            } catch (_) {}
          }
        }
      }
    } catch (_) {}
    return removed;
  }
}
