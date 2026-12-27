import 'package:flutter/material.dart';
import 'package:flutter_markdown_plus/flutter_markdown_plus.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

class TutorialDetailScreen extends ConsumerStatefulWidget {
  const TutorialDetailScreen({super.key, required this.slug});

  final String slug;

  @override
  ConsumerState<TutorialDetailScreen> createState() => _TutorialDetailScreenState();
}

class _TutorialDetailScreenState extends ConsumerState<TutorialDetailScreen> {
  static const Color _darkPrimaryText = Color(0xFFB4A1F7);
  static const Color _successTintLight = Color(0x1410B981);
  static const Color _successTintDark = Color(0x2410B981);
  static const Color _dangerTintLight = Color(0x14EF4444);
  static const Color _dangerTintDark = Color(0x24EF4444);
  static const Color _warningBgLight = Color(0x14F59E0B);
  static const Color _warningBgDark = Color(0x1FF59E0B);
  static const Color _warningBorder = Color(0x59F59E0B);

  TutorialDetail? _detail;
  bool _loading = true;
  bool _usedCache = false;
  bool _togglingComplete = false;
  bool _skipNextRefreshTick = false;
  String? _errorMessage;

  String? _feedbackMessage;
  bool _feedbackIsError = false;
  bool _feedbackNeedsLogin = false;

  final Map<int, String> _selectedOptions = {};
  final Set<int> _checkedQuestions = {};
  bool _submittingQuiz = false;
  QuizSubmitResult? _quizSubmitResult;

  @override
  void initState() {
    super.initState();
    _loadDetail();
  }

  Future<void> _loadDetail({bool silent = false}) async {
    final api = ref.read(apiClientProvider);
    if (!silent && mounted) {
      setState(() {
        _loading = true;
        _errorMessage = null;
      });
    }

    final detail = await api.getTutorialDetail(widget.slug);
    final usedCache = api.lastCallUsedCache;
    final error = api.lastErrorMessage;

    if (!mounted) return;
    setState(() {
      _detail = detail;
      _usedCache = usedCache;
      _errorMessage = detail == null ? error : null;
      _loading = false;
    });
  }

  Future<void> _toggleComplete() async {
    final detail = _detail;
    if (detail == null || _togglingComplete) return;

    final api = ref.read(apiClientProvider);
    final s = ref.read(stringsProvider);

    setState(() {
      _togglingComplete = true;
      _feedbackMessage = null;
      _feedbackNeedsLogin = false;
    });

    final result = await api.toggleCompleteTutorial(detail.id);
    if (!mounted) return;

    if (result.isSuccess) {
      ref.read(authProvider.notifier).syncUserStats(
            totalXp: result.totalXp,
            streakDays: result.streakDays,
          );
      _skipNextRefreshTick = true;
      ref.read(dataRefreshTickProvider.notifier).state++;

      final msg = result.isCompleted && result.xpEarned > 0
          ? '+${result.xpEarned} XP · ${result.message.isNotEmpty ? result.message : s.t('Đã hoàn thành bài học!', 'Lesson marked complete!')}'
          : (result.message.isNotEmpty
              ? result.message
              : (result.isCompleted
                  ? s.t('Đã đánh dấu hoàn thành.', 'Marked as completed.')
                  : s.t('Đã bỏ đánh dấu hoàn thành.', 'Unmarked as completed.')));

      setState(() {
        _detail = detail.copyWith(isCompleted: result.isCompleted);
        _togglingComplete = false;
        _feedbackMessage = msg;
        _feedbackIsError = false;
        _feedbackNeedsLogin = false;
      });
    } else {
      setState(() {
        _togglingComplete = false;
        _feedbackMessage = result.message;
        _feedbackIsError = true;
        _feedbackNeedsLogin = !api.isAuthenticated;
      });
    }
  }

