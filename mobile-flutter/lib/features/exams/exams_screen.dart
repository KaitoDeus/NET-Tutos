import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Lists available timed certification exams backed by GET /api/mobile/exams.
class ExamsScreen extends ConsumerStatefulWidget {
  const ExamsScreen({super.key});

  @override
  ConsumerState<ExamsScreen> createState() => _ExamsScreenState();
}

class _ExamsScreenState extends ConsumerState<ExamsScreen> {
  bool _loading = true;
  List<ExamTopicSummary> _topics = const [];
  String? _error;

  @override
  void initState() {
    super.initState();
    Future.microtask(_load);
  }

  Future<void> _load() async {
    if (mounted) setState(() => _loading = true);
    final api = ref.read(apiClientProvider);
    final items = await api.getExamTopics();
    if (!mounted) return;
    setState(() {
      _topics = items;
      _error = items.isEmpty ? api.lastErrorMessage : null;
      _loading = false;
    });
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
          onPressed: () => context.canPop() ? context.pop() : context.go('/home'),
        ),
        title: Text(s.t('Thi chứng chỉ', 'Timed Exams')),
        actions: [
          IconButton(
            tooltip: s.t('Chứng chỉ', 'Certificates'),
            icon: const Icon(Icons.verified_outlined),
            onPressed: () => context.push('/certificates'),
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
              if (!auth.isAuthenticated) ...[
                DevCard(
                  borderColor: AppTokens.info.withAlpha(115),
                  padding: const EdgeInsets.all(12),
                  child: Text(
                    s.t(
                      'Đăng nhập ở tab Tài khoản để bắt đầu bài thi tính giờ và nhận chứng chỉ.',
                      'Sign in on the Account tab to start timed exams and earn certificates.',
                    ),
                    style: TextStyle(fontSize: 13, color: context.textSecondary),
                  ),
                ),
                const SizedBox(height: AppTokens.spaceMd),
              ],
              if (_loading && _topics.isEmpty)
                const Center(child: Padding(padding: EdgeInsets.all(24), child: CircularProgressIndicator()))
              else if (_error != null && _topics.isEmpty)
                DevCard(
                  borderColor: AppTokens.danger,
                  padding: const EdgeInsets.all(14),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(s.offlineEmpty, style: TextStyle(color: context.textPrimary)),
                      const SizedBox(height: 8),
                      OutlinedButton(onPressed: _load, child: Text(s.retry)),
                    ],
                  ),
                )
              else
                for (var i = 0; i < _topics.length; i++) ...[
                  DevCard(
                    borderColor: _topics[i].hasPassed ? AppTokens.success.withAlpha(135) : context.borderSubtle,
                    padding: const EdgeInsets.all(14),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Wrap(
                          spacing: 6,
                          runSpacing: 6,
                          children: [
                            DotBadge(
                              label: '${_topics[i].questionCount} ${s.t('câu', 'Q')} • ${_topics[i].durationMinutes} min',
                              dotColor: AppTokens.primary,
                              compact: true,
                            ),
                            DotBadge(
                              label: '${s.t('Đạt', 'Pass')} ≥ ${_topics[i].passingScorePercent}%',
                              dotColor: AppTokens.info,
                              compact: true,
                            ),
                            if (_topics[i].hasPassed)
                              DotBadge(
                                label: s.t('Đã đạt', 'Passed'),
                                dotColor: AppTokens.success,
                                compact: true,
                              ),
                          ],
                        ),
                        const SizedBox(height: 8),
                        Text(
                          _topics[i].title,
                          style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
                        ),
                        if (_topics[i].description.isNotEmpty) ...[
                          const SizedBox(height: 4),
                          Text(
                            _topics[i].description,
                            style: TextStyle(fontSize: 12.5, color: context.textSecondary),
                          ),
                        ],
                        const SizedBox(height: 10),
                        Row(
                          children: [
                            ElevatedButton(
                              onPressed: auth.isAuthenticated
                                  ? () {
                                      final cat = _topics[i].categoryId;
                                      context.push(cat != null ? '/exams/take?categoryId=$cat' : '/exams/take');
                                    }
                                  : null,
                              child: Text(s.t('Bắt đầu thi', 'Start Exam')),
                            ),
                            if (_topics[i].bestScore != null) ...[
                              const SizedBox(width: 10),
                              Text(
                                '${s.t('Cao nhất:', 'Best:')} ${_topics[i].bestScore!.toStringAsFixed(0)}%',
                                style: TextStyle(
                                  fontFamily: AppTokens.monoFontFamily,
                                  fontSize: 12,
                                  color: context.textSecondary,
                                ),
                              ),
                            ],
                          ],
                        ),
                      ],
                    ),
                  ),
                  if (i < _topics.length - 1) const SizedBox(height: AppTokens.spaceSm),
                ],
            ],
          ),
        ),
      ),
    );
  }
}
