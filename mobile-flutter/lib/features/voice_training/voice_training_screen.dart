import 'dart:async';
import 'package:audioplayers/audioplayers.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:speech_to_text/speech_to_text.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Bilingual Speech-to-Text + Neural TTS voice interview training screen.
class VoiceTrainingScreen extends ConsumerStatefulWidget {
  const VoiceTrainingScreen({super.key});

  @override
  ConsumerState<VoiceTrainingScreen> createState() => _VoiceTrainingScreenState();
}

class _VoiceTrainingScreenState extends ConsumerState<VoiceTrainingScreen> {
  final TextEditingController _transcriptController = TextEditingController();
  final SpeechToText _speech = SpeechToText();
  final AudioPlayer _audioPlayer = AudioPlayer();

  StreamSubscription<PlayerState>? _playerStateSub;
  StreamSubscription<void>? _playerCompleteSub;

  List<FlashcardItem> _cards = const [];
  int _currentIndex = 0;
  bool _loading = true;
  bool _speechInitialized = false;
  bool _isListening = false;
  bool _evaluating = false;
  bool _loadingAudio = false;
  String? _activeAudioKey; // 'question' | 'feedback'
  String? _sttError;
  String? _audioError;
  String? _evalError;
  String _speechBaseText = '';
  VoiceEvaluationResult? _evaluation;

  FlashcardItem? get _currentCard {
    if (_cards.isEmpty) return null;
    final safeIndex = _currentIndex.clamp(0, _cards.length - 1);
    return _cards[safeIndex];
  }

  @override
  void initState() {
    super.initState();
    _transcriptController.addListener(_onTranscriptChanged);

    _playerStateSub = _audioPlayer.onPlayerStateChanged.listen((state) {
      if (!mounted) return;
      if (state == PlayerState.stopped ||
          state == PlayerState.completed ||
          state == PlayerState.paused) {
        if (_activeAudioKey != null && !_loadingAudio) {
          setState(() => _activeAudioKey = null);
        }
      }
    });
    _playerCompleteSub = _audioPlayer.onPlayerComplete.listen((_) {
      if (!mounted) return;
      setState(() => _activeAudioKey = null);
    });

    WidgetsBinding.instance.addPostFrameCallback((_) => _loadQuestions());
  }

  void _onTranscriptChanged() {
    if (mounted) setState(() {});
  }

  @override
  void dispose() {
    _transcriptController.removeListener(_onTranscriptChanged);
    _transcriptController.dispose();
    unawaited(_playerStateSub?.cancel());
    unawaited(_playerCompleteSub?.cancel());
    if (_speechInitialized && _speech.isListening) {
      unawaited(_speech.stop());
    }
    unawaited(_audioPlayer.dispose());
    super.dispose();
  }

  Future<void> _loadQuestions() async {
    if (!mounted) return;
    setState(() {
      _loading = true;
      _evalError = null;
    });

    final api = ref.read(apiClientProvider);
    final cards = await api.getFlashcards(limit: 30);

    if (!mounted) return;
    setState(() {
      _cards = cards;
      _currentIndex = 0;
      _loading = false;
      _evaluation = null;
    });
  }

  Future<void> _nextQuestion() async {
    if (_cards.isEmpty) return;
    await _stopListening();
    await _stopAudio();
    if (!mounted) return;
    setState(() {
      _currentIndex = (_currentIndex + 1) % _cards.length;
      _transcriptController.clear();
      _evaluation = null;
      _evalError = null;
      _sttError = null;
      _audioError = null;
    });
  }

  Future<void> _toggleLanguage() async {
    final current = ref.read(languageProvider);
    final next = current == 'en' ? 'vi' : 'en';
    await _stopListening();
    await _stopAudio();
    await ref.read(languageProvider.notifier).setLanguage(next);
    if (!mounted) return;
    setState(() {
      _sttError = null;
      _audioError = null;
    });
  }

