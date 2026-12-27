import 'dart:async';
import 'package:flutter/material.dart';
import 'package:flutter_markdown_plus/flutter_markdown_plus.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

class _CSharpTemplate {
  const _CSharpTemplate(this.labelVi, this.labelEn, this.code);
  final String labelVi;
  final String labelEn;
  final String code;

  String label(AppStrings s) => s.t(labelVi, labelEn);
}

const List<_CSharpTemplate> _templates = [
  _CSharpTemplate(
    'Hello .NET',
    'Hello .NET',
    'Console.WriteLine("Hello from .NET 10!");\n'
        'var nums = new[] { 1, 2, 3, 4, 5 };\n'
        'Console.WriteLine(\$"Sum = {nums.Sum()}");',
  ),
  _CSharpTemplate(
    'Chuỗi LINQ',
    'LINQ Pipeline',
    'var scores = new[] { 55, 82, 91, 67, 96, 74 };\n'
        'var top = scores\n'
        '    .Where(x => x >= 80)\n'
        '    .OrderByDescending(x => x)\n'
        '    .ToList();\n'
        'Console.WriteLine("Top: " + string.Join(", ", top));',
  ),
  _CSharpTemplate(
    'Records',
    'Records',
    'var a = new Point(3, 4);\n'
        'var b = a with { Y = 10 };\n'
        'Console.WriteLine(a);\n'
        'Console.WriteLine(b);\n'
        'record Point(int X, int Y);',
  ),
  _CSharpTemplate(
    'Span<T>',
    'Span<T>',
    'ReadOnlySpan<char> token = "NET-2026".AsSpan();\n'
        'int dash = token.IndexOf(\'-\');\n'
        'int year = int.Parse(token[(dash + 1)..]);\n'
        'Console.WriteLine(\$"Year = {year}");',
  ),
];

/// Interactive C# 14 Roslyn Playground backed by POST /Playground/Execute
/// with offline draft persistence and inline Ask Atus diagnostics/review.
class CodePlaygroundScreen extends ConsumerStatefulWidget {
  const CodePlaygroundScreen({super.key});

  @override
  ConsumerState<CodePlaygroundScreen> createState() => _CodePlaygroundScreenState();
}

class _CodePlaygroundScreenState extends ConsumerState<CodePlaygroundScreen> {
  final TextEditingController _codeController = TextEditingController();
  Timer? _draftTimer;

  int _selectedTemplateIndex = 0;
  bool _running = false;
  bool _askingAtus = false;
  bool _draftSaved = false;
  CodeExecutionResult? _result;
  AiExplainErrorResult? _explainResult;
  AiChatResult? _reviewResult;

  @override
  void initState() {
    super.initState();
    final prefs = ref.read(sharedPrefsProvider);
    final savedTpl = prefs.getInt(PrefKeys.playgroundDraftTemplate) ?? 0;
    _selectedTemplateIndex = (savedTpl >= 0 && savedTpl < _templates.length) ? savedTpl : 0;
    final savedDraft = prefs.getString(PrefKeys.playgroundDraftCode);
    if (savedDraft != null && savedDraft.isNotEmpty) {
      _codeController.text = savedDraft;
      _draftSaved = savedDraft != _templates[_selectedTemplateIndex].code;
    } else {
      _codeController.text = _templates[_selectedTemplateIndex].code;
    }
    _codeController.addListener(_onCodeChanged);
  }

  void _onCodeChanged() {
    if (mounted) {
      setState(() => _draftSaved = false);
    }
    _draftTimer?.cancel();
    _draftTimer = Timer(const Duration(milliseconds: 300), () async {
      final prefs = ref.read(sharedPrefsProvider);
      await prefs.setString(PrefKeys.playgroundDraftCode, _codeController.text);
      await prefs.setInt(PrefKeys.playgroundDraftTemplate, _selectedTemplateIndex);
      if (mounted) {
        setState(() => _draftSaved = true);
      }
    });
  }

  @override
  void dispose() {
    _draftTimer?.cancel();
    _codeController.removeListener(_onCodeChanged);
    _codeController.dispose();
    super.dispose();
  }

