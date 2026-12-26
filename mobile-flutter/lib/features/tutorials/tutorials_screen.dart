import 'dart:async';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

class TutorialsScreen extends ConsumerStatefulWidget {
  const TutorialsScreen({super.key});

  @override
  ConsumerState<TutorialsScreen> createState() => _TutorialsScreenState();
}

class _TutorialsScreenState extends ConsumerState<TutorialsScreen> {
  static const Color _darkPrimaryText = Color(0xFFB4A1F7);
  static const Color _warningBgLight = Color(0x14F59E0B);
  static const Color _warningBgDark = Color(0x1FF59E0B);
  static const Color _warningBorder = Color(0x59F59E0B);

  final TextEditingController _searchController = TextEditingController();
  Timer? _debounce;

  List<CategoryItem> _categories = const [];
  List<TutorialSummary> _tutorials = const [];
  bool _loading = true;
  bool _usedCache = false;
  String? _errorMessage;
  String? _activeCategory;
  String _searchQuery = '';
  int _totalCatalogCount = 0;
  int _requestSeq = 0;

  @override
  void initState() {
    super.initState();
    _activeCategory = ref.read(selectedTutorialCategoryProvider);
    _loadData();
  }

  @override
  void dispose() {
    _debounce?.cancel();
    _searchController.dispose();
    super.dispose();
  }

  Future<void> _loadData({bool silent = false, bool refreshCategories = false}) async {
    final seq = ++_requestSeq;
    final api = ref.read(apiClientProvider);

    if (!silent && mounted) {
      setState(() {
        _loading = true;
        _errorMessage = null;
      });
    }

    var categories = _categories;
    var categoriesUsedCache = false;
    if (refreshCategories || _categories.isEmpty) {
      categories = await api.getCategories();
      categoriesUsedCache = api.lastCallUsedCache;
      if (!mounted || seq != _requestSeq) return;
    }

    final tutorials = await api.getTutorials(
      category: _activeCategory,
      search: _searchQuery.isEmpty ? null : _searchQuery,
    );
    final tutorialsUsedCache = api.lastCallUsedCache;
    final error = api.lastErrorMessage;

    if (!mounted || seq != _requestSeq) return;

    final catSum = categories.fold<int>(0, (sum, c) => sum + c.tutorialCount);
    final isFiltered =
        (_activeCategory != null && _activeCategory!.isNotEmpty) || _searchQuery.isNotEmpty;

    setState(() {
      _categories = categories;
      _tutorials = tutorials;
      _usedCache = categoriesUsedCache || tutorialsUsedCache;
      _errorMessage = tutorials.isEmpty ? error : null;
      _loading = false;
      if (catSum > 0) {
        _totalCatalogCount = catSum;
      } else if (!isFiltered && tutorials.isNotEmpty) {
        _totalCatalogCount = tutorials.length;
      }
    });
  }

  void _onSearchChanged(String value) {
    setState(() {});
    _debounce?.cancel();
    _debounce = Timer(const Duration(milliseconds: 350), () {
      final trimmed = value.trim();
      if (trimmed == _searchQuery) return;
      _searchQuery = trimmed;
      _loadData();
    });
  }

  void _submitSearch(String value) {
    _debounce?.cancel();
    final trimmed = value.trim();
    _searchQuery = trimmed;
    _loadData();
  }

  void _clearSearch() {
    _debounce?.cancel();
    _searchController.clear();
    if (_searchQuery.isEmpty) {
      setState(() {});
      return;
    }
    _searchQuery = '';
    _loadData();
  }

  void _selectCategory(String? slug) {
    if (_activeCategory == slug) return;
    setState(() => _activeCategory = slug);
    ref.read(selectedTutorialCategoryProvider.notifier).state = slug;
    _loadData();
  }

  void _resetFilters() {
    _debounce?.cancel();
    _searchController.clear();
    _searchQuery = '';
    setState(() => _activeCategory = null);
    ref.read(selectedTutorialCategoryProvider.notifier).state = null;
    _loadData();
  }

