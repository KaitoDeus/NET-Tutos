import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

class RoadmapScreen extends ConsumerStatefulWidget {
  const RoadmapScreen({super.key});

  @override
  ConsumerState<RoadmapScreen> createState() => _RoadmapScreenState();
}

class _RoadmapScreenState extends ConsumerState<RoadmapScreen> {
  List<RoadmapModule> _modules = const [];
  bool _loading = true;
  bool _usedCache = false;
  final Set<int> _expandedModules = <int>{1};

  @override
  void initState() {
    super.initState();
    _loadRoadmap();
  }

  Future<void> _loadRoadmap({bool silent = false}) async {
    final api = ref.read(apiClientProvider);
    if (!silent && mounted) {
      setState(() => _loading = true);
    }

    final modules = await api.getRoadmap();
    if (!mounted) return;

    setState(() {
      _modules = modules;
      _usedCache = api.lastCallUsedCache;
      _loading = false;
      if (_expandedModules.isEmpty && modules.isNotEmpty) {
        _expandedModules.add(modules.first.moduleNumber);
      }
    });
  }

  void _toggleModule(int moduleNumber) {
    setState(() {
      if (_expandedModules.contains(moduleNumber)) {
        _expandedModules.remove(moduleNumber);
      } else {
        _expandedModules.add(moduleNumber);
      }
    });
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final auth = ref.watch(authProvider);
    ref.watch(dataRefreshTickProvider);

    ref.listen<int>(dataRefreshTickProvider, (_, __) {
      _loadRoadmap(silent: _modules.isNotEmpty);
    });

    final totalLessons = _modules.fold<int>(0, (sum, m) => sum + m.totalLessons);
    final completedLessons = _modules.fold<int>(0, (sum, m) => sum + m.completedLessons);

    return Scaffold(
      appBar: AppBar(
        toolbarHeight: 62,
        title: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          mainAxisSize: MainAxisSize.min,
          children: [
            Text(
              s.tabRoadmap,
              style: Theme.of(context).textTheme.titleMedium?.copyWith(
                    fontWeight: FontWeight.w700,
                    color: context.textPrimary,
                  ),
            ),
            const SizedBox(height: 1),
            Text(
              _modules.isEmpty
                  ? s.t('Lộ trình kỹ sư .NET bài bản', 'Structured .NET engineer roadmap')
                  : s.isEn
                      ? '${_modules.length} modules · $completedLessons/$totalLessons completed'
                      : '${_modules.length} chặng · $completedLessons/$totalLessons bài đã học',
              style: Theme.of(context).textTheme.bodySmall?.copyWith(
                    fontSize: 12,
                    color: context.textSecondary,
                  ),
            ),
          ],
        ),
      ),
      body: _buildBody(context, s, auth.isAuthenticated, totalLessons, completedLessons),
    );
  }

  Widget _buildBody(
    BuildContext context,
    AppStrings s,
    bool isAuthenticated,
    int totalLessons,
    int completedLessons,
  ) {
    if (_loading && _modules.isEmpty) {
      return Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            const SizedBox(
              width: 24,
              height: 24,
              child: CircularProgressIndicator(strokeWidth: 2.2, color: AppTokens.primary),
            ),
            const SizedBox(height: 12),
            Text(
              s.t('Đang tải lộ trình học...', 'Loading roadmap...'),
              style: Theme.of(context).textTheme.bodyMedium,
            ),
          ],
        ),
      );
    }

    if (_modules.isEmpty) {
      return RefreshIndicator(
        color: AppTokens.primary,
        onRefresh: () => _loadRoadmap(),
        child: ListView(
          physics: const AlwaysScrollableScrollPhysics(),
          padding: const EdgeInsets.all(16),
          children: [
            const SizedBox(height: 40),
            DevCard(
              padding: const EdgeInsets.all(20),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Icon(Icons.alt_route_rounded, size: 28, color: context.textSecondary),
                  const SizedBox(height: 12),
                  Text(
                    s.t('Chưa tải được lộ trình', 'Unable to load roadmap'),
                    style: Theme.of(context).textTheme.titleMedium,
                  ),
                  const SizedBox(height: 6),
                  Text(
                    s.offlineEmpty,
                    style: Theme.of(context).textTheme.bodyMedium,
                  ),
                  const SizedBox(height: 16),
                  ElevatedButton.icon(
                    onPressed: () => _loadRoadmap(),
                    icon: const Icon(Icons.refresh_rounded, size: 18),
                    label: Text(s.retry),
                  ),
                ],
              ),
            ),
          ],
        ),
      );
    }

    final overallRatio = totalLessons > 0 ? completedLessons / totalLessons : 0.0;
    final overallPct = (overallRatio * 100).round();
    final completedModules =
        _modules.where((m) => m.totalLessons > 0 && m.completedLessons >= m.totalLessons).length;

    return RefreshIndicator(
      color: AppTokens.primary,
      onRefresh: () => _loadRoadmap(silent: true),
      child: ListView.separated(
        physics: const AlwaysScrollableScrollPhysics(),
        padding: const EdgeInsets.fromLTRB(16, 14, 16, 28),
        itemCount: _modules.length + 1,
        separatorBuilder: (_, __) => const SizedBox(height: 10),
        itemBuilder: (context, index) {
          if (index == 0) {
            return Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                if (_usedCache) ...[
                  DevCard(
                    color: AppTokens.warning.withAlpha(context.isDark ? 36 : 20),
                    borderColor: AppTokens.warning.withAlpha(130),
                    padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
                    child: Row(
                      children: [
                        const Icon(Icons.cloud_off_rounded, size: 16, color: AppTokens.warning),
                        const SizedBox(width: 8),
                        Expanded(
                          child: Text(
                            s.offlineBanner,
                            style: TextStyle(fontSize: 12.5, color: context.textPrimary),
                          ),
                        ),
                        const SizedBox(width: 8),
                        TextButton(
                          onPressed: () => _loadRoadmap(),
                          style: TextButton.styleFrom(
                            padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                            minimumSize: Size.zero,
                            tapTargetSize: MaterialTapTargetSize.shrinkWrap,
                          ),
                          child: Text(s.retry),
                        ),
                      ],
                    ),
                  ),
                  const SizedBox(height: 10),
                ],
                _OverallProgressCard(
                  strings: s,
                  isAuthenticated: isAuthenticated,
                  completedLessons: completedLessons,
                  totalLessons: totalLessons,
                  completedModules: completedModules,
                  totalModules: _modules.length,
                  ratio: overallRatio,
                  percentage: overallPct,
                  onSignInTap: () => context.push('/account'),
                ),
              ],
            );
          }

          final mod = _modules[index - 1];
          final expanded = _expandedModules.contains(mod.moduleNumber);
          return _RoadmapModuleCard(
            module: mod,
            strings: s,
            expanded: expanded,
            onToggle: () => _toggleModule(mod.moduleNumber),
            onLessonTap: (slug) => context.push('/tutorial/$slug'),
          );
        },
      ),
    );
  }
}

