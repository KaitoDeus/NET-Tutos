import 'dart:async';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Timed certification exam runner backed by /api/mobile/exams/take & /submit.
class ExamSessionScreen extends ConsumerStatefulWidget {
  const ExamSessionScreen({super.key, this.categoryId});

  final int? categoryId;

  @override
  ConsumerState<ExamSessionScreen> createState() => _ExamSessionScreenState();
}

class _ExamSessionScreenState extends ConsumerState<ExamSessionScreen> {
  Timer? _timer;
  bool _loading = true;
  bool _submitting = false;
  int _remainingSeconds = 0;
  int _elapsedSeconds = 0;
  String? _error;

  ExamSessionData? _session;
  ExamSubmitResult? _result;
  final Map<int, String> _answers = {};

  @override
  void initState() {
    super.initState();
    Future.microtask(_load);
  }

  @override
  void dispose() {
    _timer?.cancel();
    super.dispose();
  }

  Future<void> _load() async {
    final api = ref.read(apiClientProvider);
    final session = await api.startExamSession(categoryId: widget.categoryId);
    if (!mounted) return;
    if (session == null) {
      setState(() {
        _error = api.lastErrorMessage ?? 'Unable to load exam';
        _loading = false;
      });
      return;
    }
    setState(() {
      _session = session;
      _remainingSeconds = session.durationMinutes * 60;
      _loading = false;
    });
    _timer?.cancel();
    _timer = Timer.periodic(const Duration(seconds: 1), (_) {
      if (!mounted || _result != null) return;
      if (_remainingSeconds <= 1) {
        _timer?.cancel();
        _submit();
      } else {
        setState(() {
          _remainingSeconds--;
          _elapsedSeconds++;
        });
      }
    });
  }

  Future<void> _submit() async {
    final session = _session;
    if (session == null || _submitting || _result != null) return;
    _timer?.cancel();
    setState(() => _submitting = true);
    final api = ref.read(apiClientProvider);
    final res = await api.submitExam(
      categoryId: session.categoryId,
      examTitle: session.rawExamTitle,
      elapsedSeconds: _elapsedSeconds,
      questionIds: session.questions.map((q) => q.id).toList(),
      answers: _answers,
    );
    if (!mounted) return;
    if (res != null && res.isPassed) {
      await ref.read(authProvider.notifier).refreshProfile();
    }
    setState(() {
      _result = res;
      _error = res == null ? api.lastErrorMessage : null;
      _submitting = false;
    });
  }

  String _formatTime(int totalSeconds) {
    final m = (totalSeconds ~/ 60).toString().padLeft(2, '0');
    final sec = (totalSeconds % 60).toString().padLeft(2, '0');
    return '$m:$sec';
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);

