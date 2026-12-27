using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.ViewModels;
using NET_Tutos.Services;
using Xunit;

namespace NET_Tutos.UnitTests;

public class AiTutorOfflineFallbackTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"aitutor_fallback_{Guid.NewGuid():N}")
            .Options;
        return new AppDbContext(options);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_SpanVsMemory_ReturnsTechnicalComparisonNotGreeting(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "Compare Span<T> vs Memory<T> in C# 14 with a concise example."
                : "So sánh Span<T> và Memory<T> trong C# 14 kèm ví dụ ngắn."
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("ref struct", res.ResponseMarkdown);
        Assert.Contains("ReadOnlySpan<char>", res.ResponseMarkdown);
        Assert.Contains("ReadOnlyMemory<char>", res.ResponseMarkdown);
        Assert.DoesNotContain("I am **Atus**, your interactive", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_EfCoreNPlusOne_ReturnsDetectionAndFixes(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "How do I detect and fix EF Core N+1 query issues?"
                : "Cách phát hiện và sửa triệt để lỗi truy vấn N+1 trong EF Core?"
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("AsNoTracking", res.ResponseMarkdown);
        Assert.Contains("Include", res.ResponseMarkdown);
        Assert.Contains("Select", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_AsyncDeadlock_ExplainsSynchronizationContext(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "Explain what causes async/await deadlock in .NET."
                : "Giải thích nguyên nhân gây async/await deadlock trong .NET."
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("SynchronizationContext", res.ResponseMarkdown);
        Assert.Contains("ConfigureAwait(false)", res.ResponseMarkdown);
    }

    [Fact]
    public async Task ChatAsync_ValueVsReferenceType_ExplainsBoxing()
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = "Explain value type vs reference type and boxing"
        }, isEnglish: true);

        Assert.True(res.Success);
        Assert.Contains("Boxing", res.ResponseMarkdown);
        Assert.Contains("Value Types", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_MiddlewareOrder_DoesNotCollideWithDi(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "Explain ASP.NET Core middleware order for UseAuthentication and UseAuthorization"
                : "Thứ tự middleware UseAuthentication và UseAuthorization trong ASP.NET Core"
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("UseAuthentication", res.ResponseMarkdown);
        Assert.Contains("UseAuthorization", res.ResponseMarkdown);
        Assert.DoesNotContain("Captive Dependency", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_Channels_ExplainsBackpressure(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "How does System.Threading.Channels handle backpressure?"
                : "Cách dùng Channel CreateBounded để xử lý backpressure?"
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("CreateBounded", res.ResponseMarkdown);
        Assert.Contains("FullMode", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_OutboxAndIdempotency_DoesNotCollideWithDi(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "Explain the transactional outbox pattern and idempotent consumers"
                : "Giải thích Outbox Pattern và consumer idempotent trong microservices"
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("OutboxMessage", res.ResponseMarkdown);
        Assert.DoesNotContain("Captive Dependency", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_PostgresIndexes_ExplainsBTreeGinAndHnsw(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "When to use PostgreSQL B-Tree, GIN, and pgvector HNSW indexes?"
                : "Khi nào nên dùng index PostgreSQL, HNSW pgvector và EXPLAIN ANALYZE?"
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("HNSW", res.ResponseMarkdown);
        Assert.Contains("EXPLAIN (ANALYZE, BUFFERS)", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_MinimalApisAndTypedResults_ReturnsGuidance(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "Why prefer TypedResults in ASP.NET Core Minimal APIs?"
                : "Vì sao nên dùng TypedResults trong Minimal APIs?"
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("TypedResults", res.ResponseMarkdown);
        Assert.Contains("Results<Ok<ItemDto>, NotFound>", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_CancellationToken_ExplainsLinkedSources(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "Best practices for CancellationToken in ASP.NET Core"
                : "Cách dùng CancellationToken đúng chuẩn trong ASP.NET Core"
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("CreateLinkedTokenSource", res.ResponseMarkdown);
        Assert.Contains("OperationCanceledException", res.ResponseMarkdown);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatAsync_RedisCachingAndStampede_DoesNotCollideWithDi(bool isEnglish)
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db);

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = isEnglish
                ? "How to prevent Redis cache stampede in hybrid L1/L2 caching?"
                : "Cách chống cache stampede với Redis L1/L2?"
        }, isEnglish);

        Assert.True(res.Success);
        Assert.Contains("SemaphoreSlim", res.ResponseMarkdown);
        Assert.Contains("allkeys-lru", res.ResponseMarkdown);
        Assert.DoesNotContain("Captive Dependency", res.ResponseMarkdown);
    }

    [Fact]
    public async Task ChatAsync_LinqWithSemanticSearch_AppendsRagCitations()
    {
        await using var db = CreateInMemoryContext();
        var service = new AiTutorService(db, semanticSearch: new StubSemanticSearch());

        var res = await service.ChatAsync(new AiTutorChatRequest
        {
            Message = "Explain LINQ deferred execution"
        }, isEnglish: true);

        Assert.Equal("OfflineEngine+RAG", res.ModelUsed);
        Assert.Contains("Related Lessons", res.ResponseMarkdown);
        Assert.Contains("LINQ Mastery", res.ResponseMarkdown);
    }

    private sealed class StubSemanticSearch : ISemanticCurriculumSearchService
    {
        public Task<SemanticSearchResponse> SearchAsync(string query, bool isEnglish, int topK = 5, CancellationToken cancellationToken = default) =>
            Task.FromResult(new SemanticSearchResponse
            {
                Query = query,
                Language = isEnglish ? "en" : "vi",
                Hits =
                [
                    new SemanticSearchHit
                    {
                        Title = "LINQ Mastery",
                        Summary = "Deferred vs immediate execution",
                        Slug = "linq-mastery",
                        Score = 0.95
                    }
                ]
            });

        public Task<string> BuildRagContextAsync(string query, bool isEnglish, int topK = 3, CancellationToken cancellationToken = default) => Task.FromResult(string.Empty);
        public Task<UnifiedKnowledgeSearchResponse> SearchKnowledgeBaseAsync(string query, bool isEnglish, int topK = 5, CancellationToken cancellationToken = default) => Task.FromResult(new UnifiedKnowledgeSearchResponse());
        public Task<string> BuildUnifiedRagContextAsync(string query, bool isEnglish, int topK = 4, CancellationToken cancellationToken = default) => Task.FromResult(string.Empty);
        public Task<int> GetIndexedKnowledgeCountAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
        public Task<EmbeddingSyncResult> SyncKnowledgeEmbeddingsAsync(bool forceRebuild = false, CancellationToken cancellationToken = default) => Task.FromResult(new EmbeddingSyncResult());
        public Task<EmbeddingStatusResponse> GetEmbeddingStatusAsync(CancellationToken cancellationToken = default) => Task.FromResult(new EmbeddingStatusResponse());
    }
}
