import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Interactive read-only SQLite SQL sandbox with challenges, schema explorer, and inline results table.
class SqlSandboxScreen extends ConsumerStatefulWidget {
  const SqlSandboxScreen({super.key});

  @override
  ConsumerState<SqlSandboxScreen> createState() => _SqlSandboxScreenState();
}

class _SqlSandboxScreenState extends ConsumerState<SqlSandboxScreen> {
  final TextEditingController _queryController = TextEditingController();

  bool _loading = true;
  bool _running = false;
  bool _loadFailed = false;
  bool _usedCache = false;
  bool _showHint = false;
  bool _showSchema = false;

  List<SqlTableSchemaItem> _schema = const [];
  List<SqlChallengeItem> _challenges = const [];
  int? _selectedChallengeId;
  SqlExecutionResult? _result;

  @override
  void initState() {
    super.initState();
    _queryController.addListener(_onQueryChanged);
    WidgetsBinding.instance.addPostFrameCallback((_) => _loadData());
  }

  void _onQueryChanged() {
    if (mounted) setState(() {});
  }

  @override
  void dispose() {
    _queryController.removeListener(_onQueryChanged);
    _queryController.dispose();
    super.dispose();
  }

  SqlChallengeItem? get _selectedChallenge {
    if (_challenges.isEmpty) return null;
    if (_selectedChallengeId == null) return _challenges.first;
    for (final c in _challenges) {
      if (c.id == _selectedChallengeId) return c;
    }
    return _challenges.first;
  }

  Future<void> _loadData() async {
    if (!mounted) return;
    setState(() {
      _loading = true;
      _loadFailed = false;
    });

    final api = ref.read(apiClientProvider);
    final schema = await api.getSqlSchema();
    final schemaCached = api.lastCallUsedCache;
    final challenges = await api.getSqlChallenges();
    final challengesCached = api.lastCallUsedCache;

    if (!mounted) return;

    final failed = schema.isEmpty && challenges.isEmpty;
    int? nextSelectedId = _selectedChallengeId;
    if (challenges.isNotEmpty) {
      final exists = challenges.any((c) => c.id == nextSelectedId);
      if (!exists) {
        nextSelectedId = challenges.first.id;
        if (_queryController.text.trim().isEmpty) {
          _queryController.text = challenges.first.starterQuery;
        }
      }
    }

    setState(() {
      _schema = schema;
      _challenges = challenges;
      _selectedChallengeId = nextSelectedId;
      _loadFailed = failed;
      _usedCache = !failed && (schemaCached || challengesCached);
      _loading = false;
    });
  }

  void _selectChallenge(SqlChallengeItem challenge) {
    setState(() {
      _selectedChallengeId = challenge.id;
      _showHint = false;
      _result = null;
      _queryController.text = challenge.starterQuery;
    });
  }

  void _resetQuery() {
    final challenge = _selectedChallenge;
    setState(() {
      _queryController.text = challenge?.starterQuery ?? '';
      _result = null;
    });
  }

  Future<void> _runQuery() async {
    final sql = _queryController.text.trim();
    if (sql.isEmpty || _running) return;

    setState(() => _running = true);
    final api = ref.read(apiClientProvider);
    final result = await api.executeSql(
      sql,
      challengeId: _selectedChallenge?.id,
    );

    if (!mounted) return;
    setState(() {
      _result = result;
      _running = false;
    });
  }

  Color _difficultyColor(String difficulty) {
    switch (difficulty.trim().toLowerCase()) {
      case 'beginner':
      case 'easy':
        return AppTokens.success;
      case 'intermediate':
      case 'medium':
        return AppTokens.warning;
      case 'advanced':
      case 'hard':
        return AppTokens.danger;
      default:
        return AppTokens.info;
    }
  }

