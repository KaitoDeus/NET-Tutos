import 'package:flutter/material.dart';

/// Strict design tokens derived directly from docs/DESIGN.md.
/// Grounded Zinc/Slate neutrals, 1px hairline borders, disciplined 4-8px radii,
/// and solid .NET Indigo (#512BD4) accent without decorative gradients.
abstract final class AppTokens {
  // Brand & semantic accents
  static const Color primary = Color(0xFF512BD4);
  static const Color primaryHover = Color(0xFF4323B0);
  static const Color primarySubtleLight = Color(0x14512BD4);
  static const Color primarySubtleDark = Color(0x2E7C5CE6);

  static const Color success = Color(0xFF10B981);
  static const Color warning = Color(0xFFF59E0B);
  static const Color danger = Color(0xFFEF4444);
  static const Color info = Color(0xFF0284C7);

  // Light palette (Slate)
  static const Color lightCanvas = Color(0xFFF8FAFC);
  static const Color lightSurface = Color(0xFFFFFFFF);
  static const Color lightSubtle = Color(0xFFF1F5F9);
  static const Color lightHover = Color(0xFFE2E8F0);
  static const Color lightBorderSubtle = Color(0xFFE2E8F0);
  static const Color lightBorderStrong = Color(0xFFCBD5E1);
  static const Color lightTextPrimary = Color(0xFF0F172A);
  static const Color lightTextSecondary = Color(0xFF475569);
  static const Color lightTextMuted = Color(0xFF64748B);

  // Dark palette (Deep Zinc)
  static const Color darkCanvas = Color(0xFF09090B);
  static const Color darkSurface = Color(0xFF121215);
  static const Color darkSubtle = Color(0xFF18181B);
  static const Color darkHover = Color(0xFF27272A);
  static const Color darkBorderSubtle = Color(0xFF27272A);
  static const Color darkBorderStrong = Color(0xFF3F3F46);
  static const Color darkTextPrimary = Color(0xFFF4F4F5);
  static const Color darkTextSecondary = Color(0xFFA1A1AA);
  static const Color darkTextMuted = Color(0xFF71717A);

  // Disciplined radii (DESIGN.md Section 2 & 5.2)
  static const double radiusSm = 4;
  static const double radiusMd = 6;
  static const double radiusLg = 8;

  // Spacing scale
  static const double spaceXs = 4;
  static const double spaceSm = 8;
  static const double spaceMd = 12;
  static const double spaceLg = 16;
  static const double spaceXl = 24;

  static const String monoFontFamily = 'monospace';
}

extension AppColorsX on BuildContext {
  bool get isDark => Theme.of(this).brightness == Brightness.dark;
  Color get canvasColor => isDark ? AppTokens.darkCanvas : AppTokens.lightCanvas;
  Color get surfaceColor => isDark ? AppTokens.darkSurface : AppTokens.lightSurface;
  Color get subtleColor => isDark ? AppTokens.darkSubtle : AppTokens.lightSubtle;
  Color get hoverColor => isDark ? AppTokens.darkHover : AppTokens.lightHover;
  Color get borderSubtle => isDark ? AppTokens.darkBorderSubtle : AppTokens.lightBorderSubtle;
  Color get borderStrong => isDark ? AppTokens.darkBorderStrong : AppTokens.lightBorderStrong;
  Color get textPrimary => isDark ? AppTokens.darkTextPrimary : AppTokens.lightTextPrimary;
  Color get textSecondary => isDark ? AppTokens.darkTextSecondary : AppTokens.lightTextSecondary;
  Color get textMuted => isDark ? AppTokens.darkTextMuted : AppTokens.lightTextMuted;
  Color get primarySubtle => isDark ? AppTokens.primarySubtleDark : AppTokens.primarySubtleLight;
}

abstract final class AppTheme {
  static ThemeData light() => _build(Brightness.light);
  static ThemeData dark() => _build(Brightness.dark);

