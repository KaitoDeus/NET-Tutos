import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/i18n/app_strings.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Account & Authentication screen handling signed-in profile and sign-in / register forms.
class LoginScreen extends ConsumerStatefulWidget {
  const LoginScreen({super.key});

  @override
  ConsumerState<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends ConsumerState<LoginScreen> {
  final _formKey = GlobalKey<FormState>();
  final _usernameOrEmailCtrl = TextEditingController();
  final _emailCtrl = TextEditingController();
  final _fullNameCtrl = TextEditingController();
  final _passwordCtrl = TextEditingController();
  final _serverUrlCtrl = TextEditingController();

  bool _isRegisterMode = false;
  bool _obscurePassword = true;
  bool _submitting = false;
  bool _showServerEditor = false;
  String? _errorMessage;
  String? _serverSavedMessage;
  LeaderboardResponse? _rankSnapshot;
  bool _loadingRank = false;
  String? _rankError;

  @override
  void initState() {
    super.initState();
    _serverUrlCtrl.text = ref.read(serverUrlProvider);
    Future.microtask(() {
      if (ref.read(authProvider).isAuthenticated) {
        _loadRankAndBadges();
      }
    });
  }

  Future<void> _loadRankAndBadges() async {
    if (!mounted || !ref.read(authProvider).isAuthenticated) return;
    setState(() {
      _loadingRank = true;
      _rankError = null;
    });
    final api = ref.read(apiClientProvider);
    final res = await api.getLeaderboard(limit: 50);
    if (!mounted) return;
    setState(() {
      _rankSnapshot = res;
      _rankError = res == null ? api.lastErrorMessage : null;
      _loadingRank = false;
    });
  }

  @override
  void dispose() {
    _usernameOrEmailCtrl.dispose();
    _emailCtrl.dispose();
    _fullNameCtrl.dispose();
    _passwordCtrl.dispose();
    _serverUrlCtrl.dispose();
    super.dispose();
  }

  String _initials(UserProfile user) {
    final source = user.fullName.trim().isNotEmpty ? user.fullName.trim() : user.username.trim();
    if (source.isEmpty) return 'NT';
    final parts = source.split(RegExp(r'\s+')).where((p) => p.isNotEmpty).toList();
    if (parts.length == 1) {
      return parts.first.substring(0, parts.first.length >= 2 ? 2 : 1).toUpperCase();
    }
    return '${parts.first[0]}${parts.last[0]}'.toUpperCase();
  }

  Future<void> _submit() async {
    if (_submitting) return;
    setState(() => _errorMessage = null);

    if (!(_formKey.currentState?.validate() ?? false)) return;

    setState(() => _submitting = true);
    final auth = ref.read(authProvider.notifier);

    final AuthResult result;
    if (_isRegisterMode) {
      result = await auth.register(
        _usernameOrEmailCtrl.text.trim(),
        _emailCtrl.text.trim(),
        _passwordCtrl.text,
        _fullNameCtrl.text.trim(),
      );
    } else {
      result = await auth.login(
        _usernameOrEmailCtrl.text.trim(),
        _passwordCtrl.text,
      );
    }

    if (!mounted) return;
    if (result.isSuccess) {
      _passwordCtrl.clear();
      setState(() => _submitting = false);
      ref.read(dataRefreshTickProvider.notifier).state++;
      await _loadRankAndBadges();
    } else {
      setState(() {
        _submitting = false;
        _errorMessage = result.message.trim().isNotEmpty
            ? result.message
            : ref.read(stringsProvider).t(
                  'Xác thực thất bại. Vui lòng kiểm tra thông tin đăng nhập.',
                  'Authentication failed. Please check your credentials.',
                );
      });
    }
  }

  Future<void> _saveServerUrl() async {
    final raw = _serverUrlCtrl.text.trim();
    await ref.read(serverUrlProvider.notifier).setUrl(raw);
    ref.read(dataRefreshTickProvider.notifier).state++;
    if (!mounted) return;
    setState(() {
      _serverUrlCtrl.text = ref.read(serverUrlProvider);
      _serverSavedMessage = ref.read(stringsProvider).t(
            'Đã lưu URL máy chủ API.',
            'API server URL updated.',
          );
    });
  }

  Future<void> _signOut() async {
    await ref.read(authProvider.notifier).logout();
    if (mounted) {
      setState(() {
        _rankSnapshot = null;
        _rankError = null;
      });
    }
    ref.read(dataRefreshTickProvider.notifier).state++;
  }

  @override
  Widget build(BuildContext context) {
    final auth = ref.watch(authProvider);
    final s = ref.watch(stringsProvider);
    final currentUrl = ref.watch(serverUrlProvider);

    return Scaffold(
      appBar: AppBar(
        title: Text(s.tabAccount),
        actions: [
          IconButton(
            tooltip: s.settings,
            icon: const Icon(Icons.settings_outlined),
            onPressed: () => context.push('/settings'),
          ),
        ],
      ),
      body: auth.isAuthenticated && auth.user != null
          ? _buildSignedInView(context, auth, s)
          : _buildSignedOutView(context, s, currentUrl),
    );
  }

  Widget _buildSignedInView(BuildContext context, AuthState auth, AppStrings s) {
    final user = auth.user!;
    final streakDays = auth.streak?.currentStreak ?? user.streakDays;

    return RefreshIndicator(
      onRefresh: () async {
        await ref.read(authProvider.notifier).refreshProfile();
        await _loadRankAndBadges();
      },
      child: ListView(
        padding: const EdgeInsets.all(AppTokens.spaceLg),
        children: [
          DevCard(
            child: Row(
              children: [
                Container(
                  width: 52,
                  height: 52,
                  alignment: Alignment.center,
                  decoration: BoxDecoration(
                    color: context.primarySubtle,
                    borderRadius: BorderRadius.circular(AppTokens.radiusLg),
                    border: Border.all(
                      color: AppTokens.primary.withAlpha(115),
                      width: 1,
                    ),
                  ),
                  child: Text(
                    _initials(user),
                    style: TextStyle(
                      fontFamily: AppTokens.monoFontFamily,
                      fontSize: 18,
                      fontWeight: FontWeight.w700,
                      color: context.isDark ? const Color(0xFFB4A1F7) : AppTokens.primary,
                    ),
                  ),
                ),
                const SizedBox(width: AppTokens.spaceMd),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        user.fullName.isNotEmpty ? user.fullName : user.username,
                        maxLines: 1,
                        overflow: TextOverflow.ellipsis,
                        style: Theme.of(context).textTheme.titleMedium?.copyWith(
                              color: context.textPrimary,
                            ),
                      ),
                      const SizedBox(height: 2),
                      Text(
                        user.email,
                        maxLines: 1,
                        overflow: TextOverflow.ellipsis,
                        style: Theme.of(context).textTheme.bodySmall,
                      ),
                      if (user.username.isNotEmpty) ...[
                        const SizedBox(height: 2),
                        Text(
                          '@${user.username}',
                          style: TextStyle(
                            fontFamily: AppTokens.monoFontFamily,
                            fontSize: 12,
                            color: context.textMuted,
                          ),
                        ),
                      ],
                    ],
                  ),
                ),
              ],
            ),
          ),
          const SizedBox(height: AppTokens.spaceMd),
          Row(
            children: [
              Expanded(
                child: _StatTile(
                  label: 'XP',
                  value: '${user.totalXp}',
                  accent: AppTokens.warning,
                ),
              ),
              const SizedBox(width: AppTokens.spaceSm),
              Expanded(
                child: _StatTile(
                  label: 'Level',
                  value: '${user.level}',
                  accent: AppTokens.primary,
                ),
              ),
              const SizedBox(width: AppTokens.spaceSm),
              Expanded(
                child: _StatTile(
                  label: 'Streak',
                  value: '${streakDays}d',
                  accent: AppTokens.success,
                ),
              ),
            ],
          ),
          const SizedBox(height: AppTokens.spaceMd),
          DevCard(
            onTap: () => context.push('/leaderboard'),
            child: Row(
              children: [
                Icon(Icons.leaderboard_outlined, size: 20, color: AppTokens.warning),
                const SizedBox(width: AppTokens.spaceMd),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        s.t('Bảng xếp hạng', 'Leaderboard'),
                        style: Theme.of(context).textTheme.titleSmall?.copyWith(
                              color: context.textPrimary,
                            ),
                      ),
                      const SizedBox(height: 2),
                      Text(
                        _rankSnapshot?.currentUserRank != null
                            ? s.t(
                                'Thứ hạng hiện tại: #${_rankSnapshot!.currentUserRank}',
                                'Current rank: #${_rankSnapshot!.currentUserRank}',
                              )
                            : s.t('Xem Top 50 học viên theo XP', 'View Top 50 learners by XP'),
                        style: Theme.of(context).textTheme.bodySmall,
                      ),
                    ],
                  ),
                ),
                if (_rankSnapshot?.currentUserRank != null) ...[
                  DotBadge(
                    label: '#${_rankSnapshot!.currentUserRank}',
                    dotColor: AppTokens.primary,
                    compact: true,
                  ),
                  const SizedBox(width: 6),
                ],
                Icon(Icons.chevron_right_rounded, color: context.textMuted),
              ],
            ),
          ),
          const SizedBox(height: AppTokens.spaceMd),
          _buildBadgesSection(context, s),
          const SizedBox(height: AppTokens.spaceMd),
          DevCard(
            onTap: () => context.push('/settings'),
            child: Row(
              children: [
                Icon(Icons.tune_rounded, size: 20, color: context.textSecondary),
                const SizedBox(width: AppTokens.spaceMd),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        s.settings,
                        style: Theme.of(context).textTheme.titleSmall?.copyWith(
                              color: context.textPrimary,
                            ),
                      ),
                      const SizedBox(height: 2),
                      Text(
                        s.t(
                          'Ngôn ngữ, giao diện, máy chủ API & nhắc lịch học',
                          'Language, theme, API server & streak reminders',
                        ),
                        style: Theme.of(context).textTheme.bodySmall,
                      ),
                    ],
                  ),
                ),
                Icon(Icons.chevron_right_rounded, color: context.textMuted),
              ],
            ),
          ),
          const SizedBox(height: AppTokens.spaceLg),
          OutlinedButton.icon(
            onPressed: _signOut,
            style: OutlinedButton.styleFrom(
              foregroundColor: AppTokens.danger,
              side: BorderSide(color: AppTokens.danger.withAlpha(115), width: 1),
            ),
            icon: const Icon(Icons.logout_rounded, size: 18),
            label: Text(s.t('Đăng xuất', 'Sign Out')),
          ),
        ],
      ),
    );
  }

  Widget _buildBadgesSection(BuildContext context, AppStrings s) {
    final catalog = _rankSnapshot?.allBadges ?? const <BadgeItem>[];
    final earnedCodes = (_rankSnapshot?.currentUserItem?.badges ?? const <BadgeItem>[])
        .map((b) => b.badgeCode.trim().toUpperCase())
        .toSet();

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Row(
          children: [
            Text(
              s.t('Huy hiệu đạt được', 'Badges'),
              style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
            ),
            const Spacer(),
            Text(
              catalog.isNotEmpty ? '${earnedCodes.length}/${catalog.length}' : '—',
              style: TextStyle(
                fontFamily: AppTokens.monoFontFamily,
                fontSize: 12,
                fontWeight: FontWeight.w700,
                color: context.textSecondary,
              ),
            ),
          ],
        ),
        const SizedBox(height: AppTokens.spaceSm),
        if (_loadingRank && catalog.isEmpty)
          DevCard(
            padding: const EdgeInsets.all(14),
            child: Row(
              children: [
                const SizedBox(
                  width: 16,
                  height: 16,
                  child: CircularProgressIndicator(strokeWidth: 2),
                ),
                const SizedBox(width: 10),
                Text(
                  s.t('Đang tải huy hiệu...', 'Loading badges...'),
                  style: TextStyle(fontSize: 13, color: context.textSecondary),
                ),
              ],
            ),
          )
        else if (_rankError != null && catalog.isEmpty)
          DevCard(
            borderColor: AppTokens.warning,
            padding: const EdgeInsets.all(12),
            child: Row(
              children: [
                const Icon(Icons.cloud_off_outlined, size: 17, color: AppTokens.warning),
                const SizedBox(width: 8),
                Expanded(
                  child: Text(
                    s.t('Không tải được danh sách huy hiệu.', 'Could not load badges right now.'),
                    style: TextStyle(fontSize: 12.5, color: context.textSecondary),
                  ),
                ),
                TextButton(
                  onPressed: _loadRankAndBadges,
                  child: Text(s.retry),
                ),
              ],
            ),
          )
        else if (catalog.isEmpty)
          DevCard(
            padding: const EdgeInsets.all(12),
            child: Text(
              s.t('Chưa có dữ liệu huy hiệu.', 'No badges available yet.'),
              style: TextStyle(fontSize: 12.5, color: context.textSecondary),
            ),
          )
        else
          LayoutBuilder(
            builder: (context, constraints) {
              final tileWidth = (constraints.maxWidth - 8) / 2;
              return Wrap(
                spacing: 8,
                runSpacing: 8,
                children: [
                  for (final badge in catalog)
                    SizedBox(
                      width: tileWidth,
                      child: DevCard(
                        padding: const EdgeInsets.all(10),
                        borderColor: earnedCodes.contains(badge.badgeCode.trim().toUpperCase())
                            ? AppTokens.success.withAlpha(140)
                            : context.borderSubtle,
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            DotBadge(
                              label: earnedCodes.contains(badge.badgeCode.trim().toUpperCase())
                                  ? s.t('Đã đạt', 'Earned')
                                  : s.t('Chưa đạt', 'Locked'),
                              dotColor: earnedCodes.contains(badge.badgeCode.trim().toUpperCase())
                                  ? AppTokens.success
                                  : context.textMuted,
                              compact: true,
                            ),
                            const SizedBox(height: 6),
                            Text(
                              s.badgeTitle(badge.badgeCode, badge.title),
                              maxLines: 1,
                              overflow: TextOverflow.ellipsis,
                              style: TextStyle(
                                fontSize: 13,
                                fontWeight: FontWeight.w600,
                                color: earnedCodes.contains(badge.badgeCode.trim().toUpperCase())
                                    ? context.textPrimary
                                    : context.textSecondary,
                              ),
                            ),
                            const SizedBox(height: 2),
                            Text(
                              s.badgeCondition(badge.badgeCode, badge.conditionDescription),
                              maxLines: 2,
                              overflow: TextOverflow.ellipsis,
                              style: TextStyle(fontSize: 11.5, color: context.textMuted, height: 1.3),
                            ),
                          ],
                        ),
                      ),
                    ),
                ],
              );
            },
          ),
      ],
    );
  }

  Widget _buildSignedOutView(BuildContext context, AppStrings s, String currentUrl) {
    return ListView(
      padding: const EdgeInsets.all(AppTokens.spaceLg),
      children: [
        DevCard(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(
                children: [
                  Container(
                    width: 36,
                    height: 36,
                    alignment: Alignment.center,
                    decoration: BoxDecoration(
                      color: AppTokens.primary,
                      borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                    ),
                    child: const Text(
                      '.NET',
                      style: TextStyle(
                        fontFamily: AppTokens.monoFontFamily,
                        fontSize: 11,
                        fontWeight: FontWeight.w700,
                        letterSpacing: -0.3,
                        color: Colors.white,
                      ),
                    ),
                  ),
                  const SizedBox(width: AppTokens.spaceMd),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          'NET-Tutos',
                          style: Theme.of(context).textTheme.titleMedium?.copyWith(
                                color: context.textPrimary,
                              ),
                        ),
                        Text(
                          s.t(
                            'Đồng bộ XP, streak & tiến độ học trên mọi thiết bị',
                            'Sync XP, streak & progress across devices',
                          ),
                          style: Theme.of(context).textTheme.bodySmall,
                        ),
                      ],
                    ),
                  ),
                ],
              ),
              const SizedBox(height: AppTokens.spaceLg),
              _buildModeTabs(context, s),
              const SizedBox(height: AppTokens.spaceLg),
              if (_errorMessage != null) ...[
                Container(
                  width: double.infinity,
                  padding: const EdgeInsets.all(AppTokens.spaceMd),
                  decoration: BoxDecoration(
                    color: AppTokens.danger.withAlpha(context.isDark ? 32 : 16),
                    borderRadius: BorderRadius.circular(AppTokens.radiusMd),
                    border: Border.all(color: AppTokens.danger.withAlpha(115), width: 1),
                  ),
                  child: Row(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Icon(Icons.error_outline_rounded, size: 17, color: AppTokens.danger),
                      const SizedBox(width: AppTokens.spaceSm),
                      Expanded(
                        child: Text(
                          _errorMessage!,
                          style: TextStyle(
                            fontSize: 13,
                            color: context.textPrimary,
                            height: 1.4,
                          ),
                        ),
                      ),
                    ],
                  ),
                ),
                const SizedBox(height: AppTokens.spaceMd),
              ],
              Form(
                key: _formKey,
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    if (_isRegisterMode) ...[
                      TextFormField(
                        controller: _fullNameCtrl,
                        textInputAction: TextInputAction.next,
                        decoration: InputDecoration(
                          labelText: s.t('Họ và tên', 'Full Name'),
                          prefixIcon: const Icon(Icons.badge_outlined, size: 18),
                        ),
                        validator: (val) => (val == null || val.trim().isEmpty)
                            ? s.t('Vui lòng nhập họ và tên.', 'Please enter your full name.')
                            : null,
                      ),
                      const SizedBox(height: AppTokens.spaceMd),
                      TextFormField(
                        controller: _emailCtrl,
                        keyboardType: TextInputType.emailAddress,
                        textInputAction: TextInputAction.next,
                        autocorrect: false,
                        decoration: const InputDecoration(
                          labelText: 'Email',
                          prefixIcon: Icon(Icons.email_outlined, size: 18),
                        ),
                        validator: (val) {
                          final trimmed = val?.trim() ?? '';
                          if (trimmed.isEmpty || !trimmed.contains('@')) {
                            return s.t('Email không hợp lệ.', 'Enter a valid email address.');
                          }
                          return null;
                        },
                      ),
                      const SizedBox(height: AppTokens.spaceMd),
                    ],
                    TextFormField(
                      controller: _usernameOrEmailCtrl,
                      textInputAction: TextInputAction.next,
                      autocorrect: false,
                      decoration: InputDecoration(
                        labelText: _isRegisterMode
                            ? s.t('Tên đăng nhập', 'Username')
                            : s.t('Tên đăng nhập hoặc Email', 'Username or Email'),
                        prefixIcon: const Icon(Icons.person_outline_rounded, size: 18),
                      ),
                      validator: (val) => (val == null || val.trim().isEmpty)
                          ? s.t('Trường này là bắt buộc.', 'This field is required.')
                          : null,
                    ),
                    const SizedBox(height: AppTokens.spaceMd),
                    TextFormField(
                      controller: _passwordCtrl,
                      obscureText: _obscurePassword,
                      textInputAction: TextInputAction.done,
                      onFieldSubmitted: (_) => _submit(),
                      decoration: InputDecoration(
                        labelText: s.t('Mật khẩu', 'Password'),
                        prefixIcon: const Icon(Icons.lock_outline_rounded, size: 18),
                        suffixIcon: IconButton(
                          tooltip: _obscurePassword
                              ? s.t('Hiện mật khẩu', 'Show password')
                              : s.t('Ẩn mật khẩu', 'Hide password'),
                          icon: Icon(
                            _obscurePassword ? Icons.visibility_outlined : Icons.visibility_off_outlined,
                            size: 18,
                          ),
                          onPressed: () => setState(() => _obscurePassword = !_obscurePassword),
                        ),
                      ),
                      validator: (val) {
                        if (val == null || val.isEmpty) {
                          return s.t('Vui lòng nhập mật khẩu.', 'Please enter your password.');
                        }
                        if (_isRegisterMode && val.length < 6) {
                          return s.t(
                            'Mật khẩu tối thiểu 6 ký tự.',
                            'Password must be at least 6 characters.',
                          );
                        }
                        return null;
                      },
                    ),
                    const SizedBox(height: AppTokens.spaceLg),
                    ElevatedButton(
                      onPressed: _submitting ? null : _submit,
                      child: _submitting
                          ? const SizedBox(
                              width: 18,
                              height: 18,
                              child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                            )
                          : Text(
                              _isRegisterMode
                                  ? s.t('Tạo tài khoản', 'Create Account')
                                  : s.t('Đăng nhập', 'Sign In'),
                            ),
                    ),
                    const SizedBox(height: AppTokens.spaceSm),
                    OutlinedButton(
                      onPressed: _submitting ? null : () => context.go('/home'),
                      child: Text(s.t('Tiếp tục với tư cách Khách', 'Continue as Guest')),
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
        const SizedBox(height: AppTokens.spaceMd),
        DevCard(
          padding: EdgeInsets.zero,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              InkWell(
                borderRadius: BorderRadius.circular(AppTokens.radiusLg),
                onTap: () => setState(() {
                  _showServerEditor = !_showServerEditor;
                  if (_showServerEditor) {
                    _serverUrlCtrl.text = currentUrl;
                  }
                }),
                child: Padding(
                  padding: const EdgeInsets.all(14),
                  child: Row(
                    children: [
                      const Icon(Icons.dns_outlined, size: 18, color: AppTokens.info),
                      const SizedBox(width: AppTokens.spaceSm),
                      Expanded(
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              s.t('URL máy chủ Backend', 'Backend Server URL'),
                              style: Theme.of(context).textTheme.titleSmall?.copyWith(
                                    color: context.textPrimary,
                                  ),
                            ),
                            Text(
                              currentUrl,
                              maxLines: 1,
                              overflow: TextOverflow.ellipsis,
                              style: TextStyle(
                                fontFamily: AppTokens.monoFontFamily,
                                fontSize: 12,
                                color: context.textMuted,
                              ),
                            ),
                          ],
                        ),
                      ),
                      Icon(
                        _showServerEditor ? Icons.expand_less_rounded : Icons.expand_more_rounded,
                        size: 20,
                        color: context.textSecondary,
                      ),
                    ],
                  ),
                ),
              ),
              if (_showServerEditor) ...[
                Divider(height: 1, color: context.borderSubtle),
                Padding(
                  padding: const EdgeInsets.all(14),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.stretch,
                    children: [
                      TextField(
                        controller: _serverUrlCtrl,
                        autocorrect: false,
                        enableSuggestions: false,
                        keyboardType: TextInputType.url,
                        style: TextStyle(
                          fontFamily: AppTokens.monoFontFamily,
                          fontSize: 13,
                          color: context.textPrimary,
                        ),
                        decoration: const InputDecoration(
                          hintText: 'http://10.0.2.2:5000/api/mobile',
                        ),
                      ),
                      if (_serverSavedMessage != null) ...[
                        const SizedBox(height: AppTokens.spaceSm),
                        Text(
                          _serverSavedMessage!,
                          style: const TextStyle(
                            fontSize: 12,
                            fontWeight: FontWeight.w600,
                            color: AppTokens.success,
                          ),
                        ),
                      ],
                      const SizedBox(height: AppTokens.spaceSm),
                      OutlinedButton.icon(
                        onPressed: _saveServerUrl,
                        icon: const Icon(Icons.save_outlined, size: 16),
                        label: Text(s.save),
                      ),
                    ],
                  ),
                ),
              ],
            ],
          ),
        ),
      ],
    );
  }

  Widget _buildModeTabs(BuildContext context, AppStrings s) {
    return Container(
      padding: const EdgeInsets.all(3),
      decoration: BoxDecoration(
        color: context.subtleColor,
        borderRadius: BorderRadius.circular(AppTokens.radiusMd),
        border: Border.all(color: context.borderSubtle, width: 1),
      ),
      child: Row(
        children: [
          Expanded(
            child: _ModeTabButton(
              label: s.t('Đăng nhập', 'Sign In'),
              selected: !_isRegisterMode,
              onTap: () {
                if (!_isRegisterMode) return;
                setState(() {
                  _isRegisterMode = false;
                  _errorMessage = null;
                });
              },
            ),
          ),
          const SizedBox(width: 4),
          Expanded(
            child: _ModeTabButton(
              label: s.t('Đăng ký', 'Register'),
              selected: _isRegisterMode,
              onTap: () {
                if (_isRegisterMode) return;
                setState(() {
                  _isRegisterMode = true;
                  _errorMessage = null;
                });
              },
            ),
          ),
        ],
      ),
    );
  }
}