  Future<void> _submitQuizToServer() async {
    final detail = _detail;
    if (detail == null || detail.quizzes.isEmpty || _submittingQuiz) return;

    final api = ref.read(apiClientProvider);
    final s = ref.read(stringsProvider);

    setState(() {
      _submittingQuiz = true;
      _quizSubmitResult = null;
    });

    final result = await api.submitTutorialQuiz(detail.id, _selectedOptions);
    if (!mounted) return;

    if (result.isSuccess) {
      ref.read(authProvider.notifier).syncUserStats(
            totalXp: result.totalXp,
            streakDays: result.streakDays,
          );
      setState(() {
        _submittingQuiz = false;
        _quizSubmitResult = result;
        for (final q in detail.quizzes) {
          _checkedQuestions.add(q.id);
        }
      });
    } else {
      setState(() {
        _submittingQuiz = false;
        _quizSubmitResult = result;
      });
      if (!api.isAuthenticated) {
        setState(() {
          _feedbackMessage = s.t(
            'Đăng nhập để nộp quiz lên máy chủ và nhận +10 XP.',
            'Sign in to submit quizzes and earn +10 XP.',
          );
          _feedbackIsError = true;
          _feedbackNeedsLogin = true;
        });
      }
    }
  }

  Color _difficultyDotColor(String difficulty) {
    return switch (difficulty.trim().toLowerCase()) {
      'intermediate' => AppTokens.warning,
      'advanced' => AppTokens.info,
      _ => AppTokens.success,
    };
  }

