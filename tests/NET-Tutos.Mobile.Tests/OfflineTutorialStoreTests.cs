using FluentAssertions;
using NET_Tutos.Mobile.Core.Models;
using NET_Tutos.Mobile.Core.Services;
using Xunit;

namespace NET_Tutos.Mobile.Tests;

public sealed class OfflineTutorialStoreTests : IDisposable
{
    private readonly string _tempDir;

    public OfflineTutorialStoreTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"nettutos_offline_tutorials_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task SaveAndLoadCategoriesAsync_RoundTripsData()
    {
        var store = new OfflineTutorialStore(_tempDir);
        var categories = new List<OfflineCategoryRecord>
        {
            new() { Id = 1, Name = "C# Fundamentals", Slug = "csharp-co-ban", Description = "Core C#", TutorialCount = 12 },
            new() { Id = 2, Name = "EF Core", Slug = "entity-framework-core", Description = "ORM & DB", TutorialCount = 8 }
        };

        await store.SaveCategoriesAsync(categories);
        var loaded = await store.LoadCategoriesAsync();

        loaded.Should().HaveCount(2);
        loaded.Select(c => c.Slug).Should().Equal("csharp-co-ban", "entity-framework-core");
        loaded[0].TutorialCount.Should().Be(12);
    }

    [Fact]
    public async Task SaveAndLoadTutorialsAsync_FiltersByCategorySlugNameAndSearch()
    {
        var store = new OfflineTutorialStore(_tempDir);
        await store.SaveCategoriesAsync(
        [
            new OfflineCategoryRecord { Id = 1, Name = "1. C# Core", Slug = "csharp-co-ban" },
            new OfflineCategoryRecord { Id = 2, Name = "2. EF Core", Slug = "entity-framework-core" }
        ]);

        await store.SaveTutorialsAsync(
        [
            new OfflineTutorialSummaryRecord
            {
                Id = 10,
                Title = "Async and Await Internals",
                Slug = "async-await",
                Summary = "Non-blocking I/O state machine",
                CategoryId = 1,
                CategoryName = "1. C# Core",
                OrderIndex = 2
            },
            new OfflineTutorialSummaryRecord
            {
                Id = 11,
                Title = "EF Core Migrations",
                Slug = "ef-migrations",
                Summary = "Schema versioning workflow",
                CategoryId = 2,
                CategoryName = "2. EF Core",
                OrderIndex = 1
            },
            new OfflineTutorialSummaryRecord
            {
                Id = 12,
                Title = "LINQ Expressions",
                Slug = "linq-expressions",
                Summary = "Deferred execution with Where and Select",
                CategoryId = 1,
                CategoryName = "1. C# Core",
                OrderIndex = 3
            }
        ]);

        var all = await store.LoadTutorialsAsync();
        all.Select(t => t.Id).Should().Equal(11, 10, 12);

        var bySlug = await store.LoadTutorialsAsync(category: "csharp-co-ban");
        bySlug.Select(t => t.Id).Should().Equal(10, 12);

        var byName = await store.LoadTutorialsAsync(category: "2. EF Core");
        byName.Select(t => t.Id).Should().Equal(11);

        var bySearch = await store.LoadTutorialsAsync(search: "deferred");
        bySearch.Select(t => t.Id).Should().Equal(12);

        var combined = await store.LoadTutorialsAsync(category: "csharp-co-ban", search: "async");
        combined.Select(t => t.Id).Should().Equal(10);
    }

    [Fact]
    public async Task SaveTutorialsAsync_MergeWithExisting_UpsertsWithoutDroppingOtherRecords()
    {
        var store = new OfflineTutorialStore(_tempDir);

        await store.SaveTutorialsAsync(
        [
            new OfflineTutorialSummaryRecord { Id = 1, Title = "Lesson 1", Slug = "lesson-1", OrderIndex = 1 },
            new OfflineTutorialSummaryRecord { Id = 2, Title = "Lesson 2", Slug = "lesson-2", OrderIndex = 2 }
        ]);

        await store.SaveTutorialsAsync(
        [
            new OfflineTutorialSummaryRecord { Id = 2, Title = "Lesson 2 Updated", Slug = "lesson-2", OrderIndex = 2 },
            new OfflineTutorialSummaryRecord { Id = 3, Title = "Lesson 3", Slug = "lesson-3", OrderIndex = 3 }
        ], mergeWithExisting: true);

        var loaded = await store.LoadTutorialsAsync();
        loaded.Select(t => t.Id).Should().Equal(1, 2, 3);
        loaded.Single(t => t.Id == 2).Title.Should().Be("Lesson 2 Updated");
    }