  static ThemeData _build(Brightness brightness) {
    final isDark = brightness == Brightness.dark;
    final canvas = isDark ? AppTokens.darkCanvas : AppTokens.lightCanvas;
    final surface = isDark ? AppTokens.darkSurface : AppTokens.lightSurface;
    final subtle = isDark ? AppTokens.darkSubtle : AppTokens.lightSubtle;
    final borderSubtle = isDark ? AppTokens.darkBorderSubtle : AppTokens.lightBorderSubtle;
    final borderStrong = isDark ? AppTokens.darkBorderStrong : AppTokens.lightBorderStrong;
    final textPrimary = isDark ? AppTokens.darkTextPrimary : AppTokens.lightTextPrimary;
    final textSecondary = isDark ? AppTokens.darkTextSecondary : AppTokens.lightTextSecondary;

    final colorScheme = ColorScheme(
      brightness: brightness,
      primary: AppTokens.primary,
      onPrimary: Colors.white,
      secondary: AppTokens.info,
      onSecondary: Colors.white,
      error: AppTokens.danger,
      onError: Colors.white,
      surface: surface,
      onSurface: textPrimary,
      outline: borderStrong,
      outlineVariant: borderSubtle,
      surfaceContainerHighest: subtle,
    );

    final baseText = ThemeData(brightness: brightness).textTheme.apply(
          bodyColor: textPrimary,
          displayColor: textPrimary,
        );

    final textTheme = baseText.copyWith(
      headlineSmall: baseText.headlineSmall?.copyWith(
        fontSize: 23,
        fontWeight: FontWeight.w700,
        height: 1.3,
        letterSpacing: -0.35,
      ),
      titleLarge: baseText.titleLarge?.copyWith(
        fontSize: 20,
        fontWeight: FontWeight.w600,
        height: 1.35,
        letterSpacing: -0.3,
      ),
      titleMedium: baseText.titleMedium?.copyWith(
        fontSize: 16,
        fontWeight: FontWeight.w600,
        height: 1.4,
      ),
      titleSmall: baseText.titleSmall?.copyWith(
        fontSize: 14,
        fontWeight: FontWeight.w600,
        height: 1.4,
      ),
      bodyLarge: baseText.bodyLarge?.copyWith(
        fontSize: 15,
        fontWeight: FontWeight.w400,
        height: 1.6,
      ),
      bodyMedium: baseText.bodyMedium?.copyWith(
        fontSize: 14,
        fontWeight: FontWeight.w400,
        height: 1.5,
        color: textSecondary,
      ),
      bodySmall: baseText.bodySmall?.copyWith(
        fontSize: 13,
        fontWeight: FontWeight.w500,
        height: 1.4,
        color: textSecondary,
      ),
      labelSmall: baseText.labelSmall?.copyWith(
        fontSize: 12,
        fontWeight: FontWeight.w600,
        height: 1.25,
        letterSpacing: 0.3,
      ),
    );

    return ThemeData(
      useMaterial3: true,
      brightness: brightness,
      colorScheme: colorScheme,
      scaffoldBackgroundColor: canvas,
      textTheme: textTheme,
      appBarTheme: AppBarTheme(
        backgroundColor: surface,
        foregroundColor: textPrimary,
        elevation: 0,
        scrolledUnderElevation: 0,
        centerTitle: false,
        titleTextStyle: textTheme.titleMedium?.copyWith(color: textPrimary),
        shape: Border(bottom: BorderSide(color: borderSubtle, width: 1)),
      ),
      cardTheme: CardThemeData(
        color: surface,
        elevation: 0,
        margin: EdgeInsets.zero,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(AppTokens.radiusLg),
          side: BorderSide(color: borderSubtle, width: 1),
        ),
      ),
      dividerTheme: DividerThemeData(color: borderSubtle, thickness: 1, space: 1),
      navigationBarTheme: NavigationBarThemeData(
        backgroundColor: surface,
        elevation: 0,
        height: 64,
        indicatorColor: isDark ? AppTokens.primarySubtleDark : AppTokens.primarySubtleLight,
        indicatorShape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(AppTokens.radiusMd),
        ),
        labelTextStyle: WidgetStateProperty.resolveWith((states) {
          final selected = states.contains(WidgetState.selected);
          return TextStyle(
            fontSize: 12,
            fontWeight: selected ? FontWeight.w600 : FontWeight.w500,
            color: selected ? (isDark ? const Color(0xFFB4A1F7) : AppTokens.primary) : textSecondary,
          );
        }),
        iconTheme: WidgetStateProperty.resolveWith((states) {
          final selected = states.contains(WidgetState.selected);
          return IconThemeData(
            size: 20,
            color: selected ? (isDark ? const Color(0xFFB4A1F7) : AppTokens.primary) : textSecondary,
          );
        }),
      ),
      elevatedButtonTheme: ElevatedButtonThemeData(
        style: ElevatedButton.styleFrom(
          backgroundColor: AppTokens.primary,
          foregroundColor: Colors.white,
          elevation: 0,
          minimumSize: const Size(48, 44),
          padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 10),
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
          ),
          textStyle: const TextStyle(fontSize: 14, fontWeight: FontWeight.w600),
        ),
      ),
      outlinedButtonTheme: OutlinedButtonThemeData(
        style: OutlinedButton.styleFrom(
          foregroundColor: textPrimary,
          backgroundColor: surface,
          minimumSize: const Size(48, 44),
          side: BorderSide(color: borderStrong, width: 1),
          padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(AppTokens.radiusMd),
          ),
          textStyle: const TextStyle(fontSize: 14, fontWeight: FontWeight.w600),
        ),
      ),
      inputDecorationTheme: InputDecorationTheme(
        filled: true,
        fillColor: subtle,
        contentPadding: const EdgeInsets.symmetric(horizontal: 12, vertical: 12),
        border: OutlineInputBorder(
          borderRadius: BorderRadius.circular(AppTokens.radiusMd),
          borderSide: BorderSide(color: borderSubtle, width: 1),
        ),
        enabledBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(AppTokens.radiusMd),
          borderSide: BorderSide(color: borderSubtle, width: 1),
        ),
        focusedBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(AppTokens.radiusMd),
          borderSide: const BorderSide(color: AppTokens.primary, width: 1.5),
        ),
      ),
      chipTheme: ChipThemeData(
        backgroundColor: subtle,
        selectedColor: AppTokens.primary,
        side: BorderSide(color: borderSubtle, width: 1),
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(AppTokens.radiusMd),
        ),
        labelStyle: TextStyle(fontSize: 13, fontWeight: FontWeight.w600, color: textPrimary),
        secondaryLabelStyle: const TextStyle(fontSize: 13, fontWeight: FontWeight.w600, color: Colors.white),
        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
      ),
    );
  }
}

