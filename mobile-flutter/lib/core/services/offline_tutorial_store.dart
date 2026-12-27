import 'dart:convert';
import 'dart:io';
import 'package:crypto/crypto.dart';
import '../models/models.dart';

/// Atomic JSON offline cache for categories, tutorial lists, and full tutorial details.
class OfflineTutorialStore {
  OfflineTutorialStore(this.storageDirectory);

  final Directory storageDirectory;

  File get _categoriesFile => File('${storageDirectory.path}${Platform.pathSeparator}categories.json');
  File get _tutorialsFile => File('${storageDirectory.path}${Platform.pathSeparator}tutorials.json');
  File get _roadmapFile => File('${storageDirectory.path}${Platform.pathSeparator}roadmap.json');
  File get _sqlSchemaFile => File('${storageDirectory.path}${Platform.pathSeparator}sql_schema.json');
  File get _sqlChallengesFile => File('${storageDirectory.path}${Platform.pathSeparator}sql_challenges.json');
  File get _codingChallengesFile => File('${storageDirectory.path}${Platform.pathSeparator}coding_challenges.json');
  Directory get _detailsDir => Directory('${storageDirectory.path}${Platform.pathSeparator}details');

  Future<void> _ensureDirs() async {
    if (!await storageDirectory.exists()) {
      await storageDirectory.create(recursive: true);
    }
    if (!await _detailsDir.exists()) {
      await _detailsDir.create(recursive: true);
    }
  }

  Future<void> _atomicWrite(File target, String contents) async {
    await _ensureDirs();
    final tmp = File('${target.path}.${DateTime.now().microsecondsSinceEpoch}.tmp');
    await tmp.writeAsString(contents, flush: true);
    await tmp.rename(target.path);
  }

  Future<void> saveCategories(List<CategoryItem> categories) async {
    final json = jsonEncode(categories.map((c) => c.toJson()).toList());
    await _atomicWrite(_categoriesFile, json);
  }

