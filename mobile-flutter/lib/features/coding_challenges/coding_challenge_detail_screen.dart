import 'package:flutter/material.dart';
import 'package:flutter_markdown_plus/flutter_markdown_plus.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Online Judge detail screen allowing learners to solve, run, submit, and get Atus error explanations.
class CodingChallengeDetailScreen extends ConsumerStatefulWidget {
  const CodingChallengeDetailScreen({super.key, required this.challengeId});

  final int challengeId;

  @override
  ConsumerState<CodingChallengeDetailScreen> createState() => _CodingChallengeDetailScreenState();
}

class _CodingChallengeDetailScreenState extends ConsumerState<CodingChallengeDetailScreen> {
  final TextEditingController _codeController = TextEditingController();
  bool _loading = true;
  bool _running = false;
  bool _submitting = false;
  bool _askingAtus = false;
  String? _loadError;

  CodingChallengeDetail? _detail;
  CodeExecutionResult? _runResult;
  ChallengeSubmissionResult? _submitResult;
  AiExplainErrorResult? _explainResult;

  @override
  void initState() {
    super.initState();
    Future.microtask(_load);
  }

  @override
  void dispose() {
    _codeController.dispose();
    super.dispose();
  }

  Future<void> _load() async {
    if (mounted) {
      setState(() {
        _loading = true;
        _loadError = null;
      });
    }
    final api = ref.read(apiClientProvider);
    final detail = await api.getCodingChallengeDetail(widget.challengeId);
    if (!mounted) return;
    if (detail != null) {
      _codeController.text = detail.initialCode;
    }
    setState(() {
      _detail = detail;
      _loadError = detail == null ? (api.lastErrorMessage ?? 'Not found') : null;
      _loading = false;
    });
  }

  Future<void> _runScratch() async {
    final code = _codeController.text.trim();
    if (code.isEmpty || _running || _submitting) return;
    setState(() {
      _running = true;
      _explainResult = null;
    });
    final res = await ref.read(apiClientProvider).executeCSharpCode(code);
    if (!mounted) return;
    setState(() {
      _runResult = res;
      _running = false;
    });
  }

  Future<void> _submitSolution() async {
    final detail = _detail;
    final code = _codeController.text.trim();
    if (detail == null || code.isEmpty || _running || _submitting) return;
    setState(() {
      _submitting = true;
      _explainResult = null;
    });
    final res = await ref.read(apiClientProvider).submitCodingChallenge(
          challengeId: detail.id,
          code: code,
        );
    if (!mounted) return;

    if (res.totalUserXp > 0) {
      ref.read(authProvider.notifier).syncUserStats(totalXp: res.totalUserXp);
    }
    setState(() {
      _submitResult = res;
      if (res.allPassed) {
        _detail = detail.copyWith(isPassed: true);
      }
      _submitting = false;
    });
  }

  Future<void> _askAtusExplain(String errorMessage) async {
    if (_askingAtus || errorMessage.trim().isEmpty) return;
    setState(() => _askingAtus = true);
    final res = await ref.read(apiClientProvider).explainCodeError(
          errorMessage: errorMessage,
          sourceCode: _codeController.text.trim(),
        );
    if (!mounted) return;
    setState(() {
      _explainResult = res;
      _askingAtus = false;
    });
  }

  void _resetStarter() {
    final detail = _detail;
    if (detail == null) return;
    setState(() {
      _codeController.text = detail.initialCode;
      _runResult = null;
      _submitResult = null;
      _explainResult = null;
    });
  }