  Future<void> _stopAudio() async {
    try {
      await _audioPlayer.stop();
    } catch (_) {
      // Ignore audio stop failures during teardown or idle state.
    }
    if (mounted) {
      setState(() {
        _loadingAudio = false;
        _activeAudioKey = null;
      });
    }
  }

  Future<void> _playTts(String key, String rawText) async {
    final s = ref.read(stringsProvider);
    if (_activeAudioKey == key && !_loadingAudio) {
      await _stopAudio();
      return;
    }

    final text = rawText.trim();
    if (text.isEmpty) return;

    await _stopAudio();
    if (!mounted) return;
    setState(() {
      _loadingAudio = true;
      _activeAudioKey = key;
      _audioError = null;
    });

    try {
      final api = ref.read(apiClientProvider);
      final tts = await api.getTtsCache();
      final file = await tts.getOrFetchAudioFile(text, language: s.language);
      if (!mounted) return;

      if (file == null) {
        setState(() {
          _loadingAudio = false;
          _activeAudioKey = null;
          _audioError = s.t(
            'Không thể tải âm thanh Neural TTS từ máy chủ API.',
            'Could not load Neural TTS audio from the API server.',
          );
        });
        return;
      }

      setState(() => _loadingAudio = false);
      await _audioPlayer.play(DeviceFileSource(file.path));
    } catch (_) {
      if (!mounted) return;
      setState(() {
        _loadingAudio = false;
        _activeAudioKey = null;
        _audioError = s.t(
          'Thiết bị không thể phát tệp âm thanh TTS.',
          'Unable to play TTS audio on this device.',
        );
      });
    }
  }

  Future<void> _stopListening() async {
    if (!_isListening && !_speech.isListening) return;
    try {
      if (_speechInitialized) {
        await _speech.stop();
      }
    } catch (_) {
      // Ignore stop errors on unsupported emulators.
    }
    if (mounted) {
      setState(() => _isListening = false);
    }
  }

  String _formatSttError(String rawMsg, AppStrings s) {
    final normalized = rawMsg.toLowerCase();
    if (normalized.contains('permission')) {
      return s.t(
        'Chưa có quyền micro. Hãy cấp quyền hoặc nhập trực tiếp câu trả lời.',
        'Microphone permission denied. Grant access or type your answer below.',
      );
    }
    if (normalized.contains('no_match') || normalized.contains('speech_timeout')) {
      return s.t(
        'Không nhận diện được giọng nói. Hãy thử nói lại gần micro hơn.',
        'No speech recognized. Try again closer to the microphone.',
      );
    }
    if (normalized.contains('language')) {
      return s.t(
        'Gói ngôn ngữ nhận diện giọng nói chưa sẵn sàng trên thiết bị này.',
        'Speech recognition language pack is unavailable on this device.',
      );
    }
    return s.t(
      'Lỗi nhận diện giọng nói ($rawMsg). Bạn vẫn có thể nhập câu trả lời bằng tay.',
      'Speech recognizer error ($rawMsg). You can still type your answer manually.',
    );
  }

  Future<String?> _resolvePreferredLocaleId(bool isEn) async {
    try {
      final locales = await _speech.locales();
      if (locales.isEmpty) return null;
      final prefix = isEn ? 'en' : 'vi';
      final preferredExact = isEn ? 'en_us' : 'vi_vn';
      for (final loc in locales) {
        final norm = loc.localeId.toLowerCase().replaceAll('-', '_');
        if (norm == preferredExact) return loc.localeId;
      }
      for (final loc in locales) {
        if (loc.localeId.toLowerCase().startsWith(prefix)) {
          return loc.localeId;
        }
      }
    } catch (_) {
      // Fall back to system default locale if querying locales fails.
    }
    return null;
  }

