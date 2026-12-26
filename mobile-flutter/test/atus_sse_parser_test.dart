import 'package:flutter_test/flutter_test.dart';
import 'package:net_tutos_mobile/core/models/models.dart';
import 'package:net_tutos_mobile/core/services/atus_sse_parser.dart';

void main() {
  group('AtusSseParser', () {
    test('parses init, chunk, done, and error events while ignoring comments and DONE sentinel', () async {
      final rawLines = Stream<String>.fromIterable([
        ': keepalive comment',
        '',
        'data: {"type":"init","conversationId":"abc-123","persisted":true}',
        'data: {"type":"chunk","text":"Hello "}',
        'data: {"type":"chunk","text":"World"}',
        'data: not-valid-json',
        'data: {"type":"done","conversationId":"abc-123","title":"Greeting","persisted":true}',
        'data: {"type":"error","message":"Rate limited"}',
        'data: [DONE]',
      ]);

      final events = await AtusSseParser.parseLineStream(rawLines).toList();
      expect(events.length, 5);

      expect(events[0].type, AtusStreamEventType.init);
      expect(events[0].conversationId, 'abc-123');
      expect(events[0].persisted, true);

      expect(events[1].type, AtusStreamEventType.chunk);
      expect(events[1].text, 'Hello ');

      expect(events[2].type, AtusStreamEventType.chunk);
      expect(events[2].text, 'World');

      expect(events[3].type, AtusStreamEventType.done);
      expect(events[3].title, 'Greeting');

      expect(events[4].type, AtusStreamEventType.error);
      expect(events[4].message, 'Rate limited');
    });

    test('returns null on unknown event types or malformed payloads', () {
      expect(AtusSseParser.tryParseEvent('{"type":"heartbeat"}'), isNull);
      expect(AtusSseParser.tryParseEvent('[]'), isNull);
      expect(AtusSseParser.tryParseEvent('{invalid'), isNull);
    });
  });
}