  MarkdownStyleSheet _buildMarkdownStyle(BuildContext context, double fontSize) {
    final isDark = context.isDark;
    final accent = isDark ? _darkPrimaryText : AppTokens.primary;
    final codeSize = (fontSize - 1.5).clamp(12.0, 15.0);

    return MarkdownStyleSheet(
      p: TextStyle(
        fontSize: fontSize,
        fontWeight: FontWeight.w400,
        height: 1.65,
        color: context.textPrimary,
      ),
      pPadding: const EdgeInsets.only(bottom: 8),
      h1: TextStyle(
        fontSize: fontSize + 7,
        fontWeight: FontWeight.w700,
        height: 1.3,
        letterSpacing: -0.3,
        color: context.textPrimary,
      ),
      h1Padding: const EdgeInsets.only(top: 12, bottom: 6),
      h2: TextStyle(
        fontSize: fontSize + 4.5,
        fontWeight: FontWeight.w700,
        height: 1.35,
        letterSpacing: -0.2,
        color: context.textPrimary,
      ),
      h2Padding: const EdgeInsets.only(top: 16, bottom: 6),
      h3: TextStyle(
        fontSize: fontSize + 2,
        fontWeight: FontWeight.w600,
        height: 1.4,
        color: context.textPrimary,
      ),
      h3Padding: const EdgeInsets.only(top: 14, bottom: 4),
      h4: TextStyle(
        fontSize: fontSize + 0.5,
        fontWeight: FontWeight.w600,
        height: 1.45,
        color: context.textPrimary,
      ),
      strong: TextStyle(
        fontSize: fontSize,
        fontWeight: FontWeight.w700,
        color: context.textPrimary,
      ),
      em: TextStyle(
        fontSize: fontSize,
        fontStyle: FontStyle.italic,
        color: context.textPrimary,
      ),
      a: TextStyle(
        color: accent,
        decoration: TextDecoration.underline,
        decorationColor: accent,
      ),
      code: TextStyle(
        fontFamily: AppTokens.monoFontFamily,
        fontSize: codeSize,
        height: 1.5,
        color: context.textPrimary,
        backgroundColor: context.subtleColor,
      ),
      codeblockPadding: const EdgeInsets.all(12),
      codeblockDecoration: BoxDecoration(
        color: context.subtleColor,
        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
        border: Border.all(color: context.borderSubtle, width: 1),
      ),
      blockquote: TextStyle(
        fontSize: fontSize,
        height: 1.6,
        color: context.textSecondary,
      ),
      blockquotePadding: const EdgeInsets.fromLTRB(12, 10, 12, 10),
      blockquoteDecoration: BoxDecoration(
        color: context.subtleColor,
        border: const Border(left: BorderSide(color: AppTokens.primary, width: 3)),
      ),
      listBullet: TextStyle(
        fontSize: fontSize,
        color: context.textSecondary,
      ),
      listIndent: 20,
      blockSpacing: 12,
      tableBorder: TableBorder.all(color: context.borderSubtle, width: 1),
      tableHead: TextStyle(
        fontSize: codeSize,
        fontWeight: FontWeight.w700,
        color: context.textPrimary,
      ),
      tableBody: TextStyle(
        fontSize: codeSize,
        height: 1.45,
        color: context.textPrimary,
      ),
      tableHeadCellsDecoration: BoxDecoration(color: context.subtleColor),
      tableCellsPadding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
      horizontalRuleDecoration: BoxDecoration(
        border: Border(top: BorderSide(color: context.borderSubtle, width: 1)),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final fontSize = ref.watch(readerFontSizeProvider);

    ref.listen<int>(dataRefreshTickProvider, (_, __) {
      if (_skipNextRefreshTick) {
        _skipNextRefreshTick = false;
        return;
      }
      _loadDetail(silent: _detail != null);
    });

    final detail = _detail;

    return Scaffold(
      appBar: AppBar(
        leading: IconButton(
          tooltip: s.back,
          icon: const Icon(Icons.arrow_back_rounded),
          onPressed: () {
            if (context.canPop()) {
              context.pop();
            } else {
              context.go('/lessons');
            }
          },
        ),
        titleSpacing: 0,
        title: Text(
          detail == null || detail.categoryName.trim().isEmpty
              ? s.tabLessons
              : detail.categoryName.trim(),
          maxLines: 1,
          overflow: TextOverflow.ellipsis,
        ),
      ),
      body: SafeArea(
        top: false,
        child: _buildBody(context, s, fontSize, detail),
      ),
    );
  }

  Widget _buildBody(
    BuildContext context,
    AppStrings s,
    double fontSize,
    TutorialDetail? detail,
  ) {
    if (_loading && detail == null) {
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
              s.t('Đang tải nội dung bài học...', 'Loading tutorial content...'),
              style: Theme.of(context).textTheme.bodyMedium,
            ),
          ],
        ),
      );
    }

    if (detail == null) {
      return RefreshIndicator(
        color: AppTokens.primary,
        onRefresh: () => _loadDetail(),
        child: ListView(
          physics: const AlwaysScrollableScrollPhysics(),
          padding: const EdgeInsets.all(16),
          children: [
            const SizedBox(height: 36),
            DevCard(
              padding: const EdgeInsets.all(20),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Icon(Icons.article_outlined, size: 28, color: context.textSecondary),
                  const SizedBox(height: 12),
                  Text(
                    s.t('Không tìm thấy bài học', 'Tutorial not available'),
                    style: Theme.of(context).textTheme.titleMedium,
                  ),
                  const SizedBox(height: 6),
                  Text(
                    _errorMessage ?? s.offlineEmpty,
                    style: Theme.of(context).textTheme.bodyMedium,
                  ),
                  const SizedBox(height: 16),
                  ElevatedButton.icon(
                    onPressed: () => _loadDetail(),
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

    final checkedCorrectCount = detail.quizzes
        .where((q) =>
            _checkedQuestions.contains(q.id) &&
            (_selectedOptions[q.id]?.toUpperCase() == q.correctOption.trim().toUpperCase()))
        .length;

    return RefreshIndicator(
      color: AppTokens.primary,
      onRefresh: () => _loadDetail(silent: true),
      child: SingleChildScrollView(
        physics: const AlwaysScrollableScrollPhysics(),
        padding: const EdgeInsets.fromLTRB(16, 14, 16, 32),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            if (_usedCache) ...[
              Container(
                width: double.infinity,
                padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
                decoration: BoxDecoration(
                  color: context.isDark ? _warningBgDark : _warningBgLight,
                  borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                  border: Border.all(color: _warningBorder, width: 1),
                ),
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
                  ],
                ),
              ),
              const SizedBox(height: 12),
            ],
            if (_feedbackMessage != null) ...[
              _buildFeedbackBanner(context, s),
              const SizedBox(height: 12),
            ],
            DevCard(
              padding: const EdgeInsets.all(16),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Wrap(
                    spacing: 6,
                    runSpacing: 6,
                    crossAxisAlignment: WrapCrossAlignment.center,
                    children: [
                      if (detail.categoryName.isNotEmpty)
                        DotBadge(
                          label: detail.categoryName,
                          dotColor: AppTokens.primary,
                          compact: true,
                        ),
                      DotBadge(
                        label: s.difficulty(detail.difficulty),
                        dotColor: _difficultyDotColor(detail.difficulty),
                        compact: true,
                      ),
                      Row(
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Icon(Icons.schedule_rounded, size: 14, color: context.textMuted),
                          const SizedBox(width: 4),
                          Text(
                            s.readingMinutes(detail.estimatedReadingMinutes),
                            style: TextStyle(
                              fontSize: 12,
                              fontWeight: FontWeight.w500,
                              color: context.textSecondary,
                            ),
                          ),
                        ],
                      ),
                    ],
                  ),
                  const SizedBox(height: 12),
                  Text(
                    detail.title,
                    style: Theme.of(context).textTheme.headlineSmall?.copyWith(
                          color: context.textPrimary,
                        ),
                  ),
                  if (detail.summary.trim().isNotEmpty) ...[
                    const SizedBox(height: 8),
                    Text(
                      detail.summary.trim(),
                      style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                            fontSize: 14.5,
                            height: 1.55,
                            color: context.textSecondary,
                          ),
                    ),
                  ],
                  const SizedBox(height: 14),
                  Divider(height: 1, thickness: 1, color: context.borderSubtle),
                  const SizedBox(height: 12),
                  Row(
                    children: [
                      Expanded(
                        child: detail.isCompleted
                            ? OutlinedButton.icon(
                                onPressed: _togglingComplete ? null : _toggleComplete,
                                style: OutlinedButton.styleFrom(
                                  foregroundColor: AppTokens.success,
                                  side: const BorderSide(color: AppTokens.success, width: 1),
                                  backgroundColor:
                                      context.isDark ? _successTintDark : _successTintLight,
                                ),
                                icon: _togglingComplete
                                    ? const SizedBox(
                                        width: 16,
                                        height: 16,
                                        child: CircularProgressIndicator(
                                          strokeWidth: 2,
                                          color: AppTokens.success,
                                        ),
                                      )
                                    : const Icon(Icons.check_circle_rounded, size: 18),
                                label: Text(
                                  s.t('Đã hoàn thành · Bỏ đánh dấu', 'Completed · Unmark'),
                                ),
                              )
                            : ElevatedButton.icon(
                                onPressed: _togglingComplete ? null : _toggleComplete,
                                icon: _togglingComplete
                                    ? const SizedBox(
                                        width: 16,
                                        height: 16,
                                        child: CircularProgressIndicator(
                                          strokeWidth: 2,
                                          color: Colors.white,
                                        ),
                                      )
                                    : const Icon(Icons.check_rounded, size: 18),
                                label: Text(
                                  s.t('Đánh dấu hoàn thành (+20 XP)', 'Mark Complete (+20 XP)'),
                                ),
                              ),
                      ),
                    ],
                  ),
                ],
              ),
            ),
            const SizedBox(height: 14),
            DevCard(
              padding: const EdgeInsets.all(16),
              child: MarkdownBody(
                data: detail.contentMarkdown.isEmpty
                    ? s.t('_Nội dung đang được cập nhật._', '_Content is being updated._')
                    : detail.contentMarkdown,
                selectable: true,
                softLineBreak: true,
                styleSheet: _buildMarkdownStyle(context, fontSize),
              ),
            ),
            if (detail.quizzes.isNotEmpty) ...[
              const SizedBox(height: 20),
              Row(
                children: [
                  Expanded(
                    child: Text(
                      s.t('Kiểm tra kiến thức', 'Quick Knowledge Check'),
                      style: Theme.of(context).textTheme.titleMedium?.copyWith(
                            fontWeight: FontWeight.w700,
                            color: context.textPrimary,
                          ),
                    ),
                  ),
                  DotBadge(
                    label: '$checkedCorrectCount/${detail.quizzes.length}',
                    dotColor: checkedCorrectCount == detail.quizzes.length
                        ? AppTokens.success
                        : AppTokens.primary,
                    compact: true,
                  ),
                ],
              ),
              const SizedBox(height: 10),
              for (var i = 0; i < detail.quizzes.length; i++) ...[
                _QuizCard(
                  index: i,
                  question: detail.quizzes[i],
                  strings: s,
                  selectedOption: _selectedOptions[detail.quizzes[i].id],
                  isChecked: _checkedQuestions.contains(detail.quizzes[i].id),
                  onSelectOption: (option) {
                    setState(() {
                      _selectedOptions[detail.quizzes[i].id] = option;
                    });
                  },
                  onCheckAnswer: () {
                    if (!_selectedOptions.containsKey(detail.quizzes[i].id)) return;
                    setState(() {
                      _checkedQuestions.add(detail.quizzes[i].id);
                    });
                  },
                  onReset: () {
                    setState(() {
                      _checkedQuestions.remove(detail.quizzes[i].id);
                      _selectedOptions.remove(detail.quizzes[i].id);
                    });
                  },
                ),
                if (i < detail.quizzes.length - 1) const SizedBox(height: 12),
              ],
              const SizedBox(height: 14),
              SizedBox(
                width: double.infinity,
                child: ElevatedButton.icon(
                  onPressed: (_submittingQuiz || _selectedOptions.isEmpty) ? null : _submitQuizToServer,
                  icon: _submittingQuiz
                      ? const SizedBox(
                          width: 16,
                          height: 16,
                          child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                        )
                      : const Icon(Icons.cloud_upload_outlined, size: 18),
                  label: Text(
                    s.t('Nộp Quiz đồng bộ XP (+10 XP)', 'Submit Quiz & Sync XP (+10 XP)'),
                  ),
                ),
              ),
              if (_quizSubmitResult != null) ...[
                const SizedBox(height: 10),
                DevCard(
                  color: (_quizSubmitResult!.isSuccess && _quizSubmitResult!.isPassed)
                      ? (context.isDark ? _successTintDark : _successTintLight)
                      : (context.isDark ? _dangerTintDark : _dangerTintLight),
                  borderColor: (_quizSubmitResult!.isSuccess && _quizSubmitResult!.isPassed)
                      ? AppTokens.success
                      : AppTokens.warning,
                  padding: const EdgeInsets.all(12),
                  child: Row(
                    children: [
                      Icon(
                        (_quizSubmitResult!.isSuccess && _quizSubmitResult!.isPassed)
                            ? Icons.verified_rounded
                            : Icons.info_outline_rounded,
                        size: 18,
                        color: (_quizSubmitResult!.isSuccess && _quizSubmitResult!.isPassed)
                            ? AppTokens.success
                            : AppTokens.warning,
                      ),
                      const SizedBox(width: 8),
                      Expanded(
                        child: Text(
                          _quizSubmitResult!.message,
                          style: TextStyle(
                            fontSize: 13,
                            fontWeight: FontWeight.w600,
                            color: context.textPrimary,
                          ),
                        ),
                      ),
                    ],
                  ),
                ),
              ],
            ],
            if (detail.previousTutorial != null || detail.nextTutorial != null) ...[
              const SizedBox(height: 20),
              Row(
                children: [
                  Expanded(
                    child: detail.previousTutorial != null
                        ? _LessonNavCard(
                            label: s.t('← Bài trước', '← Previous'),
                            title: detail.previousTutorial!.title,
                            alignEnd: false,
                            onTap: () => context.pushReplacement(
                              '/tutorial/${detail.previousTutorial!.slug}',
                            ),
                          )
                        : const SizedBox.shrink(),
                  ),
                  const SizedBox(width: 10),
                  Expanded(
                    child: detail.nextTutorial != null
                        ? _LessonNavCard(
                            label: s.t('Bài tiếp theo →', 'Next →'),
                            title: detail.nextTutorial!.title,
                            alignEnd: true,
                            onTap: () => context.pushReplacement(
                              '/tutorial/${detail.nextTutorial!.slug}',
                            ),
                          )
                        : const SizedBox.shrink(),
                  ),
                ],
              ),
            ],
          ],
        ),
      ),
    );
  }

  Widget _buildFeedbackBanner(BuildContext context, AppStrings s) {
    final isError = _feedbackIsError;
    final accent = isError ? AppTokens.danger : AppTokens.success;
    final bg = isError
        ? (context.isDark ? _dangerTintDark : _dangerTintLight)
        : (context.isDark ? _successTintDark : _successTintLight);

    return Container(
      width: double.infinity,
      padding: const EdgeInsets.fromLTRB(12, 10, 8, 10),
      decoration: BoxDecoration(
        color: bg,
        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
        border: Border.all(color: accent, width: 1),
      ),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.center,
        children: [
          Icon(
            isError ? Icons.info_outline_rounded : Icons.check_circle_outline_rounded,
            size: 18,
            color: accent,
          ),
          const SizedBox(width: 8),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              mainAxisSize: MainAxisSize.min,
              children: [
                Text(
                  _feedbackMessage ?? '',
                  style: TextStyle(
                    fontSize: 13,
                    fontWeight: FontWeight.w600,
                    height: 1.35,
                    color: context.textPrimary,
                  ),
                ),
                if (_feedbackNeedsLogin) ...[
                  const SizedBox(height: 4),
                  InkWell(
                    onTap: () => context.push('/account'),
                    child: Text(
                      s.t('Đăng nhập ngay →', 'Sign in now →'),
                      style: TextStyle(
                        fontSize: 12.5,
                        fontWeight: FontWeight.w700,
                        color: context.isDark ? _darkPrimaryText : AppTokens.primary,
                      ),
                    ),
                  ),
                ],
              ],
            ),
          ),
          IconButton(
            onPressed: () => setState(() => _feedbackMessage = null),
            visualDensity: VisualDensity.compact,
            icon: Icon(Icons.close_rounded, size: 16, color: context.textSecondary),
          ),
        ],
      ),
    );
  }
}

