using FluentAssertions;
using NET_Tutos.Mobile.Core.Models;
using NET_Tutos.Mobile.Core.Services;
using Xunit;

namespace NET_Tutos.Mobile.Tests;

public class OfflineOutboxSafetyTests
{
    [Fact]
    public async Task FlushPendingReviewsAsync_DoesNotWipeOutboxWhenServerReturnsEmptyAcks()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"nettutos_outbox_test_{Guid.NewGuid():N}");
        try
        {
            var store = new OfflineFlashcardStore(tempDir);
            await store.EnqueueOfflineReviewAsync(flashcardId: 1, rating: 4);

            var beforePending = await store.GetPendingReviewsAsync();
            beforePending.Should().ContainSingle();
            var expectedId = beforePending[0].ClientReviewId;

            var result = await store.FlushPendingReviewsAsync(
                (_, _) => Task.FromResult<BatchFlashcardReviewResponse?>(new BatchFlashcardReviewResponse
                {
                    IsSuccess = true,
                    ProcessedCount = 0,
                    Results = []
                }),
                "en");

            result.RemainingCount.Should().Be(1);
            var pending = await store.GetPendingReviewsAsync();
            pending.Should().ContainSingle(r => r.ClientReviewId == expectedId);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
