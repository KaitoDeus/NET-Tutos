import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Public XP leaderboard consuming sanitized GET /api/leaderboard (no email fields).
class LeaderboardScreen extends ConsumerStatefulWidget {
  const LeaderboardScreen({super.key});

  @override
  ConsumerState<LeaderboardScreen> createState() => _LeaderboardScreenState();
}

class _LeaderboardScreenState extends ConsumerState<LeaderboardScreen> {
  bool _loading = true;
  LeaderboardResponse? _data;
  String? _error;

  @override
  void initState() {
    super.initState();
    Future.microtask(_load);
  }

  Future<void> _load() async {
    if (mounted) setState(() => _loading = true);
    final api = ref.read(apiClientProvider);
    final res = await api.getLeaderboard(limit: 50);
    if (!mounted) return;
    setState(() {
      _data = res;
      _error = res == null ? (api.lastErrorMessage ?? 'Request failed') : null;
      _loading = false;
    });
  }

  String _initials(String name) {
    final clean = name.trim();
    if (clean.isEmpty) return 'NT';
    final parts = clean.split(RegExp(r'\s+')).where((p) => p.isNotEmpty).toList();
    if (parts.length == 1) {
      return parts.first.substring(0, parts.first.length >= 2 ? 2 : 1).toUpperCase();
    }
    return '${parts.first[0]}${parts.last[0]}'.toUpperCase();
  }

