/// Typed DTOs matching NET-Tutos ASP.NET Core 10 Mobile BFF & SQL Sandbox JSON contracts.
class UserProfile {
  const UserProfile({
    required this.id,
    required this.username,
    required this.email,
    required this.fullName,
    this.avatarUrl = '',
    this.totalXp = 0,
    this.level = 1,
    this.streakDays = 0,
    this.completedLessonsCount = 0,
  });

  final String id;
  final String username;
  final String email;
  final String fullName;
  final String avatarUrl;
  final int totalXp;
  final int level;
  final int streakDays;
  final int completedLessonsCount;

  UserProfile copyWith({
    int? totalXp,
    int? level,
    int? streakDays,
    int? completedLessonsCount,
  }) =>
      UserProfile(
        id: id,
        username: username,
        email: email,
        fullName: fullName,
        avatarUrl: avatarUrl,
        totalXp: totalXp ?? this.totalXp,
        level: level ?? this.level,
        streakDays: streakDays ?? this.streakDays,
        completedLessonsCount: completedLessonsCount ?? this.completedLessonsCount,
      );

  factory UserProfile.fromJson(Map<String, dynamic> json) => UserProfile(
        id: '${json['id'] ?? ''}',
        username: '${json['username'] ?? ''}',
        email: '${json['email'] ?? ''}',
        fullName: '${json['fullName'] ?? json['username'] ?? ''}',
        avatarUrl: '${json['avatarUrl'] ?? ''}',
        totalXp: _asInt(json['totalXp']),
        level: _asInt(json['level'], 1),
        streakDays: _asInt(json['streakDays']),
        completedLessonsCount: _asInt(json['completedLessonsCount']),
      );
}

class AuthResult {
  const AuthResult({
    required this.isSuccess,
    required this.message,
    this.token,
    this.user,
  });

  final bool isSuccess;
  final String message;
  final String? token;
  final UserProfile? user;

  factory AuthResult.fromJson(Map<String, dynamic> json) => AuthResult(
        isSuccess: json['isSuccess'] == true,
        message: '${json['message'] ?? ''}',
        token: json['token']?.toString(),
        user: json['user'] is Map<String, dynamic>
            ? UserProfile.fromJson(json['user'] as Map<String, dynamic>)
            : null,
      );
}

class CategoryItem {
  const CategoryItem({
    required this.id,
    required this.name,
    required this.slug,
    this.description = '',
    this.badgeColor = 'primary',
    this.iconClass = 'bi-book',
    this.tutorialCount = 0,
  });

  final int id;
  final String name;
  final String slug;
  final String description;
  final String badgeColor;
  final String iconClass;
  final int tutorialCount;

  String get shortCode {
    final s = slug.toLowerCase();
    if (s.contains('co-ban') || s.contains('basic')) return 'C#';
    if (s.contains('oop')) return 'OOP';
    if (s.contains('dsa') || s.contains('leetcode')) return 'DSA';
    if (s.contains('pattern') || s.contains('architecture')) return 'ARCH';
    if (s.contains('entity') || s.contains('ef')) return 'EF';
    if (s.contains('aspnet') || s.contains('api')) return 'API';
    if (s.contains('micro')) return 'DIST';
    if (s.contains('perf') || s.contains('devops')) return 'CLR';
    return '.NET';
  }

  factory CategoryItem.fromJson(Map<String, dynamic> json) => CategoryItem(
        id: _asInt(json['id']),
        name: '${json['name'] ?? ''}',
        slug: '${json['slug'] ?? ''}',
        description: '${json['description'] ?? ''}',
        badgeColor: '${json['badgeColor'] ?? 'primary'}',
        iconClass: '${json['iconClass'] ?? 'bi-book'}',
        tutorialCount: _asInt(json['tutorialCount']),
      );

  Map<String, dynamic> toJson() => {
        'id': id,
        'name': name,
        'slug': slug,
        'description': description,
        'badgeColor': badgeColor,
        'iconClass': iconClass,
        'tutorialCount': tutorialCount,
      };
}

class TutorialSummary {
  const TutorialSummary({
    required this.id,
    required this.title,
    required this.slug,
    this.summary = '',
    this.estimatedReadingMinutes = 5,
    this.difficulty = 'Beginner',
    this.categoryId = 0,
    this.categoryName = '',
    this.orderIndex = 0,
    this.viewCount = 0,
    this.isCompleted = false,
  });

  final int id;
  final String title;
  final String slug;
  final String summary;
  final int estimatedReadingMinutes;
  final String difficulty;
  final int categoryId;
  final String categoryName;
  final int orderIndex;
  final int viewCount;
  final bool isCompleted;

  factory TutorialSummary.fromJson(Map<String, dynamic> json) => TutorialSummary(
        id: _asInt(json['id']),
        title: '${json['title'] ?? ''}',
        slug: '${json['slug'] ?? ''}',
        summary: '${json['summary'] ?? ''}',
        estimatedReadingMinutes: _asInt(json['estimatedReadingMinutes'], 5),
        difficulty: '${json['difficulty'] ?? 'Beginner'}',
        categoryId: _asInt(json['categoryId']),
        categoryName: '${json['categoryName'] ?? ''}',
        orderIndex: _asInt(json['orderIndex']),
        viewCount: _asInt(json['viewCount']),
        isCompleted: json['isCompleted'] == true,
      );

  Map<String, dynamic> toJson() => {
        'id': id,
        'title': title,
        'slug': slug,
        'summary': summary,
        'estimatedReadingMinutes': estimatedReadingMinutes,
        'difficulty': difficulty,
        'categoryId': categoryId,
        'categoryName': categoryName,
        'orderIndex': orderIndex,
        'viewCount': viewCount,
        'isCompleted': isCompleted,
      };
}

class QuizQuestionItem {
  const QuizQuestionItem({
    required this.id,
    required this.questionText,
    required this.optionA,
    required this.optionB,
    required this.optionC,
    required this.optionD,
    required this.correctOption,
    this.explanation = '',
  });

  final int id;
  final String questionText;
  final String optionA;
  final String optionB;
  final String optionC;
  final String optionD;
  final String correctOption;
  final String explanation;

  factory QuizQuestionItem.fromJson(Map<String, dynamic> json) => QuizQuestionItem(
        id: _asInt(json['id']),
        questionText: '${json['questionText'] ?? ''}',
        optionA: '${json['optionA'] ?? ''}',
        optionB: '${json['optionB'] ?? ''}',
        optionC: '${json['optionC'] ?? ''}',
        optionD: '${json['optionD'] ?? ''}',
        correctOption: '${json['correctOption'] ?? 'A'}',
        explanation: '${json['explanation'] ?? ''}',
      );

  Map<String, dynamic> toJson() => {
        'id': id,
        'questionText': questionText,
        'optionA': optionA,
        'optionB': optionB,
        'optionC': optionC,
        'optionD': optionD,
        'correctOption': correctOption,
        'explanation': explanation,
      };
}