  Future<void> _selectTemplate(int idx, {bool clearDraft = true}) async {
    _draftTimer?.cancel();
    setState(() {
      _selectedTemplateIndex = idx;
      _codeController.removeListener(_onCodeChanged);
      _codeController.text = _templates[idx].code;
      _codeController.addListener(_onCodeChanged);
      _result = null;
      _explainResult = null;
      _reviewResult = null;
      _draftSaved = false;
    });
    if (clearDraft) {
      final prefs = ref.read(sharedPrefsProvider);
      await prefs.remove(PrefKeys.playgroundDraftCode);
      await prefs.setInt(PrefKeys.playgroundDraftTemplate, idx);
    }
  }

  Future<void> _runCode() async {
    final code = _codeController.text.trim();
    if (code.isEmpty || _running) return;
    setState(() {
      _running = true;
      _explainResult = null;
      _reviewResult = null;
    });

    final res = await ref.read(apiClientProvider).executeCSharpCode(code);
    if (!mounted) return;
    setState(() {
      _result = res;
      _running = false;
    });
  }

  Future<void> _askAtus(AppStrings s, CodeExecutionResult res) async {
    if (_askingAtus) return;
    final code = _codeController.text.trim();
    final ok = res.isSuccess && !res.isTimeout;
    setState(() {
      _askingAtus = true;
      _explainResult = null;
      _reviewResult = null;
    });

    final api = ref.read(apiClientProvider);
    if (!ok) {
      final errorText = (res.error?.trim().isNotEmpty == true)
          ? res.error!.trim()
          : (res.isTimeout
              ? s.t('Mã chạy quá thời gian giới hạn (timeout).', 'Execution timed out.')
              : res.output.trim());
      final explanation = await api.explainCodeError(
        errorMessage: errorText,
        sourceCode: code,
      );
      if (!mounted) return;
      setState(() {
        _explainResult = explanation;
        _askingAtus = false;
      });
    } else {
      final prompt = s.t(
        'Hãy phân tích độ phức tạp Big-O và gợi ý tối ưu ngắn gọn cho đoạn mã C# này:\n```csharp\n$code\n```',
        'Briefly analyze the Big-O complexity and suggest improvements for this C# snippet:\n```csharp\n$code\n```',
      );
      final chat = await api.askAiTutor(message: prompt, codeContext: code);
      if (!mounted) return;
      setState(() {
        _reviewResult = chat;
        _askingAtus = false;
      });
    }
  }

