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
}
