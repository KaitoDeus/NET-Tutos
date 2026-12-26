import 'dart:convert';
import '../models/models.dart';

/// Parses Server-Sent Events (text/event-stream) emitted by Atus AI chat endpoints.
abstract final class AtusSseParser {
  static Stream<AtusStreamEvent> parseLineStream(Stream<String> lines) async* {
    await for (final line in lines) {
      final trimmed = line.trim();
      if (trimmed.isEmpty || !trimmed.toLowerCase().startsWith('data:')) {
        continue;
      }
      final payload = trimmed.substring(5).trim();
      if (payload.isEmpty || payload == '[DONE]') {
        continue;
      }
      final parsed = tryParseEvent(payload);
      if (parsed != null) {
        yield parsed;
      }
    }
  }

  static AtusStreamEvent? tryParseEvent(String jsonPayload) {
    try {
      final decoded = jsonDecode(jsonPayload);
      if (decoded is! Map<String, dynamic>) return null;

      final typeRaw = decoded['type']?.toString().toLowerCase();
      final convId = decoded['conversationId']?.toString();
      final persisted = decoded['persisted'] == true;

      return switch (typeRaw) {
        'init' => AtusStreamEvent(
            type: AtusStreamEventType.init,
            conversationId: convId,
            persisted: persisted,
          ),
        'chunk' => AtusStreamEvent(
            type: AtusStreamEventType.chunk,
            text: decoded['text']?.toString() ?? '',
          ),
        'done' => AtusStreamEvent(
            type: AtusStreamEventType.done,
            conversationId: convId,
            title: decoded['title']?.toString() ?? '',
            persisted: persisted,
          ),
        'error' => AtusStreamEvent(
            type: AtusStreamEventType.error,
            message: decoded['message']?.toString() ?? 'Unknown stream error.',
          ),
        _ => null,
      };
    } catch (_) {
      return null;
    }
  }
}
