import 'dart:async';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

class HomeScreen extends ConsumerStatefulWidget {
  const HomeScreen({super.key});

  @override
  ConsumerState<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends ConsumerState<HomeScreen> {
  bool _isLoading = true;
  bool _hasLoaded = false;
  List<CategoryItem> _categories = const [];
  List<TutorialSummary> _tutorials = const [];
  String? _errorMessage;
  bool _usedCache = false;
  int _loadGeneration = 0;

  @override
  void initState() {
    super.initState();
    Future.microtask(() => _loadData());
  }

  Future<void> _loadData({bool refreshAuth = false}) async {
    final gen = ++_loadGeneration;
    if (mounted) {
      setState(() => _isLoading = true);
    }

    final api = ref.read(apiClientProvider);
    if (refreshAuth && ref.read(authProvider).isAuthenticated) {
      unawaited(ref.read(authProvider.notifier).refreshProfile());
    }

    final results = await Future.wait<Object>([
      api.getCategories(),
      api.getTutorials(pageSize: 6),
    ]);

    if (!mounted || gen != _loadGeneration) return;

    final cats = results[0] as List<CategoryItem>;
    final tuts = results[1] as List<TutorialSummary>;
    setState(() {
      _categories = cats;
      _tutorials = tuts;
      _errorMessage = api.lastErrorMessage;
      _usedCache = api.lastCallUsedCache;
      _isLoading = false;
      _hasLoaded = true;
    });
  }

  Color _indigoInk(BuildContext context) =>
      context.isDark ? const Color(0xFFB4A1F7) : AppTokens.primary;

  Color _difficultyColor(String difficulty) {
    final key = difficulty.trim().toLowerCase();
    return switch (key) {
      'intermediate' => AppTokens.warning,
      'advanced' => AppTokens.danger,
      _ => AppTokens.success,
    };
  }

  List<bool> _last7Days(StreakInfo? streak) {
    final raw = streak?.last7DaysActive ?? const <bool>[];
    if (raw.length >= 7) return raw.sublist(raw.length - 7);
    return [...List<bool>.filled(7 - raw.length, false), ...raw];
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final auth = ref.watch(authProvider);
    final api = ref.watch(apiClientProvider);
    ref.watch(dataRefreshTickProvider);

    ref.listen<int>(dataRefreshTickProvider, (prev, next) {
      if (prev != next) {
        _loadData();
      }
    });

    final streakDays = auth.streak?.currentStreak ?? auth.user?.streakDays ?? 0;
    final activeError = _errorMessage ?? api.lastErrorMessage;
    final usingCache = _usedCache || api.lastCallUsedCache;

    return Scaffold(
      backgroundColor: context.canvasColor,
      body: SafeArea(
        child: RefreshIndicator(
          color: AppTokens.primary,
          onRefresh: () => _loadData(refreshAuth: true),
          child: CustomScrollView(
            physics: const AlwaysScrollableScrollPhysics(),
            slivers: [
              SliverPadding(
                padding: const EdgeInsets.fromLTRB(16, 14, 16, 24),
                sliver: SliverList(
                  delegate: SliverChildListDelegate([
                    _buildTopBar(context, s, auth, streakDays),
                    const SizedBox(height: 16),
                    _buildHeroCard(context, s, auth, streakDays),
                    if (activeError != null) ...[
                      const SizedBox(height: 12),
                      _buildErrorBanner(context, s, activeError, usingCache),
                    ],
                    const SizedBox(height: 20),
                    _buildSectionHeader(
                      context,
                      title: s.t('Luyện tập nhanh', 'Quick Practice'),
                    ),
                    const SizedBox(height: 10),
                    _buildQuickPracticeGrid(context, s),
                    const SizedBox(height: 22),
                    _buildSectionHeader(
                      context,
                      title: s.t('Lộ trình theo chủ đề', 'Learning Tracks'),
                      actionLabel: s.seeAll,
                      onAction: () {
                        ref.read(selectedTutorialCategoryProvider.notifier).state = null;
                        context.go('/lessons');
                      },
                    ),
                    const SizedBox(height: 10),
                    _buildLearningTracks(context, s),
                    const SizedBox(height: 22),
                    _buildSectionHeader(
                      context,
                      title: s.t('Bài học mới nhất', 'Latest Tutorials'),
                    ),
                    const SizedBox(height: 10),
                    _buildLatestTutorials(context, s, activeError),
                  ]),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildTopBar(
    BuildContext context,
    AppStrings s,
    AuthState auth,
    int streakDays,
  ) {
    final streakDot =
        auth.isAuthenticated && streakDays > 0 ? AppTokens.success : context.textMuted;

    return Row(
      children: [
        Container(
          width: 36,
          height: 36,
          alignment: Alignment.center,
          decoration: BoxDecoration(
            color: AppTokens.primary,
            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
          ),
          child: const Text(
            '.NET',
            style: TextStyle(
              color: Colors.white,
              fontFamily: AppTokens.monoFontFamily,
              fontSize: 11,
              fontWeight: FontWeight.w700,
              letterSpacing: -0.3,
            ),
          ),
        ),
        const SizedBox(width: 10),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(
                'NET-Tutos',
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                style: Theme.of(context).textTheme.titleMedium?.copyWith(
                      fontWeight: FontWeight.w700,
                      height: 1.2,
                    ),
              ),
              const SizedBox(height: 1),
              Text(
                'C# 14 & .NET 10',
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                style: TextStyle(
                  fontSize: 12,
                  fontFamily: AppTokens.monoFontFamily,
                  color: context.textSecondary,
                  height: 1.2,
                ),
              ),
            ],
          ),
        ),
        const SizedBox(width: 8),
        ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 112),
          child: DotBadge(
            label: s.streakBadge(auth.isAuthenticated, streakDays),
            dotColor: streakDot,
            compact: true,
          ),
        ),
        const SizedBox(width: 8),
        Tooltip(
          message: s.settings,
          child: OutlinedButton(
            onPressed: () => context.push('/settings'),
            style: OutlinedButton.styleFrom(
              minimumSize: const Size(40, 40),
              maximumSize: const Size(40, 40),
              padding: EdgeInsets.zero,
              side: BorderSide(color: context.borderStrong, width: 1),
              shape: RoundedRectangleBorder(
                borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              ),
            ),
            child: Icon(Icons.settings_outlined, size: 19, color: context.textPrimary),
          ),
        ),
      ],
    );
  }

  Widget _buildHeroCard(
    BuildContext context,
    AppStrings s,
    AuthState auth,
    int streakDays,
  ) {
    final user = auth.user;
    final displayName = (user?.fullName.trim().isNotEmpty == true)
        ? user!.fullName.trim()
        : (user?.username.trim() ?? '');
    final greeting = auth.isAuthenticated && displayName.isNotEmpty
        ? s.t('Xin chào, $displayName', 'Welcome back, $displayName')
        : s.t('Không gian học .NET', 'NET-Tutos Workspace');
    final subtitle = auth.isAuthenticated
        ? s.t(
            'Tiếp tục lộ trình C# 14, ASP.NET Core 10 & SQL thực chiến.',
            'Continue your C# 14, ASP.NET Core 10 & SQL drills.',
          )
        : s.t(
            'Tài liệu C# 14 & .NET 10 cô đọng. Đăng nhập để đồng bộ XP & Streak.',
            'Concise C# 14 & .NET 10 reference. Sign in to sync XP & Streak.',
          );
    final dots = _last7Days(auth.streak);
    final isActiveToday = auth.streak?.isActiveToday == true;

    return DevCard(
      padding: const EdgeInsets.all(16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            greeting,
            style: Theme.of(context).textTheme.headlineSmall?.copyWith(
                  fontSize: 20,
                  fontWeight: FontWeight.w700,
                ),
          ),
          const SizedBox(height: 4),
          Text(
            subtitle,
            style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                  fontSize: 13,
                  color: context.textSecondary,
                ),
          ),
          const SizedBox(height: 12),
          Row(
            children: [
              for (var i = 0; i < dots.length; i++) ...[
                Container(
                  width: 10,
                  height: 10,
                  decoration: BoxDecoration(
                    color: dots[i] ? AppTokens.success : context.subtleColor,
                    borderRadius: BorderRadius.circular(2),
                    border: Border.all(
                      color: dots[i] ? AppTokens.success : context.borderStrong,
                      width: 1,
                    ),
                  ),
                ),
                if (i < dots.length - 1) const SizedBox(width: 5),
              ],
              const SizedBox(width: 10),
              Expanded(
                child: Text(
                  auth.isAuthenticated
                      ? (isActiveToday
                          ? s.t(
                              'Đã điểm danh hôm nay • Chuỗi $streakDays ngày',
                              'Checked in today • ${streakDays}d streak',
                            )
                          : s.t(
                              'Chuỗi $streakDays ngày • Chưa học hôm nay',
                              '${streakDays}d streak • Pending today',
                            ))
                      : s.t(
                          'Chế độ khách • Chưa theo dõi 7 ngày',
                          'Guest mode • 7-day check-in off',
                        ),
                  maxLines: 1,
                  overflow: TextOverflow.ellipsis,
                  style: TextStyle(
                    fontSize: 12,
                    fontWeight: FontWeight.w500,
                    color: isActiveToday ? AppTokens.success : context.textSecondary,
                  ),
                ),
              ),
            ],
          ),
          const SizedBox(height: 14),
          Row(
            children: [
              Expanded(
                child: _StatCell(
                  label: s.t('ĐIỂM XP', 'XP POINTS'),
                  value: '${user?.totalXp ?? 0}',
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: _StatCell(
                  label: s.t('CẤP ĐỘ', 'LEVEL'),
                  value: '${user?.level ?? 1}',
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: _StatCell(
                  label: s.t('HOÀN THÀNH', 'COMPLETED'),
                  value: '${user?.completedLessonsCount ?? 0}',
                ),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildErrorBanner(
    BuildContext context,
    AppStrings s,
    String errorText,
    bool usingCache,
  ) {
    final border = usingCache ? AppTokens.warning : AppTokens.danger;
    final icon = usingCache ? Icons.cloud_off_outlined : Icons.error_outline;
    final title = usingCache
        ? s.offlineBanner
        : ((_categories.isEmpty && _tutorials.isEmpty) ? s.offlineEmpty : errorText);

    return DevCard(
      borderColor: border,
      padding: const EdgeInsets.all(12),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Icon(icon, size: 18, color: border),
          const SizedBox(width: 10),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  title,
                  style: TextStyle(
                    fontSize: 13,
                    fontWeight: FontWeight.w500,
                    color: context.textPrimary,
                    height: 1.4,
                  ),
                ),
                if (usingCache || (_categories.isEmpty && _tutorials.isEmpty)) ...[
                  const SizedBox(height: 3),
                  Text(
                    errorText,
                    maxLines: 2,
                    overflow: TextOverflow.ellipsis,
                    style: TextStyle(
                      fontSize: 12,
                      fontFamily: AppTokens.monoFontFamily,
                      color: context.textMuted,
                    ),
                  ),
                ],
              ],
            ),
          ),
          const SizedBox(width: 8),
          OutlinedButton(
            onPressed: _isLoading ? null : () => _loadData(),
            style: OutlinedButton.styleFrom(
              minimumSize: const Size(0, 34),
              padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
              side: BorderSide(color: border, width: 1),
              shape: RoundedRectangleBorder(
                borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              ),
              textStyle: const TextStyle(fontSize: 12, fontWeight: FontWeight.w600),
            ),
            child: Text(s.retry),
          ),
        ],
      ),
    );
  }

  Widget _buildQuickPracticeGrid(BuildContext context, AppStrings s) {
    final items = [
      _QuickActionItem(
        title: s.t('Interview Flashcards', 'Interview Flashcards'),
        subtitle: s.t('Ôn tập Leitner ngoại tuyến', 'Offline Leitner deck'),
        icon: Icons.style_outlined,
        accent: _indigoInk(context),
        onTap: () => context.push('/flashcards'),
      ),
      _QuickActionItem(
        title: s.t('Atus AI Streaming', 'Atus AI Streaming'),
        subtitle: s.t('Hỏi đáp C# thời gian thực', 'Live C# code Q&A'),
        icon: Icons.terminal_outlined,
        accent: AppTokens.info,
        onTap: () => context.push('/atus-chat'),
      ),
      _QuickActionItem(
        title: s.t('Voice AI Practice', 'Voice AI Practice'),
        subtitle: s.t('Chấm điểm câu trả lời', 'Spoken answer rubric'),
        icon: Icons.mic_none_outlined,
        accent: AppTokens.success,
        onTap: () => context.push('/voice-training'),
      ),
      _QuickActionItem(
        title: 'SQL Sandbox',
        subtitle: s.t('Truy vấn & thử thách T-SQL', 'Queries & challenges'),
        icon: Icons.storage_outlined,
        accent: AppTokens.warning,
        onTap: () => context.push('/sql-sandbox'),
      ),
      _QuickActionItem(
        title: s.t('C# Playground', 'C# Playground'),
        subtitle: s.t('Chạy thử Roslyn & hỏi Atus', 'Roslyn sandbox & Atus AI'),
        icon: Icons.code_rounded,
        accent: _indigoInk(context),
        onTap: () => context.push('/code-playground'),
      ),
      _QuickActionItem(
        title: s.t('Bảng xếp hạng', 'Leaderboard'),
        subtitle: s.t('Top 50 XP & huy hiệu', 'Top 50 XP & badges'),
        icon: Icons.leaderboard_outlined,
        accent: AppTokens.warning,
        onTap: () => context.push('/leaderboard'),
      ),
    ];

    return Column(
      children: [
        IntrinsicHeight(
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Expanded(child: _QuickActionCard(item: items[0])),
              const SizedBox(width: 10),
              Expanded(child: _QuickActionCard(item: items[1])),
            ],
          ),
        ),
        const SizedBox(height: 10),
        IntrinsicHeight(
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Expanded(child: _QuickActionCard(item: items[2])),
              const SizedBox(width: 10),
              Expanded(child: _QuickActionCard(item: items[3])),
            ],
          ),
        ),
        const SizedBox(height: 10),
        IntrinsicHeight(
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Expanded(child: _QuickActionCard(item: items[4])),
              const SizedBox(width: 10),
              Expanded(child: _QuickActionCard(item: items[5])),
            ],
          ),
        ),
        const SizedBox(height: 10),
        DevCard(
          padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 12),
          onTap: () => context.push('/challenges'),
          child: Row(
            children: [
              Container(
                width: 34,
                height: 34,
                decoration: BoxDecoration(
                  color: context.subtleColor,
                  borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                  border: Border.all(color: context.borderSubtle, width: 1),
                ),
                child: Icon(Icons.terminal_rounded, size: 18, color: _indigoInk(context)),
              ),
              const SizedBox(width: 12),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      s.t('Thử thách lập trình C#', 'Coding Challenges'),
                      style: Theme.of(context).textTheme.titleSmall?.copyWith(
                            fontWeight: FontWeight.w600,
                            color: context.textPrimary,
                          ),
                    ),
                    Text(
                      s.t(
                        '14 bài Online Judge • 56 test cases chấm tự động',
                        '14 Online Judge problems • 56 automated tests',
                      ),
                      maxLines: 1,
                      overflow: TextOverflow.ellipsis,
                      style: TextStyle(fontSize: 12.5, color: context.textSecondary),
                    ),
                  ],
                ),
              ),
              Icon(Icons.chevron_right_rounded, color: context.textMuted, size: 20),
            ],
          ),
        ),
        const SizedBox(height: 10),
        IntrinsicHeight(
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Expanded(
                child: _QuickActionCard(
                  item: _QuickActionItem(
                    title: s.t('Sổ tay C#', 'CheatSheet'),
                    subtitle: s.t('Snippet tra nhanh', 'Quick code snippets'),
                    icon: Icons.snippet_folder_outlined,
                    accent: AppTokens.info,
                    onTap: () => context.push('/cheatsheet'),
                  ),
                ),
              ),
              const SizedBox(width: 10),
              Expanded(
                child: _QuickActionCard(
                  item: _QuickActionItem(
                    title: s.t('Thi & Chứng chỉ', 'Exams & Certs'),
                    subtitle: s.t('Đề tính giờ & QR', 'Timed tests & verify'),
                    icon: Icons.workspace_premium_outlined,
                    accent: AppTokens.success,
                    onTap: () => context.push('/exams'),
                  ),
                ),
              ),
            ],
          ),
        ),
        const SizedBox(height: 10),
        IntrinsicHeight(
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Expanded(
                child: _QuickActionCard(
                  item: _QuickActionItem(
                    title: s.t('Lịch học', 'Study Planner'),
                    subtitle: s.t('Kế hoạch 101 bài', 'Daily lesson plan'),
                    icon: Icons.calendar_today_outlined,
                    accent: _indigoInk(context),
                    onTap: () => context.push('/planner'),
                  ),
                ),
              ),
              const SizedBox(width: 10),
              Expanded(
                child: _QuickActionCard(
                  item: _QuickActionItem(
                    title: s.t('Chứng chỉ', 'Certificates'),
                    subtitle: s.t('Tra cứu & mã số', 'Verify & my certs'),
                    icon: Icons.verified_outlined,
                    accent: AppTokens.warning,
                    onTap: () => context.push('/certificates'),
                  ),
                ),
              ),
            ],
          ),
        ),
      ],
    );
  }

  Widget _buildLearningTracks(BuildContext context, AppStrings s) {
    if (_isLoading && _categories.isEmpty) {
      return SizedBox(
        height: 136,
        child: ListView.separated(
          scrollDirection: Axis.horizontal,
          itemCount: 3,
          separatorBuilder: (_, __) => const SizedBox(width: 10),
          itemBuilder: (context, _) => SizedBox(
            width: 176,
            child: DevCard(
              padding: const EdgeInsets.all(14),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Container(
                    width: 44,
                    height: 20,
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    ),
                  ),
                  const SizedBox(height: 12),
                  Container(
                    width: 120,
                    height: 14,
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    ),
                  ),
                  const SizedBox(height: 6),
                  Container(
                    width: 90,
                    height: 14,
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    ),
                  ),
                  const Spacer(),
                  Container(
                    width: 72,
                    height: 12,
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    ),
                  ),
                ],
              ),
            ),
          ),
        ),
      );
    }

    if (_categories.isEmpty) {
      return DevCard(
        padding: const EdgeInsets.all(14),
        child: Row(
          children: [
            Icon(Icons.folder_off_outlined, size: 18, color: context.textMuted),
            const SizedBox(width: 10),
            Expanded(
              child: Text(
                s.t('Chưa có chủ đề nào được tải.', 'No learning tracks loaded yet.'),
                style: TextStyle(fontSize: 13, color: context.textSecondary),
              ),
            ),
          ],
        ),
      );
    }

    final indigoInk = _indigoInk(context);

    return SizedBox(
      height: 136,
      child: ListView.separated(
        scrollDirection: Axis.horizontal,
        itemCount: _categories.length,
        separatorBuilder: (_, __) => const SizedBox(width: 10),
        itemBuilder: (context, index) {
          final cat = _categories[index];
          return SizedBox(
            width: 176,
            child: DevCard(
              padding: const EdgeInsets.all(14),
              onTap: () {
                ref.read(selectedTutorialCategoryProvider.notifier).state = cat.slug;
                context.go('/lessons');
              },
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 7, vertical: 3),
                        decoration: BoxDecoration(
                          color: context.primarySubtle,
                          borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                          border: Border.all(
                            color: context.borderSubtle,
                            width: 1,
                          ),
                        ),
                        child: Text(
                          cat.shortCode,
                          style: TextStyle(
                            fontSize: 12,
                            fontFamily: AppTokens.monoFontFamily,
                            fontWeight: FontWeight.w700,
                            color: indigoInk,
                            height: 1.15,
                          ),
                        ),
                      ),
                      Icon(Icons.arrow_forward, size: 14, color: context.textMuted),
                    ],
                  ),
                  const SizedBox(height: 12),
                  Expanded(
                    child: Text(
                      cat.name,
                      maxLines: 2,
                      overflow: TextOverflow.ellipsis,
                      style: Theme.of(context).textTheme.titleSmall?.copyWith(
                            fontSize: 14,
                            height: 1.3,
                          ),
                    ),
                  ),
                  const SizedBox(height: 6),
                  Text(
                    s.lessonCount(cat.tutorialCount),
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: TextStyle(
                      fontSize: 12,
                      fontFamily: AppTokens.monoFontFamily,
                      color: context.textSecondary,
                      fontWeight: FontWeight.w500,
                    ),
                  ),
                ],
              ),
            ),
          );
        },
      ),
    );
  }

  Widget _buildLatestTutorials(
    BuildContext context,
    AppStrings s,
    String? activeError,
  ) {
    if (_isLoading && _tutorials.isEmpty) {
      return Column(
        children: [
          for (var i = 0; i < 3; i++) ...[
            DevCard(
              padding: const EdgeInsets.all(14),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Container(
                    width: 120,
                    height: 18,
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    ),
                  ),
                  const SizedBox(height: 10),
                  Container(
                    width: double.infinity,
                    height: 16,
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    ),
                  ),
                  const SizedBox(height: 6),
                  Container(
                    width: 210,
                    height: 13,
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    ),
                  ),
                ],
              ),
            ),
            if (i < 2) const SizedBox(height: 10),
          ],
        ],
      );
    }

    if (_tutorials.isEmpty) {
      return DevCard(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Icon(Icons.menu_book_outlined, size: 18, color: context.textMuted),
                const SizedBox(width: 8),
                Expanded(
                  child: Text(
                    activeError != null || !_hasLoaded
                        ? s.offlineEmpty
                        : s.t('Chưa có bài học nào.', 'No tutorials available.'),
                    style: TextStyle(fontSize: 13, color: context.textSecondary, height: 1.45),
                  ),
                ),
              ],
            ),
            const SizedBox(height: 12),
            OutlinedButton.icon(
              onPressed: _isLoading ? null : () => _loadData(),
              icon: const Icon(Icons.refresh, size: 16),
              label: Text(s.retry),
              style: OutlinedButton.styleFrom(
                minimumSize: const Size(0, 38),
                padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
              ),
            ),
          ],
        ),
      );
    }

    final indigoInk = _indigoInk(context);

    return Column(
      children: [
        for (var i = 0; i < _tutorials.length; i++) ...[
          _buildTutorialCard(context, s, _tutorials[i], indigoInk),
          if (i < _tutorials.length - 1) const SizedBox(height: 10),
        ],
      ],
    );
  }

  Widget _buildTutorialCard(
    BuildContext context,
    AppStrings s,
    TutorialSummary tut,
    Color indigoInk,
  ) {
    return DevCard(
      padding: const EdgeInsets.all(14),
      onTap: () => context.push('/tutorial/${tut.slug}'),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Wrap(
            spacing: 6,
            runSpacing: 6,
            children: [
              if (tut.categoryName.isNotEmpty)
                DotBadge(
                  label: tut.categoryName,
                  dotColor: AppTokens.primary,
                  compact: true,
                ),
              DotBadge(
                label: s.difficulty(tut.difficulty),
                dotColor: _difficultyColor(tut.difficulty),
                compact: true,
              ),
            ],
          ),
          const SizedBox(height: 10),
          Text(
            tut.title,
            maxLines: 2,
            overflow: TextOverflow.ellipsis,
            style: Theme.of(context).textTheme.titleMedium?.copyWith(
                  fontSize: 15,
                  height: 1.35,
                ),
          ),
          if (tut.summary.trim().isNotEmpty) ...[
            const SizedBox(height: 5),
            Text(
              tut.summary.trim(),
              maxLines: 2,
              overflow: TextOverflow.ellipsis,
              style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                    fontSize: 13,
                    height: 1.45,
                    color: context.textSecondary,
                  ),
            ),
          ],
          const SizedBox(height: 12),
          Row(
            children: [
              Icon(Icons.schedule_outlined, size: 14, color: context.textMuted),
              const SizedBox(width: 5),
              Text(
                s.readingMinutes(tut.estimatedReadingMinutes),
                style: TextStyle(
                  fontSize: 12,
                  color: context.textSecondary,
                  fontWeight: FontWeight.w500,
                ),
              ),
              const Spacer(),
              if (tut.isCompleted)
                DotBadge(
                  label: s.completedBadge(true),
                  dotColor: AppTokens.success,
                  compact: true,
                )
              else
                Text(
                  s.exploreCta,
                  style: TextStyle(
                    fontSize: 13,
                    fontWeight: FontWeight.w600,
                    color: indigoInk,
                  ),
                ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildSectionHeader(
    BuildContext context, {
    required String title,
    String? actionLabel,
    VoidCallback? onAction,
  }) {
    final indigoInk = _indigoInk(context);
    return Row(
      children: [
        Expanded(
          child: Text(
            title,
            style: Theme.of(context).textTheme.titleMedium?.copyWith(
                  fontSize: 16,
                  fontWeight: FontWeight.w700,
                ),
          ),
        ),
        if (actionLabel != null && onAction != null)
          InkWell(
            onTap: onAction,
            borderRadius: BorderRadius.circular(AppTokens.radiusSm),
            child: Padding(
              padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 4),
              child: Text(
                actionLabel,
                style: TextStyle(
                  fontSize: 13,
                  fontWeight: FontWeight.w600,
                  color: indigoInk,
                ),
              ),
            ),
          ),
      ],
    );
  }
}

class _StatCell extends StatelessWidget {
  const _StatCell({required this.label, required this.value});

  final String label;
  final String value;

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 10),
      decoration: BoxDecoration(
        color: context.subtleColor,
        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
        border: Border.all(color: context.borderSubtle, width: 1),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            label,
            maxLines: 1,
            overflow: TextOverflow.ellipsis,
            style: TextStyle(
              fontSize: 12,
              fontWeight: FontWeight.w600,
              letterSpacing: 0.25,
              color: context.textMuted,
              height: 1.2,
            ),
          ),
          const SizedBox(height: 4),
          Text(
            value,
            maxLines: 1,
            overflow: TextOverflow.ellipsis,
            style: TextStyle(
              fontSize: 18,
              fontFamily: AppTokens.monoFontFamily,
              fontWeight: FontWeight.w700,
              color: context.textPrimary,
              height: 1.15,
            ),
          ),
        ],
      ),
    );
  }
}