class TutorialDetail {
  const TutorialDetail({
    required this.id,
    required this.title,
    required this.slug,
    this.summary = '',
    this.contentMarkdown = '',
    this.estimatedReadingMinutes = 5,
    this.difficulty = 'Beginner',
    this.categoryId = 0,
    this.categoryName = '',
    this.categorySlug = '',
    this.isCompleted = false,
    this.previousTutorial,
    this.nextTutorial,
    this.quizzes = const [],
  });

  final int id;
  final String title;
  final String slug;
  final String summary;
  final String contentMarkdown;
  final int estimatedReadingMinutes;
  final String difficulty;
  final int categoryId;
  final String categoryName;
  final String categorySlug;
  final bool isCompleted;
  final TutorialSummary? previousTutorial;
  final TutorialSummary? nextTutorial;
  final List<QuizQuestionItem> quizzes;

  TutorialDetail copyWith({bool? isCompleted}) => TutorialDetail(
        id: id,
        title: title,
        slug: slug,
        summary: summary,
        contentMarkdown: contentMarkdown,
        estimatedReadingMinutes: estimatedReadingMinutes,
        difficulty: difficulty,
        categoryId: categoryId,
        categoryName: categoryName,
        categorySlug: categorySlug,
        isCompleted: isCompleted ?? this.isCompleted,
        previousTutorial: previousTutorial,
        nextTutorial: nextTutorial,
        quizzes: quizzes,
      );

