import 'dart:async';
import 'package:audioplayers/audioplayers.dart';
import 'package:flutter/material.dart';
import 'package:flutter_markdown_plus/flutter_markdown_plus.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

class AtusChatScreen extends ConsumerStatefulWidget {
  const AtusChatScreen({super.key});

  @override
  ConsumerState<AtusChatScreen> createState() => _AtusChatScreenState();
}

class _AtusChatScreenState extends ConsumerState<AtusChatScreen>
    with SingleTickerProviderStateMixin {
  final TextEditingController _textController = TextEditingController();
  final ScrollController _scrollController = ScrollController();
  final AudioPlayer _audioPlayer = AudioPlayer(playerId: 'atus_chat_tts');
  late final AnimationController _cursorController;

  StreamSubscription<AtusStreamEvent>? _streamSub;
  StreamSubscription<void>? _playerCompleteSub;

  final List<AtusChatMessage> _messages = [];
  String? _conversationId;
  String? _conversationTitle;
  bool _isStreaming = false;
  bool _loadingHistory = false;
  int? _fetchingTtsIndex;
  int? _speakingIndex;

  @override
  void initState() {
    super.initState();
    _cursorController = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 520),
    )..repeat(reverse: true);
    _playerCompleteSub = _audioPlayer.onPlayerComplete.listen((_) {
      if (mounted) {
        setState(() => _speakingIndex = null);
      }
    });
  }

  @override
  void dispose() {
    _streamSub?.cancel();
    _playerCompleteSub?.cancel();
    _audioPlayer.dispose();
    _textController.dispose();
    _scrollController.dispose();
    _cursorController.dispose();
    super.dispose();
  }

  List<({String label, String prompt})> _starterPrompts(AppStrings s) => [
        (
          label: 'async/await deadlock',
          prompt: s.t(
            'Giải thích nguyên nhân gây async/await deadlock trong .NET và cách tránh.',
            'Explain what causes async/await deadlock in .NET and how to avoid it.',
          ),
        ),
        (
          label: 'EF Core N+1',
          prompt: s.t(
            'Cách phát hiện và sửa triệt để lỗi truy vấn N+1 trong EF Core?',
            'How do I detect and fix EF Core N+1 query issues?',
          ),
        ),
        (
          label: 'Span<T> vs Memory<T>',
          prompt: s.t(
            'So sánh Span<T> và Memory<T> trong C# 14 kèm ví dụ ngắn.',
            'Compare Span<T> vs Memory<T> in C# 14 with a concise example.',
          ),
        ),
      ];

  void _scrollToBottom({bool jump = false}) {
    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (!mounted || !_scrollController.hasClients) return;
      final target = _scrollController.position.maxScrollExtent;
      if (jump) {
        _scrollController.jumpTo(target);
      } else {
        _scrollController.animateTo(
          target,
          duration: const Duration(milliseconds: 120),
          curve: Curves.easeOut,
        );
      }
    });
  }

  Future<void> _stopAudio() async {
    if (_speakingIndex == null && _fetchingTtsIndex == null) return;
    try {
      await _audioPlayer.stop();
    } catch (_) {
      // Ignore platform audio errors when idle or in headless environments.
    }
    if (mounted) {
      setState(() {
        _speakingIndex = null;
        _fetchingTtsIndex = null;
      });
    }
  }

  Future<void> _toggleSpeakMessage(int index, String text) async {
    final s = ref.read(stringsProvider);
    if (_speakingIndex == index || _fetchingTtsIndex == index) {
      await _stopAudio();
      return;
    }
    if (text.trim().isEmpty) return;

    await _stopAudio();
    if (!mounted) return;
    setState(() => _fetchingTtsIndex = index);

    try {
      final cache = await ref.read(apiClientProvider).getTtsCache();
      final file = await cache.getOrFetchAudioFile(text, language: s.isEn ? 'en' : 'vi');
      if (!mounted) return;
      if (file == null) {
        setState(() => _fetchingTtsIndex = null);
        _showSnack(
          s.t('Không tải được giọng đọc Neural TTS.', 'Neural TTS audio is currently unavailable.'),
          isError: true,
        );
        return;
      }
      await _audioPlayer.stop();
      await _audioPlayer.play(DeviceFileSource(file.path));
      if (!mounted) return;
      setState(() {
        _fetchingTtsIndex = null;
        _speakingIndex = index;
      });
    } catch (_) {
      if (!mounted) return;
      setState(() {
        _fetchingTtsIndex = null;
        _speakingIndex = null;
      });
      _showSnack(
        s.t('Không phát được âm thanh TTS.', 'Unable to play TTS audio.'),
        isError: true,
      );
    }
  }

  Future<void> _sendMessage([String? overrideText]) async {
    final s = ref.read(stringsProvider);
    final raw = (overrideText ?? _textController.text).trim();
    if (raw.isEmpty || _isStreaming) return;

    await _stopAudio();
    if (overrideText == null) {
      _textController.clear();
    }

    final assistantMsg = AtusChatMessage(role: 'assistant', content: '', isStreaming: true);
    setState(() {
      _messages.add(AtusChatMessage(role: 'user', content: raw));
      _messages.add(assistantMsg);
      _isStreaming = true;
    });
    _scrollToBottom();

    try {
      final stream = ref.read(apiClientProvider).streamAtusChat(
            raw,
            conversationId: _conversationId,
          );
      _streamSub = stream.listen(
        (event) {
          if (!mounted) return;
          switch (event.type) {
            case AtusStreamEventType.init:
              setState(() {
                if (event.conversationId != null && event.conversationId!.isNotEmpty) {
                  _conversationId = event.conversationId;
                }
                if (event.title.isNotEmpty) {
                  _conversationTitle = event.title;
                }
              });
            case AtusStreamEventType.chunk:
              setState(() {
                assistantMsg.content += event.text;
              });
              _scrollToBottom(jump: true);
            case AtusStreamEventType.done:
              setState(() {
                if (event.conversationId != null && event.conversationId!.isNotEmpty) {
                  _conversationId = event.conversationId;
                }
                if (event.title.isNotEmpty) {
                  _conversationTitle = event.title;
                }
                assistantMsg.isStreaming = false;
                _isStreaming = false;
              });
            case AtusStreamEventType.error:
              setState(() {
                assistantMsg.isStreaming = false;
                _isStreaming = false;
                final errText = event.message.isNotEmpty
                    ? event.message
                    : s.t('Lỗi kết nối SSE từ máy chủ.', 'SSE stream error from server.');
                if (assistantMsg.content.isEmpty) {
                  assistantMsg.content = '**Error:** $errText';
                } else {
                  assistantMsg.content += '\n\n> **Error:** $errText';
                }
              });
          }
        },
        onError: (Object error) {
          if (!mounted) return;
          setState(() {
            assistantMsg.isStreaming = false;
            _isStreaming = false;
            final msg = s.t(
              'Không kết nối được Atus AI ($error).',
              'Could not reach Atus AI ($error).',
            );
            if (assistantMsg.content.isEmpty) {
              assistantMsg.content = msg;
            }
          });
        },
        onDone: () {
          if (!mounted) return;
          setState(() {
            assistantMsg.isStreaming = false;
            _isStreaming = false;
            if (assistantMsg.content.isEmpty) {
              assistantMsg.content = s.t(
                'Không nhận được phản hồi từ Atus AI.',
                'No response received from Atus AI.',
              );
            }
          });
        },
        cancelOnError: false,
      );
    } catch (e) {
      if (!mounted) return;
      setState(() {
        assistantMsg.isStreaming = false;
        assistantMsg.content = s.t(
          'Không kết nối được Atus AI ($e).',
          'Could not reach Atus AI ($e).',
        );
        _isStreaming = false;
      });
    }
  }

  Future<void> _stopStreaming() async {
    await _streamSub?.cancel();
    _streamSub = null;
    if (!mounted) return;
    final s = ref.read(stringsProvider);
    setState(() {
      _isStreaming = false;
      if (_messages.isNotEmpty && !_messages.last.isUser && _messages.last.isStreaming) {
        _messages.last.isStreaming = false;
        if (_messages.last.content.trim().isEmpty) {
          _messages.last.content = s.t('_Đã dừng tạo phản hồi._', '_Generation stopped._');
        }
      }
    });
  }

  Future<void> _startNewChat() async {
    await _streamSub?.cancel();
    _streamSub = null;
    await _stopAudio();
    if (!mounted) return;
    setState(() {
      _messages.clear();
      _conversationId = null;
      _conversationTitle = null;
      _isStreaming = false;
    });
  }

  Future<void> _loadSavedConversation(AtusConversationSummary item) async {
    final s = ref.read(stringsProvider);
    final api = ref.read(apiClientProvider);

    await _streamSub?.cancel();
    _streamSub = null;
    await _stopAudio();
    if (!mounted) return;

    setState(() {
      _conversationId = item.id;
      _conversationTitle = item.title;
      _isStreaming = false;
      _loadingHistory = true;
      _messages.clear();
    });

    final detail = await api.getAtusConversationDetail(item.id);
    if (!mounted) return;

    if (detail == null) {
      setState(() => _loadingHistory = false);
      _showSnack(
        s.t(
          'Không tải được tin nhắn cũ (${api.lastErrorMessage ?? 'lỗi kết nối'}). Bạn vẫn có thể tiếp tục nhắn mới.',
          'Could not load previous messages (${api.lastErrorMessage ?? 'network error'}). You can still continue chatting.',
        ),
        isError: true,
      );
      return;
    }

    setState(() {
      _conversationId = detail.id.isNotEmpty ? detail.id : item.id;
      _conversationTitle = detail.title.isNotEmpty ? detail.title : item.title;
      _messages
        ..clear()
        ..addAll(detail.messages);
      _loadingHistory = false;
    });
    if (_messages.isNotEmpty) {
      _scrollToBottom(jump: true);
    }
  }

  Future<void> _openHistorySheet() async {
    final s = ref.read(stringsProvider);
    final api = ref.read(apiClientProvider);
    final conversationsFuture = api.getAtusConversations();

    await showModalBottomSheet<void>(
      context: context,
      backgroundColor: context.surfaceColor,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(AppTokens.radiusLg)),
      ),
      builder: (sheetContext) {
        return SafeArea(
          child: SizedBox(
            height: MediaQuery.of(sheetContext).size.height * 0.6,
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                Padding(
                  padding: const EdgeInsets.fromLTRB(16, 14, 8, 12),
                  child: Row(
                    children: [
                      const Icon(Icons.history_rounded, size: 18),
                      const SizedBox(width: 8),
                      Expanded(
                        child: Text(
                          s.t('Lịch sử trò chuyện', 'Conversation History'),
                          style: Theme.of(sheetContext).textTheme.titleSmall,
                        ),
                      ),
                      IconButton(
                        icon: const Icon(Icons.close_rounded, size: 20),
                        onPressed: () => Navigator.of(sheetContext).pop(),
                      ),
                    ],
                  ),
                ),
                Divider(color: sheetContext.borderSubtle, height: 1, thickness: 1),
                Expanded(
                  child: FutureBuilder<List<AtusConversationSummary>>(
                    future: conversationsFuture,
                    builder: (ctx, snapshot) {
                      if (snapshot.connectionState == ConnectionState.waiting) {
                        return const Center(child: CircularProgressIndicator(strokeWidth: 2));
                      }
                      final items = snapshot.data ?? const [];
                      if (items.isEmpty) {
                        return Center(
                          child: Padding(
                            padding: const EdgeInsets.all(24),
                            child: Text(
                              s.t(
                                'Chưa có phiên trò chuyện nào được lưu.',
                                'No saved conversations yet.',
                              ),
                              textAlign: TextAlign.center,
                              style: Theme.of(ctx).textTheme.bodyMedium,
                            ),
                          ),
                        );
                      }
                      return ListView.separated(
                        padding: const EdgeInsets.all(12),
                        itemCount: items.length,
                        separatorBuilder: (_, __) => const SizedBox(height: 8),
                        itemBuilder: (_, idx) {
                          final item = items[idx];
                          final active = item.id == _conversationId;
                          return DevCard(
                            borderColor: active ? AppTokens.primary : null,
                            color: active ? ctx.primarySubtle : null,
                            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
                            onTap: () {
                              Navigator.of(sheetContext).pop();
                              _loadSavedConversation(item);
                            },
                            child: Row(
                              children: [
                                Icon(
                                  Icons.chat_bubble_outline_rounded,
                                  size: 16,
                                  color: active ? AppTokens.primary : ctx.textSecondary,
                                ),
                                const SizedBox(width: 10),
                                Expanded(
                                  child: Column(
                                    crossAxisAlignment: CrossAxisAlignment.start,
                                    children: [
                                      Text(
                                        item.title,
                                        maxLines: 1,
                                        overflow: TextOverflow.ellipsis,
                                        style: TextStyle(
                                          fontSize: 14,
                                          fontWeight: FontWeight.w600,
                                          color: ctx.textPrimary,
                                        ),
                                      ),
                                      if (item.updatedAt != null || item.messageCount > 0) ...[
                                        const SizedBox(height: 2),
                                        Text(
                                          [
                                            if (item.updatedAt != null) _formatTimestamp(item.updatedAt!),
                                            if (item.messageCount > 0)
                                              s.isEn ? '${item.messageCount} msgs' : '${item.messageCount} tin nhắn',
                                          ].join(' · '),
                                          style: TextStyle(
                                            fontFamily: AppTokens.monoFontFamily,
                                            fontSize: 12,
                                            color: ctx.textMuted,
                                          ),
                                        ),
                                      ],
                                    ],
                                  ),
                                ),
                                if (active)
                                  DotBadge(
                                    label: s.t('Đang mở', 'Active'),
                                    dotColor: AppTokens.primary,
                                    compact: true,
                                  ),
                              ],
                            ),
                          );
                        },
                      );
                    },
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }

  String _formatTimestamp(DateTime dt) {
    final local = dt.toLocal();
    final dd = local.day.toString().padLeft(2, '0');
    final mm = local.month.toString().padLeft(2, '0');
    final hh = local.hour.toString().padLeft(2, '0');
    final min = local.minute.toString().padLeft(2, '0');
    return '$dd/$mm $hh:$min';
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

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(stringsProvider);
    final auth = ref.watch(authProvider);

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
        title: Row(
          children: [
            const Text('Atus AI'),
            const SizedBox(width: 8),
            DotBadge(
              label: _isStreaming ? s.t('Đang trả lời', 'Streaming') : 'SSE',
              dotColor: _isStreaming ? AppTokens.warning : AppTokens.success,
              compact: true,
            ),
          ],
        ),
        actions: [
          if (auth.isAuthenticated)
            IconButton(
              icon: const Icon(Icons.history_rounded),
              tooltip: s.t('Lịch sử', 'History'),
              onPressed: _openHistorySheet,
            ),
          IconButton(
            icon: const Icon(Icons.add_comment_outlined),
            tooltip: s.t('Cuộc trò chuyện mới', 'New Chat'),
            onPressed: _startNewChat,
          ),
          const SizedBox(width: 4),
        ],
      ),
      body: Column(
        children: [
          if (_conversationTitle != null && _conversationTitle!.isNotEmpty)
            Container(
              width: double.infinity,
              padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 7),
              decoration: BoxDecoration(
                color: context.subtleColor,
                border: Border(bottom: BorderSide(color: context.borderSubtle, width: 1)),
              ),
              child: Row(
                children: [
                  Icon(Icons.tag_rounded, size: 14, color: context.textMuted),
                  const SizedBox(width: 6),
                  Expanded(
                    child: Text(
                      _conversationTitle!,
                      maxLines: 1,
                      overflow: TextOverflow.ellipsis,
                      style: TextStyle(
                        fontFamily: AppTokens.monoFontFamily,
                        fontSize: 12,
                        color: context.textSecondary,
                      ),
                    ),
                  ),
                ],
              ),
            ),
          Expanded(
            child: _loadingHistory
                ? Center(
                    child: Column(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        const SizedBox(
                          width: 24,
                          height: 24,
                          child: CircularProgressIndicator(strokeWidth: 2.2, color: AppTokens.primary),
                        ),
                        const SizedBox(height: 10),
                        Text(
                          s.t('Đang tải lịch sử hội thoại...', 'Loading conversation history...'),
                          style: Theme.of(context).textTheme.bodyMedium,
                        ),
                      ],
                    ),
                  )
                : _messages.isEmpty
                    ? _buildEmptyState(context, s)
                    : ListView.separated(
                        controller: _scrollController,
                        padding: const EdgeInsets.fromLTRB(14, 14, 14, 14),
                        itemCount: _messages.length,
                        separatorBuilder: (_, __) => const SizedBox(height: 12),
                        itemBuilder: (ctx, index) => _buildMessageBubble(ctx, s, index, _messages[index]),
                      ),
          ),
          _buildComposer(context, s),
        ],
      ),
    );
  }

  Widget _buildEmptyState(BuildContext context, AppStrings s) {
    final starters = _starterPrompts(s);
    return SingleChildScrollView(
      padding: const EdgeInsets.all(16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          const SizedBox(height: 8),
          DevCard(
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    Container(
                      width: 32,
                      height: 32,
                      decoration: BoxDecoration(
                        color: AppTokens.primary,
                        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                      ),
                      child: const Icon(Icons.terminal_rounded, size: 18, color: Colors.white),
                    ),
                    const SizedBox(width: 10),
                    Expanded(
                      child: Text(
                        s.t('Trợ lý kỹ thuật .NET 10', '.NET 10 Technical Tutor'),
                        style: Theme.of(context).textTheme.titleSmall,
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 10),
                Text(
                  s.t(
                    'Hỏi về C# 14, ASP.NET Core, EF Core, concurrency hoặc dán stack trace để phân tích từng bước.',
                    'Ask about C# 14, ASP.NET Core, EF Core, concurrency, or paste a stack trace for step-by-step analysis.',
                  ),
                  style: Theme.of(context).textTheme.bodyMedium,
                ),
                if (_conversationId != null && _conversationTitle != null) ...[
                  const SizedBox(height: 10),
                  DotBadge(
                    label: s.t(
                      'Tiếp tục mạch: $_conversationTitle',
                      'Thread: $_conversationTitle',
                    ),
                    dotColor: AppTokens.primary,
                    compact: true,
                  ),
                ],
              ],
            ),
          ),
          const SizedBox(height: 16),
          Text(
            s.t('GỢI Ý BẮT ĐẦU', 'QUICK STARTERS'),
            style: TextStyle(
              fontFamily: AppTokens.monoFontFamily,
              fontSize: 12,
              fontWeight: FontWeight.w600,
              letterSpacing: 0.4,
              color: context.textMuted,
            ),
          ),
          const SizedBox(height: 8),
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: [
              for (final starter in starters)
                _StarterChip(
                  label: starter.label,
                  onTap: () => _sendMessage(starter.prompt),
                ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildMessageBubble(
    BuildContext context,
    AppStrings s,
    int index,
    AtusChatMessage message,
  ) {
    final maxWidth = MediaQuery.of(context).size.width;
    if (message.isUser) {
      return Align(
        alignment: Alignment.centerRight,
        child: ConstrainedBox(
          constraints: BoxConstraints(maxWidth: maxWidth * 0.82),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.end,
            children: [
              Padding(
                padding: const EdgeInsets.only(right: 2, bottom: 4),
                child: Text(
                  s.roleLabel(true),
                  style: TextStyle(
                    fontSize: 12,
                    fontWeight: FontWeight.w600,
                    color: context.textMuted,
                  ),
                ),
              ),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                decoration: BoxDecoration(
                  color: AppTokens.primary,
                  borderRadius: BorderRadius.circular(AppTokens.radiusLg),
                ),
                child: SelectableText(
                  message.content,
                  style: const TextStyle(
                    fontSize: 15,
                    height: 1.5,
                    color: Colors.white,
                    fontWeight: FontWeight.w400,
                  ),
                ),
              ),
            ],
          ),
        ),
      );
    }

    final isFetchingThis = _fetchingTtsIndex == index;
    final isSpeakingThis = _speakingIndex == index;

    return Align(
      alignment: Alignment.centerLeft,
      child: ConstrainedBox(
        constraints: BoxConstraints(maxWidth: maxWidth * 0.94),
        child: DevCard(
          padding: const EdgeInsets.all(14),
          borderColor: message.isStreaming ? AppTokens.primary : context.borderSubtle,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(
                children: [
                  DotBadge(
                    label: s.roleLabel(false),
                    dotColor: message.isStreaming ? AppTokens.warning : AppTokens.primary,
                    compact: true,
                  ),
                  const Spacer(),
                  if (!message.isStreaming && message.content.trim().isNotEmpty)
                    _SpeakButton(
                      isFetching: isFetchingThis,
                      isSpeaking: isSpeakingThis,
                      label: s.t('Đọc', 'Speak'),
                      stopLabel: s.t('Dừng', 'Stop'),
                      onTap: () => _toggleSpeakMessage(index, message.content),
                    ),
                ],
              ),
              const SizedBox(height: 10),
              if (message.content.isEmpty && message.isStreaming)
                Row(
                  children: [
                    Text(
                      s.t('Đang suy nghĩ', 'Thinking'),
                      style: TextStyle(
                        fontFamily: AppTokens.monoFontFamily,
                        fontSize: 13,
                        color: context.textSecondary,
                      ),
                    ),
                    const SizedBox(width: 6),
                    _StreamingCursor(controller: _cursorController),
                  ],
                )
              else ...[
                MarkdownBody(
                  data: message.content,
                  selectable: true,
                  styleSheet: _buildChatMarkdownStyleSheet(context),
                ),
                if (message.isStreaming) ...[
                  const SizedBox(height: 6),
                  _StreamingCursor(controller: _cursorController),
                ],
              ],
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildComposer(BuildContext context, AppStrings s) {
    return Container(
      decoration: BoxDecoration(
        color: context.surfaceColor,
        border: Border(top: BorderSide(color: context.borderSubtle, width: 1)),
      ),
      child: SafeArea(
        top: false,
        child: Padding(
          padding: const EdgeInsets.fromLTRB(12, 10, 12, 10),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.end,
            children: [
              Expanded(
                child: TextField(
                  controller: _textController,
                  minLines: 1,
                  maxLines: 4,
                  textInputAction: TextInputAction.newline,
                  style: TextStyle(fontSize: 15, height: 1.4, color: context.textPrimary),
                  decoration: InputDecoration(
                    hintText: s.t(
                      'Hỏi Atus về .NET, C# 14, SQL...',
                      'Ask Atus about .NET, C# 14, SQL...',
                    ),
                    hintStyle: TextStyle(fontSize: 14, color: context.textMuted),
                  ),
                ),
              ),
              const SizedBox(width: 8),
              if (_isStreaming)
                Tooltip(
                  message: s.t('Dừng phản hồi', 'Stop streaming'),
                  child: SizedBox(
                    width: 44,
                    height: 44,
                    child: Material(
                      color: AppTokens.danger,
                      borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                      child: InkWell(
                        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                        onTap: _stopStreaming,
                        child: const Icon(Icons.stop_rounded, size: 20, color: Colors.white),
                      ),
                    ),
                  ),
                )
              else
                Tooltip(
                  message: s.t('Gửi', 'Send'),
                  child: SizedBox(
                    width: 44,
                    height: 44,
                    child: Material(
                      color: AppTokens.primary,
                      borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                      child: InkWell(
                        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                        onTap: () => _sendMessage(),
                        child: const Icon(Icons.arrow_upward_rounded, size: 20, color: Colors.white),
                      ),
                    ),
                  ),
                ),
            ],
          ),
        ),
      ),
    );
  }
}

class _StarterChip extends StatelessWidget {
  const _StarterChip({required this.label, required this.onTap});

  final String label;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusMd);
    return Material(
      color: context.subtleColor,
      borderRadius: radius,
      child: InkWell(
        borderRadius: radius,
        onTap: onTap,
        child: Container(
          padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 7),
          decoration: BoxDecoration(
            borderRadius: radius,
            border: Border.all(color: context.borderStrong, width: 1),
          ),
          child: Text(
            label,
            style: TextStyle(
              fontFamily: AppTokens.monoFontFamily,
              fontSize: 12,
              fontWeight: FontWeight.w600,
              color: context.textPrimary,
            ),
          ),
        ),
      ),
    );
  }
}

class _SpeakButton extends StatelessWidget {
  const _SpeakButton({
    required this.isFetching,
    required this.isSpeaking,
    required this.label,
    required this.stopLabel,
    required this.onTap,
  });

  final bool isFetching;
  final bool isSpeaking;
  final String label;
  final String stopLabel;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusSm);
    return Material(
      color: isSpeaking ? context.primarySubtle : context.subtleColor,
      borderRadius: radius,
      child: InkWell(
        borderRadius: radius,
        onTap: onTap,
        child: Container(
          padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
          decoration: BoxDecoration(
            borderRadius: radius,
            border: Border.all(
              color: isSpeaking ? AppTokens.primary : context.borderSubtle,
              width: 1,
            ),
          ),
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              if (isFetching)
                const SizedBox(
                  width: 12,
                  height: 12,
                  child: CircularProgressIndicator(strokeWidth: 1.6),
                )
              else
                Icon(
                  isSpeaking ? Icons.stop_rounded : Icons.volume_up_rounded,
                  size: 14,
                  color: isSpeaking ? AppTokens.primary : context.textSecondary,
                ),
              const SizedBox(width: 4),
              Text(
                isSpeaking ? stopLabel : label,
                style: TextStyle(
                  fontSize: 12,
                  fontWeight: FontWeight.w600,
                  color: isSpeaking ? AppTokens.primary : context.textSecondary,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _StreamingCursor extends StatelessWidget {
  const _StreamingCursor({required this.controller});

  final AnimationController controller;

  @override
  Widget build(BuildContext context) {
    return AnimatedBuilder(
      animation: controller,
      builder: (_, __) {
        final visible = controller.value >= 0.45;
        return Opacity(
          opacity: visible ? 1.0 : 0.15,
          child: Container(
            width: 7,
            height: 14,
            decoration: BoxDecoration(
              color: AppTokens.primary,
              borderRadius: BorderRadius.circular(1),
            ),
          ),
        );
      },
    );
  }
}

MarkdownStyleSheet _buildChatMarkdownStyleSheet(BuildContext context) {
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
