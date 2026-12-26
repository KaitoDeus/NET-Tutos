/// Lightweight VI/EN localization helpers matching NET-Tutos.Mobile.Core MobileTextFormatter.
class AppStrings {
  const AppStrings(this.language);

  final String language;

  static String normalizeLanguage(String? raw) {
    if (raw != null && raw.trim().toLowerCase().startsWith('en')) {
      return 'en';
    }
    return 'vi';
  }

  bool get isEn => normalizeLanguage(language) == 'en';

  String t(String vi, String en) => isEn ? en : vi;

  // Navigation tabs
  String get tabHome => t('Trang chủ', 'Home');
  String get tabLessons => t('Bài học', 'Lessons');
  String get tabRoadmap => t('Lộ trình', 'Roadmap');
  String get tabAccount => t('Tài khoản', 'Account');

  // Dynamic formatters
  String lessonCount(int count) => isEn
      ? (count == 1 ? '1 lesson' : '$count lessons')
      : '$count bài học';

  String readingMinutes(int minutes) => isEn ? '$minutes min read' : '$minutes phút đọc';

  String completedBadge(bool completed) {
    if (!completed) return '';
    return isEn ? 'Completed' : 'Đã học';
  }

  String get exploreCta => t('Khám phá →', 'Explore →');

  String difficulty(String? raw) {
    final key = (raw ?? 'beginner').trim().toLowerCase();
    if (isEn) {
      return switch (key) {
        'beginner' => 'Beginner',
        'intermediate' => 'Intermediate',
        'advanced' => 'Advanced',
        _ => (raw == null || raw.isEmpty) ? 'Beginner' : raw,
      };
    }
    return switch (key) {
      'beginner' => 'Cơ bản',
      'intermediate' => 'Trung cấp',
      'advanced' => 'Nâng cao',
      _ => (raw == null || raw.isEmpty) ? 'Cơ bản' : raw,
    };
  }

  String progress(int completed, int total) {
    final pct = total > 0 ? ((completed / total) * 100).round() : 0;
    return isEn ? '$completed/$total lessons ($pct%)' : '$completed/$total bài ($pct%)';
  }

  String dueStatus(bool isDue, DateTime? nextReviewDate) {
    if (isDue) return t('Đến hạn ôn', 'Due for review');
    if (nextReviewDate != null) {
      final local = nextReviewDate.toLocal();
      final dd = local.day.toString().padLeft(2, '0');
      final mm = local.month.toString().padLeft(2, '0');
      return isEn ? 'Next: $dd/$mm' : 'Ôn lại: $dd/$mm';
    }
    return t('Đã lên lịch', 'Scheduled');
  }

  String boxLevel(int box) {
    if (isEn) {
      return switch (box) {
        1 => 'Box 1 (New)',
        2 => 'Box 2 (3-day)',
        3 => 'Box 3 (7-day)',
        4 => 'Box 4 (16-day)',
        5 => 'Box 5 (Mastered)',
        _ => 'Box $box',
      };
    }
    return switch (box) {
      1 => 'Hộp 1 (Mới học)',
      2 => 'Hộp 2 (Ôn 3 ngày)',
      3 => 'Hộp 3 (Ôn 7 ngày)',
      4 => 'Hộp 4 (Ôn 16 ngày)',
      5 => 'Hộp 5 (Thành thạo)',
      _ => 'Hộp $box',
    };
  }

  String roleLabel(bool isUser) {
    if (!isUser) return 'Atus AI';
    return t('Bạn', 'You');
  }

  String streakBadge(bool isAuth, int days) => isAuth ? (isEn ? '$days d' : '$days ngày') : t('Khách', 'Guest');

  // Common actions & states
  String get retry => t('Thử lại', 'Retry');
  String get settings => t('Cài đặt', 'Settings');
  String get back => t('Quay lại', 'Back');
  String get save => t('Lưu', 'Save');
  String get reset => t('Đặt lại', 'Reset');
  String get all => t('Tất cả', 'All');
  String get seeAll => t('Xem tất cả →', 'See all →');
  String get offlineBanner => t(
        'Không kết nối được backend API — đang hiển thị bộ nhớ đệm ngoại tuyến.',
        'Unable to reach backend API — showing offline cache.',
      );
  String get offlineEmpty => t(
        'Không thể tải dữ liệu từ máy chủ API. Hãy kiểm tra URL trong Cài đặt rồi thử lại.',
        'Could not load data from the API server. Check the server URL in Settings and retry.',
      );
}