class _OverallProgressCard extends StatelessWidget {
  const _OverallProgressCard({
    required this.strings,
    required this.isAuthenticated,
    required this.completedLessons,
    required this.totalLessons,
    required this.completedModules,
    required this.totalModules,
    required this.ratio,
    required this.percentage,
    required this.onSignInTap,
  });

  static const Color _darkPrimaryText = Color(0xFFB4A1F7);

  final AppStrings strings;
  final bool isAuthenticated;
  final int completedLessons;
  final int totalLessons;
  final int completedModules;
  final int totalModules;
  final double ratio;
  final int percentage;
  final VoidCallback onSignInTap;

  @override
  Widget build(BuildContext context) {
    final isDone = totalLessons > 0 && completedLessons >= totalLessons;
    return DevCard(
      padding: const EdgeInsets.all(16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Expanded(
                child: Text(
                  strings.t('Tiến độ tổng thể', 'Overall Progress'),
                  style: Theme.of(context).textTheme.titleMedium?.copyWith(
                        fontWeight: FontWeight.w700,
                        color: context.textPrimary,
                      ),
                ),
              ),
              DotBadge(
                label: '$percentage%',
                dotColor: isDone ? AppTokens.success : AppTokens.primary,
                compact: true,
              ),
            ],
          ),
          const SizedBox(height: 12),
          ClipRRect(
            borderRadius: BorderRadius.circular(AppTokens.radiusSm),
            child: LinearProgressIndicator(
              value: ratio.clamp(0.0, 1.0),
              minHeight: 8,
              backgroundColor: context.subtleColor,
              color: isDone ? AppTokens.success : AppTokens.primary,
            ),
          ),
          const SizedBox(height: 10),
          Row(
            children: [
              Expanded(
                child: Text(
                  strings.progress(completedLessons, totalLessons),
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12.5,
                    fontWeight: FontWeight.w600,
                    color: context.textPrimary,
                  ),
                ),
              ),
              Text(
                strings.isEn
                    ? '$completedModules/$totalModules modules'
                    : '$completedModules/$totalModules chặng',
                style: TextStyle(
                  fontSize: 12.5,
                  fontWeight: FontWeight.w500,
                  color: context.textSecondary,
                ),
              ),
            ],
          ),
          if (!isAuthenticated) ...[
            const SizedBox(height: 10),
            Divider(height: 1, thickness: 1, color: context.borderSubtle),
            const SizedBox(height: 9),
            Row(
              children: [
                Icon(Icons.sync_rounded, size: 15, color: context.textMuted),
                const SizedBox(width: 6),
                Expanded(
                  child: Text(
                    strings.t(
                      'Đăng nhập để đồng bộ tiến độ giữa Web và Mobile.',
                      'Sign in to sync progress between Web and Mobile.',
                    ),
                    style: TextStyle(fontSize: 12, color: context.textSecondary),
                  ),
                ),
                const SizedBox(width: 6),
                InkWell(
                  onTap: onSignInTap,
                  child: Text(
                    strings.t('Đăng nhập →', 'Sign in →'),
                    style: TextStyle(
                      fontSize: 12,
                      fontWeight: FontWeight.w700,
                      color: context.isDark ? _darkPrimaryText : AppTokens.primary,
                    ),
                  ),
                ),
              ],
            ),
          ],
        ],
      ),
    );
  }
}

