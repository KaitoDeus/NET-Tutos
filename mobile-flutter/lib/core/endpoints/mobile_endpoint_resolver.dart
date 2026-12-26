/// Resolves Mobile BFF (/api/mobile/*) and root server (/api/sql/*, /api/tts/speak) URIs consistently.
abstract final class MobileEndpointResolver {
  static const String defaultMobileApiBase = 'http://10.0.2.2:5000/api/mobile';

  static Uri normalizeMobileApiUri(String? configuredBaseUrl) {
    var raw = (configuredBaseUrl == null || configuredBaseUrl.trim().isEmpty)
        ? defaultMobileApiBase
        : configuredBaseUrl.trim();
    if (!raw.endsWith('/')) {
      raw = '$raw/';
    }
    return Uri.parse(raw);
  }

  static Uri resolveServerRootUri(String? configuredBaseUrl) {
    final apiUri = normalizeMobileApiUri(configuredBaseUrl);
    final trimmedPath = apiUri.path.endsWith('/')
        ? apiUri.path.substring(0, apiUri.path.length - 1)
        : apiUri.path;

    if (trimmedPath.toLowerCase().endsWith('/api/mobile')) {
      final rootPath = trimmedPath.substring(0, trimmedPath.length - '/api/mobile'.length);
      return apiUri.replace(
        path: rootPath.isEmpty ? '/' : '$rootPath/',
        queryParameters: null,
        fragment: null,
      );
    }

    return Uri(
      scheme: apiUri.scheme,
      userInfo: apiUri.userInfo.isEmpty ? null : apiUri.userInfo,
      host: apiUri.host,
      port: apiUri.hasPort ? apiUri.port : null,
      path: '/',
    );
  }

  static Uri buildApiUri(
    String? configuredBaseUrl,
    String relativePath, [
    Map<String, String>? queryParameters,
  ]) {
    final base = normalizeMobileApiUri(configuredBaseUrl);
    final cleanRelative = relativePath.startsWith('/') ? relativePath.substring(1) : relativePath;
    final resolved = base.resolve(cleanRelative);
    if (queryParameters == null || queryParameters.isEmpty) {
      return resolved;
    }
    return resolved.replace(queryParameters: queryParameters);
  }

  static Uri buildRootUri(
    String? configuredBaseUrl,
    String relativePath, [
    Map<String, String>? queryParameters,
  ]) {
    final root = resolveServerRootUri(configuredBaseUrl);
    final cleanRelative = relativePath.startsWith('/') ? relativePath.substring(1) : relativePath;
    final resolved = root.resolve(cleanRelative);
    if (queryParameters == null || queryParameters.isEmpty) {
      return resolved;
    }
    return resolved.replace(queryParameters: queryParameters);
  }
}