  Color _difficultyColor(String difficulty) => switch (difficulty.trim().toLowerCase()) {
        'intermediate' => AppTokens.warning,
        'advanced' => AppTokens.danger,
        _ => AppTokens.success,
      };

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
              context.go('/challenges');
            }
          },
        ),
        title: Text(_detail?.title ?? s.t('Thử thách C#', 'Coding Challenge')),
      ),
      body: SafeArea(
        top: false,
        child: _buildBody(context, s, auth),
      ),
    );
  }

  Widget _buildBody(BuildContext context, AppStrings s, AuthState auth) {
    if (_loading) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_detail == null) {
      return ListView(
        padding: const EdgeInsets.all(AppTokens.spaceLg),
        children: [
          DevCard(
            borderColor: AppTokens.danger,
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  s.offlineEmpty,
                  style: TextStyle(color: context.textPrimary, fontSize: 13.5, height: 1.4),
                ),
                if (_loadError != null) ...[
                  const SizedBox(height: 6),
                  Text(
                    _loadError!,
                    style: TextStyle(fontFamily: AppTokens.monoFontFamily, fontSize: 12, color: context.textMuted),
                  ),
                ],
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

    final detail = _detail!;
    final publicCases = detail.testCases.where((t) => !t.isHidden).toList();
    final hiddenCount = detail.testCases.where((t) => t.isHidden).length;
    final busy = _running || _submitting;

    return ListView(
      padding: const EdgeInsets.all(AppTokens.spaceLg),
      children: [
        DevCard(
          padding: const EdgeInsets.all(14),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Wrap(
                spacing: 6,
                runSpacing: 6,
                children: [
                  DotBadge(
                    label: s.difficulty(detail.difficulty),
                    dotColor: _difficultyColor(detail.difficulty),
                    compact: true,
                  ),
                  DotBadge(label: '+${detail.xpReward} XP', dotColor: AppTokens.warning, compact: true),
                  if (detail.isPassed)
                    DotBadge(label: s.t('Đã vượt qua', 'Passed'), dotColor: AppTokens.success, compact: true),
                ],
              ),
              const SizedBox(height: 12),
              MarkdownBody(
                data: detail.descriptionMarkdown.isNotEmpty
                    ? detail.descriptionMarkdown
                    : detail.shortDescription,
                selectable: true,
                styleSheet: MarkdownStyleSheet.fromTheme(Theme.of(context)).copyWith(
                  p: TextStyle(fontSize: 13.5, height: 1.5, color: context.textPrimary),
                  code: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12.5,
                    color: context.textPrimary,
                    backgroundColor: context.subtleColor,
                  ),
                  codeblockDecoration: BoxDecoration(
                    color: context.subtleColor,
                    borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                    border: Border.all(color: context.borderSubtle, width: 1),
                  ),
                ),
              ),
            ],
          ),
        ),
        if (publicCases.isNotEmpty || hiddenCount > 0) ...[
          const SizedBox(height: AppTokens.spaceMd),
          DevCard(
            padding: const EdgeInsets.all(14),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  s.t('Test Cases công khai', 'Sample Test Cases'),
                  style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
                ),
                const SizedBox(height: 8),
                for (var i = 0; i < publicCases.length; i++) ...[
                  Container(
                    width: double.infinity,
                    padding: const EdgeInsets.all(10),
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                      border: Border.all(color: context.borderSubtle, width: 1),
                    ),
                    child: Text(
                      'Case ${i + 1}\n'
                      'Input: ${publicCases[i].input.isEmpty ? "(none)" : publicCases[i].input}\n'
                      'Expected: ${publicCases[i].expectedOutput}',
                      style: TextStyle(
                        fontFamily: AppTokens.monoFontFamily,
                        fontSize: 12,
                        height: 1.45,
                        color: context.textPrimary,
                      ),
                    ),
                  ),
                  if (i < publicCases.length - 1) const SizedBox(height: 8),
                ],
                if (hiddenCount > 0) ...[
                  if (publicCases.isNotEmpty) const SizedBox(height: 8),
                  Row(
                    children: [
                      Icon(Icons.lock_outline_rounded, size: 15, color: context.textMuted),
                      const SizedBox(width: 6),
                      Expanded(
                        child: Text(
                          s.t(
                            '$hiddenCount test case ẩn sẽ được chấm trên máy chủ.',
                            '$hiddenCount hidden test cases evaluated on the server.',
                          ),
                          style: TextStyle(fontSize: 12, color: context.textMuted),
                        ),
                      ),
                    ],
                  ),
                ],
              ],
            ),
          ),
        ],
        if (!auth.isAuthenticated) ...[
          const SizedBox(height: AppTokens.spaceMd),
          DevCard(
            borderColor: AppTokens.info.withAlpha(115),
            padding: const EdgeInsets.all(12),
            child: Text(
              s.t(
                'Chế độ khách: bạn vẫn có thể nộp bài chấm điểm, nhưng hãy đăng nhập ở tab Tài khoản để lưu lịch sử và nhận XP.',
                'Guest mode: you can run and submit challenges, but sign in on the Account tab to save history and earn XP.',
              ),
              style: TextStyle(fontSize: 12.5, color: context.textSecondary, height: 1.4),
            ),
          ),
        ],
        const SizedBox(height: AppTokens.spaceMd),
        DevCard(
          padding: const EdgeInsets.all(12),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Row(
                children: [
                  Icon(Icons.code_rounded, size: 16, color: context.textMuted),
                  const SizedBox(width: 6),
                  Text(
                    'Solution.cs',
                    style: TextStyle(
                      fontFamily: AppTokens.monoFontFamily,
                      fontSize: 12,
                      fontWeight: FontWeight.w600,
                      color: context.textSecondary,
                    ),
                  ),
                  const Spacer(),
                  TextButton(
                    onPressed: busy ? null : _resetStarter,
                    child: Text(s.reset),
                  ),
                ],
              ),
              TextField(
                controller: _codeController,
                minLines: 9,
                maxLines: 16,
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 12.5,
                  height: 1.5,
                  color: context.textPrimary,
                ),
                decoration: InputDecoration(
                  fillColor: context.subtleColor,
                  filled: true,
                ),
              ),
              const SizedBox(height: 12),
              Row(
                children: [
                  Expanded(
                    child: OutlinedButton.icon(
                      onPressed: busy ? null : _runScratch,
                      icon: _running
                          ? const SizedBox(
                              width: 14,
                              height: 14,
                              child: CircularProgressIndicator(strokeWidth: 2),
                            )
                          : const Icon(Icons.play_arrow_rounded, size: 18),
                      label: Text(s.t('Chạy thử', 'Run')),
                    ),
                  ),
                  const SizedBox(width: 8),
                  Expanded(
                    child: ElevatedButton.icon(
                      onPressed: busy ? null : _submitSolution,
                      icon: _submitting
                          ? const SizedBox(
                              width: 14,
                              height: 14,
                              child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                            )
                          : const Icon(Icons.send_rounded, size: 16),
                      label: Text(s.t('Nộp bài', 'Submit')),
                    ),
                  ),
                ],
              ),
            ],
          ),
        ),
        if (_submitResult != null) ...[
          const SizedBox(height: AppTokens.spaceMd),
          _buildJudgeResultCard(context, s, _submitResult!),
        ],
        if (_runResult != null) ...[
          const SizedBox(height: AppTokens.spaceMd),
          _buildRunOutputCard(context, s, _runResult!),
        ],
        if (_explainResult != null) ...[
          const SizedBox(height: AppTokens.spaceMd),
          _buildExplainCard(context, s, _explainResult!),
        ],
      ],
    );
  }

  Widget _buildJudgeResultCard(
    BuildContext context,
    AppStrings s,
    ChallengeSubmissionResult res,
  ) {
    final accent = res.allPassed ? AppTokens.success : AppTokens.danger;
    final hasCompileError = res.compileError?.trim().isNotEmpty == true;

    return DevCard(
      borderColor: accent.withAlpha(140),
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Row(
            children: [
              DotBadge(
                label: res.allPassed
                    ? s.t('Đạt tất cả', 'All Passed')
                    : s.t('Chưa đạt', 'Failed'),
                dotColor: accent,
                compact: true,
              ),
              const SizedBox(width: 8),
              Text(
                '${res.passedTestsCount}/${res.totalTestsCount}',
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 12.5,
                  fontWeight: FontWeight.w700,
                  color: context.textPrimary,
                ),
              ),
              const Spacer(),
              if (res.xpEarned > 0)
                Padding(
                  padding: const EdgeInsets.only(right: 8),
                  child: DotBadge(
                    label: '+${res.xpEarned} XP',
                    dotColor: AppTokens.warning,
                    compact: true,
                  ),
                ),
              Text(
                '${res.executionTimeMs} ms',
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 11.5,
                  color: context.textMuted,
                ),
              ),
            ],
          ),
          if (hasCompileError) ...[
            const SizedBox(height: 10),
            Container(
              padding: const EdgeInsets.all(10),
              decoration: BoxDecoration(
                color: context.subtleColor,
                borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                border: Border.all(color: context.borderSubtle, width: 1),
              ),
              child: SelectableText(
                res.compileError!.trim(),
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 12,
                  color: AppTokens.danger,
                  height: 1.45,
                ),
              ),
            ),
            const SizedBox(height: 8),
            OutlinedButton.icon(
              onPressed: _askingAtus ? null : () => _askAtusExplain(res.compileError!),
              icon: const Icon(Icons.troubleshoot_rounded, size: 16),
              label: Text(s.t('Hỏi Atus giải thích lỗi', 'Ask Atus: Explain Error')),
            ),
          ],
          if (res.details.isNotEmpty) ...[
            const SizedBox(height: 10),
            for (var i = 0; i < res.details.length; i++) ...[
              _buildTestCaseRow(context, s, res.details[i]),
              if (i < res.details.length - 1) const SizedBox(height: 6),
            ],
          ],
        ],
      ),
    );
  }

  Widget _buildTestCaseRow(
    BuildContext context,
    AppStrings s,
    TestCaseEvalItem tc,
  ) {
    final color = tc.passed ? AppTokens.success : AppTokens.danger;
    return Container(
      padding: const EdgeInsets.all(10),
      decoration: BoxDecoration(
        color: context.subtleColor,
        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
        border: Border.all(color: color.withAlpha(90), width: 1),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              DotBadge(
                label: tc.isHidden
                    ? s.t('Test ẩn #${tc.testIndex}', 'Hidden #${tc.testIndex}')
                    : 'Case #${tc.testIndex}',
                dotColor: color,
                compact: true,
              ),
              const Spacer(),
              Text(
                tc.passed ? s.t('Đạt', 'Pass') : s.t('Lỗi', 'Fail'),
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 11.5,
                  fontWeight: FontWeight.w700,
                  color: color,
                ),
              ),
            ],
          ),
          if (!tc.isHidden) ...[
            const SizedBox(height: 6),
            Text(
              'Expected: ${tc.expected}\nActual: ${tc.actual}',
              style: TextStyle(
                fontFamily: AppTokens.monoFontFamily,
                fontSize: 11.5,
                color: context.textSecondary,
                height: 1.4,
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildRunOutputCard(
    BuildContext context,
    AppStrings s,
    CodeExecutionResult res,
  ) {
    final ok = res.isSuccess && !res.isTimeout;
    final accent = ok ? AppTokens.info : AppTokens.danger;
    final body = ok
        ? (res.output.trim().isEmpty ? s.t('(Không có stdout)', '(No stdout)') : res.output.trimRight())
        : (res.error?.trim().isNotEmpty == true ? res.error!.trim() : res.output.trim());

    return DevCard(
      borderColor: accent.withAlpha(115),
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Row(
            children: [
              DotBadge(
                label: s.t('Kết quả chạy thử', 'Run Output'),
                dotColor: accent,
                compact: true,
              ),
              const Spacer(),
              Text(
                '${res.executionTimeMs} ms',
                style: TextStyle(fontFamily: AppTokens.monoFontFamily, fontSize: 11.5, color: context.textMuted),
              ),
            ],
          ),
          const SizedBox(height: 8),
          Container(
            padding: const EdgeInsets.all(10),
            decoration: BoxDecoration(
              color: context.subtleColor,
              borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              border: Border.all(color: context.borderSubtle, width: 1),
            ),
            child: SelectableText(
              body,
              style: TextStyle(
                fontFamily: AppTokens.monoFontFamily,
                fontSize: 12,
                height: 1.45,
                color: ok ? context.textPrimary : AppTokens.danger,
              ),
            ),
          ),
          if (!ok && body.isNotEmpty) ...[
            const SizedBox(height: 8),
            OutlinedButton.icon(
              onPressed: _askingAtus ? null : () => _askAtusExplain(body),
              icon: const Icon(Icons.troubleshoot_rounded, size: 16),
              label: Text(s.t('Hỏi Atus giải thích lỗi', 'Ask Atus: Explain Error')),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildExplainCard(
    BuildContext context,
    AppStrings s,
    AiExplainErrorResult res,
  ) {
    return DevCard(
      borderColor: AppTokens.primary.withAlpha(115),
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          DotBadge(
            label: res.errorCode?.isNotEmpty == true ? 'Atus • ${res.errorCode}' : 'Atus AI',
            dotColor: AppTokens.primary,
            compact: true,
          ),
          if (res.errorTitle.isNotEmpty) ...[
            const SizedBox(height: 8),
            Text(
              res.errorTitle,
              style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
            ),
          ],
          if (res.explanation.isNotEmpty) ...[
            const SizedBox(height: 6),
            Text(res.explanation, style: TextStyle(fontSize: 13, color: context.textSecondary, height: 1.45)),
          ],
          if (res.howToFix.isNotEmpty) ...[
            const SizedBox(height: 8),
            Text(res.howToFix, style: TextStyle(fontSize: 13, color: context.textSecondary, height: 1.45)),
          ],
        ],
      ),
    );
  }
}