class _RoadmapModuleCard extends StatelessWidget {
  const _RoadmapModuleCard({
    required this.module,
    required this.strings,
    required this.expanded,
    required this.onToggle,
    required this.onLessonTap,
  });

  final RoadmapModule module;
  final AppStrings strings;
  final bool expanded;
  final VoidCallback onToggle;
  final ValueChanged<String> onLessonTap;

  @override
  Widget build(BuildContext context) {
    final isComplete = module.totalLessons > 0 && module.completedLessons >= module.totalLessons;
    final ratio = module.progressRatio.clamp(0.0, 1.0);
    final topRadius = expanded
        ? const BorderRadius.vertical(top: Radius.circular(AppTokens.radiusLg))
        : BorderRadius.circular(AppTokens.radiusLg);

    return DevCard(
      padding: EdgeInsets.zero,
      borderColor: isComplete ? const Color(0x5910B981) : context.borderSubtle,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Material(
            color: Colors.transparent,
            borderRadius: topRadius,
            child: InkWell(
              borderRadius: topRadius,
              onTap: onToggle,
              child: Padding(
                padding: const EdgeInsets.all(14),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Container(
                          width: 36,
                          height: 36,
                          alignment: Alignment.center,
                          decoration: BoxDecoration(
                            color: isComplete ? AppTokens.success : context.subtleColor,
                            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                            border: Border.all(
                              color: isComplete ? AppTokens.success : context.borderStrong,
                              width: 1,
                            ),
                          ),
                          child: Text(
                            'M${module.moduleNumber}',
                            style: TextStyle(
                              fontFamily: AppTokens.monoFontFamily,
                              fontSize: 12.5,
                              fontWeight: FontWeight.w700,
                              color: isComplete ? Colors.white : context.textPrimary,
                            ),
                          ),
                        ),
                        const SizedBox(width: 12),
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(
                                module.title,
                                style: Theme.of(context).textTheme.titleSmall?.copyWith(
                                      fontSize: 15,
                                      fontWeight: FontWeight.w600,
                                      height: 1.35,
                                      color: context.textPrimary,
                                    ),
                              ),
                              if (module.description.trim().isNotEmpty) ...[
                                const SizedBox(height: 3),
                                Text(
                                  module.description.trim(),
                                  maxLines: 2,
                                  overflow: TextOverflow.ellipsis,
                                  style: Theme.of(context).textTheme.bodySmall?.copyWith(
                                        fontSize: 12.5,
                                        height: 1.4,
                                        color: context.textSecondary,
                                      ),
                                ),
                              ],
                            ],
                          ),
                        ),
                        const SizedBox(width: 8),
                        Icon(
                          expanded
                              ? Icons.keyboard_arrow_up_rounded
                              : Icons.keyboard_arrow_down_rounded,
                          color: context.textSecondary,
                          size: 22,
                        ),
                      ],
                    ),
                    const SizedBox(height: 12),
                    ClipRRect(
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                      child: LinearProgressIndicator(
                        value: ratio,
                        minHeight: 5,
                        backgroundColor: context.subtleColor,
                        color: isComplete ? AppTokens.success : AppTokens.primary,
                      ),
                    ),
                    const SizedBox(height: 6),
                    Row(
                      children: [
                        Text(
                          strings.progress(module.completedLessons, module.totalLessons),
                          style: TextStyle(
                            fontFamily: AppTokens.monoFontFamily,
                            fontSize: 12,
                            fontWeight: FontWeight.w600,
                            color: isComplete ? AppTokens.success : context.textSecondary,
                          ),
                        ),
                        if (isComplete) ...[
                          const Spacer(),
                          DotBadge(
                            label: strings.completedBadge(true),
                            dotColor: AppTokens.success,
                            compact: true,
                          ),
                        ],
                      ],
                    ),
                  ],
                ),
              ),
            ),
          ),
          if (expanded) ...[
            Divider(height: 1, thickness: 1, color: context.borderSubtle),
            if (module.lessons.isEmpty)
              Padding(
                padding: const EdgeInsets.all(14),
                child: Text(
                  strings.t('Chưa có bài học trong chặng này.', 'No lessons in this module yet.'),
                  style: Theme.of(context).textTheme.bodySmall,
                ),
              )
            else
              for (var i = 0; i < module.lessons.length; i++) ...[
                _LessonRow(
                  lesson: module.lessons[i],
                  strings: strings,
                  isLast: i == module.lessons.length - 1,
                  onTap: () => onLessonTap(module.lessons[i].slug),
                ),
                if (i < module.lessons.length - 1)
                  Divider(
                    height: 1,
                    thickness: 1,
                    indent: 38,
                    color: context.borderSubtle,
                  ),
              ],
          ],
        ],
      ),
    );
  }
}

