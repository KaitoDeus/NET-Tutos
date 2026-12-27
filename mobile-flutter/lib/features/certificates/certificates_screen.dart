import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../core/models/models.dart';
import '../../core/providers.dart';
import '../../core/theme/app_theme.dart';

/// Certificate lookup & signed-in learner certificates screen.
class CertificatesScreen extends ConsumerStatefulWidget {
  const CertificatesScreen({super.key});

  @override
  ConsumerState<CertificatesScreen> createState() => _CertificatesScreenState();
}

class _CertificatesScreenState extends ConsumerState<CertificatesScreen> {
  final TextEditingController _codeCtrl = TextEditingController();
  bool _verifying = false;
  bool _loadingMine = false;
  String? _verifyError;
  CertificateRecord? _verified;
  List<CertificateRecord> _mine = const [];

  @override
  void initState() {
    super.initState();
    Future.microtask(_loadMine);
  }

  @override
  void dispose() {
    _codeCtrl.dispose();
    super.dispose();
  }

  Future<void> _loadMine() async {
    if (!ref.read(authProvider).isAuthenticated) return;
    setState(() => _loadingMine = true);
    final list = await ref.read(apiClientProvider).getMyCertificates();
    if (!mounted) return;
    setState(() {
      _mine = list;
      _loadingMine = false;
    });
  }

  Future<void> _verify() async {
    final code = _codeCtrl.text.trim();
    if (code.isEmpty || _verifying) return;
    setState(() {
      _verifying = true;
      _verifyError = null;
      _verified = null;
    });
    final api = ref.read(apiClientProvider);
    final cert = await api.verifyCertificate(code);
    if (!mounted) return;
    setState(() {
      _verified = cert;
      _verifyError = cert == null ? api.lastErrorMessage : null;
      _verifying = false;
    });
  }

  Widget _buildCertCard(CertificateRecord cert, {bool highlight = false}) {
    final s = ref.read(stringsProvider);
    return DevCard(
      borderColor: highlight ? AppTokens.success.withAlpha(140) : context.borderSubtle,
      padding: const EdgeInsets.all(14),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              DotBadge(
                label: cert.certificateCode,
                dotColor: AppTokens.success,
                compact: true,
              ),
              const Spacer(),
              Text(
                '${cert.finalScore.toStringAsFixed(0)}%',
                style: TextStyle(
                  fontFamily: AppTokens.monoFontFamily,
                  fontSize: 13,
                  fontWeight: FontWeight.w700,
                  color: context.textPrimary,
                ),
              ),
            ],
          ),
          const SizedBox(height: 8),
          Text(
            cert.courseTitle,
            style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
          ),
          const SizedBox(height: 4),
          Text(
            cert.studentFullName,
            style: TextStyle(fontSize: 13, color: context.textSecondary),
          ),
          const SizedBox(height: 10),
          Row(
            children: [
              OutlinedButton.icon(
                onPressed: () {
                  Clipboard.setData(ClipboardData(text: cert.certificateCode));
                  ScaffoldMessenger.of(context).showSnackBar(
                    SnackBar(content: Text(s.t('Đã sao chép mã chứng chỉ.', 'Certificate code copied.'))),
                  );
                },
                icon: const Icon(Icons.copy_rounded, size: 15),
                label: Text(s.t('Chép mã', 'Copy Code')),
              ),
              if (cert.verifyUrl.isNotEmpty) ...[
                const SizedBox(width: 8),
                OutlinedButton.icon(
                  onPressed: () {
                    Clipboard.setData(ClipboardData(text: cert.verifyUrl));
                    ScaffoldMessenger.of(context).showSnackBar(
                      SnackBar(content: Text(s.t('Đã sao chép URL xác minh.', 'Verify URL copied.'))),
                    );
                  },
                  icon: const Icon(Icons.link_rounded, size: 15),
                  label: Text(s.t('URL QR', 'Verify URL')),
                ),
              ],
            ],
          ),
        ],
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
          tooltip: s.back,
          icon: const Icon(Icons.arrow_back_rounded),
          onPressed: () => context.canPop() ? context.pop() : context.go('/home'),
        ),
        title: Text(s.t('Chứng chỉ số', 'Certificates')),
      ),
      body: SafeArea(
        top: false,
        child: ListView(
          padding: const EdgeInsets.all(AppTokens.spaceLg),
          children: [
            DevCard(
              padding: const EdgeInsets.all(14),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  Text(
                    s.t('Xác minh chứng chỉ', 'Verify Certificate'),
                    style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _codeCtrl,
                    decoration: InputDecoration(
                      hintText: 'NT-CERT-2026-...',
                      prefixIcon: Icon(Icons.verified_outlined, size: 18, color: context.textMuted),
                    ),
                  ),
                  const SizedBox(height: 10),
                  ElevatedButton.icon(
                    onPressed: _verifying ? null : _verify,
                    icon: _verifying
                        ? const SizedBox(
                            width: 16,
                            height: 16,
                            child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                          )
                        : const Icon(Icons.search_rounded, size: 18),
                    label: Text(s.t('Kiểm tra mã', 'Verify Code')),
                  ),
                ],
              ),
            ),
            if (_verifyError != null) ...[
              const SizedBox(height: AppTokens.spaceMd),
              DevCard(
                borderColor: AppTokens.danger,
                padding: const EdgeInsets.all(12),
                child: Text(
                  _verifyError == 'NOT_FOUND'
                      ? s.t('Không tìm thấy chứng chỉ với mã này.', 'No certificate found for that code.')
                      : _verifyError!,
                  style: TextStyle(color: context.textPrimary, fontSize: 13),
                ),
              ),
            ],
            if (_verified != null) ...[
              const SizedBox(height: AppTokens.spaceMd),
              _buildCertCard(_verified!, highlight: true),
            ],
            const SizedBox(height: AppTokens.spaceLg),
            Text(
              s.t('Chứng chỉ của tôi', 'My Certificates'),
              style: Theme.of(context).textTheme.titleSmall?.copyWith(color: context.textPrimary),
            ),
            const SizedBox(height: AppTokens.spaceSm),
            if (!auth.isAuthenticated)
              DevCard(
                padding: const EdgeInsets.all(14),
                child: Text(
                  s.t(
                    'Đăng nhập ở tab Tài khoản để xem chứng chỉ bạn đã đạt được.',
                    'Sign in on the Account tab to view your issued certificates.',
                  ),
                  style: TextStyle(fontSize: 13, color: context.textSecondary),
                ),
              )
            else if (_loadingMine)
              const Center(child: Padding(padding: EdgeInsets.all(16), child: CircularProgressIndicator()))
            else if (_mine.isEmpty)
              DevCard(
                padding: const EdgeInsets.all(14),
                child: Text(
                  s.t(
                    'Bạn chưa có chứng chỉ nào. Hãy hoàn thành bài thi tính giờ để nhận chứng chỉ.',
                    'No certificates issued yet. Pass a timed certification exam to earn one.',
                  ),
                  style: TextStyle(fontSize: 13, color: context.textSecondary),
                ),
              )
            else
              for (var i = 0; i < _mine.length; i++) ...[
                _buildCertCard(_mine[i]),
                if (i < _mine.length - 1) const SizedBox(height: AppTokens.spaceSm),
              ],
          ],
        ),
      ),
    );
  }
}
