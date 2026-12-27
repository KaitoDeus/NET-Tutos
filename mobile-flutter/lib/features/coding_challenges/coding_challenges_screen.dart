import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Filterable list of C# Online Judge coding challenges backed by GET /api/playground/challenges.
class CodingChallengesScreen extends ConsumerStatefulWidget {
  const CodingChallengesScreen({super.key});

  @override
  ConsumerState<CodingChallengesScreen> createState() => _CodingChallengesScreenState();
}

class _CodingChallengesScreenState extends ConsumerState<CodingChallengesScreen> {
  final TextEditingController _searchCtrl = TextEditingController();
  bool _loading = true;
  bool _usedCache = false;
  String? _error;
  String _selectedDifficulty = '';
  List<CodingChallengeSummary> _items = const [];

  @override
  void initState() {
    super.initState();
    _searchCtrl.addListener(() {
      if (mounted) setState(() {});
    });
    Future.microtask(_load);
  }

  @override
  void dispose() {
    _searchCtrl.dispose();
    super.dispose();
  }

  Future<void> _load() async {
    if (mounted) setState(() => _loading = true);
    final api = ref.read(apiClientProvider);
    final list = await api.getCodingChallenges(
      difficulty: _selectedDifficulty.isEmpty ? null : _selectedDifficulty,
    );
    if (!mounted) return;
    setState(() {
      _items = list;
      _usedCache = api.lastCallUsedCache;
      _error = api.lastErrorMessage;
      _loading = false;
    });
  }

  Color _difficultyColor(String difficulty) {
    return switch (difficulty.trim().toLowerCase()) {
      'intermediate' => AppTokens.warning,
      'advanced' => AppTokens.danger,
      _ => AppTokens.success,
    };
  }

