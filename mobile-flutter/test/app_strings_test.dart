import 'package:flutter_test/flutter_test.dart';
import 'package:net_tutos_mobile/core/i18n/app_strings.dart';

void main() {
  group('AppStrings', () {
    test('normalizes language tags consistently', () {
      expect(AppStrings.normalizeLanguage(null), 'vi');
      expect(AppStrings.normalizeLanguage(''), 'vi');
      expect(AppStrings.normalizeLanguage('vi-VN'), 'vi');
      expect(AppStrings.normalizeLanguage('EN-US'), 'en');
      expect(AppStrings.normalizeLanguage('en'), 'en');
    });

    test('formats dynamic card labels in Vietnamese', () {
      const vi = AppStrings('vi');
      expect(vi.lessonCount(1), '1 bài học');
      expect(vi.lessonCount(12), '12 bài học');
      expect(vi.readingMinutes(8), '8 phút đọc');
      expect(vi.completedBadge(true), 'Đã học');
      expect(vi.completedBadge(false), '');
      expect(vi.difficulty('Beginner'), 'Cơ bản');
      expect(vi.difficulty('intermediate'), 'Trung cấp');
      expect(vi.difficulty('advanced'), 'Nâng cao');
      expect(vi.exploreCta, 'Khám phá →');
      expect(vi.progress(3, 10), '3/10 bài (30%)');
      expect(vi.boxLevel(5), 'Hộp 5 (Thành thạo)');
      expect(vi.streakBadge(false, 5), 'Khách');
      expect(vi.streakBadge(true, 5), '5 ngày');
    });

    test('formats dynamic card labels in English without Vietnamese leaks', () {
      const en = AppStrings('en');
      expect(en.lessonCount(1), '1 lesson');
      expect(en.lessonCount(12), '12 lessons');
      expect(en.readingMinutes(8), '8 min read');
      expect(en.completedBadge(true), 'Completed');
      expect(en.difficulty('Beginner'), 'Beginner');
      expect(en.difficulty('intermediate'), 'Intermediate');
      expect(en.difficulty('advanced'), 'Advanced');
      expect(en.exploreCta, 'Explore →');
      expect(en.progress(3, 10), '3/10 lessons (30%)');
      expect(en.boxLevel(1), 'Box 1 (New)');
      expect(en.streakBadge(false, 5), 'Guest');
      expect(en.streakBadge(true, 5), '5 d');
      expect(en.dueStatus(true, null), 'Due for review');
      expect(en.roleLabel(true), 'You');
      expect(en.roleLabel(false), 'Atus AI');
    });
  });
}