  bool _looksLikeNetworkError(CodeExecutionResult res) {
    final err = (res.error ?? '').toLowerCase();
    return err.contains('socketexception') ||
        err.contains('failed host lookup') ||
        err.contains('connection refused') ||
        err.contains('clientexception') ||
        err.contains('timeoutexception');
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final canRun = !_running && _codeController.text.trim().isNotEmpty;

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
        title: Text(s.t('Thực hành C#', 'C# Playground')),
        actions: const [
          Padding(
            padding: EdgeInsets.only(right: AppTokens.spaceMd),
            child: Center(
              child: DotBadge(
                label: 'Roslyn',
                dotColor: AppTokens.primary,
                compact: true,
              ),
            ),
          ),
        ],
      ),
      body: SafeArea(
        top: false,
        child: ListView(
          padding: const EdgeInsets.all(AppTokens.spaceLg),
          children: [
            SizedBox(
              height: 36,
              child: ListView.separated(
                scrollDirection: Axis.horizontal,
                itemCount: _templates.length,
                separatorBuilder: (_, __) => const SizedBox(width: AppTokens.spaceSm),
                itemBuilder: (context, idx) {
                  final tpl = _templates[idx];
                  final active = idx == _selectedTemplateIndex;
                  return Material(
                    color: active ? AppTokens.primary : context.surfaceColor,
                    borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                    child: InkWell(
                      borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                      onTap: () => _selectTemplate(idx),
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
                          tpl.label(s),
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
                        'Program.cs',
                        style: TextStyle(
                          fontFamily: AppTokens.monoFontFamily,
                          fontSize: 12,
                          fontWeight: FontWeight.w600,
                          color: context.textSecondary,
                        ),
                      ),
                      const Spacer(),
                      if (_draftSaved) ...[
                        Icon(Icons.cloud_done_outlined, size: 14, color: context.textMuted),
                        const SizedBox(width: 4),
                        Text(
                          s.t('Đã lưu nháp', 'Draft saved'),
                          style: TextStyle(
                            fontFamily: AppTokens.monoFontFamily,
                            fontSize: 11,
                            color: context.textMuted,
                          ),
                        ),
                        const SizedBox(width: 8),
                      ],
                      Text(
                        'C# 14',
                        style: TextStyle(
                          fontFamily: AppTokens.monoFontFamily,
                          fontSize: 12,
                          color: context.textMuted,
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 10),
                  TextField(
                    controller: _codeController,
                    minLines: 8,
                    maxLines: 14,
                    style: TextStyle(
                      fontFamily: AppTokens.monoFontFamily,
                      fontSize: 13,
                      height: 1.5,
                      color: context.textPrimary,
                    ),
                    decoration: InputDecoration(
                      fillColor: context.subtleColor,
                      filled: true,
                      hintText: s.t('Nhập mã nguồn C#...', 'Write C# code here...'),
                    ),
                  ),
                  const SizedBox(height: 12),
                  Row(
                    children: [
                      Expanded(
                        child: ElevatedButton.icon(
                          onPressed: canRun ? _runCode : null,
                          icon: _running
                              ? const SizedBox(
                                  width: 16,
                                  height: 16,
                                  child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                                )
                              : const Icon(Icons.play_arrow_rounded, size: 18),
                          label: Text(s.t('Chạy mã C#', 'Run C# Code')),
                        ),
                      ),
                      const SizedBox(width: 8),
                      OutlinedButton(
                        onPressed: _running ? null : () => _selectTemplate(_selectedTemplateIndex),
                        child: Text(s.reset),
                      ),
                    ],
                  ),
                ],
              ),
            ),
            if (_result != null) ...[
              const SizedBox(height: AppTokens.spaceMd),
              _buildOutputCard(context, s, _result!),
            ],
            if (_explainResult != null) ...[
              const SizedBox(height: AppTokens.spaceMd),
              _buildExplainCard(context, s, _explainResult!),
            ],
            if (_reviewResult != null) ...[
              const SizedBox(height: AppTokens.spaceMd),
              _buildReviewCard(context, s, _reviewResult!),
            ],
          ],
        ),
      ),
    );
  }

