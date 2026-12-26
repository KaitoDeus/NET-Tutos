import 'package:flutter_test/flutter_test.dart';
import 'package:net_tutos_mobile/core/endpoints/mobile_endpoint_resolver.dart';

void main() {
  group('MobileEndpointResolver', () {
    test('normalizes trailing slash and falls back to Android emulator loopback', () {
      expect(
        MobileEndpointResolver.normalizeMobileApiUri('').toString(),
        'http://10.0.2.2:5000/api/mobile/',
      );
      expect(
        MobileEndpointResolver.normalizeMobileApiUri('http://127.0.0.1:5000/api/mobile').toString(),
        'http://127.0.0.1:5000/api/mobile/',
      );
    });

    test('resolves server root URI cleanly by stripping /api/mobile suffix', () {
      expect(
        MobileEndpointResolver.resolveServerRootUri('http://10.0.2.2:5000/api/mobile').toString(),
        'http://10.0.2.2:5000/',
      );
      expect(
        MobileEndpointResolver.resolveServerRootUri('https://example.com/nested/api/mobile/').toString(),
        'https://example.com/nested/',
      );
      expect(
        MobileEndpointResolver.resolveServerRootUri('http://192.168.1.10:8080/custom').toString(),
        'http://192.168.1.10:8080/',
      );
    });

    test('builds Mobile BFF and root SQL/TTS URIs with query parameters', () {
      final apiUri = MobileEndpointResolver.buildApiUri(
        'http://10.0.2.2:5000/api/mobile',
        '/tutorials/hello-world',
        {'culture': 'en'},
      );
      expect(apiUri.toString(), 'http://10.0.2.2:5000/api/mobile/tutorials/hello-world?culture=en');

      final sqlUri = MobileEndpointResolver.buildRootUri(
        'http://10.0.2.2:5000/api/mobile',
        'api/sql/execute',
      );
      expect(sqlUri.toString(), 'http://10.0.2.2:5000/api/sql/execute');

      final ttsUri = MobileEndpointResolver.buildRootUri(
        'http://10.0.2.2:5000/api/mobile',
        '/api/tts/speak',
        {'text': 'hello', 'lang': 'en'},
      );
      expect(ttsUri.toString(), 'http://10.0.2.2:5000/api/tts/speak?text=hello&lang=en');
    });
  });
}