class _LessonRow extends StatelessWidget {
  const _LessonRow({
    required this.lesson,
    required this.strings,
    required this.isLast,
    required this.onTap,
  });

  final TutorialSummary lesson;
  final AppStrings strings;
  final bool isLast;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final bottomRadius = isLast
        ? const BorderRadius.vertical(bottom: Radius.circular(AppTokens.radiusLg))
        : BorderRadius.zero;

    return Material(
      color: Colors.transparent,
      borderRadius: bottomRadius,
      child: InkWell(
        borderRadius: bottomRadius,
        onTap: onTap,
        child: Container(
          constraints: const BoxConstraints(minHeight: 54),
          padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
          child: Row(
            children: [
              Container(
                width: 10,
                height: 10,
                decoration: BoxDecoration(
                  shape: BoxShape.circle,
                  color: lesson.isCompleted ? AppTokens.success : Colors.transparent,
                  border: Border.all(
                    color: lesson.isCompleted ? AppTokens.success : context.borderStrong,
                    width: 1.8,
                  ),
                ),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    Text(
                      lesson.title,
                      maxLines: 2,
                      overflow: TextOverflow.ellipsis,
                      style: TextStyle(
                        fontSize: 14,
                        fontWeight: FontWeight.w600,
                        height: 1.35,
                        color: context.textPrimary,
                      ),
                    ),
                    const SizedBox(height: 2),
                    Text(
                      '${strings.difficulty(lesson.difficulty)} · ${strings.readingMinutes(lesson.estimatedReadingMinutes)}',
                      style: TextStyle(
                        fontSize: 12,
                        fontWeight: FontWeight.w500,
                        color: context.textMuted,
                      ),
                    ),
                  ],
                ),
              ),
              const SizedBox(width: 8),
              Icon(Icons.chevron_right_rounded, size: 20, color: context.textMuted),
            ],
          ),
        ),
      ),
    );
  }
}