    [Fact]
    public async Task SaveAndLoadTutorialDetailAsync_PersistsQuizzesAndNavigation()
    {
        var store = new OfflineTutorialStore(_tempDir);
        var createdAt = new DateTime(2026, 5, 1, 10, 30, 0, DateTimeKind.Utc);
        var detail = new OfflineTutorialDetailRecord
        {
            Id = 7,
            Slug = "async-await-in-dotnet",
            Title = "Async/Await in .NET",
            Summary = "Deep dive into Task state machines",
            ContentMarkdown = "# Async\nUse `await` carefully.",
            EstimatedReadingMinutes = 12,
            Difficulty = "Intermediate",
            CategoryId = 2,
            CategoryName = "OOP & Advanced C#",
            CategorySlug = "oop-csharp-nang-cao",
            IsCompleted = true,
            CreatedAt = createdAt,
            Quizzes =
            [
                new OfflineQuizQuestionRecord
                {
                    Id = 101,
                    QuestionText = "Which type avoids deadlock?",
                    OptionA = "ConfigureAwait(false)",
                    OptionB = ".Result",
                    OptionC = ".Wait()",
                    OptionD = "Thread.Sleep",
                    CorrectOption = "A",
                    Explanation = "Avoid blocking synchronization contexts."
                }
            ],
            PreviousTutorial = new OfflineTutorialSummaryRecord { Id = 6, Slug = "linq", Title = "LINQ" },
            NextTutorial = new OfflineTutorialSummaryRecord { Id = 8, Slug = "ef-core", Title = "EF Core" }
        };

        await store.SaveTutorialDetailAsync(detail);
        var loaded = await store.LoadTutorialDetailAsync("ASYNC-AWAIT-IN-DOTNET");

        loaded.Should().NotBeNull();
        loaded!.Title.Should().Be("Async/Await in .NET");
        loaded.IsCompleted.Should().BeTrue();
        loaded.CreatedAt.Should().Be(createdAt);
        loaded.Quizzes.Should().ContainSingle(q => q.CorrectOption == "A");
        loaded.PreviousTutorial!.Slug.Should().Be("linq");
        loaded.NextTutorial!.Slug.Should().Be("ef-core");
    }

    [Fact]
    public async Task LoadMethods_HandleMissingAndCorruptedFilesGracefully()
    {
        var store = new OfflineTutorialStore(_tempDir);

        (await store.LoadCategoriesAsync()).Should().BeEmpty();
        (await store.LoadTutorialsAsync()).Should().BeEmpty();
        (await store.LoadTutorialDetailAsync("does-not-exist")).Should().BeNull();
        (await store.LoadTutorialDetailAsync("   ")).Should().BeNull();

        await File.WriteAllTextAsync(Path.Combine(_tempDir, "categories.json"), "{ invalid json");
        await File.WriteAllTextAsync(Path.Combine(_tempDir, "tutorials.json"), "not-an-array");

        var detailsDir = Path.Combine(_tempDir, "details");
        Directory.CreateDirectory(detailsDir);
        await store.SaveTutorialDetailAsync(new OfflineTutorialDetailRecord { Id = 1, Slug = "corrupted-lesson", Title = "Valid" });
        var detailFile = Directory.GetFiles(detailsDir, "*.json").Single();
        await File.WriteAllTextAsync(detailFile, "{ broken");

        (await store.LoadCategoriesAsync()).Should().BeEmpty();
        (await store.LoadTutorialsAsync()).Should().BeEmpty();
        (await store.LoadTutorialDetailAsync("corrupted-lesson")).Should().BeNull();
    }

    [Fact]
    public async Task AtomicOverwrite_ReplacesPreviousContentAndLeavesNoTempFiles()
    {
        var store = new OfflineTutorialStore(_tempDir);

        await store.SaveCategoriesAsync([new OfflineCategoryRecord { Id = 1, Name = "Old Cat", Slug = "old" }]);
        await store.SaveCategoriesAsync([new OfflineCategoryRecord { Id = 2, Name = "New Cat", Slug = "new" }]);

        await store.SaveTutorialsAsync(
        [
            new OfflineTutorialSummaryRecord { Id = 1, Title = "Old Tutorial", Slug = "old-tut" },
            new OfflineTutorialSummaryRecord { Id = 2, Title = "Removed Tutorial", Slug = "removed-tut" }
        ]);
        await store.SaveTutorialsAsync(
        [
            new OfflineTutorialSummaryRecord { Id = 3, Title = "Replacement Tutorial", Slug = "new-tut" }
        ]);

        await store.SaveTutorialDetailAsync(new OfflineTutorialDetailRecord { Id = 3, Slug = "new-tut", Title = "Draft v1" });
        await store.SaveTutorialDetailAsync(new OfflineTutorialDetailRecord { Id = 3, Slug = "new-tut", Title = "Final v2" });

        (await store.LoadCategoriesAsync()).Should().ContainSingle(c => c.Slug == "new");
        (await store.LoadTutorialsAsync()).Should().ContainSingle(t => t.Slug == "new-tut");
        (await store.LoadTutorialDetailAsync("new-tut"))!.Title.Should().Be("Final v2");

        Directory.GetFiles(_tempDir, "*.tmp", SearchOption.AllDirectories).Should().BeEmpty();
    }
}