  factory TutorialDetail.fromJson(Map<String, dynamic> json) => TutorialDetail(
        id: _asInt(json['id']),
        title: '${json['title'] ?? ''}',
        slug: '${json['slug'] ?? ''}',
        summary: '${json['summary'] ?? ''}',
        contentMarkdown: '${json['contentMarkdown'] ?? ''}',
        estimatedReadingMinutes: _asInt(json['estimatedReadingMinutes'], 5),
        difficulty: '${json['difficulty'] ?? 'Beginner'}',
        categoryId: _asInt(json['categoryId']),
        categoryName: '${json['categoryName'] ?? ''}',
        categorySlug: '${json['categorySlug'] ?? ''}',
        isCompleted: json['isCompleted'] == true,
        previousTutorial: json['previousTutorial'] is Map<String, dynamic>
            ? TutorialSummary.fromJson(json['previousTutorial'] as Map<String, dynamic>)
            : null,
        nextTutorial: json['nextTutorial'] is Map<String, dynamic>
            ? TutorialSummary.fromJson(json['nextTutorial'] as Map<String, dynamic>)
            : null,
        quizzes: (json['quizzes'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(QuizQuestionItem.fromJson)
            .toList(),
      );

  Map<String, dynamic> toJson() => {
        'id': id,
        'title': title,
        'slug': slug,
        'summary': summary,
        'contentMarkdown': contentMarkdown,
        'estimatedReadingMinutes': estimatedReadingMinutes,
        'difficulty': difficulty,
        'categoryId': categoryId,
        'categoryName': categoryName,
        'categorySlug': categorySlug,
        'isCompleted': isCompleted,
        'previousTutorial': previousTutorial?.toJson(),
        'nextTutorial': nextTutorial?.toJson(),
        'quizzes': quizzes.map((q) => q.toJson()).toList(),
      };
}

class CompleteLessonResult {
  const CompleteLessonResult({
    required this.isSuccess,
    required this.message,
    this.isCompleted = false,
    this.xpEarned = 0,
    this.totalXp = 0,
    this.streakDays = 0,
  });

  final bool isSuccess;
  final String message;
  final bool isCompleted;
  final int xpEarned;
  final int totalXp;
  final int streakDays;

  factory CompleteLessonResult.fromJson(Map<String, dynamic> json) => CompleteLessonResult(
        isSuccess: json['isSuccess'] == true,
        message: '${json['message'] ?? ''}',
        isCompleted: json['isCompleted'] == true,
        xpEarned: _asInt(json['xpEarned']),
        totalXp: _asInt(json['totalXp']),
        streakDays: _asInt(json['streakDays']),
      );
}

class RoadmapModule {
  const RoadmapModule({
    required this.moduleNumber,
    required this.title,
    this.description = '',
    this.totalLessons = 0,
    this.completedLessons = 0,
    this.lessons = const [],
  });

  final int moduleNumber;
  final String title;
  final String description;
  final int totalLessons;
  final int completedLessons;
  final List<TutorialSummary> lessons;

  double get progressRatio => totalLessons > 0 ? completedLessons / totalLessons : 0;

  factory RoadmapModule.fromJson(Map<String, dynamic> json) => RoadmapModule(
        moduleNumber: _asInt(json['moduleNumber']),
        title: '${json['title'] ?? ''}',
        description: '${json['description'] ?? ''}',
        totalLessons: _asInt(json['totalLessons']),
        completedLessons: _asInt(json['completedLessons']),
        lessons: (json['lessons'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(TutorialSummary.fromJson)
            .toList(),
      );

  Map<String, dynamic> toJson() => {
        'moduleNumber': moduleNumber,
        'title': title,
        'description': description,
        'totalLessons': totalLessons,
        'completedLessons': completedLessons,
        'lessons': lessons.map((l) => l.toJson()).toList(),
      };
}

class StreakInfo {
  const StreakInfo({
    this.currentStreak = 0,
    this.longestStreak = 0,
    this.isActiveToday = false,
    this.lastActivityDate,
    this.last7DaysActive = const [],
  });

  final int currentStreak;
  final int longestStreak;
  final bool isActiveToday;
  final DateTime? lastActivityDate;
  final List<bool> last7DaysActive;

  factory StreakInfo.fromJson(Map<String, dynamic> json) => StreakInfo(
        currentStreak: _asInt(json['currentStreak']),
        longestStreak: _asInt(json['longestStreak']),
        isActiveToday: json['isActiveToday'] == true,
        lastActivityDate: _asDateTime(json['lastActivityDate']),
        last7DaysActive: (json['last7DaysActive'] as List<dynamic>? ?? [])
            .map((e) => e == true)
            .toList(),
      );
}

class FlashcardTopicItem {
  const FlashcardTopicItem({
    required this.topic,
    required this.name,
    this.description = '',
    this.colorClass = '#512BD4',
    this.totalCards = 0,
    this.masteredCards = 0,
  });

  final String topic;
  final String name;
  final String description;
  final String colorClass;
  final int totalCards;
  final int masteredCards;

  factory FlashcardTopicItem.fromJson(Map<String, dynamic> json) => FlashcardTopicItem(
        topic: '${json['topic'] ?? ''}',
        name: '${json['name'] ?? ''}',
        description: '${json['description'] ?? ''}',
        colorClass: '${json['colorClass'] ?? '#512BD4'}',
        totalCards: _asInt(json['totalCards']),
        masteredCards: _asInt(json['masteredCards']),
      );
}

class FlashcardItem {
  FlashcardItem({
    required this.id,
    required this.slug,
    required this.topic,
    this.topicName = '',
    this.difficulty = 'Beginner',
    required this.questionVi,
    this.questionEn = '',
    required this.answerMarkdownVi,
    this.answerMarkdownEn = '',
    this.interviewTipVi = '',
    this.interviewTipEn = '',
    this.orderIndex = 0,
    this.boxLevel = 1,
    this.isMastered = false,
    this.reviewCount = 0,
    this.nextReviewDate,
    this.isDue = true,
  });

  final int id;
  final String slug;
  final String topic;
  final String topicName;
  final String difficulty;
  final String questionVi;
  final String questionEn;
  final String answerMarkdownVi;
  final String answerMarkdownEn;
  final String interviewTipVi;
  final String interviewTipEn;
  final int orderIndex;
  int boxLevel;
  bool isMastered;
  int reviewCount;
  DateTime? nextReviewDate;
  bool isDue;

  String activeQuestion(bool isEn) => (isEn && questionEn.trim().isNotEmpty) ? questionEn : questionVi;
  String activeAnswer(bool isEn) => (isEn && answerMarkdownEn.trim().isNotEmpty) ? answerMarkdownEn : answerMarkdownVi;
  String activeTip(bool isEn) => (isEn && interviewTipEn.trim().isNotEmpty) ? interviewTipEn : interviewTipVi;

  factory FlashcardItem.fromJson(Map<String, dynamic> json) => FlashcardItem(
        id: _asInt(json['id']),
        slug: '${json['slug'] ?? ''}',
        topic: '${json['topic'] ?? ''}',
        topicName: '${json['topicName'] ?? ''}',
        difficulty: '${json['difficulty'] ?? 'Beginner'}',
        questionVi: '${json['questionVi'] ?? ''}',
        questionEn: '${json['questionEn'] ?? ''}',
        answerMarkdownVi: '${json['answerMarkdownVi'] ?? ''}',
        answerMarkdownEn: '${json['answerMarkdownEn'] ?? ''}',
        interviewTipVi: '${json['interviewTipVi'] ?? ''}',
        interviewTipEn: '${json['interviewTipEn'] ?? ''}',
        orderIndex: _asInt(json['orderIndex']),
        boxLevel: _asInt(json['boxLevel'], 1),
        isMastered: json['isMastered'] == true,
        reviewCount: _asInt(json['reviewCount']),
        nextReviewDate: _asDateTime(json['nextReviewDate']),
        isDue: json['isDue'] != false,
      );

  Map<String, dynamic> toJson() => {
        'id': id,
        'slug': slug,
        'topic': topic,
        'topicName': topicName,
        'difficulty': difficulty,
        'questionVi': questionVi,
        'questionEn': questionEn,
        'answerMarkdownVi': answerMarkdownVi,
        'answerMarkdownEn': answerMarkdownEn,
        'interviewTipVi': interviewTipVi,
        'interviewTipEn': interviewTipEn,
        'orderIndex': orderIndex,
        'boxLevel': boxLevel,
        'isMastered': isMastered,
        'reviewCount': reviewCount,
        'nextReviewDate': nextReviewDate?.toUtc().toIso8601String(),
        'isDue': isDue,
      };
}

class QueuedFlashcardReview {
  const QueuedFlashcardReview({
    required this.clientReviewId,
    required this.flashcardId,
    required this.rating,
    required this.reviewedAtUtc,
  });

  final String clientReviewId;
  final int flashcardId;
  final int rating;
  final DateTime reviewedAtUtc;

  factory QueuedFlashcardReview.fromJson(Map<String, dynamic> json) => QueuedFlashcardReview(
        clientReviewId: '${json['clientReviewId'] ?? ''}',
        flashcardId: _asInt(json['flashcardId']),
        rating: _asInt(json['rating'], 3),
        reviewedAtUtc: _asDateTime(json['reviewedAtUtc']) ?? DateTime.now().toUtc(),
      );

  Map<String, dynamic> toJson() => {
        'clientReviewId': clientReviewId,
        'flashcardId': flashcardId,
        'rating': rating,
        'reviewedAtUtc': reviewedAtUtc.toUtc().toIso8601String(),
      };
}

class FlashcardReviewResult {
  const FlashcardReviewResult({
    required this.isSuccess,
    required this.message,
    this.newBoxLevel = 1,
    this.xpEarned = 0,
    this.totalXp = 0,
    this.streakDays = 0,
    this.isMastered = false,
    this.nextReviewDate,
    this.queuedOffline = false,
  });

  final bool isSuccess;
  final String message;
  final int newBoxLevel;
  final int xpEarned;
  final int totalXp;
  final int streakDays;
  final bool isMastered;
  final DateTime? nextReviewDate;
  final bool queuedOffline;

  factory FlashcardReviewResult.fromJson(Map<String, dynamic> json) => FlashcardReviewResult(
        isSuccess: json['isSuccess'] == true,
        message: '${json['message'] ?? ''}',
        newBoxLevel: _asInt(json['newBoxLevel'], 1),
        xpEarned: _asInt(json['xpEarned']),
        totalXp: _asInt(json['totalXp']),
        streakDays: _asInt(json['streakDays']),
        isMastered: json['isMastered'] == true,
        nextReviewDate: _asDateTime(json['nextReviewDate']),
      );
}

class BatchFlashcardReviewResponse {
  const BatchFlashcardReviewResponse({
    required this.isSuccess,
    required this.message,
    this.processedCount = 0,
    this.duplicateSkippedCount = 0,
    this.totalXpEarned = 0,
    this.totalXp = 0,
    this.streakDays = 0,
  });

  final bool isSuccess;
  final String message;
  final int processedCount;
  final int duplicateSkippedCount;
  final int totalXpEarned;
  final int totalXp;
  final int streakDays;

  factory BatchFlashcardReviewResponse.fromJson(Map<String, dynamic> json) => BatchFlashcardReviewResponse(
        isSuccess: json['isSuccess'] == true,
        message: '${json['message'] ?? ''}',
        processedCount: _asInt(json['processedCount']),
        duplicateSkippedCount: _asInt(json['duplicateSkippedCount']),
        totalXpEarned: _asInt(json['totalXpEarned']),
        totalXp: _asInt(json['totalXp']),
        streakDays: _asInt(json['streakDays']),
      );
}

class AtusConversationSummary {
  const AtusConversationSummary({
    required this.id,
    required this.title,
    this.updatedAt,
    this.messageCount = 0,
    this.timeGroup = '',
  });

  final String id;
  final String title;
  final DateTime? updatedAt;
  final int messageCount;
  final String timeGroup;

  factory AtusConversationSummary.fromJson(Map<String, dynamic> json) => AtusConversationSummary(
        id: '${json['id'] ?? ''}',
        title: '${json['title'] ?? 'Atus Session'}',
        updatedAt: _asDateTime(json['updatedAt'] ?? json['createdAt']),
        messageCount: _asInt(json['messageCount']),
        timeGroup: '${json['timeGroup'] ?? ''}',
      );
}

class AtusConversationDetail {
  const AtusConversationDetail({
    required this.id,
    required this.title,
    this.isPinned = false,
    this.updatedAt,
    this.messages = const [],
  });

  final String id;
  final String title;
  final bool isPinned;
  final DateTime? updatedAt;
  final List<AtusChatMessage> messages;

  factory AtusConversationDetail.fromJson(Map<String, dynamic> json) => AtusConversationDetail(
        id: '${json['id'] ?? ''}',
        title: '${json['title'] ?? 'Atus Session'}',
        isPinned: json['isPinned'] == true,
        updatedAt: _asDateTime(json['updatedAt'] ?? json['createdAt']),
        messages: (json['messages'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(AtusChatMessage.fromJson)
            .toList(),
      );
}

class AtusChatMessage {
  AtusChatMessage({
    required this.role,
    required this.content,
    this.isStreaming = false,
    this.codeSnippet,
    this.createdAt,
  });

  final String role;
  String content;
  bool isStreaming;
  final String? codeSnippet;
  final DateTime? createdAt;

  bool get isUser => role.toLowerCase() == 'user';

  factory AtusChatMessage.fromJson(Map<String, dynamic> json) {
    final snippet = json['codeSnippet']?.toString().trim();
    final rawContent = '${json['content'] ?? ''}';
    final combined = (snippet != null && snippet.isNotEmpty && !rawContent.contains(snippet))
        ? '$rawContent\n\n```csharp\n$snippet\n```'
        : rawContent;
    return AtusChatMessage(
      role: '${json['role'] ?? 'model'}',
      content: combined,
      codeSnippet: snippet,
      createdAt: _asDateTime(json['createdAt']),
    );
  }
}

enum AtusStreamEventType { init, chunk, done, error }

class AtusStreamEvent {
  const AtusStreamEvent({
    required this.type,
    this.text = '',
    this.conversationId,
    this.title = '',
    this.persisted = false,
    this.message = '',
  });

  final AtusStreamEventType type;
  final String text;
  final String? conversationId;
  final String title;
  final bool persisted;
  final String message;
}

class VoiceEvaluationResult {
  const VoiceEvaluationResult({
    required this.isSuccess,
    this.overallScore = 0,
    this.technicalAccuracyScore = 0,
    this.clarityStructureScore = 0,
    this.depthPracticalScore = 0,
    this.performanceRating = '',
    this.feedback = '',
    this.strengths = const [],
    this.missingPoints = const [],
    this.followUpQuestion = '',
    this.spokenSummary = '',
  });

  final bool isSuccess;
  final int overallScore;
  final int technicalAccuracyScore;
  final int clarityStructureScore;
  final int depthPracticalScore;
  final String performanceRating;
  final String feedback;
  final List<String> strengths;
  final List<String> missingPoints;
  final String followUpQuestion;
  final String spokenSummary;

  factory VoiceEvaluationResult.fromJson(Map<String, dynamic> json) => VoiceEvaluationResult(
        isSuccess: json['isSuccess'] == true,
        overallScore: _asInt(json['overallScore']),
        technicalAccuracyScore: _asInt(json['technicalAccuracyScore']),
        clarityStructureScore: _asInt(json['clarityStructureScore']),
        depthPracticalScore: _asInt(json['depthPracticalScore']),
        performanceRating: '${json['performanceRating'] ?? ''}',
        feedback: '${json['feedback'] ?? ''}',
        strengths: (json['strengths'] as List<dynamic>? ?? []).map((e) => '$e').toList(),
        missingPoints: (json['missingPoints'] as List<dynamic>? ?? []).map((e) => '$e').toList(),
        followUpQuestion: '${json['followUpQuestion'] ?? ''}',
        spokenSummary: '${json['spokenSummary'] ?? ''}',
      );
}

class SqlTableSchemaItem {
  const SqlTableSchemaItem({
    required this.tableName,
    required this.columns,
  });

  final String tableName;
  final List<String> columns;

  factory SqlTableSchemaItem.fromJson(Map<String, dynamic> json) => SqlTableSchemaItem(
        tableName: '${json['tableName'] ?? ''}',
        columns: (json['columns'] as List<dynamic>? ?? []).map((e) => '$e').toList(),
      );

  Map<String, dynamic> toJson() => {
        'tableName': tableName,
        'columns': columns,
      };
}

class SqlChallengeItem {
  const SqlChallengeItem({
    required this.id,
    required this.slug,
    required this.titleVi,
    required this.titleEn,
    required this.difficulty,
    required this.promptVi,
    required this.promptEn,
    required this.hintVi,
    required this.hintEn,
    required this.starterQuery,
  });

  final int id;
  final String slug;
  final String titleVi;
  final String titleEn;
  final String difficulty;
  final String promptVi;
  final String promptEn;
  final String hintVi;
  final String hintEn;
  final String starterQuery;

  String displayTitle(bool isEn) => isEn && titleEn.isNotEmpty ? titleEn : titleVi;
  String displayPrompt(bool isEn) => isEn && promptEn.isNotEmpty ? promptEn : promptVi;
  String displayHint(bool isEn) => isEn && hintEn.isNotEmpty ? hintEn : hintVi;

  factory SqlChallengeItem.fromJson(Map<String, dynamic> json) => SqlChallengeItem(
        id: _asInt(json['id']),
        slug: '${json['slug'] ?? ''}',
        titleVi: '${json['titleVi'] ?? ''}',
        titleEn: '${json['titleEn'] ?? ''}',
        difficulty: '${json['difficulty'] ?? 'Beginner'}',
        promptVi: '${json['promptVi'] ?? ''}',
        promptEn: '${json['promptEn'] ?? ''}',
        hintVi: '${json['hintVi'] ?? ''}',
        hintEn: '${json['hintEn'] ?? ''}',
        starterQuery: '${json['starterQuery'] ?? ''}',
      );

  Map<String, dynamic> toJson() => {
        'id': id,
        'slug': slug,
        'titleVi': titleVi,
        'titleEn': titleEn,
        'difficulty': difficulty,
        'promptVi': promptVi,
        'promptEn': promptEn,
        'hintVi': hintVi,
        'hintEn': hintEn,
        'starterQuery': starterQuery,
      };
}

class SqlExecutionResult {
  const SqlExecutionResult({
    required this.isSuccess,
    this.error,
    this.columns = const [],
    this.rows = const [],
    this.rowCount = 0,
    this.truncated = false,
    this.executionTimeMs = 0,
    this.challengePassed,
    this.challengeMessage,
  });

  final bool isSuccess;
  final String? error;
  final List<String> columns;
  final List<List<String>> rows;
  final int rowCount;
  final bool truncated;
  final int executionTimeMs;
  final bool? challengePassed;
  final String? challengeMessage;

  factory SqlExecutionResult.fromJson(Map<String, dynamic> json) => SqlExecutionResult(
        isSuccess: json['isSuccess'] == true,
        error: json['error']?.toString(),
        columns: (json['columns'] as List<dynamic>? ?? []).map((e) => '$e').toList(),
        rows: (json['rows'] as List<dynamic>? ?? [])
            .whereType<List<dynamic>>()
            .map((row) => row.map((cell) => '$cell').toList())
            .toList(),
        rowCount: _asInt(json['rowCount']),
        truncated: json['truncated'] == true,
        executionTimeMs: _asInt(json['executionTimeMs']),
        challengePassed: json['challengePassed'] is bool ? json['challengePassed'] as bool : null,
        challengeMessage: json['challengeMessage']?.toString(),
      );
}

class QuizQuestionResultItem {
  const QuizQuestionResultItem({
    required this.questionId,
    required this.isCorrect,
    required this.selectedOption,
    required this.correctOption,
    this.explanation = '',
  });

  final int questionId;
  final bool isCorrect;
  final String selectedOption;
  final String correctOption;
  final String explanation;

  factory QuizQuestionResultItem.fromJson(Map<String, dynamic> json) => QuizQuestionResultItem(
        questionId: _asInt(json['questionId']),
        isCorrect: json['isCorrect'] == true,
        selectedOption: '${json['selectedOption'] ?? ''}',
        correctOption: '${json['correctOption'] ?? ''}',
        explanation: '${json['explanation'] ?? ''}',
      );
}

class QuizSubmitResult {
  const QuizSubmitResult({
    required this.isSuccess,
    this.message = '',
    this.score = 0,
    this.totalQuestions = 0,
    this.scorePercentage = 0,
    this.isPassed = false,
    this.alreadyRewarded = false,
    this.xpEarned = 0,
    this.totalXp = 0,
    this.streakDays = 0,
    this.results = const [],
  });

  final bool isSuccess;
  final String message;
  final int score;
  final int totalQuestions;
  final double scorePercentage;
  final bool isPassed;
  final bool alreadyRewarded;
  final int xpEarned;
  final int totalXp;
  final int streakDays;
  final List<QuizQuestionResultItem> results;

  factory QuizSubmitResult.fromJson(Map<String, dynamic> json) => QuizSubmitResult(
        isSuccess: json['isSuccess'] == true,
        message: '${json['message'] ?? ''}',
        score: _asInt(json['score']),
        totalQuestions: _asInt(json['totalQuestions']),
        scorePercentage: (json['scorePercentage'] is num) ? (json['scorePercentage'] as num).toDouble() : 0,
        isPassed: json['isPassed'] == true,
        alreadyRewarded: json['alreadyRewarded'] == true,
        xpEarned: _asInt(json['xpEarned']),
        totalXp: _asInt(json['totalXp']),
        streakDays: _asInt(json['streakDays']),
        results: (json['results'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(QuizQuestionResultItem.fromJson)
            .toList(),
      );
}

class CodeExecutionResult {
  const CodeExecutionResult({
    required this.isSuccess,
    this.output = '',
    this.error,
    this.executionTimeMs = 0,
    this.isTimeout = false,
  });

  final bool isSuccess;
  final String output;
  final String? error;
  final int executionTimeMs;
  final bool isTimeout;

  factory CodeExecutionResult.fromJson(Map<String, dynamic> json) => CodeExecutionResult(
        isSuccess: json['isSuccess'] == true,
        output: '${json['output'] ?? ''}',
        error: json['error']?.toString(),
        executionTimeMs: _asInt(json['executionTimeMs']),
        isTimeout: json['isTimeout'] == true,
      );
}

class AiExplainErrorResult {
  const AiExplainErrorResult({
    required this.success,
    this.errorCode,
    this.lineNumber,
    this.errorTitle = '',
    this.explanation = '',
    this.howToFix = '',
    this.suggestedFixCode,
    this.proTip,
  });

  final bool success;
  final String? errorCode;
  final int? lineNumber;
  final String errorTitle;
  final String explanation;
  final String howToFix;
  final String? suggestedFixCode;
  final String? proTip;

  factory AiExplainErrorResult.fromJson(Map<String, dynamic> json) => AiExplainErrorResult(
        success: json['success'] != false,
        errorCode: json['errorCode']?.toString(),
        lineNumber: json['lineNumber'] == null ? null : _asInt(json['lineNumber']),
        errorTitle: '${json['errorTitle'] ?? ''}',
        explanation: '${json['explanation'] ?? ''}',
        howToFix: '${json['howToFix'] ?? ''}',
        suggestedFixCode: json['suggestedFixCode']?.toString(),
        proTip: json['proTip']?.toString(),
      );
}

class AiChatResult {
  const AiChatResult({
    required this.success,
    this.responseMarkdown = '',
    this.codeSnippet,
    this.modelUsed,
  });

  final bool success;
  final String responseMarkdown;
  final String? codeSnippet;
  final String? modelUsed;

  factory AiChatResult.fromJson(Map<String, dynamic> json) => AiChatResult(
        success: json['success'] != false,
        responseMarkdown: '${json['responseMarkdown'] ?? json['message'] ?? ''}',
        codeSnippet: json['codeSnippet']?.toString(),
        modelUsed: json['modelUsed']?.toString(),
      );
}

class BadgeItem {
  const BadgeItem({
    required this.badgeCode,
    this.title = '',
    this.description = '',
    this.conditionDescription = '',
    this.iconClass = 'bi-award',
    this.colorClass = 'primary',
    this.earnedAt,
  });

  final String badgeCode;
  final String title;
  final String description;
  final String conditionDescription;
  final String iconClass;
  final String colorClass;
  final DateTime? earnedAt;

  factory BadgeItem.fromJson(Map<String, dynamic> json) => BadgeItem(
        badgeCode: '${json['badgeCode'] ?? ''}',
        title: '${json['title'] ?? ''}',
        description: '${json['description'] ?? ''}',
        conditionDescription: '${json['conditionDescription'] ?? ''}',
        iconClass: '${json['iconClass'] ?? 'bi-award'}',
        colorClass: '${json['colorClass'] ?? 'primary'}',
        earnedAt: _asDateTime(json['earnedAt']),
      );
}

class LeaderboardEntry {
  const LeaderboardEntry({
    required this.rank,
    required this.userId,
    required this.fullName,
    this.avatarUrl,
    this.experiencePoints = 0,
    this.completedLessonsCount = 0,
    this.completedChallengesCount = 0,
    this.certificatesCount = 0,
    this.helpfulCommentsCount = 0,
    this.currentStreak = 0,
    this.longestStreak = 0,
    this.badges = const [],
  });

  final int rank;
  final String userId;
  final String fullName;
  final String? avatarUrl;
  final int experiencePoints;
  final int completedLessonsCount;
  final int completedChallengesCount;
  final int certificatesCount;
  final int helpfulCommentsCount;
  final int currentStreak;
  final int longestStreak;
  final List<BadgeItem> badges;

  factory LeaderboardEntry.fromJson(Map<String, dynamic> json) => LeaderboardEntry(
        rank: _asInt(json['rank']),
        userId: '${json['userId'] ?? ''}',
        fullName: '${json['fullName'] ?? ''}',
        avatarUrl: json['avatarUrl']?.toString(),
        experiencePoints: _asInt(json['experiencePoints']),
        completedLessonsCount: _asInt(json['completedLessonsCount']),
        completedChallengesCount: _asInt(json['completedChallengesCount']),
        certificatesCount: _asInt(json['certificatesCount']),
        helpfulCommentsCount: _asInt(json['helpfulCommentsCount']),
        currentStreak: _asInt(json['currentStreak']),
        longestStreak: _asInt(json['longestStreak']),
        badges: (json['badges'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(BadgeItem.fromJson)
            .toList(),
      );
}

class LeaderboardResponse {
  const LeaderboardResponse({
    this.topUsers = const [],
    this.allBadges = const [],
    this.currentUserRank,
    this.currentUserItem,
  });

  final List<LeaderboardEntry> topUsers;
  final List<BadgeItem> allBadges;
  final int? currentUserRank;
  final LeaderboardEntry? currentUserItem;

  factory LeaderboardResponse.fromJson(Map<String, dynamic> json) => LeaderboardResponse(
        topUsers: (json['topUsers'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(LeaderboardEntry.fromJson)
            .toList(),
        allBadges: (json['allBadges'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(BadgeItem.fromJson)
            .toList(),
        currentUserRank: json['currentUserRank'] == null ? null : _asInt(json['currentUserRank']),
        currentUserItem: json['currentUserItem'] is Map<String, dynamic>
            ? LeaderboardEntry.fromJson(json['currentUserItem'] as Map<String, dynamic>)
            : null,
      );
}

class CodingChallengeSummary {
  const CodingChallengeSummary({
    required this.id,
    required this.title,
    required this.slug,
    this.shortDescription = '',
    this.descriptionMarkdown = '',
    this.difficulty = 'Beginner',
    this.orderIndex = 0,
    this.initialCode = '',
    this.xpReward = 20,
    this.categoryName = '',
    this.totalTestCases = 0,
    this.hiddenTestCases = 0,
    this.isPassed = false,
  });

  final int id;
  final String title;
  final String slug;
  final String shortDescription;
  final String descriptionMarkdown;
  final String difficulty;
  final int orderIndex;
  final String initialCode;
  final int xpReward;
  final String categoryName;
  final int totalTestCases;
  final int hiddenTestCases;
  final bool isPassed;

  CodingChallengeSummary copyWith({bool? isPassed}) => CodingChallengeSummary(
        id: id,
        title: title,
        slug: slug,
        shortDescription: shortDescription,
        descriptionMarkdown: descriptionMarkdown,
        difficulty: difficulty,
        orderIndex: orderIndex,
        initialCode: initialCode,
        xpReward: xpReward,
        categoryName: categoryName,
        totalTestCases: totalTestCases,
        hiddenTestCases: hiddenTestCases,
        isPassed: isPassed ?? this.isPassed,
      );

  factory CodingChallengeSummary.fromJson(Map<String, dynamic> json) => CodingChallengeSummary(
        id: _asInt(json['id']),
        title: '${json['title'] ?? ''}',
        slug: '${json['slug'] ?? ''}',
        shortDescription: '${json['shortDescription'] ?? ''}',
        descriptionMarkdown: '${json['descriptionMarkdown'] ?? ''}',
        difficulty: '${json['difficulty'] ?? 'Beginner'}',
        orderIndex: _asInt(json['orderIndex']),
        initialCode: '${json['initialCode'] ?? ''}',
        xpReward: _asInt(json['xpReward'], 20),
        categoryName: '${json['categoryName'] ?? ''}',
        totalTestCases: _asInt(json['totalTestCases']),
        hiddenTestCases: _asInt(json['hiddenTestCases']),
        isPassed: json['isPassed'] == true,
      );

  Map<String, dynamic> toJson() => {
        'id': id,
        'title': title,
        'slug': slug,
        'shortDescription': shortDescription,
        'descriptionMarkdown': descriptionMarkdown,
        'difficulty': difficulty,
        'orderIndex': orderIndex,
        'initialCode': initialCode,
        'xpReward': xpReward,
        'categoryName': categoryName,
        'totalTestCases': totalTestCases,
        'hiddenTestCases': hiddenTestCases,
        'isPassed': isPassed,
      };
}

class CodingChallengeTestCase {
  const CodingChallengeTestCase({
    required this.id,
    this.input = '',
    this.expectedOutput = '',
    this.isHidden = false,
    this.explanation,
  });

  final int id;
  final String input;
  final String expectedOutput;
  final bool isHidden;
  final String? explanation;

  factory CodingChallengeTestCase.fromJson(Map<String, dynamic> json) => CodingChallengeTestCase(
        id: _asInt(json['id']),
        input: '${json['input'] ?? ''}',
        expectedOutput: '${json['expectedOutput'] ?? ''}',
        isHidden: json['isHidden'] == true,
        explanation: json['explanation']?.toString(),
      );
}

class CodingChallengeDetail {
  const CodingChallengeDetail({
    required this.id,
    required this.title,
    required this.slug,
    this.shortDescription = '',
    this.descriptionMarkdown = '',
    this.difficulty = 'Beginner',
    this.orderIndex = 0,
    this.initialCode = '',
    this.xpReward = 20,
    this.categoryName = '',
    this.isPassed = false,
    this.testCases = const [],
  });

  final int id;
  final String title;
  final String slug;
  final String shortDescription;
  final String descriptionMarkdown;
  final String difficulty;
  final int orderIndex;
  final String initialCode;
  final int xpReward;
  final String categoryName;
  final bool isPassed;
  final List<CodingChallengeTestCase> testCases;

  CodingChallengeDetail copyWith({bool? isPassed}) => CodingChallengeDetail(
        id: id,
        title: title,
        slug: slug,
        shortDescription: shortDescription,
        descriptionMarkdown: descriptionMarkdown,
        difficulty: difficulty,
        orderIndex: orderIndex,
        initialCode: initialCode,
        xpReward: xpReward,
        categoryName: categoryName,
        isPassed: isPassed ?? this.isPassed,
        testCases: testCases,
      );

  factory CodingChallengeDetail.fromJson(Map<String, dynamic> json) => CodingChallengeDetail(
        id: _asInt(json['id']),
        title: '${json['title'] ?? ''}',
        slug: '${json['slug'] ?? ''}',
        shortDescription: '${json['shortDescription'] ?? ''}',
        descriptionMarkdown: '${json['descriptionMarkdown'] ?? ''}',
        difficulty: '${json['difficulty'] ?? 'Beginner'}',
        orderIndex: _asInt(json['orderIndex']),
        initialCode: '${json['initialCode'] ?? ''}',
        xpReward: _asInt(json['xpReward'], 20),
        categoryName: '${json['categoryName'] ?? ''}',
        isPassed: json['isPassed'] == true,
        testCases: (json['testCases'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(CodingChallengeTestCase.fromJson)
            .toList(),
      );
}

class TestCaseEvalItem {
  const TestCaseEvalItem({
    required this.testIndex,
    this.input = '',
    this.expected = '',
    this.actual = '',
    this.passed = false,
    this.isHidden = false,
    this.error,
  });

  final int testIndex;
  final String input;
  final String expected;
  final String actual;
  final bool passed;
  final bool isHidden;
  final String? error;

  factory TestCaseEvalItem.fromJson(Map<String, dynamic> json) => TestCaseEvalItem(
        testIndex: _asInt(json['testIndex']),
        input: '${json['input'] ?? ''}',
        expected: '${json['expected'] ?? ''}',
        actual: '${json['actual'] ?? ''}',
        passed: json['passed'] == true,
        isHidden: json['isHidden'] == true,
        error: json['error']?.toString(),
      );
}

class ChallengeSubmissionResult {
  const ChallengeSubmissionResult({
    this.allPassed = false,
    this.passedTestsCount = 0,
    this.totalTestsCount = 0,
    this.xpEarned = 0,
    this.totalUserXp = 0,
    this.executionTimeMs = 0,
    this.compileError,
    this.details = const [],
  });

  final bool allPassed;
  final int passedTestsCount;
  final int totalTestsCount;
  final int xpEarned;
  final int totalUserXp;
  final int executionTimeMs;
  final String? compileError;
  final List<TestCaseEvalItem> details;

  factory ChallengeSubmissionResult.fromJson(Map<String, dynamic> json) => ChallengeSubmissionResult(
        allPassed: json['allPassed'] == true,
        passedTestsCount: _asInt(json['passedTestsCount']),
        totalTestsCount: _asInt(json['totalTestsCount']),
        xpEarned: _asInt(json['xpEarned']),
        totalUserXp: _asInt(json['totalUserXp']),
        executionTimeMs: _asInt(json['executionTimeMs']),
        compileError: json['compileError']?.toString(),
        details: (json['details'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(TestCaseEvalItem.fromJson)
            .toList(),
      );
}

class CodeSnippetItem {
  const CodeSnippetItem({
    required this.id,
    required this.title,
    this.category = '',
    this.description = '',
    this.code = '',
    this.language = 'csharp',
  });

  final int id;
  final String title;
  final String category;
  final String description;
  final String code;
  final String language;

  factory CodeSnippetItem.fromJson(Map<String, dynamic> json) => CodeSnippetItem(
        id: _asInt(json['id']),
        title: '${json['title'] ?? ''}',
        category: '${json['category'] ?? json['categoryName'] ?? ''}',
        description: '${json['description'] ?? ''}',
        code: '${json['code'] ?? ''}',
        language: '${json['language'] ?? 'csharp'}',
      );
}

class CheatSheetResponse {
  const CheatSheetResponse({
    this.categories = const [],
    this.items = const [],
  });

  final List<String> categories;
  final List<CodeSnippetItem> items;

  factory CheatSheetResponse.fromJson(Map<String, dynamic> json) => CheatSheetResponse(
        categories: (json['categories'] as List<dynamic>? ?? []).map((e) => '$e').toList(),
        items: (json['items'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(CodeSnippetItem.fromJson)
            .toList(),
      );
}

class CertificateRecord {
  const CertificateRecord({
    required this.certificateCode,
    this.courseTitle = '',
    this.studentFullName = '',
    this.finalScore = 0,
    this.issuedAt,
    this.verifyUrl = '',
    this.pdfUrl = '',
  });

  final String certificateCode;
  final String courseTitle;
  final String studentFullName;
  final double finalScore;
  final DateTime? issuedAt;
  final String verifyUrl;
  final String pdfUrl;

  factory CertificateRecord.fromJson(Map<String, dynamic> json) => CertificateRecord(
        certificateCode: '${json['certificateCode'] ?? ''}',
        courseTitle: '${json['courseTitle'] ?? ''}',
        studentFullName: '${json['studentFullName'] ?? ''}',
        finalScore: (json['finalScore'] is num) ? (json['finalScore'] as num).toDouble() : 0,
        issuedAt: _asDateTime(json['issuedAt']),
        verifyUrl: '${json['verifyUrl'] ?? ''}',
        pdfUrl: '${json['pdfUrl'] ?? ''}',
      );
}

class StudyPlanItem {
  const StudyPlanItem({
    required this.id,
    required this.lessonNumber,
    this.lessonTitleVi = '',
    this.lessonTitleEn = '',
    this.sectionTitleVi = '',
    this.sectionTitleEn = '',
    this.estimatedMinutes = 20,
    this.scheduledDate,
    this.isCompleted = false,
    this.isToday = false,
    this.isOverdue = false,
    this.matchingTutorialSlug,
  });

  final int id;
  final int lessonNumber;
  final String lessonTitleVi;
  final String lessonTitleEn;
  final String sectionTitleVi;
  final String sectionTitleEn;
  final int estimatedMinutes;
  final DateTime? scheduledDate;
  final bool isCompleted;
  final bool isToday;
  final bool isOverdue;
  final String? matchingTutorialSlug;

  String title(bool isEn) => isEn && lessonTitleEn.isNotEmpty ? lessonTitleEn : lessonTitleVi;
  String section(bool isEn) => isEn && sectionTitleEn.isNotEmpty ? sectionTitleEn : sectionTitleVi;

  factory StudyPlanItem.fromJson(Map<String, dynamic> json) => StudyPlanItem(
        id: _asInt(json['id']),
        lessonNumber: _asInt(json['lessonNumber']),
        lessonTitleVi: '${json['lessonTitleVi'] ?? ''}',
        lessonTitleEn: '${json['lessonTitleEn'] ?? ''}',
        sectionTitleVi: '${json['sectionTitleVi'] ?? ''}',
        sectionTitleEn: '${json['sectionTitleEn'] ?? ''}',
        estimatedMinutes: _asInt(json['estimatedMinutes'], 20),
        scheduledDate: _asDateTime(json['scheduledDate']),
        isCompleted: json['isCompleted'] == true,
        isToday: json['isToday'] == true,
        isOverdue: json['isOverdue'] == true,
        matchingTutorialSlug: json['matchingTutorialSlug']?.toString(),
      );
}

class StudyPlannerDashboard {
  const StudyPlannerDashboard({
    this.hasActivePlan = false,
    this.title = '',
    this.targetMinutesPerDay = 30,
    this.daysRemaining = 0,
    this.totalLessons = 0,
    this.completedLessons = 0,
    this.progressPercentage = 0,
    this.currentStreak = 0,
    this.canReschedule = false,
    this.todayLessons = const [],
    this.overdueLessons = const [],
  });

  final bool hasActivePlan;
  final String title;
  final int targetMinutesPerDay;
  final int daysRemaining;
  final int totalLessons;
  final int completedLessons;
  final int progressPercentage;
  final int currentStreak;
  final bool canReschedule;
  final List<StudyPlanItem> todayLessons;
  final List<StudyPlanItem> overdueLessons;

  factory StudyPlannerDashboard.fromJson(Map<String, dynamic> json) => StudyPlannerDashboard(
        hasActivePlan: json['hasActivePlan'] == true,
        title: '${json['title'] ?? ''}',
        targetMinutesPerDay: _asInt(json['targetMinutesPerDay'], 30),
        daysRemaining: _asInt(json['daysRemaining']),
        totalLessons: _asInt(json['totalLessons']),
        completedLessons: _asInt(json['completedLessons']),
        progressPercentage: _asInt(json['progressPercentage']),
        currentStreak: _asInt(json['currentStreak']),
        canReschedule: json['canReschedule'] == true,
        todayLessons: (json['todayLessons'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(StudyPlanItem.fromJson)
            .toList(),
        overdueLessons: (json['overdueLessons'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(StudyPlanItem.fromJson)
            .toList(),
      );
}

class ExamTopicSummary {
  const ExamTopicSummary({
    this.categoryId,
    required this.title,
    this.description = '',
    this.questionCount = 15,
    this.durationMinutes = 15,
    this.passingScorePercent = 80,
    this.hasPassed = false,
    this.bestScore,
    this.certificateCode,
  });

  final int? categoryId;
  final String title;
  final String description;
  final int questionCount;
  final int durationMinutes;
  final int passingScorePercent;
  final bool hasPassed;
  final double? bestScore;
  final String? certificateCode;

  factory ExamTopicSummary.fromJson(Map<String, dynamic> json) => ExamTopicSummary(
        categoryId: json['categoryId'] == null ? null : _asInt(json['categoryId']),
        title: '${json['title'] ?? ''}',
        description: '${json['description'] ?? ''}',
        questionCount: _asInt(json['questionCount'], 15),
        durationMinutes: _asInt(json['durationMinutes'], 15),
        passingScorePercent: _asInt(json['passingScorePercent'], 80),
        hasPassed: json['hasPassed'] == true,
        bestScore: (json['bestScore'] is num) ? (json['bestScore'] as num).toDouble() : null,
        certificateCode: json['certificateCode']?.toString(),
      );
}

class ExamSessionQuestion {
  const ExamSessionQuestion({
    required this.id,
    required this.question,
    required this.optionA,
    required this.optionB,
    required this.optionC,
    required this.optionD,
    this.codeSnippet,
  });

  final int id;
  final String question;
  final String optionA;
  final String optionB;
  final String optionC;
  final String optionD;
  final String? codeSnippet;

  factory ExamSessionQuestion.fromJson(Map<String, dynamic> json) => ExamSessionQuestion(
        id: _asInt(json['id']),
        question: '${json['question'] ?? ''}',
        optionA: '${json['optionA'] ?? ''}',
        optionB: '${json['optionB'] ?? ''}',
        optionC: '${json['optionC'] ?? ''}',
        optionD: '${json['optionD'] ?? ''}',
        codeSnippet: json['codeSnippet']?.toString(),
      );
}

class ExamSessionData {
  const ExamSessionData({
    this.categoryId,
    required this.examTitle,
    this.rawExamTitle = '',
    this.durationMinutes = 15,
    this.questions = const [],
  });

  final int? categoryId;
  final String examTitle;
  final String rawExamTitle;
  final int durationMinutes;
  final List<ExamSessionQuestion> questions;

  factory ExamSessionData.fromJson(Map<String, dynamic> json) => ExamSessionData(
        categoryId: json['categoryId'] == null ? null : _asInt(json['categoryId']),
        examTitle: '${json['examTitle'] ?? ''}',
        rawExamTitle: '${json['rawExamTitle'] ?? json['examTitle'] ?? ''}',
        durationMinutes: _asInt(json['durationMinutes'], 15),
        questions: (json['questions'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(ExamSessionQuestion.fromJson)
            .toList(),
      );
}

class ExamQuestionOutcome {
  const ExamQuestionOutcome({
    required this.id,
    required this.question,
    this.selectedOption = '',
    this.correctOption = '',
    this.isCorrect = false,
    this.explanation = '',
  });

  final int id;
  final String question;
  final String selectedOption;
  final String correctOption;
  final bool isCorrect;
  final String explanation;

  factory ExamQuestionOutcome.fromJson(Map<String, dynamic> json) => ExamQuestionOutcome(
        id: _asInt(json['id']),
        question: '${json['question'] ?? ''}',
        selectedOption: '${json['selectedOption'] ?? ''}',
        correctOption: '${json['correctOption'] ?? ''}',
        isCorrect: json['isCorrect'] == true,
        explanation: '${json['explanation'] ?? ''}',
      );
}

class ExamSubmitResult {
  const ExamSubmitResult({
    this.attemptId = 0,
    this.examTitle = '',
    this.totalQuestions = 0,
    this.correctAnswers = 0,
    this.scorePercentage = 0,
    this.isPassed = false,
    this.certificateCode,
    this.questionResults = const [],
  });

  final int attemptId;
  final String examTitle;
  final int totalQuestions;
  final int correctAnswers;
  final double scorePercentage;
  final bool isPassed;
  final String? certificateCode;
  final List<ExamQuestionOutcome> questionResults;

  factory ExamSubmitResult.fromJson(Map<String, dynamic> json) => ExamSubmitResult(
        attemptId: _asInt(json['attemptId']),
        examTitle: '${json['examTitle'] ?? ''}',
        totalQuestions: _asInt(json['totalQuestions']),
        correctAnswers: _asInt(json['correctAnswers']),
        scorePercentage: (json['scorePercentage'] is num) ? (json['scorePercentage'] as num).toDouble() : 0,
        isPassed: json['isPassed'] == true,
        certificateCode: json['certificateCode']?.toString(),
        questionResults: (json['questionResults'] as List<dynamic>? ?? [])
            .whereType<Map<String, dynamic>>()
            .map(ExamQuestionOutcome.fromJson)
            .toList(),
      );
}

class ApiConnectionCheckResult {
  const ApiConnectionCheckResult({
    required this.isSuccess,
    required this.elapsedMs,
    this.categoryCount = 0,
    this.errorMessage,
  });

  final bool isSuccess;
  final int elapsedMs;
  final int categoryCount;
  final String? errorMessage;
}

int _asInt(dynamic value, [int fallback = 0]) {
  if (value is int) return value;
  if (value is num) return value.toInt();
  if (value is String) return int.tryParse(value) ?? fallback;
  return fallback;
}

DateTime? _asDateTime(dynamic value) {
  if (value == null) return null;
  if (value is DateTime) return value;
  return DateTime.tryParse('$value');
}