  Color _rankAccent(BuildContext context, int rank) {
    return switch (rank) {
      1 => AppTokens.warning,
      2 => AppTokens.info,
      3 => AppTokens.primary,
      _ => context.borderSubtle,
    };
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
          onPressed: () {
            if (context.canPop()) {
              context.pop();
            } else {
              context.go('/home');
            }
          },
        ),
        title: Text(s.t('Bảng xếp hạng', 'Leaderboard')),
        actions: [
          Padding(
            padding: const EdgeInsets.only(right: AppTokens.spaceMd),
            child: Center(
              child: DotBadge(
                label: s.t('Top 50', 'Top 50'),
                dotColor: AppTokens.warning,
                compact: true,
              ),
            ),
          ),
        ],
      ),
      body: SafeArea(
        top: false,
        child: RefreshIndicator(
          color: AppTokens.primary,
          onRefresh: _load,
          child: _buildBody(context, s, auth),
        ),
      ),
    );
  }

  Widget _buildBody(BuildContext context, AppStrings s, AuthState auth) {
    if (_loading && _data == null) {
      return ListView(
        padding: const EdgeInsets.all(AppTokens.spaceLg),
        children: [
          for (var i = 0; i < 6; i++) ...[
            DevCard(
              padding: const EdgeInsets.all(14),
              child: Row(
                children: [
                  Container(
                    width: 32,
                    height: 32,
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    ),
                  ),
                  const SizedBox(width: 12),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Container(width: 140, height: 14, color: context.subtleColor),
                        const SizedBox(height: 6),
                        Container(width: 90, height: 12, color: context.subtleColor),
                      ],
                    ),
                  ),
                  Container(width: 52, height: 18, color: context.subtleColor),
                ],
              ),
            ),
            if (i < 5) const SizedBox(height: AppTokens.spaceSm),
          ],
        ],
      );
    }

    if (_error != null && _data == null) {
      return ListView(
        padding: const EdgeInsets.all(AppTokens.spaceLg),
        physics: const AlwaysScrollableScrollPhysics(),
        children: [
          DevCard(
            borderColor: AppTokens.danger,
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    const Icon(Icons.cloud_off_outlined, size: 18, color: AppTokens.danger),
                    const SizedBox(width: 8),
                    Expanded(
                      child: Text(
                        s.offlineEmpty,
                        style: TextStyle(fontSize: 13.5, color: context.textPrimary, height: 1.4),
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 6),
                Text(
                  _error!,
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12,
                    color: context.textMuted,
                  ),
                ),
                const SizedBox(height: 12),
                OutlinedButton.icon(
                  onPressed: _load,
                  icon: const Icon(Icons.refresh, size: 16),
                  label: Text(s.retry),
                ),
              ],
            ),
          ),
        ],
      );
    }

    final data = _data!;
    final me = data.currentUserItem;
    final currentUserId = auth.user?.id;

    return ListView(
      padding: const EdgeInsets.all(AppTokens.spaceLg),
      physics: const AlwaysScrollableScrollPhysics(),
      children: [
        if (me != null) ...[
          DevCard(
            borderColor: AppTokens.primary.withAlpha(130),
            padding: const EdgeInsets.all(14),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    DotBadge(
                      label: s.t('Hạng của bạn • #${me.rank}', 'Your Rank • #${me.rank}'),
                      dotColor: AppTokens.primary,
                      compact: true,
                    ),
                    const Spacer(),
                    Text(
                      '${me.experiencePoints} XP',
                      style: TextStyle(
                        fontFamily: AppTokens.monoFontFamily,
                        fontSize: 14,
                        fontWeight: FontWeight.w700,
                        color: context.isDark ? const Color(0xFFB4A1F7) : AppTokens.primary,
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 8),
                Text(
                  me.fullName,
                  style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
                ),
                const SizedBox(height: 6),
                Wrap(
                  spacing: 12,
                  runSpacing: 4,
                  children: [
                    Text(
                      s.t('Chuỗi ${me.currentStreak}d', '${me.currentStreak}d streak'),
                      style: TextStyle(fontSize: 12, color: context.textSecondary),
                    ),
                    Text(
                      s.lessonCount(me.completedLessonsCount),
                      style: TextStyle(fontSize: 12, color: context.textSecondary),
                    ),
                    Text(
                      s.t('${me.badges.length} huy hiệu', '${me.badges.length} badges'),
                      style: TextStyle(fontSize: 12, color: context.textSecondary),
                    ),
                  ],
                ),
              ],
            ),
          ),
          const SizedBox(height: AppTokens.spaceMd),
        ],
        if (data.topUsers.isEmpty)
          DevCard(
            padding: const EdgeInsets.all(16),
            child: Text(
              s.t('Chưa có dữ liệu bảng xếp hạng.', 'No leaderboard entries yet.'),
              style: TextStyle(color: context.textSecondary),
            ),
          )
        else
          for (var i = 0; i < data.topUsers.length; i++) ...[
            _buildEntryRow(
              context,
              s,
              data.topUsers[i],
              isCurrentUser: currentUserId != null && data.topUsers[i].userId == currentUserId,
            ),
            if (i < data.topUsers.length - 1) const SizedBox(height: AppTokens.spaceSm),
          ],
      ],
    );
  }

  Widget _buildEntryRow(
    BuildContext context,
    AppStrings s,
    LeaderboardEntry entry, {
    required bool isCurrentUser,
  }) {
    final isTop3 = entry.rank <= 3;
    final rankColor = _rankAccent(context, entry.rank);
    final border = isCurrentUser
        ? AppTokens.primary
        : (isTop3 ? rankColor.withAlpha(140) : context.borderSubtle);

    return DevCard(
      borderColor: border,
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 11),
      child: Row(
        children: [
          Container(
            width: 34,
            height: 34,
            alignment: Alignment.center,
            decoration: BoxDecoration(
              color: isTop3 ? rankColor.withAlpha(context.isDark ? 36 : 24) : context.subtleColor,
              borderRadius: BorderRadius.circular(AppTokens.radiusSm),
              border: Border.all(
                color: isTop3 ? rankColor.withAlpha(130) : context.borderSubtle,
                width: 1,
              ),
            ),
            child: Text(
              '#${entry.rank}',
              style: TextStyle(
                fontFamily: AppTokens.monoFontFamily,
                fontSize: 12,
                fontWeight: FontWeight.w700,
                color: isTop3 ? rankColor : context.textSecondary,
              ),
            ),
          ),
          const SizedBox(width: 10),
          Container(
            width: 32,
            height: 32,
            alignment: Alignment.center,
            decoration: BoxDecoration(
              color: context.primarySubtle,
              borderRadius: BorderRadius.circular(AppTokens.radiusSm),
            ),
            child: Text(
              _initials(entry.fullName),
              style: TextStyle(
                fontFamily: AppTokens.monoFontFamily,
                fontSize: 11,
                fontWeight: FontWeight.w700,
                color: context.isDark ? const Color(0xFFB4A1F7) : AppTokens.primary,
              ),
            ),
          ),
          const SizedBox(width: 10),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  isCurrentUser ? '${entry.fullName} (${s.t('Bạn', 'You')})' : entry.fullName,
                  maxLines: 1,
                  overflow: TextOverflow.ellipsis,
                  style: Theme.of(context).textTheme.titleSmall?.copyWith(
                        fontSize: 13.5,
                        color: context.textPrimary,
                      ),
                ),
                const SizedBox(height: 2),
                Text(
                  '${s.lessonCount(entry.completedLessonsCount)} • ${entry.currentStreak}d • ${entry.badges.length} ${s.t('huy hiệu', 'badges')}',
                  maxLines: 1,
                  overflow: TextOverflow.ellipsis,
                  style: TextStyle(fontSize: 11.5, color: context.textMuted),
                ),
              ],
            ),
          ),
          const SizedBox(width: 8),
          Text(
            '${entry.experiencePoints} XP',
            style: TextStyle(
              fontFamily: AppTokens.monoFontFamily,
              fontSize: 12.5,
              fontWeight: FontWeight.w700,
              color: context.textPrimary,
            ),
          ),
        ],
      ),
    );
  }
}
