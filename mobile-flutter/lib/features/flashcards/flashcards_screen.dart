import 'dart:async';
import 'package:audioplayers/audioplayers.dart';
import 'package:flutter/material.dart';
import 'package:flutter_markdown_plus/flutter_markdown_plus.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/services/leitner_engine.dart';
import '../../core/theme/app_theme.dart';

class FlashcardsScreen extends ConsumerStatefulWidget {
  const FlashcardsScreen({super.key});

  @override
  ConsumerState<FlashcardsScreen> createState() => _FlashcardsScreenState();
}

class _FlashcardsScreenState extends ConsumerState<FlashcardsScreen> {
  final AudioPlayer _audioPlayer = AudioPlayer(playerId: 'flashcards_tts');
  StreamSubscription<void>? _playerCompleteSub;

  List<FlashcardTopicItem> _topics = const [];
  List<FlashcardItem> _cards = [];
  String? _selectedTopic;
  bool _dueOnly = false;
  bool _isLoading = true;
  bool _isSyncing = false;
  bool _isReviewing = false;
  bool _isFlipped = false;
  bool _isFetchingTts = false;
  bool _isPlayingTts = false;
  int _currentIndex = 0;
  int _pendingCount = 0;
  int _reviewedInSession = 0;

  @override
  void initState() {
    super.initState();
    _playerCompleteSub = _audioPlayer.onPlayerComplete.listen((_) {
      if (mounted) {
        setState(() => _isPlayingTts = false);
      }
    });
    _bootstrap();
  }

  @override
  void dispose() {
    _playerCompleteSub?.cancel();
    _audioPlayer.dispose();
    super.dispose();
  }

  Future<void> _bootstrap() async {
    await Future.wait([
      _refreshPendingCount(),
      _loadTopics(),
      _loadCards(resetIndex: true),
    ]);
  }

  Future<void> _refreshPendingCount() async {
    final count = await ref.read(apiClientProvider).getPendingOfflineReviewCount();
    if (mounted) {
      setState(() => _pendingCount = count);
    }
  }

  Future<void> _loadTopics() async {
    final topics = await ref.read(apiClientProvider).getFlashcardTopics();
    if (mounted) {
      setState(() => _topics = topics);
    }
  }

  Future<void> _loadCards({bool resetIndex = false}) async {
    await _stopAudio();
    if (mounted) {
      setState(() {
        _isLoading = true;
        if (resetIndex) {
          _currentIndex = 0;
          _isFlipped = false;
        }
      });
    }

    final cards = await ref.read(apiClientProvider).getFlashcards(
          topic: _selectedTopic,
          dueOnly: _dueOnly,
        );
    if (!mounted) return;
    setState(() {
      _cards = cards;
      _isLoading = false;
      if (_cards.isEmpty) {
        _currentIndex = 0;
        _isFlipped = false;
      } else if (_currentIndex >= _cards.length) {
        _currentIndex = _cards.length - 1;
      }
    });
  }

  Future<void> _toggleDueOnly() async {
    setState(() => _dueOnly = !_dueOnly);
    await _loadCards(resetIndex: true);
  }

  Future<void> _selectTopic(String? topic) async {
    if (_selectedTopic == topic) return;
    setState(() => _selectedTopic = topic);
    await _loadCards(resetIndex: true);
  }

  Future<void> _reloadAll() async {
    setState(() {
      _dueOnly = false;
      _selectedTopic = null;
    });
    await Future.wait([
      _loadTopics(),
      _loadCards(resetIndex: true),
    ]);
  }

  Future<void> _syncOfflineReviews() async {
    if (_isSyncing) return;
    final s = ref.read(stringsProvider);
    setState(() => _isSyncing = true);
    try {
      final res = await ref.read(apiClientProvider).syncOfflineReviews();
      if (!mounted) return;
      await _refreshPendingCount();
      if (!mounted) return;
      if (res.isSuccess && res.syncedCount > 0) {
        ref.read(authProvider.notifier).syncUserStats(
              totalXp: res.totalXp > 0 ? res.totalXp : null,
              streakDays: res.streakDays > 0 ? res.streakDays : null,
            );
        await _loadTopics();
      }
      if (!mounted) return;
      _showSnack(
        res.message.isNotEmpty
            ? res.message
            : s.t('Đã đồng bộ xong.', 'Sync complete.'),
        isError: res.attempted && !res.isSuccess,
      );
    } catch (e) {
      if (mounted) {
        _showSnack(e.toString(), isError: true);
      }
    } finally {
      if (mounted) {
        setState(() => _isSyncing = false);
      }
    }
  }