class _QuizCard extends StatelessWidget {
  const _QuizCard({
    required this.index,
    required this.question,
    required this.strings,
    required this.selectedOption,
    required this.isChecked,
    required this.onSelectOption,
    required this.onCheckAnswer,
    required this.onReset,
  });

  static const Color _darkPrimaryText = Color(0xFFB4A1F7);
  static const Color _successTintLight = Color(0x1410B981);
  static const Color _successTintDark = Color(0x2410B981);
  static const Color _dangerTintLight = Color(0x14EF4444);
  static const Color _dangerTintDark = Color(0x24EF4444);

  final int index;
  final QuizQuestionItem question;
  final AppStrings strings;
  final String? selectedOption;
  final bool isChecked;
  final ValueChanged<String> onSelectOption;
  final VoidCallback onCheckAnswer;
  final VoidCallback onReset;

  @override
  Widget build(BuildContext context) {
    final correctKey = question.correctOption.trim().toUpperCase();
    final isAnswerCorrect = isChecked && selectedOption == correctKey;
    final options = <(String key, String text)>[
      ('A', question.optionA),
      ('B', question.optionB),
      ('C', question.optionC),
      ('D', question.optionD),
    ];

    return DevCard(
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 7, vertical: 2),
                decoration: BoxDecoration(
                  color: context.subtleColor,
                  borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                  border: Border.all(color: context.borderSubtle, width: 1),
                ),
                child: Text(
                  'Q${index + 1}',
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12,
                    fontWeight: FontWeight.w700,
                    color: context.textSecondary,
                  ),
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: Text(
                  question.questionText,
                  style: Theme.of(context).textTheme.titleSmall?.copyWith(
                        fontSize: 14.5,
                        fontWeight: FontWeight.w600,
                        height: 1.45,
                        color: context.textPrimary,
                      ),
                ),
              ),
            ],
          ),
          const SizedBox(height: 12),
          for (var i = 0; i < options.length; i++) ...[
            _buildOptionRow(
              context,
              keyLetter: options[i].$1,
              text: options[i].$2,
              correctKey: correctKey,
            ),
            if (i < options.length - 1) const SizedBox(height: 8),
          ],
          const SizedBox(height: 12),
          if (!isChecked)
            SizedBox(
              width: double.infinity,
              child: ElevatedButton(
                onPressed: selectedOption == null ? null : onCheckAnswer,
                child: Text(strings.t('Kiểm tra đáp án', 'Check Answer')),
              ),
            )
          else ...[
            Container(
              width: double.infinity,
              padding: const EdgeInsets.all(12),
              decoration: BoxDecoration(
                color: isAnswerCorrect
                    ? (context.isDark ? _successTintDark : _successTintLight)
                    : (context.isDark ? _dangerTintDark : _dangerTintLight),
                borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                border: Border.all(
                  color: isAnswerCorrect ? AppTokens.success : AppTokens.danger,
                  width: 1,
                ),
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    children: [
                      Icon(
                        isAnswerCorrect ? Icons.check_circle_rounded : Icons.cancel_rounded,
                        size: 16,
                        color: isAnswerCorrect ? AppTokens.success : AppTokens.danger,
                      ),
                      const SizedBox(width: 6),
                      Expanded(
                        child: Text(
                          isAnswerCorrect
                              ? strings.t('Chính xác!', 'Correct!')
                              : strings.t(
                                  'Chưa đúng · Đáp án đúng: $correctKey',
                                  'Not quite · Correct answer: $correctKey',
                                ),
                          style: TextStyle(
                            fontSize: 13,
                            fontWeight: FontWeight.w700,
                            color: isAnswerCorrect ? AppTokens.success : AppTokens.danger,
                          ),
                        ),
                      ),
                    ],
                  ),
                  if (question.explanation.trim().isNotEmpty) ...[
                    const SizedBox(height: 6),
                    Text(
                      question.explanation.trim(),
                      style: TextStyle(
                        fontSize: 13.5,
                        height: 1.5,
                        color: context.textPrimary,
                      ),
                    ),
                  ],
                ],
              ),
            ),
            const SizedBox(height: 8),
            Align(
              alignment: Alignment.centerRight,
              child: TextButton.icon(
                onPressed: onReset,
                icon: const Icon(Icons.replay_rounded, size: 16),
                label: Text(
                  strings.t('Làm lại câu này', 'Try again'),
                  style: TextStyle(
                    fontSize: 12.5,
                    fontWeight: FontWeight.w600,
                    color: context.isDark ? _darkPrimaryText : AppTokens.primary,
                  ),
                ),
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildOptionRow(
    BuildContext context, {
    required String keyLetter,
    required String text,
    required String correctKey,
  }) {
    final isSelected = selectedOption == keyLetter;
    final isCorrectOption = keyLetter == correctKey;

    Color bg = context.subtleColor;
    Color border = context.borderSubtle;
    double borderWidth = 1;
    Color badgeBg = context.surfaceColor;
    Color badgeFg = context.textPrimary;
    IconData? trailingIcon;
    Color? trailingColor;

    if (!isChecked) {
      if (isSelected) {
        bg = context.primarySubtle;
        border = AppTokens.primary;
        borderWidth = 1.5;
        badgeBg = AppTokens.primary;
        badgeFg = Colors.white;
      }
    } else {
      if (isSelected && isCorrectOption) {
        bg = context.isDark ? _successTintDark : _successTintLight;
        border = AppTokens.success;
        borderWidth = 1.5;
        badgeBg = AppTokens.success;
        badgeFg = Colors.white;
        trailingIcon = Icons.check_circle_rounded;
        trailingColor = AppTokens.success;
      } else if (isSelected && !isCorrectOption) {
        bg = context.isDark ? _dangerTintDark : _dangerTintLight;
        border = AppTokens.danger;
        borderWidth = 1.5;
        badgeBg = AppTokens.danger;
        badgeFg = Colors.white;
        trailingIcon = Icons.cancel_rounded;
        trailingColor = AppTokens.danger;
      } else if (isCorrectOption) {
        bg = context.isDark ? _successTintDark : _successTintLight;
        border = AppTokens.success;
        borderWidth = 1.2;
        badgeBg = AppTokens.success;
        badgeFg = Colors.white;
        trailingIcon = Icons.check_circle_outline_rounded;
        trailingColor = AppTokens.success;
      } else {
        bg = context.surfaceColor;
        border = context.borderSubtle;
        badgeFg = context.textMuted;
      }
    }

    final radius = BorderRadius.circular(AppTokens.radiusMd);

    return Material(
      color: bg,
      borderRadius: radius,
      child: InkWell(
        borderRadius: radius,
        onTap: isChecked ? null : () => onSelectOption(keyLetter),
        child: Container(
          constraints: const BoxConstraints(minHeight: 48),
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
          decoration: BoxDecoration(
            borderRadius: radius,
            border: Border.all(color: border, width: borderWidth),
          ),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.center,
            children: [
              Container(
                width: 26,
                height: 26,
                alignment: Alignment.center,
                decoration: BoxDecoration(
                  color: badgeBg,
                  borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                  border: Border.all(
                    color: badgeBg == context.surfaceColor ? context.borderStrong : badgeBg,
                    width: 1,
                  ),
                ),
                child: Text(
                  keyLetter,
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12.5,
                    fontWeight: FontWeight.w700,
                    color: badgeFg,
                  ),
                ),
              ),
              const SizedBox(width: 10),
              Expanded(
                child: Text(
                  text,
                  style: TextStyle(
                    fontSize: 14,
                    fontWeight: isSelected ? FontWeight.w600 : FontWeight.w400,
                    height: 1.4,
                    color: context.textPrimary,
                  ),
                ),
              ),
              if (trailingIcon != null) ...[
                const SizedBox(width: 8),
                Icon(trailingIcon, size: 18, color: trailingColor),
              ],
            ],
          ),
        ),
      ),
    );
  }
}

class _LessonNavCard extends StatelessWidget {
  const _LessonNavCard({
    required this.label,
    required this.title,
    required this.alignEnd,
    required this.onTap,
  });

  static const Color _darkPrimaryText = Color(0xFFB4A1F7);

  final String label;
  final String title;
  final bool alignEnd;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    return DevCard(
      padding: const EdgeInsets.all(12),
      onTap: onTap,
      child: Column(
        crossAxisAlignment: alignEnd ? CrossAxisAlignment.end : CrossAxisAlignment.start,
        children: [
          Text(
            label,
            style: TextStyle(
              fontSize: 12,
              fontWeight: FontWeight.w600,
              color: context.isDark ? _darkPrimaryText : AppTokens.primary,
            ),
          ),
          const SizedBox(height: 4),
          Text(
            title,
            maxLines: 2,
            overflow: TextOverflow.ellipsis,
            textAlign: alignEnd ? TextAlign.end : TextAlign.start,
            style: TextStyle(
              fontSize: 13.5,
              fontWeight: FontWeight.w600,
              height: 1.35,
              color: context.textPrimary,
            ),
          ),
        ],
      ),
    );
  }
}
