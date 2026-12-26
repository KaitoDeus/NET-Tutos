import 'dart:convert';
import 'dart:io';
import 'package:uuid/uuid.dart';
import '../models/models.dart';
import 'leitner_engine.dart';

class OfflineSyncFlushResult {
  const OfflineSyncFlushResult({
    required this.attempted,
    required this.isSuccess,
    this.syncedCount = 0,
    this.remainingCount = 0,
    this.totalXpEarned = 0,
    this.totalXp = 0,
    this.streakDays = 0,
    this.message = '',
  });

  final bool attempted;
  final bool isSuccess;
  final int syncedCount;
  final int remainingCount;
  final int totalXpEarned;
  final int totalXp;
  final int streakDays;
  final String message;
}

/// Offline spaced-repetition flashcard deck & idempotent review outbox queue.
/// Preserves queued reviews safely whenever network sync fails.
class OfflineFlashcardStore {
  OfflineFlashcardStore(this.storageDirectory);

  final Directory storageDirectory;
  static const _uuid = Uuid();

  File get _deckFile => File('${storageDirectory.path}${Platform.pathSeparator}deck.json');
  File get _outboxFile => File('${storageDirectory.path}${Platform.pathSeparator}outbox.json');

  Future<void> _atomicWrite(File target, String contents) async {
    if (!await storageDirectory.exists()) {
      await storageDirectory.create(recursive: true);
    }
    final tmp = File('${target.path}.${DateTime.now().microsecondsSinceEpoch}.tmp');
    await tmp.writeAsString(contents, flush: true);
    await tmp.rename(target.path);
  }

  Future<void> saveDeck(List<FlashcardItem> cards) async {
    await _atomicWrite(_deckFile, jsonEncode(cards.map((c) => c.toJson()).toList()));
  }

  Future<List<FlashcardItem>> loadDeck({String? topic, bool dueOnly = false, DateTime? utcNow}) async {
    try {
      if (!await _deckFile.exists()) return [];
      final raw = await _deckFile.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! List) return [];
      var cards = decoded
          .whereType<Map<String, dynamic>>()
          .map(FlashcardItem.fromJson)
          .toList();
      if (topic != null && topic.trim().isNotEmpty) {
        final t = topic.trim().toLowerCase();
        cards = cards.where((c) => c.topic.toLowerCase() == t).toList();
      }
      return LeitnerEngine.orderForStudySession(cards, utcNow ?? DateTime.now().toUtc(), dueOnly: dueOnly);
    } catch (_) {
      return [];
    }
  }

  Future<LeitnerReviewOutcome> enqueueOfflineReview(int flashcardId, int rating, {DateTime? utcNow}) async {
    final now = (utcNow ?? DateTime.now().toUtc()).toUtc();
    final deck = await loadDeck(utcNow: now);
    final idx = deck.indexWhere((c) => c.id == flashcardId);

    final LeitnerReviewOutcome outcome;
    if (idx >= 0) {
      outcome = LeitnerEngine.applyLocalReview(deck[idx], rating, now);
      await saveDeck(deck);
    } else {
      outcome = LeitnerEngine.calculateNextReview(1, rating, now);
    }

    final pending = await getPendingReviews();
    // Deduplicate consecutive queued reviews for the same flashcard? Preserve unique IDs for audit safety.
    pending.add(
      QueuedFlashcardReview(
        clientReviewId: _uuid.v4(),
        flashcardId: flashcardId,
        rating: rating.clamp(1, 4),
        reviewedAtUtc: now,
      ),
    );
    await _atomicWrite(_outboxFile, jsonEncode(pending.map((r) => r.toJson()).toList()));
    return outcome;
  }

  Future<List<QueuedFlashcardReview>> getPendingReviews() async {
    try {
      if (!await _outboxFile.exists()) return [];
      final raw = await _outboxFile.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! List) return [];
      return decoded
          .whereType<Map<String, dynamic>>()
          .map(QueuedFlashcardReview.fromJson)
          .toList();
    } catch (_) {
      return [];
    }
  }

  Future<int> getPendingReviewCount() async => (await getPendingReviews()).length;

  Future<OfflineSyncFlushResult> flushPendingReviews(
    Future<BatchFlashcardReviewResponse?> Function(List<QueuedFlashcardReview> batch, String language) sender, {
    String language = 'vi',
  }) async {
    final pending = await getPendingReviews();
    if (pending.isEmpty) {
      return OfflineSyncFlushResult(
        attempted: false,
        isSuccess: true,
        message: language == 'en' ? 'No pending offline reviews.' : 'Không có lượt ôn chờ đồng bộ.',
      );
    }

    final response = await sender(pending, language);
    if (response == null || !response.isSuccess) {
      // Never wipe outbox on network/server failure.
      return OfflineSyncFlushResult(
        attempted: true,
        isSuccess: false,
        remainingCount: pending.length,
        message: response?.message.isNotEmpty == true
            ? response!.message
            : (language == 'en'
                ? 'Sync failed; ${pending.length} review(s) preserved offline.'
                : 'Đồng bộ thất bại; đã giữ lại ${pending.length} lượt ôn ngoại tuyến.'),
      );
    }

    await _atomicWrite(_outboxFile, '[]');
    return OfflineSyncFlushResult(
      attempted: true,
      isSuccess: true,
      syncedCount: response.processedCount,
      remainingCount: 0,
      totalXpEarned: response.totalXpEarned,
      totalXp: response.totalXp,
      streakDays: response.streakDays,
      message: response.message,
    );
  }
}