  Color _difficultyDotColor(String difficulty) {
    return switch (difficulty.trim().toLowerCase()) {
      'intermediate' => AppTokens.warning,
      'advanced' => AppTokens.info,
      _ => AppTokens.success,
    };
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    ref.watch(selectedTutorialCategoryProvider);
    ref.watch(dataRefreshTickProvider);

    ref.listen<String?>(selectedTutorialCategoryProvider, (_, next) {
      if (next != _activeCategory) {
        setState(() => _activeCategory = next);
        _loadData();
      }
    });

    ref.listen<int>(dataRefreshTickProvider, (_, __) {
      _loadData(silent: _tutorials.isNotEmpty, refreshCategories: true);
    });

    final hasFilters =
        (_activeCategory != null && _activeCategory!.isNotEmpty) || _searchQuery.isNotEmpty;

    final subtitle = _buildSubtitle(s, hasFilters);

    return Scaffold(
      appBar: AppBar(
        toolbarHeight: 62,
        title: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          mainAxisSize: MainAxisSize.min,
          children: [
            Text(
              s.tabLessons,
              style: Theme.of(context).textTheme.titleMedium?.copyWith(
                    fontWeight: FontWeight.w700,
                    color: context.textPrimary,
                  ),
            ),
            const SizedBox(height: 1),
            Text(
              subtitle,
              style: Theme.of(context).textTheme.bodySmall?.copyWith(
                    fontSize: 12,
                    color: context.textSecondary,
                  ),
            ),
          ],
        ),
        actions: [
          if (hasFilters)
            TextButton(
              onPressed: _resetFilters,
              child: Text(
                s.reset,
                style: TextStyle(
                  fontSize: 13,
                  fontWeight: FontWeight.w600,
                  color: context.isDark ? _darkPrimaryText : AppTokens.primary,
                ),
              ),
            ),
          const SizedBox(width: 4),
        ],
      ),
      body: Column(
        children: [
          Container(
            color: context.surfaceColor,
            padding: const EdgeInsets.fromLTRB(16, 12, 16, 12),
            child: Column(
              children: [
                TextField(
                  controller: _searchController,
                  onChanged: _onSearchChanged,
                  onSubmitted: _submitSearch,
                  textInputAction: TextInputAction.search,
                  style: TextStyle(fontSize: 14, color: context.textPrimary),
                  decoration: InputDecoration(
                    hintText: s.t(
                      'Tìm bài học: C#, LINQ, EF Core, Async...',
                      'Search lessons: C#, LINQ, EF Core, Async...',
                    ),
                    hintStyle: TextStyle(fontSize: 14, color: context.textMuted),
                    prefixIcon: Icon(Icons.search_rounded, size: 20, color: context.textMuted),
                    suffixIcon: _searchController.text.isNotEmpty
                        ? IconButton(
                            onPressed: _clearSearch,
                            tooltip: s.t('Xóa tìm kiếm', 'Clear search'),
                            icon: Icon(Icons.close_rounded, size: 18, color: context.textSecondary),
                          )
                        : null,
                    isDense: true,
                    contentPadding: const EdgeInsets.symmetric(horizontal: 12, vertical: 11),
                  ),
                ),
                const SizedBox(height: 10),
                SizedBox(
                  height: 36,
                  child: ListView.separated(
                    scrollDirection: Axis.horizontal,
                    itemCount: _categories.length + 1,
                    separatorBuilder: (_, __) => const SizedBox(width: 8),
                    itemBuilder: (context, index) {
                      if (index == 0) {
                        final selected = _activeCategory == null || _activeCategory!.isEmpty;
                        return _CategoryChip(
                          label: s.all,
                          selected: selected,
                          onTap: () => _selectCategory(null),
                        );
                      }
                      final cat = _categories[index - 1];
                      final selected = _activeCategory == cat.slug;
                      return _CategoryChip(
                        code: cat.shortCode,
                        label: cat.name,
                        selected: selected,
                        onTap: () => _selectCategory(cat.slug),
                      );
                    },
                  ),
                ),
              ],
            ),
          ),
          Divider(height: 1, thickness: 1, color: context.borderSubtle),
          if (_usedCache)
            Container(
              width: double.infinity,
              padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 9),
              decoration: BoxDecoration(
                color: context.isDark ? _warningBgDark : _warningBgLight,
                border: const Border(bottom: BorderSide(color: _warningBorder, width: 1)),
              ),
              child: Row(
                children: [
                  const Icon(Icons.cloud_off_rounded, size: 16, color: AppTokens.warning),
                  const SizedBox(width: 8),
                  Expanded(
                    child: Text(
                      s.offlineBanner,
                      style: TextStyle(
                        fontSize: 12,
                        fontWeight: FontWeight.w500,
                        height: 1.35,
                        color: context.textPrimary,
                      ),
                    ),
                  ),
                ],
              ),
            ),
          Expanded(
            child: _buildBody(context, s, hasFilters),
          ),
        ],
      ),
    );
  }

  String _buildSubtitle(AppStrings s, bool hasFilters) {
    if (_loading && _tutorials.isEmpty && _totalCatalogCount == 0) {
      return s.t('Đang tải chương trình học song ngữ...', 'Loading bilingual curriculum...');
    }
    if (hasFilters && _totalCatalogCount > 0) {
      return s.isEn
          ? '${_tutorials.length} of $_totalCatalogCount bilingual tutorials'
          : '${_tutorials.length}/$_totalCatalogCount bài học song ngữ';
    }
    final displayCount = _totalCatalogCount > 0 ? _totalCatalogCount : _tutorials.length;
    if (displayCount == 0) {
      return s.t('Chương trình .NET & C# song ngữ', 'Bilingual .NET & C# curriculum');
    }
    return s.isEn
        ? '$displayCount bilingual tutorials'
        : '$displayCount bài học song ngữ';
  }

  Widget _buildBody(BuildContext context, AppStrings s, bool hasFilters) {
    if (_loading && _tutorials.isEmpty) {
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
              s.t('Đang tải danh sách bài học...', 'Loading tutorials...'),
              style: Theme.of(context).textTheme.bodyMedium,
            ),
          ],
        ),
      );
    }

    if (_tutorials.isEmpty) {
      return RefreshIndicator(
        color: AppTokens.primary,
        onRefresh: () => _loadData(refreshCategories: true),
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
                  Icon(
                    hasFilters ? Icons.search_off_rounded : Icons.wifi_off_rounded,
                    size: 28,
                    color: context.textSecondary,
                  ),
                  const SizedBox(height: 12),
                  Text(
                    hasFilters
                        ? s.t('Không tìm thấy bài học phù hợp', 'No matching tutorials found')
                        : s.t('Chưa tải được bài học', 'Unable to load tutorials'),
                    style: Theme.of(context).textTheme.titleMedium,
                  ),
                  const SizedBox(height: 6),
                  Text(
                    hasFilters
                        ? s.t(
                            'Thử từ khóa khác hoặc xóa bộ lọc danh mục.',
                            'Try a different search keyword or reset the category filter.',
                          )
                        : (_errorMessage ?? s.offlineEmpty),
                    style: Theme.of(context).textTheme.bodyMedium,
                  ),
                  const SizedBox(height: 16),
                  Wrap(
                    spacing: 8,
                    runSpacing: 8,
                    children: [
                      ElevatedButton.icon(
                        onPressed: () => _loadData(refreshCategories: true),
                        icon: const Icon(Icons.refresh_rounded, size: 18),
                        label: Text(s.retry),
                      ),
                      if (hasFilters)
                        OutlinedButton(
                          onPressed: _resetFilters,
                          child: Text(s.reset),
                        ),
                    ],
                  ),
                ],
              ),
            ),
          ],
        ),
      );
    }

    return RefreshIndicator(
      color: AppTokens.primary,
      onRefresh: () => _loadData(silent: true, refreshCategories: true),
      child: ListView.separated(
        physics: const AlwaysScrollableScrollPhysics(),
        padding: const EdgeInsets.fromLTRB(16, 14, 16, 24),
        itemCount: _tutorials.length,
        separatorBuilder: (_, __) => const SizedBox(height: 10),
        itemBuilder: (context, index) {
          final item = _tutorials[index];
          return _TutorialCard(
            item: item,
            strings: s,
            difficultyDotColor: _difficultyDotColor(item.difficulty),
            onTap: () => context.push('/tutorial/${item.slug}'),
          );
        },
      ),
    );
  }
}