  List<CodingChallengeSummary> get _filtered {
    final q = _searchCtrl.text.trim().toLowerCase();
    if (q.isEmpty) return _items;
    return _items
        .where((c) =>
            c.title.toLowerCase().contains(q) ||
            c.shortDescription.toLowerCase().contains(q) ||
            c.categoryName.toLowerCase().contains(q))
        .toList();
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final filtered = _filtered;

    final filters = <(String, String)>[
      ('', s.all),
      ('Beginner', s.difficulty('Beginner')),
      ('Intermediate', s.difficulty('Intermediate')),
      ('Advanced', s.difficulty('Advanced')),
    ];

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
        title: Text(s.t('Thử thách C#', 'Coding Challenges')),
        actions: [
          Padding(
            padding: const EdgeInsets.only(right: AppTokens.spaceMd),
            child: Center(
              child: DotBadge(
                label: '${_items.length}',
                dotColor: AppTokens.primary,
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
          child: ListView(
            padding: const EdgeInsets.all(AppTokens.spaceLg),
            physics: const AlwaysScrollableScrollPhysics(),
            children: [
              TextField(
                controller: _searchCtrl,
                decoration: InputDecoration(
                  prefixIcon: Icon(Icons.search_rounded, size: 19, color: context.textMuted),
                  hintText: s.t('Tìm thử thách thuật toán C#...', 'Search C# coding challenges...'),
                  suffixIcon: _searchCtrl.text.isEmpty
                      ? null
                      : IconButton(
                          icon: const Icon(Icons.close_rounded, size: 18),
                          onPressed: () => _searchCtrl.clear(),
                        ),
                ),
              ),
              const SizedBox(height: AppTokens.spaceMd),
              SizedBox(
                height: 36,
                child: ListView.separated(
                  scrollDirection: Axis.horizontal,
                  itemCount: filters.length,
                  separatorBuilder: (_, __) => const SizedBox(width: AppTokens.spaceSm),
                  itemBuilder: (context, idx) {
                    final (value, label) = filters[idx];
                    final active = _selectedDifficulty == value;
                    return Material(
                      color: active ? AppTokens.primary : context.surfaceColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                      child: InkWell(
                        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                        onTap: () {
                          if (_selectedDifficulty == value) return;
                          setState(() => _selectedDifficulty = value);
                          _load();
                        },
                        child: Container(
                          padding: const EdgeInsets.symmetric(horizontal: 12),
                          alignment: Alignment.center,
                          decoration: BoxDecoration(
                            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                            border: Border.all(
                              color: active ? AppTokens.primary : context.borderSubtle,
                              width: 1,
                            ),
                          ),
                          child: Text(
                            label,
                            style: TextStyle(
                              fontSize: 13,
                              fontWeight: FontWeight.w600,
                              color: active ? Colors.white : context.textPrimary,
                            ),
                          ),
                        ),
                      ),
                    );
                  },
                ),
              ),
              if (_error != null) ...[
                const SizedBox(height: AppTokens.spaceMd),
                DevCard(
                  borderColor: _usedCache ? AppTokens.warning : AppTokens.danger,
                  padding: const EdgeInsets.all(12),
                  child: Row(
                    children: [
                      Icon(
                        _usedCache ? Icons.cloud_off_outlined : Icons.error_outline,
                        size: 18,
                        color: _usedCache ? AppTokens.warning : AppTokens.danger,
                      ),
                      const SizedBox(width: 8),
                      Expanded(
                        child: Text(
                          _usedCache ? s.offlineBanner : s.offlineEmpty,
                          style: TextStyle(fontSize: 12.5, color: context.textPrimary, height: 1.4),
                        ),
                      ),
                      TextButton(onPressed: _load, child: Text(s.retry)),
                    ],
                  ),
                ),
              ],
              const SizedBox(height: AppTokens.spaceMd),
              if (_loading && _items.isEmpty)
                for (var i = 0; i < 4; i++) ...[
                  DevCard(
                    padding: const EdgeInsets.all(14),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Container(width: 110, height: 16, color: context.subtleColor),
                        const SizedBox(height: 10),
                        Container(width: double.infinity, height: 14, color: context.subtleColor),
                        const SizedBox(height: 6),
                        Container(width: 180, height: 12, color: context.subtleColor),
                      ],
                    ),
                  ),
                  if (i < 3) const SizedBox(height: AppTokens.spaceSm),
                ]
              else if (filtered.isEmpty)
                DevCard(
                  padding: const EdgeInsets.all(16),
                  child: Text(
                    s.t('Không tìm thấy thử thách phù hợp.', 'No matching coding challenges.'),
                    style: TextStyle(color: context.textSecondary),
                  ),
                )
              else
                for (var i = 0; i < filtered.length; i++) ...[
                  _buildChallengeCard(context, s, filtered[i]),
                  if (i < filtered.length - 1) const SizedBox(height: AppTokens.spaceSm),
                ],
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildChallengeCard(
    BuildContext context,
    AppStrings s,
    CodingChallengeSummary item,
  ) {
    final diffColor = _difficultyColor(item.difficulty);
    return DevCard(
      borderColor: item.isPassed ? AppTokens.success.withAlpha(135) : context.borderSubtle,
      padding: const EdgeInsets.all(14),
      onTap: () => context.push('/challenges/${item.id}'),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Wrap(
            spacing: 6,
            runSpacing: 6,
            crossAxisAlignment: WrapCrossAlignment.center,
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 7, vertical: 2),
                decoration: BoxDecoration(
                  color: context.subtleColor,
                  borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                  border: Border.all(color: context.borderSubtle, width: 1),
                ),
                child: Text(
                  '#${item.orderIndex > 0 ? item.orderIndex : item.id}',
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 11.5,
                    fontWeight: FontWeight.w700,
                    color: context.textSecondary,
                  ),
                ),
              ),
              DotBadge(label: s.difficulty(item.difficulty), dotColor: diffColor, compact: true),
              DotBadge(label: '+${item.xpReward} XP', dotColor: AppTokens.warning, compact: true),
              if (item.isPassed)
                DotBadge(label: s.t('Đã vượt qua', 'Passed'), dotColor: AppTokens.success, compact: true),
            ],
          ),
          const SizedBox(height: 10),
          Text(
            item.title,
            style: Theme.of(context).textTheme.titleSmall?.copyWith(
                  fontSize: 14.5,
                  color: context.textPrimary,
                ),
          ),
          if (item.shortDescription.isNotEmpty) ...[
            const SizedBox(height: 4),
            Text(
              item.shortDescription,
              maxLines: 2,
              overflow: TextOverflow.ellipsis,
              style: TextStyle(fontSize: 13, color: context.textSecondary, height: 1.4),
            ),
          ],
          const SizedBox(height: 8),
          Row(
            children: [
              Text(
                item.hiddenTestCases > 0
                    ? s.t(
                        '${item.totalTestCases} test (${item.hiddenTestCases} test ẩn)',
                        '${item.totalTestCases} tests (${item.hiddenTestCases} hidden)',
                      )
                    : s.t('${item.totalTestCases} test', '${item.totalTestCases} tests'),
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 11.5,
                  color: context.textMuted,
                ),
              ),
              const Spacer(),
              Icon(Icons.chevron_right_rounded, size: 18, color: context.textMuted),
            ],
          ),
        ],
      ),
    );
  }
}