  Future<List<CategoryItem>> loadCategories() async {
    try {
      if (!await _categoriesFile.exists()) return [];
      final raw = await _categoriesFile.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! List) return [];
      return decoded
          .whereType<Map<String, dynamic>>()
          .map(CategoryItem.fromJson)
          .toList();
    } catch (_) {
      return [];
    }
  }

  Future<void> saveTutorials(List<TutorialSummary> incoming, {bool mergeWithExisting = true}) async {
    final Map<String, TutorialSummary> bySlug = {};
    if (mergeWithExisting) {
      for (final existing in await loadTutorials()) {
        bySlug[existing.slug.toLowerCase()] = existing;
      }
    }
    for (final item in incoming) {
      bySlug[item.slug.toLowerCase()] = item;
    }
    final merged = bySlug.values.toList()
      ..sort((a, b) {
        final catCmp = a.categoryId.compareTo(b.categoryId);
        return catCmp != 0 ? catCmp : a.orderIndex.compareTo(b.orderIndex);
      });
    await _atomicWrite(_tutorialsFile, jsonEncode(merged.map((t) => t.toJson()).toList()));
  }

  Future<List<TutorialSummary>> loadTutorials({String? category, String? search}) async {
    try {
      if (!await _tutorialsFile.exists()) return [];
      final raw = await _tutorialsFile.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! List) return [];
      var items = decoded
          .whereType<Map<String, dynamic>>()
          .map(TutorialSummary.fromJson)
          .toList();

      if (category != null && category.trim().isNotEmpty) {
        final filter = category.trim().toLowerCase();
        final cats = await loadCategories();
        final matchedCatIds = cats
            .where((c) => c.slug.toLowerCase() == filter || c.name.toLowerCase() == filter)
            .map((c) => c.id)
            .toSet();
        items = items
            .where((t) =>
                matchedCatIds.contains(t.categoryId) ||
                t.categoryName.toLowerCase() == filter ||
                t.categoryName.toLowerCase().contains(filter))
            .toList();
      }

      if (search != null && search.trim().isNotEmpty) {
        final q = search.trim().toLowerCase();
        items = items
            .where((t) => t.title.toLowerCase().contains(q) || t.summary.toLowerCase().contains(q))
            .toList();
      }

      return items;
    } catch (_) {
      return [];
    }
  }

  Future<void> saveTutorialDetail(TutorialDetail detail) async {
    final file = _detailFileForSlug(detail.slug);
    await _atomicWrite(file, jsonEncode(detail.toJson()));
  }

  Future<TutorialDetail?> loadTutorialDetail(String slug) async {
    try {
      final file = _detailFileForSlug(slug);
      if (!await file.exists()) return null;
      final raw = await file.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! Map<String, dynamic>) return null;
      return TutorialDetail.fromJson(decoded);
    } catch (_) {
      return null;
    }
  }

  Future<void> saveRoadmap(List<RoadmapModule> modules) async {
    await _atomicWrite(_roadmapFile, jsonEncode(modules.map((m) => m.toJson()).toList()));
  }

  Future<List<RoadmapModule>> loadRoadmap() async {
    try {
      if (!await _roadmapFile.exists()) return [];
      final raw = await _roadmapFile.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! List) return [];
      return decoded
          .whereType<Map<String, dynamic>>()
          .map(RoadmapModule.fromJson)
          .toList();
    } catch (_) {
      return [];
    }
  }

  Future<void> saveSqlSchema(List<SqlTableSchemaItem> schema) async {
    await _atomicWrite(_sqlSchemaFile, jsonEncode(schema.map((s) => s.toJson()).toList()));
  }

  Future<List<SqlTableSchemaItem>> loadSqlSchema() async {
    try {
      if (!await _sqlSchemaFile.exists()) return [];
      final raw = await _sqlSchemaFile.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! List) return [];
      return decoded
          .whereType<Map<String, dynamic>>()
          .map(SqlTableSchemaItem.fromJson)
          .toList();
    } catch (_) {
      return [];
    }
  }

  Future<void> saveSqlChallenges(List<SqlChallengeItem> challenges) async {
    await _atomicWrite(_sqlChallengesFile, jsonEncode(challenges.map((c) => c.toJson()).toList()));
  }

  Future<List<SqlChallengeItem>> loadSqlChallenges() async {
    try {
      if (!await _sqlChallengesFile.exists()) return [];
      final raw = await _sqlChallengesFile.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! List) return [];
      return decoded
          .whereType<Map<String, dynamic>>()
          .map(SqlChallengeItem.fromJson)
          .toList();
    } catch (_) {
      return [];
    }
  }

  Future<void> saveCodingChallenges(List<CodingChallengeSummary> challenges) async {
    await _atomicWrite(_codingChallengesFile, jsonEncode(challenges.map((c) => c.toJson()).toList()));
  }

  Future<List<CodingChallengeSummary>> loadCodingChallenges({String? difficulty}) async {
    try {
      if (!await _codingChallengesFile.exists()) return [];
      final raw = await _codingChallengesFile.readAsString();
      final decoded = jsonDecode(raw);
      if (decoded is! List) return [];
      var items = decoded
          .whereType<Map<String, dynamic>>()
          .map(CodingChallengeSummary.fromJson)
          .toList();
      if (difficulty != null && difficulty.trim().isNotEmpty) {
        final key = difficulty.trim().toLowerCase();
        items = items.where((c) => c.difficulty.toLowerCase() == key).toList();
      }
      return items;
    } catch (_) {
      return [];
    }
  }

  File _detailFileForSlug(String slug) {
    final hash = sha256.convert(utf8.encode(slug.trim().toLowerCase())).toString().substring(0, 20);
    return File('${_detailsDir.path}${Platform.pathSeparator}$hash.json');
  }
}