class _ModeTabButton extends StatelessWidget {
  const _ModeTabButton({
    required this.label,
    required this.selected,
    required this.onTap,
  });

  final String label;
  final bool selected;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    return Material(
      color: selected ? context.surfaceColor : Colors.transparent,
      borderRadius: BorderRadius.circular(AppTokens.radiusSm),
      child: InkWell(
        borderRadius: BorderRadius.circular(AppTokens.radiusSm),
        onTap: onTap,
        child: Container(
          height: 36,
          alignment: Alignment.center,
          decoration: selected
              ? BoxDecoration(
                  borderRadius: BorderRadius.circular(AppTokens.radiusSm),
                  border: Border.all(color: context.borderSubtle, width: 1),
                )
              : null,
          child: Text(
            label,
            style: TextStyle(
              fontSize: 13,
              fontWeight: selected ? FontWeight.w600 : FontWeight.w500,
              color: selected ? context.textPrimary : context.textSecondary,
            ),
          ),
        ),
      ),
    );
  }
}

class _StatTile extends StatelessWidget {
  const _StatTile({
    required this.label,
    required this.value,
    required this.accent,
  });

  final String label;
  final String value;
  final Color accent;

  @override
  Widget build(BuildContext context) {
    return DevCard(
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 12),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          DotBadge(label: label, dotColor: accent, compact: true),
          const SizedBox(height: AppTokens.spaceSm),
          Text(
            value,
            style: TextStyle(
              fontFamily: AppTokens.monoFontFamily,
              fontSize: 18,
              fontWeight: FontWeight.w700,
              color: context.textPrimary,
            ),
          ),
        ],
      ),
    );
  }
}
