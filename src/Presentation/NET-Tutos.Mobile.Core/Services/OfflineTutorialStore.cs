using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using NET_Tutos.Mobile.Core.Models;

namespace NET_Tutos.Mobile.Core.Services;

/// <summary>
/// Thread-safe local JSON persistence for offline categories, tutorial summaries, and tutorial details.
/// </summary>
public sealed class OfflineTutorialStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly string _storageDirectory;
    private readonly string _categoriesFilePath;
    private readonly string _tutorialsFilePath;
    private readonly string _detailsDirectory;
    private readonly SemaphoreSlim _mutex = new(1, 1);

    public OfflineTutorialStore(string storageDirectory)
    {
        if (string.IsNullOrWhiteSpace(storageDirectory))
        {
            throw new ArgumentException("Storage directory path cannot be empty.", nameof(storageDirectory));
        }

        _storageDirectory = storageDirectory;
        _detailsDirectory = Path.Combine(_storageDirectory, "details");
        Directory.CreateDirectory(_storageDirectory);
        Directory.CreateDirectory(_detailsDirectory);

        _categoriesFilePath = Path.Combine(_storageDirectory, "categories.json");
        _tutorialsFilePath = Path.Combine(_storageDirectory, "tutorials.json");
    }

    public async Task SaveCategoriesAsync(
        IEnumerable<OfflineCategoryRecord> categories,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(categories);

        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var list = categories.ToList();
            await WriteJsonAtomicUnsafeAsync(_categoriesFilePath, list, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<List<OfflineCategoryRecord>> LoadCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await ReadJsonUnsafeAsync<List<OfflineCategoryRecord>>(_categoriesFilePath, cancellationToken)
                .ConfigureAwait(false) ?? new List<OfflineCategoryRecord>();
        }
        finally
        {
            _mutex.Release();
        }
    }

    public Task SaveTutorialsAsync(
        IEnumerable<OfflineTutorialSummaryRecord> tutorials,
        CancellationToken cancellationToken = default)
        => SaveTutorialsAsync(tutorials, mergeWithExisting: false, cancellationToken);

    public async Task SaveTutorialsAsync(
        IEnumerable<OfflineTutorialSummaryRecord> tutorials,
        bool mergeWithExisting,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tutorials);

        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var incoming = tutorials.ToList();
            var categories = await ReadJsonUnsafeAsync<List<OfflineCategoryRecord>>(_categoriesFilePath, cancellationToken)
                .ConfigureAwait(false) ?? new List<OfflineCategoryRecord>();
            var categorySlugById = categories
                .Where(c => !string.IsNullOrWhiteSpace(c.Slug))
                .GroupBy(c => c.Id)
                .ToDictionary(g => g.Key, g => g.First().Slug);

            foreach (var tutorial in incoming)
            {
                if (string.IsNullOrWhiteSpace(tutorial.CategorySlug) &&
                    categorySlugById.TryGetValue(tutorial.CategoryId, out var slug))
                {
                    tutorial.CategorySlug = slug;
                }
            }

            List<OfflineTutorialSummaryRecord> toPersist;
            if (mergeWithExisting)
            {
                var existing = await ReadJsonUnsafeAsync<List<OfflineTutorialSummaryRecord>>(_tutorialsFilePath, cancellationToken)
                    .ConfigureAwait(false) ?? new List<OfflineTutorialSummaryRecord>();
                var byKey = new Dictionary<string, OfflineTutorialSummaryRecord>(StringComparer.OrdinalIgnoreCase);

                foreach (var item in existing)
                {
                    byKey[BuildTutorialKey(item)] = item;
                }

                foreach (var item in incoming)
                {
                    byKey[BuildTutorialKey(item)] = item;
                }

                toPersist = byKey.Values
                    .OrderBy(t => t.OrderIndex)
                    .ThenBy(t => t.Id)
                    .ToList();
            }
            else
            {
                toPersist = incoming;
            }

            await WriteJsonAtomicUnsafeAsync(_tutorialsFilePath, toPersist, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<List<OfflineTutorialSummaryRecord>> LoadTutorialsAsync(
        string? category = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var tutorials = await ReadJsonUnsafeAsync<List<OfflineTutorialSummaryRecord>>(_tutorialsFilePath, cancellationToken)
                .ConfigureAwait(false) ?? new List<OfflineTutorialSummaryRecord>();

            if (!string.IsNullOrWhiteSpace(category))
            {
                var normalizedCategory = category.Trim();
                var categories = await ReadJsonUnsafeAsync<List<OfflineCategoryRecord>>(_categoriesFilePath, cancellationToken)
                    .ConfigureAwait(false) ?? new List<OfflineCategoryRecord>();

                var matchingCategoryIds = categories
                    .Where(c =>
                        string.Equals(c.Slug, normalizedCategory, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(c.Name, normalizedCategory, StringComparison.OrdinalIgnoreCase))
                    .Select(c => c.Id)
                    .ToHashSet();

                tutorials = tutorials
                    .Where(t =>
                        string.Equals(t.CategorySlug, normalizedCategory, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(t.CategoryName, normalizedCategory, StringComparison.OrdinalIgnoreCase) ||
                        matchingCategoryIds.Contains(t.CategoryId))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();
                tutorials = tutorials
                    .Where(t =>
                        (t.Title?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (t.Summary?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (t.CategoryName?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();
            }

            return tutorials
                .OrderBy(t => t.OrderIndex)
                .ThenBy(t => t.Id)
                .ToList();
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task SaveTutorialDetailAsync(
        OfflineTutorialDetailRecord detail,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(detail);

        if (string.IsNullOrWhiteSpace(detail.Slug))
        {
            throw new ArgumentException("Tutorial detail slug cannot be empty.", nameof(detail));
        }

        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var detailPath = ResolveDetailFilePath(detail.Slug);
            await WriteJsonAtomicUnsafeAsync(detailPath, detail, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<OfflineTutorialDetailRecord?> LoadTutorialDetailAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        await _mutex.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var detailPath = ResolveDetailFilePath(slug);
            return await ReadJsonUnsafeAsync<OfflineTutorialDetailRecord>(detailPath, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            _mutex.Release();
        }
    }

    private string ResolveDetailFilePath(string slug)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        var invalidChars = Path.GetInvalidFileNameChars().ToHashSet();
        var builder = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            builder.Append(invalidChars.Contains(ch) || ch is '/' or '\\' or '.' ? '_' : ch);
        }

        var safePrefix = builder.ToString();
        if (safePrefix.Length > 64)
        {
            safePrefix = safePrefix[..64];
        }

        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        var hashSuffix = Convert.ToHexString(hashBytes[..6]).ToLowerInvariant();

        Directory.CreateDirectory(_detailsDirectory);
        return Path.Combine(_detailsDirectory, $"{safePrefix}_{hashSuffix}.json");
    }

    private static string BuildTutorialKey(OfflineTutorialSummaryRecord tutorial)
        => tutorial.Id > 0 ? $"id:{tutorial.Id}" : $"slug:{tutorial.Slug.Trim().ToLowerInvariant()}";

    private static async Task<T?> ReadJsonUnsafeAsync<T>(string path, CancellationToken cancellationToken) where T : class
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            var json = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null;
        }
    }

    private static async Task WriteJsonAtomicUnsafeAsync<T>(string path, T value, CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var tempPath = $"{path}.{Guid.NewGuid():N}.tmp";
        var json = JsonSerializer.Serialize(value, JsonOptions);
        try
        {
            await File.WriteAllTextAsync(tempPath, json, cancellationToken).ConfigureAwait(false);
            File.Move(tempPath, path, overwrite: true);
        }
        catch
        {
            TryDeleteFile(tempPath);
            throw;
        }
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Ignore cleanup errors for transient temp files.
        }
    }
}