/// Reusable hairline container matching docs/DESIGN.md Section 5.2.
class DevCard extends StatelessWidget {
  const DevCard({
    super.key,
    required this.child,
    this.padding = const EdgeInsets.all(14),
    this.onTap,
    this.borderColor,
    this.color,
  });

  final Widget child;
  final EdgeInsetsGeometry padding;
  final VoidCallback? onTap;
  final Color? borderColor;
  final Color? color;

  @override
  Widget build(BuildContext context) {
    final radius = BorderRadius.circular(AppTokens.radiusLg);
    final bg = color ?? context.surfaceColor;
    final border = borderColor ?? context.borderSubtle;

    final shape = RoundedRectangleBorder(
      borderRadius: radius,
      side: BorderSide(color: border, width: 1),
    );

    final content = Padding(padding: padding, child: child);

    return Material(
      color: bg,
      shape: shape,
      clipBehavior: Clip.antiAlias,
      child: onTap == null
          ? content
          : InkWell(
              customBorder: shape,
              onTap: onTap,
              child: content,
            ),
    );
  }
}

/// Dot + Label status badge matching docs/DESIGN.md Section 5.3.
class DotBadge extends StatelessWidget {
  const DotBadge({
    super.key,
    required this.label,
    required this.dotColor,
    this.compact = false,
  });

  final String label;
  final Color dotColor;
  final bool compact;

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: EdgeInsets.symmetric(
        horizontal: compact ? 8 : 10,
        vertical: compact ? 3 : 4,
      ),
      decoration: BoxDecoration(
        color: context.subtleColor,
        borderRadius: BorderRadius.circular(AppTokens.radiusSm),
        border: Border.all(color: context.borderSubtle, width: 1),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Container(
            width: 6,
            height: 6,
            decoration: BoxDecoration(
              color: dotColor,
              shape: BoxShape.circle,
            ),
          ),
          const SizedBox(width: 6),
          Flexible(
            child: Text(
              label,
              overflow: TextOverflow.ellipsis,
              maxLines: 1,
              style: TextStyle(
                fontSize: 12,
                fontWeight: FontWeight.w600,
                height: 1.25,
                color: context.textPrimary,
              ),
            ),
          ),
        ],
      ),
    );
  }
}