class _QuickActionItem {
  const _QuickActionItem({
    required this.title,
    required this.subtitle,
    required this.icon,
    required this.accent,
    required this.onTap,
  });

  final String title;
  final String subtitle;
  final IconData icon;
  final Color accent;
  final VoidCallback onTap;
}

class _QuickActionCard extends StatelessWidget {
  const _QuickActionCard({required this.item});

  final _QuickActionItem item;

  @override
  Widget build(BuildContext context) {
    return DevCard(
      padding: const EdgeInsets.all(12),
      onTap: item.onTap,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Container(
            width: 34,
            height: 34,
            decoration: BoxDecoration(
              color: context.subtleColor,
              borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              border: Border.all(color: context.borderSubtle, width: 1),
            ),
            child: Icon(item.icon, size: 18, color: item.accent),
          ),
          const SizedBox(height: 10),
          Text(
            item.title,
            maxLines: 2,
            overflow: TextOverflow.ellipsis,
            style: Theme.of(context).textTheme.titleSmall?.copyWith(
                  fontSize: 13.5,
                  height: 1.3,
                ),
          ),
          const SizedBox(height: 3),
          Text(
            item.subtitle,
            maxLines: 2,
            overflow: TextOverflow.ellipsis,
            style: TextStyle(
              fontSize: 12,
              color: context.textSecondary,
              height: 1.35,
            ),
          ),
        ],
      ),
    );
  }
}