    return Scaffold(
      appBar: AppBar(
        leading: IconButton(
          tooltip: s.back,
          icon: const Icon(Icons.arrow_back_rounded),
          onPressed: () => context.canPop() ? context.pop() : context.go('/exams'),
        ),
        title: Text(_session?.examTitle ?? s.t('Bài thi tính giờ', 'Timed Exam')),
        actions: [
          if (_session != null && _result == null)
            Padding(
              padding: const EdgeInsets.only(right: AppTokens.spaceMd),
              child: Center(
                child: DotBadge(
                  label: _formatTime(_remainingSeconds),
                  dotColor: _remainingSeconds < 60 ? AppTokens.danger : AppTokens.warning,
                  compact: true,
                ),
              ),
            ),
        ],
      ),
      body: SafeArea(
        top: false,
        child: _loading
            ? const Center(child: CircularProgressIndicator())
            : _result != null
                ? _buildResult(context, s, _result!)
                : _session == null
                    ? Center(
                        child: Padding(
                          padding: const EdgeInsets.all(24),
                          child: Text(_error ?? s.offlineEmpty, style: TextStyle(color: context.textSecondary)),
                        ),
                      )
                    : ListView(
                        padding: const EdgeInsets.all(AppTokens.spaceLg),
                        children: [
                          for (var i = 0; i < _session!.questions.length; i++) ...[
                            _buildQuestionCard(context, i, _session!.questions[i]),
                            const SizedBox(height: AppTokens.spaceMd),
                          ],
                          ElevatedButton.icon(
                            onPressed: _submitting ? null : _submit,
                            icon: _submitting
                                ? const SizedBox(
                                    width: 16,
                                    height: 16,
                                    child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                                  )
                                : const Icon(Icons.check_circle_outline_rounded, size: 18),
                            label: Text(s.t('Nộp bài thi', 'Submit Exam')),
                          ),
                        ],
                      ),
      ),
    );
  }

  Widget _buildQuestionCard(BuildContext context, int idx, ExamSessionQuestion q) {
    final options = [('A', q.optionA), ('B', q.optionB), ('C', q.optionC), ('D', q.optionD)];
    final selected = _answers[q.id];

    return DevCard(
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            '${idx + 1}. ${q.question}',
            style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary, height: 1.4),
          ),
          const SizedBox(height: 10),
          for (final (code, text) in options) ...[
            InkWell(
              onTap: () => setState(() => _answers[q.id] = code),
              borderRadius: BorderRadius.circular(AppTokens.radiusMd),
              child: Container(
                width: double.infinity,
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 9),
                margin: const EdgeInsets.only(bottom: 6),
                decoration: BoxDecoration(
                  color: selected == code ? context.primarySubtle : context.subtleColor,
                  borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                  border: Border.all(
                    color: selected == code ? AppTokens.primary : context.borderSubtle,
                    width: 1,
                  ),
                ),
                child: Text(
                  '$code. $text',
                  style: TextStyle(fontSize: 13, color: context.textPrimary),
                ),
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildResult(BuildContext context, AppStrings s, ExamSubmitResult res) {
    final accent = res.isPassed ? AppTokens.success : AppTokens.danger;
    return ListView(
      padding: const EdgeInsets.all(AppTokens.spaceLg),
      children: [
        DevCard(
          borderColor: accent.withAlpha(140),
          padding: const EdgeInsets.all(16),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              DotBadge(
                label: res.isPassed ? s.t('Đạt chứng chỉ', 'Passed') : s.t('Chưa đạt', 'Not Passed'),
                dotColor: accent,
                compact: true,
              ),
              const SizedBox(height: 8),
              Text(
                '${res.scorePercentage.toStringAsFixed(0)}% (${res.correctAnswers}/${res.totalQuestions})',
                style: Theme.of(context).textTheme.headlineSmall?.copyWith(color: context.textPrimary),
              ),
              if (res.certificateCode != null && res.certificateCode!.isNotEmpty) ...[
                const SizedBox(height: 6),
                Text(
                  '${s.t('Mã chứng chỉ:', 'Certificate:')} ${res.certificateCode}',
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12.5,
                    color: AppTokens.success,
                  ),
                ),
              ],
            ],
          ),
        ),
        const SizedBox(height: AppTokens.spaceMd),
        for (final q in res.questionResults) ...[
          DevCard(
            borderColor: (q.isCorrect ? AppTokens.success : AppTokens.danger).withAlpha(100),
            padding: const EdgeInsets.all(12),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(q.question, style: TextStyle(fontSize: 13, fontWeight: FontWeight.w600, color: context.textPrimary)),
                const SizedBox(height: 4),
                Text(
                  '${s.t('Chọn:', 'Picked:')} ${q.selectedOption.isEmpty ? "-" : q.selectedOption} • ${s.t('Đáp án:', 'Answer:')} ${q.correctOption}',
                  style: TextStyle(fontFamily: AppTokens.monoFontFamily, fontSize: 12, color: context.textSecondary),
                ),
                if (q.explanation.isNotEmpty) ...[
                  const SizedBox(height: 4),
                  Text(q.explanation, style: TextStyle(fontSize: 12.5, color: context.textMuted, height: 1.4)),
                ],
              ],
            ),
          ),
          const SizedBox(height: AppTokens.spaceSm),
        ],
      ],
    );
  }
}