  Future<void> _stopAudio() async {
    try {
      await _audioPlayer.stop();
    } catch (_) {
      // Ignore platform audio errors when idle or in headless environments.
    }
    if (mounted && (_isPlayingTts || _isFetchingTts)) {
      setState(() {
        _isPlayingTts = false;
        _isFetchingTts = false;
      });
    }
  }

  Future<void> _toggleSpeak(String text) async {
    final s = ref.read(stringsProvider);
    if (_isPlayingTts || _isFetchingTts) {
      await _stopAudio();
      return;
    }

    if (text.trim().isEmpty) return;
    setState(() => _isFetchingTts = true);
    try {
      final cache = await ref.read(apiClientProvider).getTtsCache();
      final file = await cache.getOrFetchAudioFile(text, language: s.isEn ? 'en' : 'vi');
      if (!mounted) return;
      if (file == null) {
        setState(() => _isFetchingTts = false);
        _showSnack(
          s.t('Không tải được giọng đọc TTS.', 'TTS audio is currently unavailable.'),
          isError: true,
        );
        return;
      }
      await _audioPlayer.stop();
      await _audioPlayer.play(DeviceFileSource(file.path));
      if (!mounted) return;
      setState(() {
        _isFetchingTts = false;
        _isPlayingTts = true;
      });
    } catch (_) {
      if (!mounted) return;
      setState(() {
        _isFetchingTts = false;
        _isPlayingTts = false;
      });
      _showSnack(
        s.t('Không phát được âm thanh TTS.', 'Unable to play TTS audio.'),
        isError: true,
      );
    }
  }

  Future<void> _submitRating(int rating) async {
    if (_isReviewing || _cards.isEmpty) return;
    final s = ref.read(stringsProvider);
    final card = _cards[_currentIndex];

    await _stopAudio();
    setState(() => _isReviewing = true);

    try {
      final res = await ref.read(apiClientProvider).reviewFlashcard(card.id, rating);
      if (!mounted) return;

      if (!res.isSuccess) {
        _showSnack(
          res.message.isNotEmpty
              ? res.message
              : s.t('Không lưu được kết quả ôn tập.', 'Could not save review.'),
          isError: true,
        );
        return;
      }

      card
        ..boxLevel = res.newBoxLevel
        ..isMastered = card.isMastered || res.isMastered
        ..reviewCount = card.reviewCount + 1
        ..nextReviewDate = res.nextReviewDate ?? card.nextReviewDate
        ..isDue = false;

      if (!res.queuedOffline && (res.totalXp > 0 || res.streakDays > 0)) {
        ref.read(authProvider.notifier).syncUserStats(
              totalXp: res.totalXp > 0 ? res.totalXp : null,
              streakDays: res.streakDays > 0 ? res.streakDays : null,
            );
      }

      await _refreshPendingCount();
      if (!mounted) return;

      final snackMessage = res.queuedOffline
          ? (res.message.isNotEmpty
              ? res.message
              : s.t(
                  'Đã lưu ngoại tuyến (+${res.xpEarned} XP chờ đồng bộ)',
                  'Saved offline (+${res.xpEarned} XP queued)',
                ))
          : s.t(
              '+${res.xpEarned} XP · ${s.boxLevel(res.newBoxLevel)}',
              '+${res.xpEarned} XP · ${s.boxLevel(res.newBoxLevel)}',
            );
      _showSnack(snackMessage);

      setState(() {
        _reviewedInSession++;
        _isFlipped = false;
        if (_dueOnly) {
          _cards.removeAt(_currentIndex);
          if (_currentIndex >= _cards.length && _cards.isNotEmpty) {
            _currentIndex = 0;
          }
        } else if (_cards.length > 1) {
          _currentIndex = (_currentIndex + 1) % _cards.length;
        }
      });
    } catch (e) {
      if (mounted) {
        _showSnack(e.toString(), isError: true);
      }
    } finally {
      if (mounted) {
        setState(() => _isReviewing = false);
      }
    }
  }

  Future<void> _goPrevious() async {
    if (_cards.length <= 1 || _currentIndex <= 0) return;
    await _stopAudio();
    setState(() {
      _currentIndex--;
      _isFlipped = false;
    });
  }

