import 'dart:io';
import 'package:flutter_test/flutter_test.dart';
import 'package:net_tutos_mobile/core/models/models.dart';
import 'package:net_tutos_mobile/core/services/leitner_engine.dart';
import 'package:net_tutos_mobile/core/services/offline_flashcard_store.dart';

void main() {
  final fixedNow = DateTime.utc(2026, 12, 26, 12, 0, 0);

  group('LeitnerEngine', () {
    test('calculates expected intervals and XP for all ratings', () {
      final again = LeitnerEngine.calculateNextReview(3, 1, fixedNow);
      expect(again.newBoxLevel, 1);
      expect(again.intervalDays, 1);
      expect(again.xpEarned, 2);
      expect(again.isMastered, false);

      final hard = LeitnerEngine.calculateNextReview(2, 2, fixedNow);
      expect(hard.newBoxLevel, 2);
      expect(hard.intervalDays, 3);
      expect(hard.xpEarned, 3);

      final good = LeitnerEngine.calculateNextReview(3, 3, fixedNow);
      expect(good.newBoxLevel, 4);
      expect(good.intervalDays, 16);
      expect(good.xpEarned, 5);
      expect(good.isMastered, true);

      final easy = LeitnerEngine.calculateNextReview(1, 4, fixedNow);
      expect(easy.newBoxLevel, 4);
      expect(easy.intervalDays, 21);
      expect(easy.xpEarned, 10);
      expect(easy.isMastered, true);
    });

    test('orders due cards ahead of future scheduled cards', () {
      final cards = [
        FlashcardItem(
          id: 1,
          slug: 'future',
          topic: 'csharp',
          questionVi: 'Q1',
          answerMarkdownVi: 'A1',
          nextReviewDate: fixedNow.add(const Duration(days: 5)),
          orderIndex: 1,
        ),
        FlashcardItem(
          id: 2,
          slug: 'due',
          topic: 'csharp',
          questionVi: 'Q2',
          answerMarkdownVi: 'A2',
          nextReviewDate: fixedNow.subtract(const Duration(hours: 2)),
          orderIndex: 2,
        ),
      ];

      final ordered = LeitnerEngine.orderForStudySession(cards, fixedNow);
      expect(ordered.first.id, 2);
      expect(ordered.first.isDue, true);
      expect(ordered.last.isDue, false);

      final dueOnly = LeitnerEngine.orderForStudySession(cards, fixedNow, dueOnly: true);
      expect(dueOnly.map((c) => c.id), [2]);
    });
  });

  group('OfflineFlashcardStore', () {
    late Directory tempDir;
    late OfflineFlashcardStore store;

    setUp(() async {
      tempDir = await Directory.systemTemp.createTemp('net_tutos_fc_test_');
      store = OfflineFlashcardStore(tempDir);
    });

    tearDown(() async {
      if (await tempDir.exists()) {
        await tempDir.delete(recursive: true);
      }
    });

    test('enqueues offline reviews, updates local box, and preserves outbox on failure', () async {
      await store.saveDeck([
        FlashcardItem(
          id: 42,
          slug: 'span-vs-memory',
          topic: 'performance',
          questionVi: 'Span<T> vs Memory<T>?',
          answerMarkdownVi: 'Stack-only vs heap-safe.',
        ),
      ]);

      final outcome = await store.enqueueOfflineReview(42, 3, utcNow: fixedNow);
      expect(outcome.newBoxLevel, 2);
      expect(await store.getPendingReviewCount(), 1);

      final reloaded = await store.loadDeck(utcNow: fixedNow);
      expect(reloaded.single.boxLevel, 2);
      expect(reloaded.single.reviewCount, 1);

      // Network failure must NOT clear outbox.
      final failedFlush = await store.flushPendingReviews(
        (_, __) async => null,
        language: 'en',
      );
      expect(failedFlush.attempted, true);
      expect(failedFlush.isSuccess, false);
      expect(failedFlush.remainingCount, 1);
      expect(await store.getPendingReviewCount(), 1);

      // Server error response must also preserve outbox.
      final rejectedFlush = await store.flushPendingReviews(
        (_, __) async => const BatchFlashcardReviewResponse(
          isSuccess: false,
          message: 'Server busy',
        ),
        language: 'en',
      );
      expect(rejectedFlush.isSuccess, false);
      expect(await store.getPendingReviewCount(), 1);

      // Successful sync clears outbox.
      final okFlush = await store.flushPendingReviews(
        (batch, lang) async {
          expect(batch.length, 1);
          expect(batch.single.flashcardId, 42);
          expect(lang, 'en');
          return const BatchFlashcardReviewResponse(
            isSuccess: true,
            message: 'Synced',
            processedCount: 1,
            totalXpEarned: 5,
            totalXp: 105,
            streakDays: 4,
          );
        },
        language: 'en',
      );
      expect(okFlush.isSuccess, true);
      expect(okFlush.syncedCount, 1);
      expect(await store.getPendingReviewCount(), 0);
    });
  });
}