  Future<void> _toggleRecording() async {
    final s = ref.read(stringsProvider);
    if (_isListening) {
      await _stopListening();
      return;
    }

    await _stopAudio();
    if (!mounted) return;
    setState(() => _sttError = null);

    try {
      if (!_speechInitialized) {
        _speechInitialized = await _speech.initialize(
          onError: (err) {
            if (!mounted) return;
            setState(() {
              _isListening = false;
              _sttError = _formatSttError(err.errorMsg, ref.read(stringsProvider));
            });
          },
          onStatus: (status) {
            if (!mounted) return;
            if (status == 'done' || status == 'notListening') {
              setState(() => _isListening = false);
            }
          },
        );
      }

      if (!_speechInitialized) {
        if (!mounted) return;
        setState(() {
          _isListening = false;
          _sttError = s.t(
            'Micro hoặc dịch vụ Speech-to-Text không khả dụng trên thiết bị/máy ảo này. Bạn có thể gõ câu trả lời trực tiếp.',
            'Microphone or Speech-to-Text is unavailable on this device/emulator. You can type your answer directly.',
          );
        });
        return;
      }

      final localeId = await _resolvePreferredLocaleId(s.isEn);
      _speechBaseText = _transcriptController.text.trim();

      if (!mounted) return;
      setState(() => _isListening = true);

      await _speech.listen(
        onResult: (result) {
          if (!mounted) return;
          final spoken = result.recognizedWords.trim();
          final combined = _speechBaseText.isEmpty
              ? spoken
              : (spoken.isEmpty ? _speechBaseText : '$_speechBaseText $spoken');
          _transcriptController.value = TextEditingValue(
            text: combined,
            selection: TextSelection.collapsed(offset: combined.length),
          );
        },
        listenOptions: SpeechListenOptions(
          listenMode: ListenMode.dictation,
          partialResults: true,
          cancelOnError: false,
          localeId: localeId,
          listenFor: const Duration(seconds: 60),
          pauseFor: const Duration(seconds: 5),
        ),
      );
    } catch (_) {
      if (!mounted) return;
      setState(() {
        _isListening = false;
        _sttError = s.t(
          'Không thể khởi động ghi âm giọng nói. Hãy kiểm tra quyền micro hoặc nhập câu trả lời bằng tay.',
          'Unable to start speech recognition. Check microphone permissions or type your answer.',
        );
      });
    }
  }

