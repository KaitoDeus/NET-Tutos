import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

class _CSharpTemplate {
  const _CSharpTemplate(this.label, this.code);
  final String label;
  final String code;
}

const List<_CSharpTemplate> _templates = [
  _CSharpTemplate(
    'Hello .NET',
    'Console.WriteLine("Hello from .NET 10!");\n'
        'var nums = new[] { 1, 2, 3, 4, 5 };\n'
        'Console.WriteLine(\$"Sum = {nums.Sum()}");',
  ),
  _CSharpTemplate(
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
    'var a = new Point(3, 4);\n'
        'var b = a with { Y = 10 };\n'
        'Console.WriteLine(a);\n'
        'Console.WriteLine(b);\n'
        'record Point(int X, int Y);',
  ),
  _CSharpTemplate(
    'Span<T>',
    'ReadOnlySpan<char> token = "NET-2026".AsSpan();\n'
        'int dash = token.IndexOf(\'-\');\n'
        'int year = int.Parse(token[(dash + 1)..]);\n'
        'Console.WriteLine(\$"Year = {year}");',
  ),
];

/// Interactive C# 14 Roslyn Playground backed by POST /Playground/Execute.
class CodePlaygroundScreen extends ConsumerStatefulWidget {
  const CodePlaygroundScreen({super.key});

  @override
  ConsumerState<CodePlaygroundScreen> createState() => _CodePlaygroundScreenState();
}

class _CodePlaygroundScreenState extends ConsumerState<CodePlaygroundScreen> {
  final TextEditingController _codeController = TextEditingController(text: _templates.first.code);
  int _selectedTemplateIndex = 0;
  bool _running = false;
  CodeExecutionResult? _result;

  @override
  void initState() {
    super.initState();
    _codeController.addListener(_onChanged);
  }

  void _onChanged() {
    if (mounted) setState(() {});
  }

  @override
  void dispose() {
    _codeController.removeListener(_onChanged);
    _codeController.dispose();
    super.dispose();
  }

  void _selectTemplate(int idx) {
    setState(() {
      _selectedTemplateIndex = idx;
      _codeController.text = _templates[idx].code;
      _result = null;
    });
  }

  Future<void> _runCode() async {
    final code = _codeController.text.trim();
    if (code.isEmpty || _running) return;
    setState(() => _running = true);

    final res = await ref.read(apiClientProvider).executeCSharpCode(code);
    if (!mounted) return;
    setState(() {
      _result = res;
      _running = false;
    });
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
        title: Text(s.t('C# Playground', 'C# Playground')),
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
                          tpl.label,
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
              _buildOutputCard(context, _result!),
            ],
          ],
        ),
      ),
    );
  }

  Widget _buildOutputCard(BuildContext context, CodeExecutionResult res) {
    final s = ref.watch(stringsProvider);
    final ok = res.isSuccess && !res.isTimeout;
    final accent = ok ? AppTokens.success : AppTokens.danger;
    final statusLabel = res.isTimeout
        ? s.t('Quá thời gian', 'Timeout')
        : (ok ? s.t('Thành công', 'Success') : s.t('Lỗi', 'Error'));

    final outputText = ok
        ? (res.output.trim().isEmpty ? s.t('(Không có stdout)', '(No stdout)') : res.output.trimRight())
        : (res.error?.trim().isNotEmpty == true ? res.error!.trim() : res.output.trim());

    return DevCard(
      borderColor: accent.withAlpha(130),
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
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
        ],
      ),
    );
  }
}