  Widget _buildOutputCard(BuildContext context, AppStrings s, CodeExecutionResult res) {
    final ok = res.isSuccess && !res.isTimeout;
    final accent = ok ? AppTokens.success : AppTokens.danger;
    final statusLabel = res.isTimeout
        ? s.t('Quá thời gian', 'Timeout')
        : (ok ? s.t('Thành công', 'Success') : s.t('Lỗi', 'Error'));

    final outputText = ok
        ? (res.output.trim().isEmpty ? s.t('(Không có stdout)', '(No stdout)') : res.output.trimRight())
        : (res.error?.trim().isNotEmpty == true ? res.error!.trim() : res.output.trim());
    final isOffline = !ok && _looksLikeNetworkError(res);

    return DevCard(
      borderColor: accent.withAlpha(130),
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Row(
            children: [
              DotBadge(label: statusLabel, dotColor: accent, compact: true),
              const Spacer(),
              Text(
                '${res.executionTimeMs} ms',
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 12,
                  color: context.textMuted,
                ),
              ),
            ],
          ),
          const SizedBox(height: 10),
          Container(
            width: double.infinity,
            padding: const EdgeInsets.all(12),
            decoration: BoxDecoration(
              color: context.subtleColor,
              borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              border: Border.all(color: context.borderSubtle, width: 1),
            ),
            child: SelectableText(
              outputText,
              style: TextStyle(
                fontFamily: AppTokens.monoFontFamily,
                fontSize: 13,
                height: 1.5,
                color: ok ? context.textPrimary : AppTokens.danger,
              ),
            ),
          ),
          if (isOffline) ...[
            const SizedBox(height: 8),
            Text(
              s.t(
                'Bản nháp của bạn đã được lưu ngoại tuyến. Hãy kiểm tra URL máy chủ API trong Cài đặt khi có mạng.',
                'Your draft is saved offline. Check your API server URL in Settings once back online.',
              ),
              style: TextStyle(fontSize: 12.5, color: context.textSecondary, height: 1.4),
            ),
          ],
          const SizedBox(height: 10),
          OutlinedButton.icon(
            onPressed: _askingAtus ? null : () => _askAtus(s, res),
            icon: _askingAtus
                ? SizedBox(
                    width: 14,
                    height: 14,
                    child: CircularProgressIndicator(strokeWidth: 2, color: context.textSecondary),
                  )
                : Icon(
                    ok ? Icons.auto_awesome_outlined : Icons.troubleshoot_rounded,
                    size: 16,
                  ),
            label: Text(
              ok
                  ? s.t('Atus: Phân tích Big-O & Review', 'Atus: Review & Big-O')
                  : s.t('Hỏi Atus giải thích lỗi', 'Ask Atus: Explain Error'),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildExplainCard(BuildContext context, AppStrings s, AiExplainErrorResult res) {
    final accent = res.success ? AppTokens.primary : AppTokens.danger;
    return DevCard(
      borderColor: accent.withAlpha(115),
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              DotBadge(
                label: res.errorCode?.isNotEmpty == true ? 'Atus • ${res.errorCode}' : 'Atus AI',
                dotColor: accent,
                compact: true,
              ),
              if (res.lineNumber != null) ...[
                const SizedBox(width: 8),
                Text(
                  s.t('Dòng ${res.lineNumber}', 'Line ${res.lineNumber}'),
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12,
                    color: context.textMuted,
                  ),
                ),
              ],
            ],
          ),
          if (res.errorTitle.isNotEmpty) ...[
            const SizedBox(height: 10),
            Text(
              res.errorTitle,
              style: Theme.of(context).textTheme.titleSmall?.copyWith(
                    color: context.textPrimary,
                    fontWeight: FontWeight.w600,
                  ),
            ),
          ],
          if (res.explanation.isNotEmpty) ...[
            const SizedBox(height: 6),
            Text(
              res.explanation,
              style: TextStyle(fontSize: 13, height: 1.5, color: context.textSecondary),
            ),
          ],
          if (res.howToFix.isNotEmpty) ...[
            const SizedBox(height: 10),
            Text(
              s.t('Cách khắc phục', 'How to fix'),
              style: TextStyle(fontSize: 12, fontWeight: FontWeight.w700, color: context.textPrimary),
            ),
            const SizedBox(height: 4),
            Text(
              res.howToFix,
              style: TextStyle(fontSize: 13, height: 1.5, color: context.textSecondary),
            ),
          ],
          if (res.suggestedFixCode?.trim().isNotEmpty == true) ...[
            const SizedBox(height: 10),
            Container(
              width: double.infinity,
              padding: const EdgeInsets.all(10),
              decoration: BoxDecoration(
                color: context.subtleColor,
                borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                border: Border.all(color: context.borderSubtle, width: 1),
              ),
              child: SelectableText(
                res.suggestedFixCode!.trim(),
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 12.5,
                  height: 1.45,
                  color: context.textPrimary,
                ),
              ),
            ),
          ],
          if (res.proTip?.trim().isNotEmpty == true) ...[
            const SizedBox(height: 8),
            Text(
              '${s.t('Mẹo:', 'Tip:')} ${res.proTip!.trim()}',
              style: TextStyle(fontSize: 12.5, color: context.textMuted, height: 1.4),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildReviewCard(BuildContext context, AppStrings s, AiChatResult res) {
    final accent = res.success ? AppTokens.info : AppTokens.danger;
    return DevCard(
      borderColor: accent.withAlpha(115),
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              DotBadge(label: s.t('Atus • Đánh giá', 'Atus • Review'), dotColor: accent, compact: true),
              if (res.modelUsed?.isNotEmpty == true) ...[
                const Spacer(),
                Text(
                  res.modelUsed!,
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 11,
                    color: context.textMuted,
                  ),
                ),
              ],
            ],
          ),
          const SizedBox(height: 10),
          MarkdownBody(
            data: res.responseMarkdown,
            selectable: true,
            styleSheet: MarkdownStyleSheet.fromTheme(Theme.of(context)).copyWith(
              p: TextStyle(fontSize: 13, height: 1.5, color: context.textPrimary),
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
    );
  }
}