  Future<void> _evaluateAnswer() async {
    final s = ref.read(stringsProvider);
    final card = _currentCard;
    final transcript = _transcriptController.text.trim();
    if (card == null || transcript.isEmpty || _evaluating) return;

    await _stopListening();
    await _stopAudio();

    if (!mounted) return;
    setState(() {
      _evaluating = true;
      _evalError = null;
    });

    final api = ref.read(apiClientProvider);
    final result = await api.evaluateVoiceAnswer(
      flashcardId: card.id,
      question: card.activeQuestion(s.isEn),
      transcript: transcript,
      topic: card.topic,
      difficulty: card.difficulty,
    );

    if (!mounted) return;
    if (!result.isSuccess) {
      setState(() {
        _evaluating = false;
        _evalError = s.t(
          'Không thể chấm điểm câu trả lời lúc này. Hãy kiểm tra kết nối máy chủ API.',
          'Could not evaluate your answer right now. Please check your API server connection.',
        );
      });
      return;
    }

    setState(() {
      _evaluating = false;
      _evaluation = result;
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

  Color _scoreColor(int score) {
    if (score >= 80) return AppTokens.success;
    if (score >= 60) return AppTokens.warning;
    return AppTokens.danger;
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    ref.listen<int>(dataRefreshTickProvider, (_, __) => _loadQuestions());

    final card = _currentCard;
    final canEvaluate = !_evaluating && card != null && _transcriptController.text.trim().isNotEmpty;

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
        title: Text(s.t('Luyện phỏng vấn AI', 'Voice Interview Lab')),
        actions: [
          Padding(
            padding: const EdgeInsets.symmetric(vertical: 12),
            child: InkWell(
              borderRadius: BorderRadius.circular(AppTokens.radiusSm),
              onTap: _toggleLanguage,
              child: Container(
                padding: const EdgeInsets.symmetric(horizontal: 10),
                alignment: Alignment.center,
                decoration: BoxDecoration(
                  color: context.subtleColor,
                  borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                  border: Border.all(color: context.borderStrong, width: 1),
                ),
                child: Text(
                  s.isEn ? 'EN' : 'VI',
                  style: TextStyle(
                    fontFamily: AppTokens.monoFontFamily,
                    fontSize: 12,
                    fontWeight: FontWeight.w700,
                    color: context.textPrimary,
                  ),
                ),
              ),
            ),
          ),
          IconButton(
            tooltip: s.t('Câu tiếp theo', 'Next Question'),
            onPressed: _cards.isEmpty ? null : _nextQuestion,
            icon: const Icon(Icons.skip_next_rounded),
          ),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : card == null
              ? _buildEmptyState(context, s)
              : ListView(
                  padding: const EdgeInsets.all(AppTokens.spaceLg),
                  children: [
                    _buildQuestionCard(context, card, s),
                    const SizedBox(height: AppTokens.spaceMd),
                    _buildRecorderCard(context, s, canEvaluate),
                    if (_evalError != null) ...[
                      const SizedBox(height: AppTokens.spaceMd),
                      _buildInlineBanner(context, _evalError!, AppTokens.danger, Icons.error_outline_rounded),
                    ],
                    if (_evaluation != null) ...[
                      const SizedBox(height: AppTokens.spaceMd),
                      _buildEvaluationCard(context, _evaluation!, s),
                    ],
                    const SizedBox(height: AppTokens.spaceXl),
                  ],
                ),
    );
  }

  Widget _buildEmptyState(BuildContext context, AppStrings s) {
    return Padding(
      padding: const EdgeInsets.all(AppTokens.spaceLg),
      child: DevCard(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const DotBadge(label: 'Offline', dotColor: AppTokens.warning, compact: true),
            const SizedBox(height: AppTokens.spaceMd),
            Text(
              s.t(
                'Chưa có câu hỏi phỏng vấn. Hãy kiểm tra kết nối máy chủ API rồi thử lại.',
                'No interview questions loaded yet. Check your API server connection and retry.',
              ),
              style: Theme.of(context).textTheme.bodyMedium?.copyWith(color: context.textPrimary),
            ),
            const SizedBox(height: AppTokens.spaceMd),
            ElevatedButton.icon(
              onPressed: _loadQuestions,
              icon: const Icon(Icons.refresh_rounded, size: 18),
              label: Text(s.retry),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildQuestionCard(BuildContext context, FlashcardItem card, AppStrings s) {
    final isPlayingQuestion = _activeAudioKey == 'question';
    final topicLabel = card.topicName.trim().isNotEmpty ? card.topicName : card.topic;

    return DevCard(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Flexible(
                child: DotBadge(
                  label: topicLabel.isNotEmpty ? topicLabel : '.NET',
                  dotColor: AppTokens.primary,
                  compact: true,
                ),
              ),
              const SizedBox(width: AppTokens.spaceSm),
              DotBadge(
                label: s.difficulty(card.difficulty),
                dotColor: _difficultyColor(card.difficulty),
                compact: true,
              ),
              const Spacer(),
              Text(
                '${_currentIndex + 1}/${_cards.length}',
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 12,
                  fontWeight: FontWeight.w600,
                  color: context.textMuted,
                ),
              ),
            ],
          ),
          const SizedBox(height: AppTokens.spaceMd),
          Text(
            card.activeQuestion(s.isEn),
            style: Theme.of(context).textTheme.titleMedium?.copyWith(
                  color: context.textPrimary,
                  height: 1.5,
                ),
          ),
          const SizedBox(height: AppTokens.spaceMd),
          Wrap(
            spacing: AppTokens.spaceSm,
            runSpacing: AppTokens.spaceSm,
            children: [
              OutlinedButton.icon(
                onPressed: () => _playTts('question', card.activeQuestion(s.isEn)),
                icon: isPlayingQuestion && _loadingAudio
                    ? const SizedBox(
                        width: 15,
                        height: 15,
                        child: CircularProgressIndicator(strokeWidth: 2),
                      )
                    : Icon(
                        isPlayingQuestion ? Icons.stop_rounded : Icons.volume_up_outlined,
                        size: 18,
                      ),
                label: Text(
                  isPlayingQuestion && !_loadingAudio
                      ? s.t('Dừng nghe', 'Stop')
                      : s.t('Nghe câu hỏi', 'Listen'),
                ),
              ),
              OutlinedButton.icon(
                onPressed: _nextQuestion,
                icon: const Icon(Icons.skip_next_rounded, size: 18),
                label: Text(s.t('Câu khác', 'Next Question')),
              ),
            ],
          ),
          if (_audioError != null) ...[
            const SizedBox(height: AppTokens.spaceSm),
            _buildInlineBanner(context, _audioError!, AppTokens.warning, Icons.volume_off_outlined),
          ],
        ],
      ),
    );
  }

  Widget _buildRecorderCard(BuildContext context, AppStrings s, bool canEvaluate) {
    return DevCard(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Row(
            children: [
              DotBadge(
                label: _isListening ? s.t('Đang nghe...', 'Listening') : s.t('Sẵn sàng', 'Ready'),
                dotColor: _isListening ? AppTokens.danger : context.textMuted,
                compact: true,
              ),
              const Spacer(),
              if (_transcriptController.text.isNotEmpty)
                TextButton.icon(
                  onPressed: _evaluating
                      ? null
                      : () => _transcriptController.clear(),
                  icon: const Icon(Icons.close_rounded, size: 16),
                  label: Text(s.t('Xóa', 'Clear')),
                ),
            ],
          ),
          const SizedBox(height: AppTokens.spaceMd),
          SizedBox(
            height: 44,
            child: _isListening
                ? ElevatedButton.icon(
                    onPressed: _toggleRecording,
                    style: ElevatedButton.styleFrom(
                      backgroundColor: AppTokens.danger,
                      foregroundColor: Colors.white,
                    ),
                    icon: const Icon(Icons.stop_rounded, size: 18),
                    label: Text(s.t('Dừng ghi âm', 'Stop Recording')),
                  )
                : OutlinedButton.icon(
                    onPressed: _evaluating ? null : _toggleRecording,
                    icon: Icon(
                      Icons.mic_none_rounded,
                      size: 18,
                      color: context.isDark ? const Color(0xFFB4A1F7) : AppTokens.primary,
                    ),
                    label: Text(s.t('Bắt đầu nói (STT)', 'Start Recording')),
                  ),
          ),
          if (_sttError != null) ...[
            const SizedBox(height: AppTokens.spaceSm),
            _buildInlineBanner(context, _sttError!, AppTokens.warning, Icons.mic_off_outlined),
          ],
          const SizedBox(height: AppTokens.spaceMd),
          Text(
            s.t('Bản ghi câu trả lời (có thể chỉnh sửa)', 'Transcript (editable)'),
            style: Theme.of(context).textTheme.bodySmall?.copyWith(color: context.textSecondary),
          ),
          const SizedBox(height: 6),
          TextField(
            controller: _transcriptController,
            minLines: 4,
            maxLines: 8,
            decoration: InputDecoration(
              hintText: s.t(
                'Nhấn ghi âm hoặc nhập trực tiếp câu trả lời phỏng vấn...',
                'Start recording or type your interview answer directly...',
              ),
              hintStyle: TextStyle(color: context.textMuted, fontSize: 14),
            ),
          ),
          const SizedBox(height: AppTokens.spaceMd),
          ElevatedButton.icon(
            onPressed: canEvaluate ? _evaluateAnswer : null,
            icon: _evaluating
                ? const SizedBox(
                    width: 16,
                    height: 16,
                    child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                  )
                : const Icon(Icons.analytics_outlined, size: 18),
            label: Text(
              _evaluating
                  ? s.t('Đang chấm điểm...', 'Evaluating...')
                  : s.t('Chấm điểm câu trả lời', 'Evaluate Answer'),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildEvaluationCard(BuildContext context, VoiceEvaluationResult eval, AppStrings s) {
    final overallColor = _scoreColor(eval.overallScore);
    final isPlayingFeedback = _activeAudioKey == 'feedback';
    final spokenText = eval.spokenSummary.trim().isNotEmpty ? eval.spokenSummary : eval.feedback;

    return DevCard(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            crossAxisAlignment: CrossAxisAlignment.center,
            children: [
              Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    s.t('Điểm tổng kết', 'Overall Score'),
                    style: Theme.of(context).textTheme.bodySmall?.copyWith(color: context.textSecondary),
                  ),
                  const SizedBox(height: 2),
                  Row(
                    crossAxisAlignment: CrossAxisAlignment.baseline,
                    textBaseline: TextBaseline.alphabetic,
                    children: [
                      Text(
                        '${eval.overallScore}',
                        style: TextStyle(
                          fontFamily: AppTokens.monoFontFamily,
                          fontSize: 28,
                          fontWeight: FontWeight.w700,
                          color: overallColor,
                        ),
                      ),
                      Text(
                        ' / 100',
                        style: TextStyle(
                          fontFamily: AppTokens.monoFontFamily,
                          fontSize: 13,
                          fontWeight: FontWeight.w600,
                          color: context.textMuted,
                        ),
                      ),
                    ],
                  ),
                ],
              ),
              const Spacer(),
              if (eval.performanceRating.trim().isNotEmpty)
                Flexible(
                  child: DotBadge(
                    label: eval.performanceRating,
                    dotColor: overallColor,
                  ),
                ),
            ],
          ),
          const SizedBox(height: AppTokens.spaceMd),
          Divider(height: 1, color: context.borderSubtle),
          const SizedBox(height: AppTokens.spaceMd),
          _RubricRow(
            label: s.t('Độ chính xác kỹ thuật', 'Technical Accuracy'),
            score: eval.technicalAccuracyScore,
            color: _scoreColor(eval.technicalAccuracyScore),
          ),
          const SizedBox(height: AppTokens.spaceSm),
          _RubricRow(
            label: s.t('Mạch lạc & cấu trúc', 'Clarity & Structure'),
            score: eval.clarityStructureScore,
            color: _scoreColor(eval.clarityStructureScore),
          ),
          const SizedBox(height: AppTokens.spaceSm),
          _RubricRow(
            label: s.t('Chiều sâu & thực tế', 'Depth & Practicality'),
            score: eval.depthPracticalScore,
            color: _scoreColor(eval.depthPracticalScore),
          ),
          if (eval.feedback.trim().isNotEmpty) ...[
            const SizedBox(height: AppTokens.spaceMd),
            Text(
              s.t('Nhận xét', 'Feedback'),
              style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
            ),
            const SizedBox(height: 4),
            Text(
              eval.feedback,
              style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                    color: context.textPrimary,
                    height: 1.55,
                  ),
            ),
          ],
          if (eval.strengths.isNotEmpty) ...[
            const SizedBox(height: AppTokens.spaceMd),
            Text(
              s.t('Điểm mạnh', 'Strengths'),
              style: Theme.of(context).textTheme.titleSmall?.copyWith(color: AppTokens.success),
            ),
            const SizedBox(height: 6),
            for (final item in eval.strengths)
              _BulletLine(text: item, dotColor: AppTokens.success),
          ],
          if (eval.missingPoints.isNotEmpty) ...[
            const SizedBox(height: AppTokens.spaceMd),
            Text(
              s.t('Điểm cần bổ sung', 'Missing Points'),
              style: Theme.of(context).textTheme.titleSmall?.copyWith(color: AppTokens.warning),
            ),
            const SizedBox(height: 6),
            for (final item in eval.missingPoints)
              _BulletLine(text: item, dotColor: AppTokens.warning),
          ],
          if (eval.followUpQuestion.trim().isNotEmpty) ...[
            const SizedBox(height: AppTokens.spaceMd),
            Container(
              width: double.infinity,
              padding: const EdgeInsets.all(AppTokens.spaceMd),
              decoration: BoxDecoration(
                color: context.subtleColor,
                borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                border: Border.all(color: context.borderSubtle, width: 1),
              ),
              child: Row(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const Icon(Icons.help_outline_rounded, size: 17, color: AppTokens.info),
                  const SizedBox(width: AppTokens.spaceSm),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          s.t('Câu hỏi đào sâu', 'Follow-up Question'),
                          style: TextStyle(
                            fontSize: 12,
                            fontWeight: FontWeight.w700,
                            color: context.textSecondary,
                          ),
                        ),
                        const SizedBox(height: 3),
                        Text(
                          eval.followUpQuestion,
                          style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                                color: context.textPrimary,
                              ),
                        ),
                      ],
                    ),
                  ),
                ],
              ),
            ),
          ],
          if (spokenText.trim().isNotEmpty) ...[
            const SizedBox(height: AppTokens.spaceMd),
            OutlinedButton.icon(
              onPressed: () => _playTts('feedback', spokenText),
              icon: isPlayingFeedback && _loadingAudio
                  ? const SizedBox(
                      width: 15,
                      height: 15,
                      child: CircularProgressIndicator(strokeWidth: 2),
                    )
                  : Icon(
                      isPlayingFeedback ? Icons.stop_rounded : Icons.record_voice_over_outlined,
                      size: 18,
                    ),
              label: Text(
                isPlayingFeedback && !_loadingAudio
                    ? s.t('Dừng phát', 'Stop Audio')
                    : s.t('Nghe nhận xét', 'Listen Feedback'),
              ),
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildInlineBanner(BuildContext context, String message, Color accent, IconData icon) {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(10),
      decoration: BoxDecoration(
        color: accent.withAlpha(context.isDark ? 32 : 16),
        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
        border: Border.all(color: accent.withAlpha(115), width: 1),
      ),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Icon(icon, size: 16, color: accent),
          const SizedBox(width: AppTokens.spaceSm),
          Expanded(
            child: Text(
              message,
              style: TextStyle(
                fontSize: 12.5,
                height: 1.4,
                color: context.textPrimary,
              ),
            ),
          ),
        ],
      ),
    );
  }
}