  Future<void> _goNext() async {
    if (_cards.length <= 1 || _currentIndex >= _cards.length - 1) return;
    await _stopAudio();
    setState(() {
      _currentIndex++;
      _isFlipped = false;
    });
  }

  void _showSnack(String message, {bool isError = false}) {
    if (!mounted) return;
    ScaffoldMessenger.of(context)
      ..hideCurrentSnackBar()
      ..showSnackBar(
        SnackBar(
          behavior: SnackBarBehavior.floating,
          backgroundColor: isError ? AppTokens.danger : (context.isDark ? AppTokens.darkHover : AppTokens.lightTextPrimary),
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
          ),
          duration: const Duration(seconds: 2),
          content: Text(
            message,
            style: const TextStyle(color: Colors.white, fontSize: 13, fontWeight: FontWeight.w500),
          ),
        ),
      );
  }

  Color _boxDotColor(int boxLevel) => switch (boxLevel) {
        1 => AppTokens.danger,
        2 => AppTokens.warning,
        3 => AppTokens.info,
        4 => AppTokens.primary,
        _ => AppTokens.success,
      };

  Color _difficultyDotColor(String difficulty) => switch (difficulty.toLowerCase()) {
        'advanced' => AppTokens.danger,
        'intermediate' => AppTokens.warning,
        _ => AppTokens.success,
      };

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);

    ref.listen<int>(dataRefreshTickProvider, (_, __) {
      _bootstrap();
    });

    return Scaffold(
      appBar: AppBar(
        leading: IconButton(
          icon: const Icon(Icons.arrow_back_rounded),
          tooltip: s.back,
          onPressed: () {
            if (context.canPop()) {
              context.pop();
            } else {
              context.go('/home');
            }
          },
        ),
        titleSpacing: 0,
        title: Text(s.t('Thẻ ghi nhớ', 'Flashcards')),
        actions: [
          _DueOnlyToggle(
            active: _dueOnly,
            label: s.t('Đến hạn', 'Due'),
            onTap: _toggleDueOnly,
          ),
          const SizedBox(width: 6),
          _SyncButton(
            pendingCount: _pendingCount,
            isSyncing: _isSyncing,
            tooltip: s.t('Đồng bộ ngoại tuyến', 'Sync offline reviews'),
            onTap: _syncOfflineReviews,
          ),
          const SizedBox(width: 8),
        ],
      ),
      body: Column(
        children: [
          _buildTopicStrip(context, s),
          Divider(color: context.borderSubtle, height: 1, thickness: 1),
          Expanded(
            child: _isLoading
                ? const Center(child: CircularProgressIndicator(strokeWidth: 2))
                : _cards.isEmpty
                    ? _buildEmptyState(context, s)
                    : _buildDeckView(context, s, _cards[_currentIndex]),
          ),
        ],
      ),
    );
  }

  Widget _buildTopicStrip(BuildContext context, AppStrings s) {
    return Container(
      color: context.surfaceColor,
      height: 48,
      child: ListView(
        scrollDirection: Axis.horizontal,
        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
        children: [
          _TopicChip(
            label: s.all,
            selected: _selectedTopic == null,
            onTap: () => _selectTopic(null),
          ),
          for (final topic in _topics) ...[
            const SizedBox(width: 6),
            _TopicChip(
              label: topic.totalCards > 0
                  ? '${topic.name} (${topic.masteredCards}/${topic.totalCards})'
                  : topic.name,
              selected: _selectedTopic?.toLowerCase() == topic.topic.toLowerCase(),
              onTap: () => _selectTopic(topic.topic),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildEmptyState(BuildContext context, AppStrings s) {
    final title = _dueOnly
        ? s.t('Bạn đã ôn hết thẻ đến hạn', 'All due cards reviewed')
        : s.t('Không có thẻ ghi nhớ', 'No flashcards found');
    final subtitle = _dueOnly
        ? s.t(
            'Đã hoàn thành $_reviewedInSession lượt trong phiên này. Tải lại tất cả để tiếp tục luyện tập.',
            'Completed $_reviewedInSession review(s) this session. Reload all cards to continue practicing.',
          )
        : s.t(
            'Chưa có thẻ nào phù hợp bộ lọc hiện tại hoặc máy chủ đang ngoại tuyến.',
            'No cards match the current filter or the API server is offline.',
          );

    return Center(
      child: SingleChildScrollView(
        padding: const EdgeInsets.all(20),
        child: ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 420),
          child: DevCard(
            padding: const EdgeInsets.all(24),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Container(
                  width: 44,
                  height: 44,
                  decoration: BoxDecoration(
                    color: context.subtleColor,
                    borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                    border: Border.all(color: context.borderSubtle, width: 1),
                  ),
                  child: Icon(
                    _dueOnly ? Icons.check_circle_outline_rounded : Icons.layers_clear_outlined,
                    size: 22,
                    color: _dueOnly ? AppTokens.success : context.textSecondary,
                  ),
                ),
                const SizedBox(height: 14),
                Text(
                  title,
                  textAlign: TextAlign.center,
                  style: Theme.of(context).textTheme.titleMedium,
                ),
                const SizedBox(height: 6),
                Text(
                  subtitle,
                  textAlign: TextAlign.center,
                  style: Theme.of(context).textTheme.bodyMedium,
                ),
                const SizedBox(height: 16),
                ElevatedButton.icon(
                  onPressed: _reloadAll,
                  icon: const Icon(Icons.refresh_rounded, size: 18),
                  label: Text(s.t('Tải lại tất cả', 'Reload All')),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _buildDeckView(BuildContext context, AppStrings s, FlashcardItem card) {
    final progressRatio = _cards.isEmpty ? 0.0 : (_currentIndex + 1) / _cards.length;
    final hasSecondary = _secondaryQuestion(card, s.isEn) != null;

    return Column(
      children: [
        // Subtle 2px linear progress indicator
        Container(
          height: 2,
          width: double.infinity,
          color: context.borderSubtle,
          alignment: Alignment.centerLeft,
          child: FractionallySizedBox(
            widthFactor: progressRatio.clamp(0.0, 1.0),
            child: Container(color: AppTokens.primary),
          ),
        ),
        Expanded(
          child: SingleChildScrollView(
            padding: const EdgeInsets.fromLTRB(16, 14, 16, 16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                // Counter & DotBadge metadata bar
                Wrap(
                  spacing: 6,
                  runSpacing: 6,
                  crossAxisAlignment: WrapCrossAlignment.center,
                  children: [
                    Container(
                      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                      decoration: BoxDecoration(
                        color: context.subtleColor,
                        borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                        border: Border.all(color: context.borderSubtle, width: 1),
                      ),
                      child: Text(
                        '${_currentIndex + 1} / ${_cards.length}',
                        style: TextStyle(
                          fontFamily: AppTokens.monoFontFamily,
                          fontSize: 12,
                          fontWeight: FontWeight.w600,
                          color: context.textPrimary,
                        ),
                      ),
                    ),
                    DotBadge(
                      label: s.boxLevel(card.boxLevel),
                      dotColor: _boxDotColor(card.boxLevel),
                      compact: true,
                    ),
                    DotBadge(
                      label: s.dueStatus(card.isDue, card.nextReviewDate),
                      dotColor: card.isDue ? AppTokens.warning : AppTokens.success,
                      compact: true,
                    ),
                    DotBadge(
                      label: s.difficulty(card.difficulty),
                      dotColor: _difficultyDotColor(card.difficulty),
                      compact: true,
                    ),
                  ],
                ),
                const SizedBox(height: 12),

                // Interactive tap-to-flip DevCard
                AnimatedSwitcher(
                  duration: const Duration(milliseconds: 140),
                  switchInCurve: Curves.easeOut,
                  switchOutCurve: Curves.easeIn,
                  transitionBuilder: (child, animation) => FadeTransition(
                    opacity: animation,
                    child: child,
                  ),
                  child: _isFlipped
                      ? _buildBackCard(context, s, card)
                      : _buildFrontCard(context, s, card, hasSecondary),
                ),

                const SizedBox(height: 12),

                // Prev / Next controls
                Row(
                  children: [
                    Expanded(
                      child: OutlinedButton.icon(
                        onPressed: _currentIndex > 0 ? _goPrevious : null,
                        icon: const Icon(Icons.chevron_left_rounded, size: 18),
                        label: Text(s.t('Trước', 'Previous')),
                      ),
                    ),
                    const SizedBox(width: 8),
                    Expanded(
                      child: OutlinedButton.icon(
                        onPressed: _currentIndex < _cards.length - 1 ? _goNext : null,
                        iconAlignment: IconAlignment.end,
                        icon: const Icon(Icons.chevron_right_rounded, size: 18),
                        label: Text(s.t('Sau', 'Next')),
                      ),
                    ),
                  ],
                ),
              ],
            ),
          ),
        ),

        // Fixed bottom 4-rating Leitner bar
        _buildLeitnerBar(context, s, card),
      ],
    );
  }

  String? _secondaryQuestion(FlashcardItem card, bool isEn) {
    final primary = card.activeQuestion(isEn).trim();
    final secondary = (isEn ? card.questionVi : card.questionEn).trim();
    if (secondary.isEmpty || secondary == primary) return null;
    return secondary;
  }

  Widget _buildFrontCard(BuildContext context, AppStrings s, FlashcardItem card, bool hasSecondary) {
    final question = card.activeQuestion(s.isEn);
    final secondary = _secondaryQuestion(card, s.isEn);
    final topicLabel = card.topicName.trim().isNotEmpty ? card.topicName.trim() : card.topic.toUpperCase();

    return DevCard(
      key: ValueKey('front_${card.id}'),
      onTap: () => setState(() => _isFlipped = true),
      padding: const EdgeInsets.all(16),
      child: ConstrainedBox(
        constraints: const BoxConstraints(minHeight: 280),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          mainAxisAlignment: MainAxisAlignment.spaceBetween,
          children: [
            Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    Expanded(
                      child: Wrap(
                        spacing: 6,
                        runSpacing: 4,
                        crossAxisAlignment: WrapCrossAlignment.center,
                        children: [
                          Text(
                            s.t('CÂU HỎI', 'QUESTION'),
                            style: TextStyle(
                              fontFamily: AppTokens.monoFontFamily,
                              fontSize: 12,
                              fontWeight: FontWeight.w600,
                              letterSpacing: 0.4,
                              color: context.textMuted,
                            ),
                          ),
                          if (topicLabel.isNotEmpty)
                            Container(
                              padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                              decoration: BoxDecoration(
                                color: context.primarySubtle,
                                borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                              ),
                              child: Text(
                                topicLabel,
                                style: TextStyle(
                                  fontSize: 12,
                                  fontWeight: FontWeight.w600,
                                  color: context.isDark ? const Color(0xFFC4B5FD) : AppTokens.primary,
                                ),
                              ),
                            ),
                        ],
                      ),
                    ),
                    _TtsActionButton(
                      isFetching: _isFetchingTts,
                      isPlaying: _isPlayingTts,
                      label: s.t('Nghe', 'Listen'),
                      stopLabel: s.t('Dừng', 'Stop'),
                      onTap: () => _toggleSpeak(question),
                    ),
                  ],
                ),
                const SizedBox(height: 16),
                Text(
                  question,
                  style: TextStyle(
                    fontSize: 19,
                    fontWeight: FontWeight.w600,
                    height: 1.45,
                    color: context.textPrimary,
                    letterSpacing: -0.2,
                  ),
                ),
                if (hasSecondary && secondary != null) ...[
                  const SizedBox(height: 14),
                  Container(
                    width: double.infinity,
                    padding: const EdgeInsets.all(10),
                    decoration: BoxDecoration(
                      color: context.subtleColor,
                      borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                      border: Border.all(color: context.borderSubtle, width: 1),
                    ),
                    child: Text(
                      secondary,
                      style: TextStyle(
                        fontSize: 13,
                        height: 1.45,
                        color: context.textSecondary,
                      ),
                    ),
                  ),
                ],
              ],
            ),
            const SizedBox(height: 24),
            Divider(color: context.borderSubtle, height: 1, thickness: 1),
            const SizedBox(height: 10),
            Row(
              children: [
                Icon(Icons.flip_rounded, size: 16, color: context.textMuted),
                const SizedBox(width: 6),
                Expanded(
                  child: Text(
                    s.t('Chạm vào thẻ để xem đáp án', 'Tap card to reveal answer'),
                    style: TextStyle(
                      fontSize: 13,
                      fontWeight: FontWeight.w500,
                      color: context.textSecondary,
                    ),
                  ),
                ),
                Icon(Icons.arrow_forward_rounded, size: 15, color: context.textMuted),
              ],
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildBackCard(BuildContext context, AppStrings s, FlashcardItem card) {
    final answer = card.activeAnswer(s.isEn);
    final tip = card.activeTip(s.isEn).trim();

    return DevCard(
      key: ValueKey('back_${card.id}'),
      onTap: () => setState(() => _isFlipped = false),
      borderColor: context.borderStrong,
      padding: const EdgeInsets.all(16),
      child: ConstrainedBox(
        constraints: const BoxConstraints(minHeight: 280),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Text(
                  s.t('ĐÁP ÁN', 'ANSWER'),
                  style: const TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12,
                    fontWeight: FontWeight.w600,
                    letterSpacing: 0.4,
                    color: AppTokens.success,
                  ),
                ),
                const Spacer(),
                _TtsActionButton(
                  isFetching: _isFetchingTts,
                  isPlaying: _isPlayingTts,
                  label: s.t('Nghe', 'Listen'),
                  stopLabel: s.t('Dừng', 'Stop'),
                  onTap: () => _toggleSpeak(answer),
                ),
              ],
            ),
            const SizedBox(height: 12),
            Divider(color: context.borderSubtle, height: 1, thickness: 1),
            const SizedBox(height: 12),
            MarkdownBody(
              data: answer,
              selectable: true,
              styleSheet: _buildMarkdownStyleSheet(context),
            ),
            if (tip.isNotEmpty) ...[
              const SizedBox(height: 14),
              Container(
                width: double.infinity,
                decoration: BoxDecoration(
                  color: context.subtleColor,
                  borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                  border: Border.all(color: context.borderSubtle, width: 1),
                ),
                child: IntrinsicHeight(
                  child: Row(
                    crossAxisAlignment: CrossAxisAlignment.stretch,
                    children: [
                      Container(
                        width: 3,
                        decoration: const BoxDecoration(
                          color: AppTokens.warning,
                          borderRadius: BorderRadius.only(
                            topLeft: Radius.circular(AppTokens.radiusMd),
                            bottomLeft: Radius.circular(AppTokens.radiusMd),
                          ),
                        ),
                      ),
                      Expanded(
                        child: Padding(
                          padding: const EdgeInsets.fromLTRB(10, 10, 12, 10),
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Row(
                                children: [
                                  const Icon(
                                    Icons.lightbulb_outline_rounded,
                                    size: 15,
                                    color: AppTokens.warning,
                                  ),
                                  const SizedBox(width: 6),
                                  Text(
                                    s.t('Mẹo phỏng vấn', 'Interview Tip'),
                                    style: TextStyle(
                                      fontSize: 12,
                                      fontWeight: FontWeight.w600,
                                      color: context.textPrimary,
                                    ),
                                  ),
                                ],
                              ),
                              const SizedBox(height: 4),
                              Text(
                                tip,
                                style: TextStyle(
                                  fontSize: 13,
                                  height: 1.5,
                                  color: context.textSecondary,
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    ],
                  ),
                ),
              ),
            ],
            const SizedBox(height: 14),
            Row(
              children: [
                Icon(Icons.flip_rounded, size: 15, color: context.textMuted),
                const SizedBox(width: 6),
                Text(
                  s.t('Chạm để quay lại câu hỏi', 'Tap to flip back to question'),
                  style: TextStyle(fontSize: 12, color: context.textMuted, fontWeight: FontWeight.w500),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildLeitnerBar(BuildContext context, AppStrings s, FlashcardItem card) {
    final now = DateTime.now().toUtc();
    final ratings = [
      (
        rating: 1,
        label: s.t('Lại', 'Again'),
        color: AppTokens.danger,
        interval: LeitnerEngine.calculateNextReview(card.boxLevel, 1, now).intervalDays,
      ),
      (
        rating: 2,
        label: s.t('Khó', 'Hard'),
        color: AppTokens.warning,
        interval: LeitnerEngine.calculateNextReview(card.boxLevel, 2, now).intervalDays,
      ),
      (
        rating: 3,
        label: s.t('Tốt', 'Good'),
        color: AppTokens.info,
        interval: LeitnerEngine.calculateNextReview(card.boxLevel, 3, now).intervalDays,
      ),
      (
        rating: 4,
        label: s.t('Thuộc', 'Mastered'),
        color: AppTokens.success,
        interval: LeitnerEngine.calculateNextReview(card.boxLevel, 4, now).intervalDays,
      ),
    ];

    return Container(
      decoration: BoxDecoration(
        color: context.surfaceColor,
        border: Border(top: BorderSide(color: context.borderSubtle, width: 1)),
      ),
      child: SafeArea(
        top: false,
        child: Padding(
          padding: const EdgeInsets.fromLTRB(12, 10, 12, 10),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Row(
                children: [
                  for (var i = 0; i < ratings.length; i++) ...[
                    if (i > 0) const SizedBox(width: 6),
                    Expanded(
                      child: _RatingButton(
                        label: ratings[i].label,
                        hint: '${ratings[i].interval}d',
                        dotColor: ratings[i].color,
                        enabled: !_isReviewing,
                        onTap: () => _submitRating(ratings[i].rating),
                      ),
                    ),
                  ],
                ],
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _DueOnlyToggle extends StatelessWidget {
  const _DueOnlyToggle({
    required this.active,
    required this.label,
    required this.onTap,
  });

  final bool active;
  final String label;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusMd);
    return Material(
      color: active ? AppTokens.primary : context.subtleColor,
      borderRadius: radius,
      child: InkWell(
        borderRadius: radius,
        onTap: onTap,
        child: Container(
          height: 34,
          padding: const EdgeInsets.symmetric(horizontal: 10),
          decoration: BoxDecoration(
            borderRadius: radius,
            border: Border.all(
              color: active ? AppTokens.primary : context.borderSubtle,
              width: 1,
            ),
          ),
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              Container(
                width: 6,
                height: 6,
                decoration: BoxDecoration(
                  shape: BoxShape.circle,
                  color: active ? Colors.white : AppTokens.warning,
                ),
              ),
              const SizedBox(width: 6),
              Text(
                label,
                style: TextStyle(
                  fontSize: 12,
                  fontWeight: FontWeight.w600,
                  color: active ? Colors.white : context.textPrimary,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _SyncButton extends StatelessWidget {
  const _SyncButton({
    required this.pendingCount,
    required this.isSyncing,
    required this.tooltip,
    required this.onTap,
  });

  final int pendingCount;
  final bool isSyncing;
  final String tooltip;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusMd);
    return Tooltip(
      message: tooltip,
      child: Material(
        color: context.subtleColor,
        borderRadius: radius,
        child: InkWell(
          borderRadius: radius,
          onTap: isSyncing ? null : onTap,
          child: Container(
            height: 34,
            padding: const EdgeInsets.symmetric(horizontal: 9),
            decoration: BoxDecoration(
              borderRadius: radius,
              border: Border.all(
                color: pendingCount > 0 ? AppTokens.warning : context.borderSubtle,
                width: 1,
              ),
            ),
            child: Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                if (isSyncing)
                  const SizedBox(
                    width: 14,
                    height: 14,
                    child: CircularProgressIndicator(strokeWidth: 1.8),
                  )
                else
                  Icon(
                    Icons.sync_rounded,
                    size: 16,
                    color: pendingCount > 0 ? AppTokens.warning : context.textPrimary,
                  ),
                if (pendingCount > 0) ...[
                  const SizedBox(width: 5),
                  Text(
                    '$pendingCount',
                    style: const TextStyle(
                      fontFamily: AppTokens.monoFontFamily,
                      fontSize: 12,
                      fontWeight: FontWeight.w600,
                      color: AppTokens.warning,
                    ),
                  ),
                ],
              ],
            ),
          ),
        ),
      ),
    );
  }
}

class _TopicChip extends StatelessWidget {
  const _TopicChip({
    required this.label,
    required this.selected,
    required this.onTap,
  });

  final String label;
  final bool selected;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusMd);
    return Material(
      color: selected ? AppTokens.primary : context.subtleColor,
      borderRadius: radius,
      child: InkWell(
        borderRadius: radius,
        onTap: onTap,
        child: Container(
          alignment: Alignment.center,
          padding: const EdgeInsets.symmetric(horizontal: 10),
          decoration: BoxDecoration(
            borderRadius: radius,
            border: Border.all(
              color: selected ? AppTokens.primary : context.borderSubtle,
              width: 1,
            ),
          ),
          child: Text(
            label,
            style: TextStyle(
              fontSize: 12,
              fontWeight: FontWeight.w600,
              color: selected ? Colors.white : context.textPrimary,
            ),
          ),
        ),
      ),
    );
  }
}

class _TtsActionButton extends StatelessWidget {
  const _TtsActionButton({
    required this.isFetching,
    required this.isPlaying,
    required this.label,
    required this.stopLabel,
    required this.onTap,
  });

  final bool isFetching;
  final bool isPlaying;
  final String label;
  final String stopLabel;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusMd);
    return Material(
      color: isPlaying ? context.primarySubtle : context.subtleColor,
      borderRadius: radius,
      child: InkWell(
        borderRadius: radius,
        onTap: onTap,
        child: Container(
          padding: const EdgeInsets.symmetric(horizontal: 9, vertical: 5),
          decoration: BoxDecoration(
            borderRadius: radius,
            border: Border.all(
              color: isPlaying ? AppTokens.primary : context.borderSubtle,
              width: 1,
            ),
          ),
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              if (isFetching)
                const SizedBox(
                  width: 13,
                  height: 13,
                  child: CircularProgressIndicator(strokeWidth: 1.8),
                )
              else
                Icon(
                  isPlaying ? Icons.stop_rounded : Icons.volume_up_rounded,
                  size: 15,
                  color: isPlaying ? AppTokens.primary : context.textPrimary,
                ),
              const SizedBox(width: 5),
              Text(
                isPlaying ? stopLabel : label,
                style: TextStyle(
                  fontSize: 12,
                  fontWeight: FontWeight.w600,
                  color: isPlaying ? AppTokens.primary : context.textPrimary,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _RatingButton extends StatelessWidget {
  const _RatingButton({
    required this.label,
    required this.hint,
    required this.dotColor,
    required this.enabled,
    required this.onTap,
  });

  final String label;
  final String hint;
  final Color dotColor;
  final bool enabled;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusMd);
    return Material(
      color: context.subtleColor,
      borderRadius: radius,
      child: InkWell(
        borderRadius: radius,
        onTap: enabled ? onTap : null,
        child: Container(
          padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 9),
          decoration: BoxDecoration(
            borderRadius: radius,
            border: Border.all(color: context.borderStrong, width: 1),
          ),
          child: Opacity(
            opacity: enabled ? 1 : 0.5,
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Row(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    Container(
                      width: 6,
                      height: 6,
                      decoration: BoxDecoration(color: dotColor, shape: BoxShape.circle),
                    ),
                    const SizedBox(width: 5),
                    Flexible(
                      child: Text(
                        label,
                        maxLines: 1,
                        overflow: TextOverflow.ellipsis,
                        style: TextStyle(
                          fontSize: 12,
                          fontWeight: FontWeight.w600,
                          color: context.textPrimary,
                        ),
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 2),
                Text(
                  hint,
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12,
                    fontWeight: FontWeight.w500,
                    color: context.textMuted,
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}

MarkdownStyleSheet _buildMarkdownStyleSheet(BuildContext context) {
  final base = Theme.of(context).textTheme;
  return MarkdownStyleSheet(
    p: TextStyle(fontSize: 15, height: 1.6, color: context.textPrimary),
    h1: base.titleLarge?.copyWith(color: context.textPrimary),
    h2: base.titleMedium?.copyWith(color: context.textPrimary),
    h3: base.titleSmall?.copyWith(color: context.textPrimary),
    strong: TextStyle(fontWeight: FontWeight.w700, color: context.textPrimary),
    em: TextStyle(fontStyle: FontStyle.italic, color: context.textPrimary),
    listBullet: TextStyle(fontSize: 15, height: 1.6, color: context.textSecondary),
    code: TextStyle(
      fontFamily: AppTokens.monoFontFamily,
      fontSize: 13,
      color: context.textPrimary,
      backgroundColor: context.subtleColor,
    ),
    codeblockPadding: const EdgeInsets.all(12),
    codeblockDecoration: BoxDecoration(
      color: context.subtleColor,
      borderRadius: BorderRadius.circular(AppTokens.radiusMd),
      border: Border.all(color: context.borderSubtle, width: 1),
    ),
    blockquote: TextStyle(fontSize: 14, height: 1.55, color: context.textSecondary),
    blockquotePadding: const EdgeInsets.fromLTRB(12, 8, 12, 8),
    blockquoteDecoration: BoxDecoration(
      color: context.subtleColor,
      border: Border(
        left: const BorderSide(color: AppTokens.primary, width: 3),
        top: BorderSide(color: context.borderSubtle, width: 1),
        right: BorderSide(color: context.borderSubtle, width: 1),
        bottom: BorderSide(color: context.borderSubtle, width: 1),
      ),
    ),
    tableHead: TextStyle(fontSize: 13, fontWeight: FontWeight.w600, color: context.textPrimary),
    tableBody: TextStyle(fontSize: 13, color: context.textSecondary),
    tableBorder: TableBorder.all(color: context.borderSubtle, width: 1),
    horizontalRuleDecoration: BoxDecoration(
      border: Border(top: BorderSide(color: context.borderSubtle, width: 1)),
    ),
  );
}
