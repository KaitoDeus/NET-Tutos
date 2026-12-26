import '../models/models.dart';

class LeitnerReviewOutcome {
  const LeitnerReviewOutcome({
    required this.newBoxLevel,
    required this.intervalDays,
    required this.xpEarned,
    required this.isMastered,
    required this.nextReviewUtc,
  });

  final int newBoxLevel;
  final int intervalDays;
  final int xpEarned;
  final bool isMastered;
  final DateTime nextReviewUtc;
}

/// Deterministic 5-box Leitner spaced-repetition scheduler synchronized with Web FlashcardService.
abstract final class LeitnerEngine {
  static LeitnerReviewOutcome calculateNextReview(int currentBoxLevel, int rating, DateTime utcNow) {
    final current = currentBoxLevel.clamp(1, 5);
    final clampedRating = rating.clamp(1, 4);

    int newBox = current;
    int nextDays = 1;
    int xpEarned = 5;
    bool isMastered = false;

    switch (clampedRating) {
      case 1:
        newBox = 1;
        nextDays = 1;
        xpEarned = 2;
        isMastered = false;
      case 2:
        newBox = current < 1 ? 1 : current;
        nextDays = 3;
        xpEarned = 3;
        isMastered = false;
      case 3:
        newBox = (current + 1).clamp(1, 5);
        nextDays = switch (newBox) {
          1 => 2,
          2 => 5,
          3 => 9,
          4 => 16,
          _ => 30,
        };
        xpEarned = 5;
        isMastered = newBox >= 4;
      case 4:
        final bumped = current + 2;
        newBox = (bumped < 4 ? 4 : bumped).clamp(1, 5);
        nextDays = 21;
        xpEarned = 10;
        isMastered = true;
    }

    return LeitnerReviewOutcome(
      newBoxLevel: newBox,
      intervalDays: nextDays,
      xpEarned: xpEarned,
      isMastered: isMastered,
      nextReviewUtc: utcNow.toUtc().add(Duration(days: nextDays)),
    );
  }

  static LeitnerReviewOutcome applyLocalReview(FlashcardItem card, int rating, DateTime utcNow) {
    final outcome = calculateNextReview(card.boxLevel, rating, utcNow);
    card
      ..boxLevel = outcome.newBoxLevel
      ..reviewCount = card.reviewCount + 1
      ..isMastered = card.isMastered || outcome.isMastered
      ..nextReviewDate = outcome.nextReviewUtc
      ..isDue = false;
    return outcome;
  }

  static List<FlashcardItem> orderForStudySession(
    Iterable<FlashcardItem> cards,
    DateTime utcNow, {
    bool dueOnly = false,
  }) {
    final nowUtc = utcNow.toUtc();
    final updated = cards.map((c) {
      c.isDue = c.nextReviewDate == null || !c.nextReviewDate!.toUtc().isAfter(nowUtc);
      return c;
    }).toList();

    final filtered = dueOnly ? updated.where((c) => c.isDue).toList() : updated;
    filtered.sort((a, b) {
      if (a.isDue != b.isDue) return a.isDue ? -1 : 1;
      final aDate = a.nextReviewDate?.toUtc() ?? DateTime.fromMillisecondsSinceEpoch(0, isUtc: true);
      final bDate = b.nextReviewDate?.toUtc() ?? DateTime.fromMillisecondsSinceEpoch(0, isUtc: true);
      final cmpDate = aDate.compareTo(bDate);
      if (cmpDate != 0) return cmpDate;
      return a.orderIndex.compareTo(b.orderIndex);
    });
    return filtered;
  }
}