class _RubricRow extends StatelessWidget {
  const _RubricRow({
    required this.label,
    required this.score,
    required this.color,
  });

  final String label;
  final int score;
  final Color color;

  @override
  Widget build(BuildContext context) {
    final ratio = (score / 100).clamp(0.0, 1.0);
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Row(
          children: [
            Expanded(
              child: Text(
                label,
                style: TextStyle(
                  fontSize: 13,
                  fontWeight: FontWeight.w500,
                  color: context.textSecondary,
                ),
              ),
            ),
            Text(
              '$score/100',
              style: TextStyle(
                fontFamily: AppTokens.monoFontFamily,
                fontSize: 12,
                fontWeight: FontWeight.w700,
                color: context.textPrimary,
              ),
            ),
          ],
        ),
        const SizedBox(height: 5),
        ClipRRect(
          borderRadius: BorderRadius.circular(AppTokens.radiusSm),
          child: LinearProgressIndicator(
            value: ratio,
            minHeight: 6,
            backgroundColor: context.subtleColor,
            valueColor: AlwaysStoppedAnimation<Color>(color),
          ),
        ),
      ],
    );
  }
}

class _BulletLine extends StatelessWidget {
  const _BulletLine({
    required this.text,
    required this.dotColor,
  });

  final String text;
  final Color dotColor;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 5),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Container(
            width: 6,
            height: 6,
            margin: const EdgeInsets.only(top: 7, right: 8),
            decoration: BoxDecoration(color: dotColor, shape: BoxShape.circle),
          ),
          Expanded(
            child: Text(
              text,
              style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                    color: context.textPrimary,
                    height: 1.45,
                  ),
            ),
          ),
        ],
      ),
    );
  }
}
