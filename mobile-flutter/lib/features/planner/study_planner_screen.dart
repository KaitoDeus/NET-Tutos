import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Daily Study Planner screen backed by /api/mobile/planner/*.
class StudyPlannerScreen extends ConsumerStatefulWidget {
  const StudyPlannerScreen({super.key});

  @override
  ConsumerState<StudyPlannerScreen> createState() => _StudyPlannerScreenState();
}

class _StudyPlannerScreenState extends ConsumerState<StudyPlannerScreen> {
  bool _loading = true;
  bool _busy = false;
  StudyPlannerDashboard? _dashboard;
  String? _error;

  @override
  void initState() {
    super.initState();
    Future.microtask(_load);
  }

  Future<void> _load() async {
    if (!ref.read(authProvider).isAuthenticated) {
      if (mounted) setState(() => _loading = false);
      return;
    }
    if (mounted) setState(() => _loading = true);
    final api = ref.read(apiClientProvider);
    final res = await api.getStudyPlanner();
    if (!mounted) return;
    setState(() {
      _dashboard = res;
      _error = res == null ? api.lastErrorMessage : null;
      _loading = false;
    });
  }

  Future<void> _createPlan(AppStrings s) async {
    if (_busy) return;
    setState(() => _busy = true);
    final res = await ref.read(apiClientProvider).createStudyPlan(
          title: s.t('Lộ trình .NET 10 mỗi ngày 30 phút', '.NET 10 Daily 30-Min Plan'),
          targetMinutesPerDay: 30,
        );
    if (!mounted) return;
    setState(() {
      _dashboard = res ?? _dashboard;
      _busy = false;
    });
  }

  Future<void> _toggleItem(StudyPlanItem item) async {
    if (_busy) return;
    setState(() => _busy = true);
    final ok = await ref.read(apiClientProvider).toggleStudyPlanItem(item.id);
    if (ok) {
      await _load();
      await ref.read(authProvider.notifier).refreshProfile();
    }
    if (mounted) setState(() => _busy = false);
  }

  Future<void> _reschedule() async {
    if (_busy) return;
    setState(() => _busy = true);
    final res = await ref.read(apiClientProvider).rescheduleStudyPlan();
    if (!mounted) return;
    setState(() {
      if (res != null) _dashboard = res;
      _busy = false;
    });
  }

  Future<void> _reset() async {
    if (_busy) return;
    setState(() => _busy = true);
    await ref.read(apiClientProvider).resetStudyPlan();
    await _load();
    if (mounted) setState(() => _busy = false);
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final auth = ref.watch(authProvider);

    return Scaffold(
      appBar: AppBar(
        leading: IconButton(
          tooltip: s.back,
          icon: const Icon(Icons.arrow_back_rounded),
          onPressed: () => context.canPop() ? context.pop() : context.go('/home'),
        ),
        title: Text(s.t('Lịch học cá nhân', 'Study Planner')),
      ),
      body: SafeArea(
        top: false,
        child: !auth.isAuthenticated
            ? ListView(
                padding: const EdgeInsets.all(AppTokens.spaceLg),
                children: [
                  DevCard(
                    padding: const EdgeInsets.all(16),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          s.t(
                            'Đăng nhập để tạo lịch học cá nhân 101 bài và đồng bộ tiến độ mỗi ngày.',
                            'Sign in to build a personalized 101-lesson schedule and track daily progress.',
                          ),
                          style: TextStyle(fontSize: 13.5, color: context.textSecondary, height: 1.45),
                        ),
                        const SizedBox(height: 12),
                        ElevatedButton(
                          onPressed: () => context.go('/account'),
                          child: Text(s.t('Mở trang Tài khoản', 'Go to Account')),
                        ),
                      ],
                    ),
                  ),
                ],
              )
            : _loading && _dashboard == null
                ? const Center(child: CircularProgressIndicator())
                : _error != null && _dashboard == null
                    ? ListView(
                        padding: const EdgeInsets.all(AppTokens.spaceLg),
                        children: [
                          DevCard(
                            borderColor: AppTokens.danger,
                            padding: const EdgeInsets.all(14),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text(s.offlineEmpty, style: TextStyle(color: context.textPrimary)),
                                const SizedBox(height: 8),
                                OutlinedButton(onPressed: _load, child: Text(s.retry)),
                              ],
                            ),
                          ),
                        ],
                      )
                    : _buildDashboard(context, s),
      ),
    );
  }

  Widget _buildDashboard(BuildContext context, AppStrings s) {
    final d = _dashboard!;
    if (!d.hasActivePlan) {
      return ListView(
        padding: const EdgeInsets.all(AppTokens.spaceLg),
        children: [
          DevCard(
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                Text(
                  s.t('Chưa có kế hoạch học tập', 'No Active Study Plan'),
                  style: Theme.of(context).textTheme.titleMedium?.copyWith(color: context.textPrimary),
                ),
                const SizedBox(height: 6),
                Text(
                  s.t(
                    'Tạo lịch học tiêu chuẩn 30 phút/ngày (Thứ 2 – Thứ 6) phủ toàn bộ lộ trình .NET 10.',
                    'Create a standard 30 min/day plan (Mon–Fri) covering your .NET 10 track.',
                  ),
                  style: TextStyle(fontSize: 13, color: context.textSecondary, height: 1.45),
                ),
                const SizedBox(height: 14),
                ElevatedButton.icon(
                  onPressed: _busy ? null : () => _createPlan(s),
                  icon: const Icon(Icons.add_task_rounded, size: 18),
                  label: Text(s.t('Tạo lịch học ngay', 'Create Study Plan')),
                ),
              ],
            ),
          ),
        ],
      );
    }

    return RefreshIndicator(
      color: AppTokens.primary,
      onRefresh: _load,
      child: ListView(
        padding: const EdgeInsets.all(AppTokens.spaceLg),
        physics: const AlwaysScrollableScrollPhysics(),
        children: [
          DevCard(
            padding: const EdgeInsets.all(14),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(d.title, style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary)),
                const SizedBox(height: 8),
                LinearProgressIndicator(
                  value: (d.progressPercentage / 100).clamp(0.0, 1.0),
                  color: AppTokens.primary,
                  backgroundColor: context.subtleColor,
                ),
                const SizedBox(height: 8),
                Wrap(
                  spacing: 10,
                  runSpacing: 6,
                  children: [
                    DotBadge(
                      label: '${d.completedLessons}/${d.totalLessons} (${d.progressPercentage}%)',
                      dotColor: AppTokens.primary,
                      compact: true,
                    ),
                    DotBadge(
                      label: '${d.targetMinutesPerDay} ${s.t('phút/ngày', 'min/day')}',
                      dotColor: AppTokens.info,
                      compact: true,
                    ),
                    DotBadge(
                      label: '${d.daysRemaining} ${s.t('ngày còn lại', 'days left')}',
                      dotColor: AppTokens.success,
                      compact: true,
                    ),
                  ],
                ),
                const SizedBox(height: 10),
                Row(
                  children: [
                    if (d.canReschedule) ...[
                      Expanded(
                        child: OutlinedButton(
                          onPressed: _busy ? null : _reschedule,
                          child: Text(s.t('Dời bài trễ', 'Reschedule')),
                        ),
                      ),
                      const SizedBox(width: 8),
                    ],
                    Expanded(
                      child: OutlinedButton(
                        onPressed: _busy ? null : _reset,
                        child: Text(s.reset),
                      ),
                    ),
                  ],
                ),
              ],
            ),
          ),
          if (d.overdueLessons.isNotEmpty) ...[
            const SizedBox(height: AppTokens.spaceMd),
            Text(
              s.t('Quá hạn (${d.overdueLessons.length})', 'Overdue (${d.overdueLessons.length})'),
              style: Theme.of(context).textTheme.titleSmall?.copyWith(color: AppTokens.danger),
            ),
            const SizedBox(height: AppTokens.spaceSm),
            for (final item in d.overdueLessons.take(8)) ...[
              _buildItemRow(context, s, item, overdue: true),
              const SizedBox(height: AppTokens.spaceSm),
            ],
          ],
          const SizedBox(height: AppTokens.spaceMd),
          Text(
            s.t('Bài học hôm nay (${d.todayLessons.length})', 'Today (${d.todayLessons.length})'),
            style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
          ),
          const SizedBox(height: AppTokens.spaceSm),
          if (d.todayLessons.isEmpty)
            DevCard(
              padding: const EdgeInsets.all(14),
              child: Text(
                s.t('Không còn bài học nào cần hoàn thành hôm nay.', 'No remaining lessons scheduled for today.'),
                style: TextStyle(fontSize: 13, color: context.textSecondary),
              ),
            )
          else
            for (final item in d.todayLessons) ...[
              _buildItemRow(context, s, item),
              const SizedBox(height: AppTokens.spaceSm),
            ],
        ],
      ),
    );
  }

  Widget _buildItemRow(
    BuildContext context,
    AppStrings s,
    StudyPlanItem item, {
    bool overdue = false,
  }) {
    return DevCard(
      borderColor: overdue ? AppTokens.danger.withAlpha(115) : context.borderSubtle,
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
      child: Row(
        children: [
          Checkbox(
            value: item.isCompleted,
            onChanged: _busy ? null : (_) => _toggleItem(item),
          ),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  item.title(s.isEn),
                  maxLines: 2,
                  overflow: TextOverflow.ellipsis,
                  style: TextStyle(
                    fontSize: 13.5,
                    fontWeight: FontWeight.w600,
                    color: context.textPrimary,
                    decoration: item.isCompleted ? TextDecoration.lineThrough : null,
                  ),
                ),
                Text(
                  '${item.section(s.isEn)} • ${item.estimatedMinutes} min',
                  maxLines: 1,
                  overflow: TextOverflow.ellipsis,
                  style: TextStyle(fontSize: 12, color: context.textMuted),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