class _CategoryChip extends StatelessWidget {
  const _CategoryChip({
    this.code,
    required this.label,
    required this.selected,
    required this.onTap,
  });

  final String? code;
  final String label;
  final bool selected;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusMd);
    final bg = selected ? AppTokens.primary : context.subtleColor;
    final border = selected ? AppTokens.primary : context.borderSubtle;
    final fg = selected ? Colors.white : context.textPrimary;

    return Material(
      color: bg,
      borderRadius: radius,
      child: InkWell(
        borderRadius: radius,
        onTap: onTap,
        child: Container(
          padding: const EdgeInsets.symmetric(horizontal: 11),
          decoration: BoxDecoration(
            borderRadius: radius,
            border: Border.all(color: border, width: 1),
          ),
          alignment: Alignment.center,
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              if (code != null && code!.isNotEmpty) ...[
                Text(
                  code!,
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 11,
                    fontWeight: FontWeight.w700,
                    color: selected ? const Color(0xFFE9E2FF) : context.textSecondary,
                  ),
                ),
                const SizedBox(width: 6),
              ],
              Text(
                label,
                style: TextStyle(
                  fontSize: 13,
                  fontWeight: FontWeight.w600,
                  color: fg,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _TutorialCard extends StatelessWidget {
  const _TutorialCard({
    required this.item,
    required this.strings,
    required this.difficultyDotColor,
    required this.onTap,
  });

  static const Color _darkPrimaryText = Color(0xFFB4A1F7);

  final TutorialSummary item;
  final AppStrings strings;
  final Color difficultyDotColor;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final accentText = context.isDark ? _darkPrimaryText : AppTokens.primary;

    return DevCard(
      padding: const EdgeInsets.all(14),
      borderColor: item.isCompleted ? const Color(0x5910B981) : context.borderSubtle,
      onTap: onTap,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Wrap(
            spacing: 6,
            runSpacing: 6,
            crossAxisAlignment: WrapCrossAlignment.center,
            children: [
              if (item.categoryName.isNotEmpty)
                Container(
                  padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                  decoration: BoxDecoration(
                    color: context.primarySubtle,
                    borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                    border: Border.all(
                      color: context.isDark
                          ? const Color(0x4D7C5CE6)
                          : const Color(0x33512BD4),
                      width: 1,
                    ),
                  ),
                  child: Text(
                    item.categoryName,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: TextStyle(
                      fontSize: 12,
                      fontWeight: FontWeight.w600,
                      height: 1.25,
                      color: accentText,
                    ),
                  ),
                ),
              DotBadge(
                label: strings.difficulty(item.difficulty),
                dotColor: difficultyDotColor,
                compact: true,
              ),
              if (item.isCompleted)
                DotBadge(
                  label: strings.completedBadge(true),
                  dotColor: AppTokens.success,
                  compact: true,
                ),
            ],
          ),
          const SizedBox(height: 10),
          Text(
            item.title,
            maxLines: 2,
            overflow: TextOverflow.ellipsis,
            style: Theme.of(context).textTheme.titleMedium?.copyWith(
                  fontSize: 15.5,
                  fontWeight: FontWeight.w600,
                  height: 1.38,
                  color: context.textPrimary,
                ),
          ),
          if (item.summary.trim().isNotEmpty) ...[
            const SizedBox(height: 5),
            Text(
              item.summary.trim(),
              maxLines: 2,
              overflow: TextOverflow.ellipsis,
              style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                    fontSize: 13.5,
                    height: 1.48,
                    color: context.textSecondary,
                  ),
            ),
          ],
          const SizedBox(height: 12),
          Divider(height: 1, thickness: 1, color: context.borderSubtle),
          const SizedBox(height: 10),
          Row(
            children: [
              Icon(Icons.schedule_rounded, size: 15, color: context.textMuted),
              const SizedBox(width: 5),
              Text(
                strings.readingMinutes(item.estimatedReadingMinutes),
                style: TextStyle(
                  fontSize: 12.5,
                  fontWeight: FontWeight.w500,
                  color: context.textSecondary,
                ),
              ),
              const Spacer(),
              Text(
                item.isCompleted ? strings.t('Xem lại →', 'Review →') : strings.exploreCta,
                style: TextStyle(
                  fontSize: 13,
                  fontWeight: FontWeight.w600,
                  color: item.isCompleted ? AppTokens.success : accentText,
                ),
              ),
            ],
          ),
        ],
      ),
    );
  }
}
