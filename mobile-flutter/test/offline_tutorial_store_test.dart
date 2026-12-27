import 'dart:io';
import 'package:flutter_test/flutter_test.dart';
import 'package:net_tutos_mobile/core/models/models.dart';
import 'package:net_tutos_mobile/core/services/offline_tutorial_store.dart';

void main() {
  late Directory tempDir;
  late OfflineTutorialStore viStore;
  late OfflineTutorialStore enStore;

  setUp(() async {
    tempDir = await Directory.systemTemp.createTemp('net_tutos_tut_test_');
    viStore = OfflineTutorialStore(Directory('${tempDir.path}${Platform.pathSeparator}vi'));
    enStore = OfflineTutorialStore(Directory('${tempDir.path}${Platform.pathSeparator}en'));
  });

  tearDown(() async {
    if (await tempDir.exists()) {
      await tempDir.delete(recursive: true);
    }
  });

  test('saves, merges, filters, and isolates VI/EN tutorial caches', () async {
    await viStore.saveCategories([
      const CategoryItem(id: 1, name: 'C# Cơ bản', slug: 'csharp-basic', tutorialCount: 2),
      const CategoryItem(id: 2, name: 'EF Core', slug: 'ef-core', tutorialCount: 1),
    ]);
    await enStore.saveCategories([
      const CategoryItem(id: 1, name: 'C# Basics', slug: 'csharp-basic', tutorialCount: 2),
    ]);

    expect((await viStore.loadCategories()).first.name, 'C# Cơ bản');
    expect((await enStore.loadCategories()).single.name, 'C# Basics');

    await viStore.saveTutorials([
      const TutorialSummary(
        id: 10,
        title: 'Biến và kiểu dữ liệu',
        slug: 'variables',
        summary: 'Học kiểu nguyên thủy',
        categoryId: 1,
        categoryName: 'C# Cơ bản',
        orderIndex: 1,
      ),
      const TutorialSummary(
        id: 11,
        title: 'Truy vấn LINQ',
        slug: 'linq',
        summary: 'Select và Where',
        categoryId: 2,
        categoryName: 'EF Core',
        orderIndex: 1,
      ),
    ]);

    final filteredCat = await viStore.loadTutorials(category: 'ef-core');
    expect(filteredCat.map((t) => t.slug), ['linq']);

    final filteredSearch = await viStore.loadTutorials(search: 'nguyên thủy');
    expect(filteredSearch.map((t) => t.slug), ['variables']);
  });

  test('persists tutorial details atomically and recovers from corrupt JSON', () async {
    const detail = TutorialDetail(
      id: 99,
      title: 'Channels Deep Dive',
      slug: 'dotnet-channels',
      summary: 'High-throughput async queues',
      contentMarkdown: '# Channels\nUse `System.Threading.Channels`.',
      quizzes: [
        QuizQuestionItem(
          id: 1,
          questionText: 'Which mode drops oldest items?',
          optionA: 'Wait',
          optionB: 'DropOldest',
          optionC: 'DropWrite',
          optionD: 'None',
          correctOption: 'B',
        ),
      ],
    );

    await enStore.saveTutorialDetail(detail);
    final loaded = await enStore.loadTutorialDetail('dotnet-channels');
    expect(loaded, isNotNull);
    expect(loaded!.title, 'Channels Deep Dive');
    expect(loaded.quizzes.single.correctOption, 'B');

    // Corrupt cache file and verify graceful fallback.
    final corruptCategories = File('${tempDir.path}${Platform.pathSeparator}vi${Platform.pathSeparator}categories.json');
    await corruptCategories.parent.create(recursive: true);
    await corruptCategories.writeAsString('{broken-json');
    expect(await viStore.loadCategories(), isEmpty);
  });

  test('persists roadmap modules atomically per language and recovers from corrupt JSON', () async {
    await enStore.saveRoadmap([
      const RoadmapModule(
        moduleNumber: 1,
        title: 'Foundations',
        description: 'CLR and C# basics',
        totalLessons: 2,
        completedLessons: 1,
        lessons: [
          TutorialSummary(
            id: 1,
            title: 'Lesson 1',
            slug: 'lesson-1',
            isCompleted: true,
          ),
          TutorialSummary(
            id: 2,
            title: 'Lesson 2',
            slug: 'lesson-2',
            isCompleted: false,
          ),
        ],
      ),
    ]);

    final loaded = await enStore.loadRoadmap();
    expect(loaded.length, 1);
    expect(loaded.single.title, 'Foundations');
    expect(loaded.single.completedLessons, 1);
    expect(loaded.single.lessons.length, 2);
    expect(await viStore.loadRoadmap(), isEmpty);

    final roadmapFile = File('${tempDir.path}${Platform.pathSeparator}en${Platform.pathSeparator}roadmap.json');
    await roadmapFile.writeAsString('{invalid');
    expect(await enStore.loadRoadmap(), isEmpty);
  });

  test('persists SQL schema and challenges atomically and recovers from corrupt JSON', () async {
    await viStore.saveSqlSchema([
      const SqlTableSchemaItem(tableName: 'Students', columns: ['Id', 'FullName', 'XpPoints']),
    ]);
    await viStore.saveSqlChallenges([
      const SqlChallengeItem(
        id: 1,
        slug: 'top-3-students',
        titleVi: 'Top 3 học viên',
        titleEn: 'Top 3 Students',
        difficulty: 'Beginner',
        promptVi: 'Truy vấn 3 học viên',
        promptEn: 'Query top 3 students',
        hintVi: 'LIMIT 3',
        hintEn: 'LIMIT 3',
        starterQuery: 'SELECT * FROM Students LIMIT 3;',
      ),
    ]);

    expect((await viStore.loadSqlSchema()).single.tableName, 'Students');
    expect((await viStore.loadSqlChallenges()).single.titleEn, 'Top 3 Students');

    final challengesFile =
        File('${tempDir.path}${Platform.pathSeparator}vi${Platform.pathSeparator}sql_challenges.json');
    await challengesFile.writeAsString('not-json');
    expect(await viStore.loadSqlChallenges(), isEmpty);
  });
}
