import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Quick C#/.NET snippet CheatSheet backed by GET /api/cheatsheet.
class CheatSheetScreen extends ConsumerStatefulWidget {
  const CheatSheetScreen({super.key});

  @override
  ConsumerState<CheatSheetScreen> createState() => _CheatSheetScreenState();
}

class _CheatSheetScreenState extends ConsumerState<CheatSheetScreen> {
  final TextEditingController _searchCtrl = TextEditingController();
  bool _loading = true;
  String? _error;
  String _selectedCategory = '';
  CheatSheetResponse _data = const CheatSheetResponse();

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
    final res = await api.getCheatSheet(
      category: _selectedCategory.isEmpty ? null : _selectedCategory,
    );
    if (!mounted) return;
    setState(() {
      if (res != null) {
        _data = res;
        _error = null;
      } else {
        _error = api.lastErrorMessage ?? 'Request failed';
      }
      _loading = false;
    });
  }

  List<CodeSnippetItem> get _filtered {
    final q = _searchCtrl.text.trim().toLowerCase();
    if (q.isEmpty) return _data.items;
    return _data.items
        .where((i) =>
            i.title.toLowerCase().contains(q) ||
            i.description.toLowerCase().contains(q) ||
            i.code.toLowerCase().contains(q))
        .toList();
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final filtered = _filtered;

    return Scaffold(
      appBar: AppBar(
        leading: IconButton(
          tooltip: s.back,
          icon: const Icon(Icons.arrow_back_rounded),
          onPressed: () => context.canPop() ? context.pop() : context.go('/home'),
        ),
        title: Text(s.t('Sổ tay C#', 'CheatSheet')),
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
                  prefixIcon: Icon(Icons.search_rounded, size: 18, color: context.textMuted),
                  hintText: s.t('Tìm snippet LINQ, Async, EF Core...', 'Search LINQ, Async, EF Core snippets...'),
                ),
              ),
              if (_data.categories.isNotEmpty) ...[
                const SizedBox(height: AppTokens.spaceMd),
                SizedBox(
                  height: 36,
                  child: ListView.separated(
                    scrollDirection: Axis.horizontal,
                    itemCount: _data.categories.length + 1,
                    separatorBuilder: (_, __) => const SizedBox(width: AppTokens.spaceSm),
                    itemBuilder: (context, idx) {
                      final isAll = idx == 0;
                      final value = isAll ? '' : _data.categories[idx - 1];
                      final label = isAll ? s.all : value;
                      final active = _selectedCategory == value;
                      return Material(
                        color: active ? AppTokens.primary : context.surfaceColor,
                        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                        child: InkWell(
                          borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                          onTap: () {
                            setState(() => _selectedCategory = value);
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
                                fontSize: 12.5,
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
              ],
              const SizedBox(height: AppTokens.spaceMd),
              if (_loading && _data.items.isEmpty)
                const Center(child: Padding(padding: EdgeInsets.all(24), child: CircularProgressIndicator()))
              else if (_error != null && _data.items.isEmpty)
                DevCard(
                  borderColor: AppTokens.danger,
                  padding: const EdgeInsets.all(14),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(s.offlineEmpty, style: TextStyle(fontSize: 13, color: context.textPrimary)),
                      const SizedBox(height: 8),
                      OutlinedButton.icon(
                        onPressed: _load,
                        icon: const Icon(Icons.refresh, size: 16),
                        label: Text(s.retry),
                      ),
                    ],
                  ),
                )
              else if (filtered.isEmpty)
                DevCard(
                  padding: const EdgeInsets.all(16),
                  child: Text(s.t('Không có snippet phù hợp.', 'No snippets found.'), style: TextStyle(color: context.textSecondary)),
                )
              else
                for (var i = 0; i < filtered.length; i++) ...[
                  DevCard(
                    padding: const EdgeInsets.all(14),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Row(
                          children: [
                            Expanded(
                              child: Text(
                                filtered[i].title,
                                style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
                              ),
                            ),
                            IconButton(
                              tooltip: s.t('Sao chép', 'Copy'),
                              icon: Icon(Icons.copy_rounded, size: 17, color: context.textSecondary),
                              onPressed: () {
                                Clipboard.setData(ClipboardData(text: filtered[i].code));
                                ScaffoldMessenger.of(context).showSnackBar(
                                  SnackBar(content: Text(s.t('Đã sao chép snippet.', 'Snippet copied.'))),
                                );
                              },
                            ),
                          ],
                        ),
                        if (filtered[i].category.isNotEmpty) ...[
                          DotBadge(label: filtered[i].category, dotColor: AppTokens.info, compact: true),
                          const SizedBox(height: 6),
                        ],
                        if (filtered[i].description.isNotEmpty) ...[
                          Text(filtered[i].description, style: TextStyle(fontSize: 12.5, color: context.textSecondary)),
                          const SizedBox(height: 8),
                        ],
                        Container(
                          width: double.infinity,
                          padding: const EdgeInsets.all(10),
                          decoration: BoxDecoration(
                            color: context.subtleColor,
                            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                            border: Border.all(color: context.borderSubtle, width: 1),
                          ),
                          child: SelectableText(
                            filtered[i].code,
                            style: TextStyle(
                              fontFamily: AppTokens.monoFontFamily,
                              fontSize: 12,
                              height: 1.45,
                              color: context.textPrimary,
                            ),
                          ),
                        ),
                      ],
                    ),
                  ),
                  if (i < filtered.length - 1) const SizedBox(height: AppTokens.spaceSm),
                ],
            ],
          ),
        ),
      ),
    );
  }
}