  /// Parses inline backtick spans (`column_name`) into styled monospace TextSpans.
  List<InlineSpan> _parseInlineCodeSpans(String input, BuildContext context) {
    final spans = <InlineSpan>[];
    final codeFg = context.isDark ? const Color(0xFFB4A1F7) : AppTokens.primary;
    final codeBg = context.subtleColor;
    final baseStyle = Theme.of(context).textTheme.bodyMedium?.copyWith(
          color: context.textPrimary,
          height: 1.55,
        );
    final codeStyle = TextStyle(
      fontFamily: AppTokens.monoFontFamily,
      fontSize: 13,
      fontWeight: FontWeight.w600,
      color: codeFg,
      backgroundColor: codeBg,
    );

    var index = 0;
    while (index < input.length) {
      final start = input.indexOf('`', index);
      if (start == -1) {
        spans.add(TextSpan(text: input.substring(index), style: baseStyle));
        break;
      }

      if (start > index) {
        spans.add(TextSpan(text: input.substring(index, start), style: baseStyle));
      }

      final end = input.indexOf('`', start + 1);
      if (end == -1) {
        // Unclosed backtick: emit remaining text without the stray raw backtick.
        final tail = input.substring(start + 1);
        if (tail.isNotEmpty) {
          spans.add(TextSpan(text: tail, style: baseStyle));
        }
        break;
      }

      final codeText = input.substring(start + 1, end);
      if (codeText.isNotEmpty) {
        spans.add(TextSpan(text: ' $codeText ', style: codeStyle));
      }
      index = end + 1;
    }

    return spans;
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    ref.listen<int>(dataRefreshTickProvider, (_, __) => _loadData());

    final challenge = _selectedChallenge;
    final canRun = !_running && _queryController.text.trim().isNotEmpty;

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
        title: const Text('SQL Sandbox'),
        actions: const [
          Padding(
            padding: EdgeInsets.only(right: AppTokens.spaceMd),
            child: Center(
              child: DotBadge(
                label: 'SQLite',
                dotColor: AppTokens.info,
                compact: true,
              ),
            ),
          ),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : RefreshIndicator(
              onRefresh: _loadData,
              child: ListView(
                padding: const EdgeInsets.all(AppTokens.spaceLg),
                children: [
                  if (_loadFailed) ...[
                    _buildErrorBanner(
                      context,
                      message: s.offlineEmpty,
                      retryLabel: s.retry,
                      onRetry: _loadData,
                    ),
                    const SizedBox(height: AppTokens.spaceMd),
                  ] else if (_usedCache) ...[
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
                          TextButton(
                            onPressed: _loadData,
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
                    const SizedBox(height: AppTokens.spaceMd),
                  ],
                  if (_challenges.isNotEmpty) ...[
                    _buildChallengeChipBar(context),
                    const SizedBox(height: AppTokens.spaceMd),
                  ],
                  if (challenge != null) ...[
                    _buildChallengeCard(context, challenge, s),
                    const SizedBox(height: AppTokens.spaceMd),
                  ],
                  if (_schema.isNotEmpty) ...[
                    _buildSchemaReferenceCard(context, s),
                    const SizedBox(height: AppTokens.spaceMd),
                  ],
                  _buildEditorCard(context, s, canRun),
                  if (_result != null) ...[
                    const SizedBox(height: AppTokens.spaceMd),
                    _buildStatusBanner(context, _result!, s),
                    if (_result!.isSuccess) ...[
                      const SizedBox(height: AppTokens.spaceMd),
                      _buildResultsTableCard(context, _result!, s),
                    ],
                  ],
                  const SizedBox(height: AppTokens.spaceXl),
                ],
              ),
            ),
    );
  }

  Widget _buildErrorBanner(
    BuildContext context, {
    required String message,
    required String retryLabel,
    required VoidCallback onRetry,
  }) {
    return DevCard(
      color: AppTokens.danger.withAlpha(context.isDark ? 32 : 16),
      borderColor: AppTokens.danger.withAlpha(115),
      padding: const EdgeInsets.all(AppTokens.spaceMd),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          const Icon(Icons.cloud_off_rounded, size: 18, color: AppTokens.danger),
          const SizedBox(width: AppTokens.spaceSm),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  message,
                  style: Theme.of(context).textTheme.bodySmall?.copyWith(
                        color: context.textPrimary,
                      ),
                ),
                const SizedBox(height: AppTokens.spaceSm),
                OutlinedButton.icon(
                  onPressed: onRetry,
                  icon: const Icon(Icons.refresh_rounded, size: 16),
                  label: Text(retryLabel),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildChallengeChipBar(BuildContext context) {
    return SizedBox(
      height: 36,
      child: ListView.separated(
        scrollDirection: Axis.horizontal,
        itemCount: _challenges.length,
        separatorBuilder: (_, __) => const SizedBox(width: AppTokens.spaceSm),
        itemBuilder: (context, index) {
          final item = _challenges[index];
          final selected = item.id == _selectedChallenge?.id;
          return Material(
            color: selected ? AppTokens.primary : context.surfaceColor,
            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
            child: InkWell(
              borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              onTap: () => _selectChallenge(item),
              child: Container(
                padding: const EdgeInsets.symmetric(horizontal: 12),
                alignment: Alignment.center,
                decoration: BoxDecoration(
                  borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                  border: Border.all(
                    color: selected ? AppTokens.primary : context.borderSubtle,
                    width: 1,
                  ),
                ),
                child: Text(
                  '#${item.id}',
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 13,
                    fontWeight: FontWeight.w600,
                    color: selected ? Colors.white : context.textPrimary,
                  ),
                ),
              ),
            ),
          );
        },
      ),
    );
  }

  Widget _buildChallengeCard(BuildContext context, SqlChallengeItem challenge, AppStrings s) {
    final isEn = s.isEn;
    final hint = challenge.displayHint(isEn).trim();

    return DevCard(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                decoration: BoxDecoration(
                  color: context.subtleColor,
                  borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                  border: Border.all(color: context.borderSubtle, width: 1),
                ),
                child: Text(
                  '#${challenge.id}',
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12,
                    fontWeight: FontWeight.w600,
                    color: context.textPrimary,
                  ),
                ),
              ),
              const SizedBox(width: AppTokens.spaceSm),
              DotBadge(
                label: s.difficulty(challenge.difficulty),
                dotColor: _difficultyColor(challenge.difficulty),
                compact: true,
              ),
            ],
          ),
          const SizedBox(height: AppTokens.spaceMd),
          Text(
            challenge.displayTitle(isEn),
            style: Theme.of(context).textTheme.titleMedium?.copyWith(
                  color: context.textPrimary,
                ),
          ),
          const SizedBox(height: AppTokens.spaceSm),
          Text.rich(
            TextSpan(children: _parseInlineCodeSpans(challenge.displayPrompt(isEn), context)),
          ),
          if (hint.isNotEmpty) ...[
            const SizedBox(height: AppTokens.spaceMd),
            InkWell(
              borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              onTap: () => setState(() => _showHint = !_showHint),
              child: Container(
                width: double.infinity,
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
                decoration: BoxDecoration(
                  color: context.subtleColor,
                  borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                  border: Border.all(color: context.borderSubtle, width: 1),
                ),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      children: [
                        const Icon(Icons.lightbulb_outline_rounded, size: 16, color: AppTokens.warning),
                        const SizedBox(width: 6),
                        Expanded(
                          child: Text(
                            s.t('Gợi ý', 'Hint'),
                            style: TextStyle(
                              fontSize: 13,
                              fontWeight: FontWeight.w600,
                              color: context.textPrimary,
                            ),
                          ),
                        ),
                        Icon(
                          _showHint ? Icons.expand_less_rounded : Icons.expand_more_rounded,
                          size: 18,
                          color: context.textSecondary,
                        ),
                      ],
                    ),
                    if (_showHint) ...[
                      const SizedBox(height: 6),
                      Text.rich(
                        TextSpan(children: _parseInlineCodeSpans(hint, context)),
                      ),
                    ],
                  ],
                ),
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildSchemaReferenceCard(BuildContext context, AppStrings s) {
    final tableCount = _schema.length;
    return DevCard(
      padding: EdgeInsets.zero,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          InkWell(
            borderRadius: BorderRadius.circular(AppTokens.radiusLg),
            onTap: () => setState(() => _showSchema = !_showSchema),
            child: Padding(
              padding: const EdgeInsets.all(14),
              child: Row(
                children: [
                  const Icon(Icons.table_chart_outlined, size: 18, color: AppTokens.info),
                  const SizedBox(width: AppTokens.spaceSm),
                  Expanded(
                    child: Text(
                      s.t(
                        'Tham khảo Schema ($tableCount bảng)',
                        'Schema Reference ($tableCount tables)',
                      ),
                      style: Theme.of(context).textTheme.titleSmall?.copyWith(
                            color: context.textPrimary,
                          ),
                    ),
                  ),
                  Icon(
                    _showSchema ? Icons.expand_less_rounded : Icons.expand_more_rounded,
                    size: 20,
                    color: context.textSecondary,
                  ),
                ],
              ),
            ),
          ),
          if (_showSchema) ...[
            Divider(height: 1, color: context.borderSubtle),
            Padding(
              padding: const EdgeInsets.all(14),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  for (var i = 0; i < _schema.length; i++) ...[
                    if (i > 0) const SizedBox(height: AppTokens.spaceMd),
                    Text(
                      _schema[i].tableName,
                      style: TextStyle(
                        fontFamily: AppTokens.monoFontFamily,
                        fontSize: 13,
                        fontWeight: FontWeight.w700,
                        color: context.textPrimary,
                      ),
                    ),
                    const SizedBox(height: 6),
                    Wrap(
                      spacing: 6,
                      runSpacing: 6,
                      children: [
                        for (final col in _schema[i].columns)
                          Container(
                            padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                            decoration: BoxDecoration(
                              color: context.subtleColor,
                              borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                              border: Border.all(color: context.borderSubtle, width: 1),
                            ),
                            child: Text(
                              col,
                              style: TextStyle(
                                fontFamily: AppTokens.monoFontFamily,
                                fontSize: 12,
                                color: context.textSecondary,
                              ),
                            ),
                          ),
                      ],
                    ),
                  ],
                ],
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildEditorCard(BuildContext context, AppStrings s, bool canRun) {
    return DevCard(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              const Icon(Icons.terminal_rounded, size: 16, color: AppTokens.primary),
              const SizedBox(width: 6),
              Text(
                'query.sql',
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 13,
                  fontWeight: FontWeight.w600,
                  color: context.textPrimary,
                ),
              ),
            ],
          ),
          const SizedBox(height: AppTokens.spaceSm),
          TextField(
            controller: _queryController,
            minLines: 4,
            maxLines: 6,
            autocorrect: false,
            enableSuggestions: false,
            keyboardType: TextInputType.multiline,
            style: TextStyle(
              fontFamily: AppTokens.monoFontFamily,
              fontSize: 13,
              height: 1.5,
              color: context.textPrimary,
            ),
            decoration: InputDecoration(
              hintText: 'SELECT * FROM ...',
              hintStyle: TextStyle(
                fontFamily: AppTokens.monoFontFamily,
                fontSize: 13,
                color: context.textMuted,
              ),
            ),
          ),
          const SizedBox(height: AppTokens.spaceMd),
          Row(
            children: [
              Expanded(
                child: ElevatedButton.icon(
                  onPressed: canRun ? _runQuery : null,
                  icon: _running
                      ? const SizedBox(
                          width: 16,
                          height: 16,
                          child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                        )
                      : const Icon(Icons.play_arrow_rounded, size: 18),
                  label: Text(_running ? s.t('Đang chạy...', 'Running...') : 'Run SQL'),
                ),
              ),
              const SizedBox(width: AppTokens.spaceSm),
              OutlinedButton.icon(
                onPressed: _running ? null : _resetQuery,
                icon: const Icon(Icons.restart_alt_rounded, size: 18),
                label: Text(s.reset),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildStatusBanner(BuildContext context, SqlExecutionResult result, AppStrings s) {
    final isError = !result.isSuccess;
    final passed = result.challengePassed;

    final Color accent;
    final IconData icon;
    final String statusLabel;

    if (isError) {
      accent = AppTokens.danger;
      icon = Icons.error_outline_rounded;
      statusLabel = s.t('Lỗi SQL', 'SQL Error');
    } else if (passed == true) {
      accent = AppTokens.success;
      icon = Icons.check_circle_outline_rounded;
      statusLabel = s.t('Đạt', 'Passed');
    } else if (passed == false) {
      accent = AppTokens.danger;
      icon = Icons.cancel_outlined;
      statusLabel = s.t('Chưa đạt', 'Failed');
    } else {
      accent = AppTokens.info;
      icon = Icons.info_outline_rounded;
      statusLabel = s.t('Hoàn tất', 'Executed');
    }

    final detailText = isError
        ? (result.error ?? s.t('Không thể thực thi truy vấn.', 'Query execution failed.'))
        : (result.challengeMessage?.trim().isNotEmpty == true ? result.challengeMessage! : null);

    return DevCard(
      color: accent.withAlpha(context.isDark ? 32 : 16),
      borderColor: accent.withAlpha(115),
      padding: const EdgeInsets.all(AppTokens.spaceMd),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Icon(icon, size: 18, color: accent),
              const SizedBox(width: AppTokens.spaceSm),
              Text(
                statusLabel,
                style: TextStyle(
                  fontSize: 13,
                  fontWeight: FontWeight.w700,
                  color: accent,
                ),
              ),
              const Spacer(),
              Text(
                '${result.rowCount} rows  •  ${result.executionTimeMs} ms',
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 12,
                  color: context.textSecondary,
                ),
              ),
            ],
          ),
          if (detailText != null) ...[
            const SizedBox(height: 6),
            Text(
              detailText,
              style: TextStyle(
                fontFamily: isError ? AppTokens.monoFontFamily : null,
                fontSize: isError ? 12.5 : 13,
                height: 1.45,
                color: context.textPrimary,
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildResultsTableCard(BuildContext context, SqlExecutionResult result, AppStrings s) {
    if (result.columns.isEmpty) {
      return DevCard(
        child: Text(
          s.t('Truy vấn không trả về cột dữ liệu.', 'Query returned no columns.'),
          style: Theme.of(context).textTheme.bodyMedium,
        ),
      );
    }

    return DevCard(
      padding: EdgeInsets.zero,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
            child: Row(
              children: [
                Text(
                  s.t('Kết quả truy vấn', 'Query Results'),
                  style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
                ),
                const Spacer(),
                Text(
                  '${result.rows.length}/${result.rowCount}',
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12,
                    color: context.textMuted,
                  ),
                ),
              ],
            ),
          ),
          if (result.truncated) ...[
            Container(
              width: double.infinity,
              padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 6),
              decoration: BoxDecoration(
                color: AppTokens.warning.withAlpha(context.isDark ? 36 : 20),
                border: Border(
                  top: BorderSide(color: AppTokens.warning.withAlpha(90), width: 1),
                  bottom: BorderSide(color: AppTokens.warning.withAlpha(90), width: 1),
                ),
              ),
              child: Row(
                children: [
                  const Icon(Icons.warning_amber_rounded, size: 15, color: AppTokens.warning),
                  const SizedBox(width: 6),
                  Expanded(
                    child: Text(
                      s.t(
                        'Kết quả đã được rút gọn để bảo đảm hiệu năng.',
                        'Result set truncated for display.',
                      ),
                      style: TextStyle(
                        fontSize: 12,
                        fontWeight: FontWeight.w500,
                        color: context.textPrimary,
                      ),
                    ),
                  ),
                ],
              ),
            ),
          ] else
            Divider(height: 1, color: context.borderSubtle),
          if (result.rows.isEmpty)
            Padding(
              padding: const EdgeInsets.all(14),
              child: Text(
                s.t('Không có dòng dữ liệu nào khớp (0 rows).', 'No rows returned (0 rows).'),
                style: Theme.of(context).textTheme.bodyMedium,
              ),
            )
          else
            SingleChildScrollView(
              scrollDirection: Axis.horizontal,
              child: DataTable(
                headingRowHeight: 38,
                dataRowMinHeight: 36,
                dataRowMaxHeight: 48,
                horizontalMargin: 14,
                columnSpacing: 20,
                headingRowColor: WidgetStateProperty.all(context.subtleColor),
                dividerThickness: 1,
                border: TableBorder(
                  horizontalInside: BorderSide(color: context.borderSubtle, width: 1),
                ),
                columns: [
                  for (final col in result.columns)
                    DataColumn(
                      label: Text(
                        col,
                        style: TextStyle(
                          fontFamily: AppTokens.monoFontFamily,
                          fontSize: 12,
                          fontWeight: FontWeight.w700,
                          color: context.textPrimary,
                        ),
                      ),
                    ),
                ],
                rows: [
                  for (final row in result.rows)
                    DataRow(
                      cells: [
                        for (var c = 0; c < result.columns.length; c++)
                          DataCell(
                            Text(
                              c < row.length ? row[c] : '',
                              style: TextStyle(
                                fontFamily: AppTokens.monoFontFamily,
                                fontSize: 12,
                                color: context.textSecondary,
                              ),
                            ),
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
}
