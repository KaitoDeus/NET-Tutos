using Microsoft.EntityFrameworkCore;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

/// <summary>
/// Idempotently expands the coding challenge bank (+5 challenges / +20 test cases),
/// quiz bank (+15 questions), and interview flashcard deck (+10 cards) across both
/// fresh and existing databases.
/// </summary>
public static class PracticeBankExpansionSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedExtraCodingChallengesAsync(context);
        await SeedExtraQuizQuestionsAsync(context);
        await SeedExtraFlashcardsAsync(context);
    }

    private static async Task SeedExtraCodingChallengesAsync(AppDbContext context)
    {
        var catCsharp = await context.Categories.FirstOrDefaultAsync(c => c.Slug == "csharp-co-ban");
        var catOop = await context.Categories.FirstOrDefaultAsync(c => c.Slug == "oop-csharp-nang-cao");
        var catDsa = await context.Categories.FirstOrDefaultAsync(c => c.Slug == "csharp-dsa-leetcode") ?? catOop;

        var extras = new List<CodingChallenge>
        {
            new()
            {
                Title = "6. Two Sum (Tìm cặp chỉ số có tổng bằng Target)",
                Slug = "two-sum-chi-so",
                ShortDescription = "Dùng Dictionary O(n) tìm hai chỉ số i < j sao cho nums[i] + nums[j] == target.",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `TwoSum(int[] nums, int target)` trả về cặp chỉ số `i, j` (dạng `int[]`, với `i < j`) sao cho `nums[i] + nums[j] == target`. Trả về `[-1, -1]` nếu không tìm thấy.

#### Ví dụ / Example:
- Input: `[2, 7, 11, 15], 9`
- Output: `0, 1`",
                InitialCode = @"using System.Collections.Generic;

public class Solution
{
    public static int[] TwoSum(int[] nums, int target)
    {
        // Return indices [i, j] in O(n) using Dictionary
        return [-1, -1];
    }
}",
                SolutionCode = @"using System.Collections.Generic;

public class Solution
{
    public static int[] TwoSum(int[] nums, int target)
    {
        var seen = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            int need = target - nums[i];
            if (seen.TryGetValue(need, out int j))
            {
                return [j, i];
            }
            seen[nums[i]] = i;
        }
        return [-1, -1];
    }
}",
                Difficulty = DifficultyLevel.Intermediate,
                CategoryId = catDsa?.Id,
                XpReward = 60,
                OrderIndex = 6,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "[2, 7, 11, 15], 9", ExpectedOutput = "0, 1", IsHidden = false, Explanation = "2 + 7 = 9" },
                    new() { InputParameters = "[3, 2, 4], 6", ExpectedOutput = "1, 2", IsHidden = false, Explanation = "2 + 4 = 6" },
                    new() { InputParameters = "[3, 3], 6", ExpectedOutput = "0, 1", IsHidden = true },
                    new() { InputParameters = "[1, 5, 9], 20", ExpectedOutput = "-1, -1", IsHidden = true }
                }
            },
            new()
            {
                Title = "7. Kiểm tra chuỗi Palindrome (Bỏ qua ký tự đặc biệt)",
                Slug = "kiem-tra-chuoi-palindrome",
                ShortDescription = "Áp dụng kỹ thuật Two Pointers kiểm tra chuỗi đối xứng không phân biệt hoa thường.",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `IsPalindrome(string s)` trả về `True` nếu chuỗi chỉ xét chữ và số (`char.IsLetterOrDigit`) đọc xuôi ngược giống nhau (không phân biệt hoa/thường).

#### Ví dụ / Example:
- Input: `""A man, a plan, a canal: Panama""`
- Output: `True`",
                InitialCode = @"public class Solution
{
    public static bool IsPalindrome(string s)
    {
        // Use two pointers
        return false;
    }
}",
                SolutionCode = @"public class Solution
{
    public static bool IsPalindrome(string s)
    {
        int left = 0, right = s.Length - 1;
        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(s[left])) left++;
            while (left < right && !char.IsLetterOrDigit(s[right])) right--;
            if (char.ToLowerInvariant(s[left]) != char.ToLowerInvariant(s[right]))
                return false;
            left++;
            right--;
        }
        return true;
    }
}",
                Difficulty = DifficultyLevel.Beginner,
                CategoryId = catDsa?.Id,
                XpReward = 45,
                OrderIndex = 7,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "\"A man, a plan, a canal: Panama\"", ExpectedOutput = "True", IsHidden = false },
                    new() { InputParameters = "\"race a car\"", ExpectedOutput = "False", IsHidden = false },
                    new() { InputParameters = "\" \"", ExpectedOutput = "True", IsHidden = true },
                    new() { InputParameters = "\"No 'x' in Nixon\"", ExpectedOutput = "True", IsHidden = true }
                }
            },
            new()
            {
                Title = "8. Đếm số lần xuất hiện từ khóa (Case-Insensitive)",
                Slug = "dem-tan-suat-tu-dictionary",
                ShortDescription = "Tách từ và đếm tần suất bằng StringComparison.OrdinalIgnoreCase.",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `CountWord(string text, string target)` đếm số lần từ `target` xuất hiện nguyên vẹn trong `text` (tách bởi dấu cách, không phân biệt hoa/thường).

#### Ví dụ / Example:
- Input: `""dotNet core and DOTNET 10"", ""dotnet""`
- Output: `2`",
                InitialCode = @"using System;

public class Solution
{
    public static int CountWord(string text, string target)
    {
        return 0;
    }
}",
                SolutionCode = @"using System;

public class Solution
{
    public static int CountWord(string text, string target)
    {
        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(target)) return 0;
        var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int count = 0;
        foreach (var part in parts)
        {
            if (string.Equals(part, target, StringComparison.OrdinalIgnoreCase)) count++;
        }
        return count;
    }
}",
                Difficulty = DifficultyLevel.Beginner,
                CategoryId = catCsharp?.Id,
                XpReward = 40,
                OrderIndex = 8,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "\"dotNet core and DOTNET 10\", \"dotnet\"", ExpectedOutput = "2", IsHidden = false },
                    new() { InputParameters = "\"hello world\", \"csharp\"", ExpectedOutput = "0", IsHidden = false },
                    new() { InputParameters = "\"C# c# C#\", \"c#\"", ExpectedOutput = "3", IsHidden = true },
                    new() { InputParameters = "\"\", \"test\"", ExpectedOutput = "0", IsHidden = true }
                }
            },
            new()
            {
                Title = "9. Tìm phần tử lớn thứ hai phân biệt",
                Slug = "tim-phan-tu-lon-thu-hai",
                ShortDescription = "Duyệt mảng một lần O(n) không cần Sort để tìm giá trị lớn thứ hai khác giá trị lớn nhất.",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `SecondLargest(int[] nums)` trả về số nguyên lớn thứ hai (phân biệt với số lớn nhất). Nếu không tồn tại (ít hơn 2 giá trị phân biệt), trả về `-1`.

#### Ví dụ / Example:
- Input: `[10, 5, 20, 20, 8]`
- Output: `10`",
                InitialCode = @"public class Solution
{
    public static int SecondLargest(int[] nums)
    {
        return -1;
    }
}",
                SolutionCode = @"public class Solution
{
    public static int SecondLargest(int[] nums)
    {
        int? first = null;
        int? second = null;
        foreach (int n in nums)
        {
            if (first == null || n > first)
            {
                if (first != n) second = first;
                first = n;
            }
            else if (n != first && (second == null || n > second))
            {
                second = n;
            }
        }
        return second ?? -1;
    }
}",
                Difficulty = DifficultyLevel.Intermediate,
                CategoryId = catOop?.Id,
                XpReward = 50,
                OrderIndex = 9,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "[10, 5, 20, 20, 8]", ExpectedOutput = "10", IsHidden = false },
                    new() { InputParameters = "[5, 5, 5]", ExpectedOutput = "-1", IsHidden = false },
                    new() { InputParameters = "[1, 2]", ExpectedOutput = "1", IsHidden = true },
                    new() { InputParameters = "[-10, -3, -5]", ExpectedOutput = "-5", IsHidden = true }
                }
            },
            new()
            {
                Title = "10. Kiểm tra dấu ngoặc hợp lệ (Stack)",
                Slug = "valid-parentheses-stack",
                ShortDescription = "Sử dụng Stack<char> giải bài toán LeetCode Valid Parentheses kinh điển trong O(n).",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `IsValidBrackets(string s)` kiểm tra chuỗi chứa `(`, `)`, `[`, `]`, `<`, `>` có đóng mở đúng thứ tự hay không.

#### Ví dụ / Example:
- Input: `""([])<>""`
- Output: `True`",
                InitialCode = @"using System.Collections.Generic;

public class Solution
{
    public static bool IsValidBrackets(string s)
    {
        return false;
    }
}",
                SolutionCode = @"using System.Collections.Generic;

public class Solution
{
    public static bool IsValidBrackets(string s)
    {
        var stack = new Stack<char>();
        foreach (char c in s)
        {
            if (c == '(' || c == '[' || c == '<')
            {
                stack.Push(c);
            }
            else
            {
                if (stack.Count == 0) return false;
                char top = stack.Pop();
                bool match = (c == ')' && top == '(') ||
                             (c == ']' && top == '[') ||
                             (c == '>' && top == '<');
                if (!match) return false;
            }
        }
        return stack.Count == 0;
    }
}",
                Difficulty = DifficultyLevel.Intermediate,
                CategoryId = catDsa?.Id,
                XpReward = 55,
                OrderIndex = 10,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "\"([])<>\"", ExpectedOutput = "True", IsHidden = false },
                    new() { InputParameters = "\"(]\"", ExpectedOutput = "False", IsHidden = false },
                    new() { InputParameters = "\"([)]\"", ExpectedOutput = "False", IsHidden = true },
                    new() { InputParameters = "\"((()))\"", ExpectedOutput = "True", IsHidden = true }
                }
            },
            new()
            {
                Title = "11. Tính tổng CSV zero-allocation với ReadOnlySpan<char>",
                Slug = "span-csv-sum-zero-alloc",
                ShortDescription = "Dùng ReadOnlySpan<char> tách chuỗi số nguyên không cấp phát mảng Split() và bỏ qua khoảng trắng/mục rỗng.",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `SumCsvSpan(string csv)` sử dụng `ReadOnlySpan<char>` (tránh `string.Split`) để tính tổng các số nguyên phân tách bởi dấu phẩy. Bỏ qua phần tử rỗng hoặc khoảng trắng thừa.

#### Ví dụ / Example:
- Input: `""10, 20, , -5, 15""`
- Output: `40`",
                InitialCode = @"using System;

public class Solution
{
    public static int SumCsvSpan(string csv)
    {
        // Parse with ReadOnlySpan<char> without allocating string[]
        return 0;
    }
}",
                SolutionCode = @"using System;

public class Solution
{
    public static int SumCsvSpan(string csv)
    {
        ReadOnlySpan<char> span = csv.AsSpan();
        int sum = 0;

        while (!span.IsEmpty)
        {
            int comma = span.IndexOf(',');
            ReadOnlySpan<char> token = comma >= 0 ? span[..comma] : span;
            token = token.Trim();

            if (!token.IsEmpty && int.TryParse(token, out int val))
            {
                sum += val;
            }

            if (comma < 0) break;
            span = span[(comma + 1)..];
        }

        return sum;
    }
}",
                Difficulty = DifficultyLevel.Advanced,
                CategoryId = catOop?.Id,
                XpReward = 80,
                OrderIndex = 11,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "\"10, 20, , -5, 15\"", ExpectedOutput = "40", IsHidden = false },
                    new() { InputParameters = "\"1,2,3,4\"", ExpectedOutput = "10", IsHidden = false },
                    new() { InputParameters = "\"   \"", ExpectedOutput = "0", IsHidden = true },
                    new() { InputParameters = "\"-100, 250, 50\"", ExpectedOutput = "200", IsHidden = true }
                }
            },
            new()
            {
                Title = "12. Bounded Channel Backpressure Batcher (System.Threading.Channels)",
                Slug = "channel-bounded-backpressure-sum",
                ShortDescription = "Mô phỏng producer-consumer có giới hạn bằng Channel.CreateBounded với TryWrite/TryRead để đếm tổng các phần tử được chấp nhận.",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `AcceptAndDrainSum(int[] items, int capacity)` dùng `Channel.CreateBounded<int>` (mode `DropWrite`) nạp lần lượt các phần tử trong `items` qua `TryWrite`, đóng writer rồi đọc toàn bộ phần tử qua `TryRead` và trả về tổng của chúng.

#### Ví dụ / Example:
- Input: `[10, 20, 30, 40], 2`
- Output: `30`",
                InitialCode = @"using System.Threading.Channels;

public class Solution
{
    public static int AcceptAndDrainSum(int[] items, int capacity)
    {
        return 0;
    }
}",
                SolutionCode = @"using System.Threading.Channels;

public class Solution
{
    public static int AcceptAndDrainSum(int[] items, int capacity)
    {
        var channel = Channel.CreateBounded<int>(new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.DropWrite,
            SingleWriter = true,
            SingleReader = true
        });

        foreach (int item in items)
        {
            channel.Writer.TryWrite(item);
        }

        channel.Writer.Complete();

        int sum = 0;
        while (channel.Reader.TryRead(out int value))
        {
            sum += value;
        }

        return sum;
    }
}",
                Difficulty = DifficultyLevel.Advanced,
                CategoryId = catOop?.Id,
                XpReward = 90,
                OrderIndex = 12,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "[10, 20, 30, 40], 2", ExpectedOutput = "30", IsHidden = false },
                    new() { InputParameters = "[5, 5, 5], 5", ExpectedOutput = "15", IsHidden = false },
                    new() { InputParameters = "[7, 8, 9], 1", ExpectedOutput = "7", IsHidden = true },
                    new() { InputParameters = "[], 3", ExpectedOutput = "0", IsHidden = true }
                }
            },
            new()
            {
                Title = "13. Mô phỏng LRU Cache O(1) (Dictionary + LinkedList)",
                Slug = "lru-cache-o1-eviction",
                ShortDescription = "Đọc chuỗi khóa truy cập trên LRU Cache dung lượng cố định và trả về thứ tự khóa còn lại từ mới nhất đến cũ nhất.",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `SimulateLru(string[] accesses, int capacity)` mô phỏng bộ đệm LRU với `Dictionary<string, LinkedListNode<string>>` + `LinkedList<string>`. Trả về mảng các khóa còn lại theo thứ tự từ MRU (mới nhất) đến LRU (cũ nhất).

#### Ví dụ / Example:
- Input: `[""A"", ""B"", ""A"", ""C""], 2`
- Output: `C, A`",
                InitialCode = @"using System.Collections.Generic;

public class Solution
{
    public static string[] SimulateLru(string[] accesses, int capacity)
    {
        return [];
    }
}",
                SolutionCode = @"using System.Collections.Generic;

public class Solution
{
    public static string[] SimulateLru(string[] accesses, int capacity)
    {
        if (capacity <= 0) return [];

        var list = new LinkedList<string>();
        var map = new Dictionary<string, LinkedListNode<string>>();

        foreach (string key in accesses)
        {
            if (map.TryGetValue(key, out var existing))
            {
                list.Remove(existing);
                list.AddFirst(existing);
            }
            else
            {
                if (map.Count >= capacity && list.Last is not null)
                {
                    map.Remove(list.Last.Value);
                    list.RemoveLast();
                }

                var node = list.AddFirst(key);
                map[key] = node;
            }
        }

        var result = new string[list.Count];
        list.CopyTo(result, 0);
        return result;
    }
}",
                Difficulty = DifficultyLevel.Advanced,
                CategoryId = catDsa?.Id,
                XpReward = 95,
                OrderIndex = 13,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "[\"A\", \"B\", \"A\", \"C\"], 2", ExpectedOutput = "C, A", IsHidden = false },
                    new() { InputParameters = "[\"X\", \"Y\", \"Z\", \"W\"], 3", ExpectedOutput = "W, Z, Y", IsHidden = false },
                    new() { InputParameters = "[\"K\", \"K\", \"K\"], 2", ExpectedOutput = "K", IsHidden = true },
                    new() { InputParameters = "[\"A\", \"B\", \"C\", \"B\", \"D\"], 2", ExpectedOutput = "D, B", IsHidden = true }
                }
            },
            new()
            {
                Title = "14. Sliding Window Rate Limiter (Cửa sổ thời gian cố định)",
                Slug = "sliding-window-rate-limiter",
                ShortDescription = "Dùng Queue<int> đếm số lượng request hợp lệ khi mỗi cửa sổ [t - windowSeconds, t] chỉ cho phép tối đa limit request.",
                InstructionsMarkdown = @"### Đề bài / Problem
Viết hàm `CountAllowedRequests(int[] timestamps, int windowSeconds, int limit)` nhận mảng thời điểm tăng dần (`timestamps`), độ dài cửa sổ trượt (`windowSeconds`, tính cả biên `ts - windowSeconds`) và giới hạn tối đa (`limit`). Trả về tổng số request được chấp nhận.

#### Ví dụ / Example:
- Input: `[1, 2, 3, 4, 10], 5, 2`
- Output: `3`",
                InitialCode = @"using System.Collections.Generic;

public class Solution
{
    public static int CountAllowedRequests(int[] timestamps, int windowSeconds, int limit)
    {
        return 0;
    }
}",
                SolutionCode = @"using System.Collections.Generic;

public class Solution
{
    public static int CountAllowedRequests(int[] timestamps, int windowSeconds, int limit)
    {
        var window = new Queue<int>();
        int allowed = 0;

        foreach (int ts in timestamps)
        {
            while (window.Count > 0 && ts - window.Peek() > windowSeconds)
            {
                window.Dequeue();
            }

            if (window.Count < limit)
            {
                window.Enqueue(ts);
                allowed++;
            }
        }

        return allowed;
    }
}",
                Difficulty = DifficultyLevel.Advanced,
                CategoryId = catDsa?.Id,
                XpReward = 85,
                OrderIndex = 14,
                TestCases = new List<CodeTestCase>
                {
                    new() { InputParameters = "[1, 2, 3, 4, 10], 5, 2", ExpectedOutput = "3", IsHidden = false },
                    new() { InputParameters = "[0, 1, 2, 3, 4], 10, 3", ExpectedOutput = "3", IsHidden = false },
                    new() { InputParameters = "[1, 10, 20, 30], 5, 1", ExpectedOutput = "4", IsHidden = true },
                    new() { InputParameters = "[], 5, 2", ExpectedOutput = "0", IsHidden = true }
                }
            }
        };

        var existingSlugs = (await context.CodingChallenges.Select(c => c.Slug).ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var toAdd = extras.Where(e => !existingSlugs.Contains(e.Slug)).ToList();
        if (toAdd.Count > 0)
        {
            context.CodingChallenges.AddRange(toAdd);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedExtraQuizQuestionsAsync(AppDbContext context)
    {
        var tutorials = await context.Tutorials.Select(t => new { t.Id, t.Slug }).ToListAsync();
        if (tutorials.Count == 0) return;

        int ResolveTutorialId(params string[] preferredSlugs)
        {
            foreach (var slug in preferredSlugs)
            {
                var found = tutorials.FirstOrDefault(t => string.Equals(t.Slug, slug, StringComparison.OrdinalIgnoreCase));
                if (found != null) return found.Id;
            }
            return tutorials[0].Id;
        }

        var existingQuestions = (await context.QuizQuestions.Select(q => q.Question).ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var candidates = new List<(int TutorialId, string Q, string A, string B, string C, string D, string Correct, string Exp, DifficultyLevel Diff)>
        {
            (ResolveTutorialId("dsa-big-o-complexity-va-net-collections-internals"),
                "Độ phức tạp tra cứu trung bình của Dictionary<TKey, TValue> trong .NET là bao nhiêu?",
                "O(n)", "O(log n)", "O(1)", "O(n log n)", "C",
                "Dictionary sử dụng bảng băm (hash table) nên độ phức tạp tra cứu trung bình là O(1).", DifficultyLevel.Intermediate),
            (ResolveTutorialId("dsa-monotonic-stack-queue-priorityqueue-csharp"),
                "Cấu trúc dữ liệu nào trong .NET 6+ được tối ưu sẵn để giải bài toán Top-K hoặc Dijkstra?",
                "LinkedList<T>", "PriorityQueue<TElement, TPriority>", "ObservableCollection<T>", "BitArray", "B",
                "PriorityQueue<TElement, TPriority> dùng cấu trúc binary min-heap giúp lấy phần tử ưu tiên nhỏ nhất trong O(log n).", DifficultyLevel.Intermediate),
            (ResolveTutorialId("dsa-dynamic-programming-memoization-tabulation-csharp"),
                "Điểm khác biệt chính giữa Memoization và Tabulation trong Quy hoạch động là gì?",
                "Memoization là bottom-up lặp, Tabulation là đệ quy top-down", "Memoization là đệ quy top-down có cache, Tabulation là vòng lặp bottom-up", "Cả hai đều không lưu kết quả trung gian", "Tabulation chỉ áp dụng cho đồ thị", "B",
                "Memoization lưu nhớ kết quả từ trên xuống (đệ quy), còn Tabulation điền bảng dần từ bài toán con nhỏ nhất lên.", DifficultyLevel.Advanced),
            (ResolveTutorialId("design-patterns-creational-singleton-factory-builder-dotnet"),
                "Lớp nào trong .NET giúp triển khai Singleton thread-safe và khởi tạo lười (lazy) gọn gàng nhất?",
                "Task<T>", "Lazy<T>", "WeakReference<T>", "SpinWait", "B",
                "Lazy<T> mặc định sử dụng LazyThreadSafetyMode.ExecutionAndPublication đảm bảo khởi tạo đúng 1 lần an toàn đa luồng.", DifficultyLevel.Intermediate),
            (ResolveTutorialId("design-patterns-structural-adapter-decorator-facade-proxy"),
                "Design Pattern nào cho phép bổ sung logging hoặc caching quanh một service mà không sửa code gốc của service đó?",
                "Singleton", "Decorator", "Prototype", "Builder", "B",
                "Decorator bọc cùng interface với đối tượng gốc để chèn hành vi bổ sung trước/sau lời gọi.", DifficultyLevel.Intermediate),
            (ResolveTutorialId("cqrs-mediator-pattern-mediatr-pipeline-behaviors"),
                "Trong kiến trúc CQRS, mục đích chính của việc tách Command và Query là gì?",
                "Giảm số lượng file trong project", "Tách biệt mô hình ghi (thay đổi trạng thái) và đọc (truy vấn tối ưu) để mở rộng độc lập", "Loại bỏ hoàn toàn database quan hệ", "Thay thế giao thức HTTP", "B",
                "CQRS tách riêng trách nhiệm ghi và đọc giúp tối ưu hóa truy vấn, caching và scale độc lập.", DifficultyLevel.Advanced),
            (ResolveTutorialId("ket-hop-efcore-va-dapper-micro-orm-high-throughput"),
                "Khi nào việc kết hợp Dapper cùng EF Core mang lại lợi ích rõ rệt nhất?",
                "Khi chỉ có 1 bảng cấu hình nhỏ", "Khi cần EF Core cho migration/write phức tạp và Dapper cho báo cáo/truy vấn SQL thô tốc độ cao", "Khi muốn tránh viết SQL", "Khi không sử dụng database", "B",
                "Dapper ánh xạ trực tiếp SQL sang object với overhead tối thiểu, lý tưởng cho các truy vấn đọc throughput cao.", DifficultyLevel.Advanced),
            (ResolveTutorialId("efcore-interceptors-soft-delete-audit-logging-multitenancy"),
                "Tính năng nào của EF Core giúp tự động loại bỏ các bản ghi IsDeleted = true khỏi mọi truy vấn LINQ?",
                "Global Query Filter (HasQueryFilter)", "Explicit Loading", "Change Tracker Snapshot", "Ambient Transaction", "A",
                "HasQueryFilter gắn điều kiện lọc mặc định ở cấp độ model cho toàn bộ truy vấn trên entity đó.", DifficultyLevel.Advanced),
            (ResolveTutorialId("event-driven-architecture-rabbitmq-kafka-trieu-request"),
                "Ưu thế cốt lõi của Apache Kafka so với hàng đợi thông điệp RabbitMQ truyền thống là gì?",
                "Không cần đĩa cứng", "Lưu log bất biến (commit log) cho phép nhiều consumer group đọc lại sự kiện theo offset ở thông lượng rất cao", "Tự động biên dịch mã C#", "Chỉ chạy được trên Windows", "B",
                "Kafka lưu sự kiện bền vững trên phân vùng theo offset, hỗ trợ replay và mở rộng consumer theo chiều ngang.", DifficultyLevel.Advanced),
            (ResolveTutorialId("masstransit-microservices-pub-sub-dlq-outbox-pattern"),
                "Transactional Outbox Pattern giải quyết vấn đề kinh điển nào trong hệ thống Microservices?",
                "Lỗi giao diện CSS", "Đảm bảo ghi DB và xuất bản event sang Message Broker nhất quán nguyên tử (tránh mất event khi crash)", "Tăng kích thước file Docker image", "Mã hóa HTTPS", "B",
                "Outbox lưu event trong cùng transaction với dữ liệu nghiệp vụ rồi worker nền phát hành ra broker đảm bảo at-least-once delivery.", DifficultyLevel.Advanced),
            (ResolveTutorialId("inter-service-grpc-protobuf-streaming-dotnet10"),
                "gRPC trong .NET 10 đạt hiệu năng cao hơn REST/JSON nội bộ chủ yếu nhờ yếu tố nào?",
                "Dùng XML thay JSON", "Sử dụng HTTP/2 multiplexing kết hợp tuần tự hóa nhị phân Protobuf", "Chạy qua UDP không kiểm soát", "Tắt toàn bộ mã hóa TLS", "B",
                "Protobuf tạo payload nhỏ gọn và HTTP/2 cho phép ghép kênh nhiều request trên cùng một kết nối TCP.", DifficultyLevel.Advanced),
            (ResolveTutorialId("distributed-resilience-polly-circuit-breaker-backoff"),
                "Trạng thái 'Open' của Circuit Breaker trong Polly nhằm mục đích gì?",
                "Gửi gấp đôi số request", "Ngắt tạm thời lời gọi sang dịch vụ downstream đang lỗi để tránh hiệu ứng sập dây chuyền (cascading failure)", "Xóa toàn bộ log hệ thống", "Tắt authentication", "B",
                "Circuit Breaker fail-fast khi downstream quá tải, cho hệ thống đối tác thời gian phục hồi trước khi thử Half-Open.", DifficultyLevel.Advanced),
            (ResolveTutorialId("quan-ly-bo-nho-gc-clr-internals-gen0-gen1-gen2-loh"),
                "Trong CLR .NET, đối tượng có kích thước từ khoảng bao nhiêu byte trở lên sẽ được cấp phát thẳng vào Large Object Heap (LOH)?",
                "8 KB", "32 KB", "85,000 bytes", "10 MB", "C",
                "Các đối tượng >= 85,000 bytes đi thẳng vào LOH để tránh chi phí copy lớn trong Gen 0/1.", DifficultyLevel.Advanced),
            (ResolveTutorialId("high-performance-csharp-span-memory-ref-struct-arraypool"),
                "Tại sao Span<T> không thể dùng trực tiếp làm trường (field) của một class thông thường hoặc xuyên qua await?",
                "Vì Span<T> là enum", "Vì Span<T> là ref struct chỉ sống trên Stack để đảm bảo an toàn bộ nhớ không cấp phát Heap", "Vì Span<T> chỉ chứa kiểu string", "Vì trình biên dịch cấm dùng trong hàm public", "B",
                "ref struct bị ràng buộc ở Stack; khi cần lưu trữ bất đồng bộ qua await hãy sử dụng Memory<T>.", DifficultyLevel.Advanced),
            (ResolveTutorialId("container-hoa-docker-trien-khai-kubernetes-helm-chart"),
                "Lợi ích chính của việc sử dụng Multi-stage Dockerfile khi đóng gói ứng dụng .NET 10 là gì?",
                "Cài thêm Visual Studio vào container production", "Tách giai đoạn build SDK khỏi runtime image giúp image nhỏ gọn hơn và giảm bề mặt tấn công bảo mật", "Cho phép container chạy với quyền root mặc định", "Loại bỏ nhu cầu cấu hình health probe", "B",
                "Multi-stage build chỉ copy artifact đã publish sang runtime image nhẹ (Alpine/Chiseled), không mang theo SDK.", DifficultyLevel.Intermediate)
        };

        var toAdd = new List<QuizQuestion>();
        foreach (var c in candidates)
        {
            if (existingQuestions.Contains(c.Q)) continue;
            toAdd.Add(new QuizQuestion
            {
                TutorialId = c.TutorialId,
                Question = c.Q,
                OptionA = c.A,
                OptionB = c.B,
                OptionC = c.C,
                OptionD = c.D,
                CorrectOption = c.Correct,
                Explanation = c.Exp,
                Difficulty = c.Diff
            });
        }

        if (toAdd.Count > 0)
        {
            context.QuizQuestions.AddRange(toAdd);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedExtraFlashcardsAsync(AppDbContext context)
    {
        var existingSlugs = (await context.InterviewFlashcards.Select(f => f.Slug).ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var extras = new List<InterviewFlashcard>
        {
            new()
            {
                Slug = "span-vs-memory-ref-struct",
                Topic = FlashcardTopic.CSharpCore,
                Difficulty = DifficultyLevel.Advanced,
                OrderIndex = 21,
                QuestionVi = "Phân biệt `Span<T>` và `Memory<T>` trong C#? Vì sao `Span<T>` không thể dùng xuyên qua `await`?",
                QuestionEn = "Compare `Span<T>` and `Memory<T>` in C#. Why cannot `Span<T>` be kept across an `await` boundary?",
                QuickHintVi = "ref struct trên Stack vs Heap-friendly Memory<T>, state machine của async.",
                QuickHintEn = "Stack-only ref struct vs heap-safe Memory<T>, async state machines.",
                AnswerMarkdownVi = "### Span<T> vs Memory<T>\n- **`Span<T>`** là `ref struct` chỉ nằm trên Stack, cho phép cắt mảng/chuỗi zero-allocation cực nhanh nhưng không thể boxing hoặc làm field của class/async state machine.\n- **`Memory<T>`** là struct thường (có thể lưu trên Heap), dùng được làm field hoặc truyền qua `await`, sau đó lấy `.Span` trong đoạn đồng bộ.",
                AnswerMarkdownEn = "### Span<T> vs Memory<T>\n- **`Span<T>`** is a stack-only `ref struct` for zero-allocation slicing. Because async methods hoist locals into a heap state machine, `Span<T>` cannot cross `await`.\n- **`Memory<T>`** can live on the heap, be stored in fields, and cross `await`; access `.Span` synchronously inside each slice.",
                InterviewTipVi = "Mẹo: Dùng `ReadOnlySpan<char>` khi parse đồng bộ, và `ReadOnlyMemory<byte>` trong pipeline I/O bất đồng bộ.",
                InterviewTipEn = "Tip: Prefer `ReadOnlySpan<char>` for synchronous parsing and `ReadOnlyMemory<byte>` for async I/O pipelines."
            },
            new()
            {
                Slug = "channels-vs-blockingcollection",
                Topic = FlashcardTopic.AsyncConcurrency,
                Difficulty = DifficultyLevel.Advanced,
                OrderIndex = 22,
                QuestionVi = "`System.Threading.Channels` khác gì `BlockingCollection<T>` trong mô hình Producer-Consumer?",
                QuestionEn = "How does `System.Threading.Channels` improve upon `BlockingCollection<T>` for Producer-Consumer workflows?",
                QuickHintVi = "Async non-blocking backpressure vs thread blocking.",
                QuickHintEn = "Non-blocking async backpressure vs blocking worker threads.",
                AnswerMarkdownVi = "`BlockingCollection<T>` khóa thread khi rỗng/đầy, còn `Channel<T>` hỗ trợ `WriteAsync`/`ReadAllAsync` bất đồng bộ hoàn toàn kèm cơ chế **backpressure** (`BoundedChannelFullMode`) không làm cạn kiệt ThreadPool.",
                AnswerMarkdownEn = "`BlockingCollection<T>` blocks OS threads when empty or full. `Channel<T>` provides fully async `WriteAsync`/`ReadAllAsync` APIs with bounded backpressure policies (`BoundedChannelFullMode`), protecting the ThreadPool.",
                InterviewTipVi = "Mẹo: Nhắc đến `BoundedChannelOptions` để chống OOM khi producer nhanh hơn consumer.",
                InterviewTipEn = "Tip: Always mention `BoundedChannelOptions` to prevent unbounded memory growth under bursty producers."
            },
            new()
            {
                Slug = "ioptions-vs-ioptionssnapshot-vs-ioptionsmonitor",
                Topic = FlashcardTopic.OopDesignPatterns,
                Difficulty = DifficultyLevel.Intermediate,
                OrderIndex = 23,
                QuestionVi = "Phân biệt `IOptions<T>`, `IOptionsSnapshot<T>`, và `IOptionsMonitor<T>` trong ASP.NET Core?",
                QuestionEn = "Differentiate `IOptions<T>`, `IOptionsSnapshot<T>`, and `IOptionsMonitor<T>` in ASP.NET Core.",
                QuickHintVi = "Singleton tĩnh, Scoped reload theo request, Singleton reload theo thời gian thực.",
                QuickHintEn = "Static Singleton, per-request Scoped reload, live-reload Singleton.",
                AnswerMarkdownVi = "- `IOptions<T>`: Singleton, đọc 1 lần khi startup, không reload.\n- `IOptionsSnapshot<T>`: Scoped, tự tính lại mỗi HTTP request khi file cấu hình thay đổi.\n- `IOptionsMonitor<T>`: Singleton, luôn đọc giá trị mới nhất (`CurrentValue`) và hỗ trợ callback `OnChange`.",
                AnswerMarkdownEn = "- `IOptions<T>`: Singleton, evaluated once at startup.\n- `IOptionsSnapshot<T>`: Scoped, recomputed once per HTTP request when config changes.\n- `IOptionsMonitor<T>`: Singleton, live `CurrentValue` updates with `OnChange` callbacks.",
                InterviewTipVi = "Mẹo: Đừng tiêm `IOptionsSnapshot<T>` vào Singleton — đó chính là Captive Dependency!",
                InterviewTipEn = "Tip: Never inject `IOptionsSnapshot<T>` into a Singleton — it fails scope validation as a Captive Dependency."
            },
            new()
            {
                Slug = "minimal-apis-vs-mvc-controllers",
                Topic = FlashcardTopic.ArchitectureCloud,
                Difficulty = DifficultyLevel.Intermediate,
                OrderIndex = 24,
                QuestionVi = "Khi nào nên chọn Minimal APIs thay vì MVC Controllers trong .NET 10?",
                QuestionEn = "When should you prefer Minimal APIs over MVC Controllers in .NET 10?",
                QuickHintVi = "Overhead, Native AOT, TypedResults, Route Groups vs Filter/View nặng.",
                QuickHintEn = "Low overhead, Native AOT, TypedResults, Route Groups vs Razor Views/complex MVC.",
                AnswerMarkdownVi = "Minimal APIs phù hợp microservices nhỏ gọn, hiệu năng cao, hỗ trợ **Native AOT** tốt hơn với `TypedResults` và `EndpointFilter`. Controllers vẫn hữu ích cho hệ thống lớn có Razor Views hoặc nhiều convention/model-binder phức tạp.",
                AnswerMarkdownEn = "Minimal APIs shine in lightweight microservices, high-throughput APIs, and **Native AOT** builds using `TypedResults` and endpoint filters. Controllers remain strong for large MVC apps using Razor views and rich attribute conventions.",
                InterviewTipVi = "Mẹo: Bạn hoàn toàn có thể dùng song song cả hai trong cùng một ứng dụng ASP.NET Core!",
                InterviewTipEn = "Tip: Both models coexist cleanly in the same ASP.NET Core application."
            },
            new()
            {
                Slug = "ef-core-split-query-cartesian-explosion",
                Topic = FlashcardTopic.EfCoreDatabase,
                Difficulty = DifficultyLevel.Advanced,
                OrderIndex = 25,
                QuestionVi = "Cartesian Explosion khi dùng nhiều `.Include()` trong EF Core là gì và cách xử lý?",
                QuestionEn = "What is Cartesian Explosion in EF Core when chaining multiple `.Include()` calls, and how do you fix it?",
                QuickHintVi = "JOIN nhiều bảng 1-N làm nhân bản dòng dữ liệu; dùng `AsSplitQuery()`.",
                QuickHintEn = "Multiple 1-to-N JOINs multiply row counts; solve with `AsSplitQuery()`.",
                AnswerMarkdownVi = "Khi `Include` nhiều collection 1-N cùng cấp trong một câu `LEFT JOIN`, số dòng kết quả nhân lên theo tích Descartes ($M \\times N$). Dùng `.AsSplitQuery()` tách thành nhiều câu SQL nhỏ (đánh đổi thêm round-trip và nên cân nhắc transaction consistency).",
                AnswerMarkdownEn = "Joining multiple sibling 1-to-N collections in a single SQL query multiplies rows (`M * N`). Use `.AsSplitQuery()` to execute separate queries per collection, trading extra round-trips for far less duplicated network payload.",
                InterviewTipVi = "Mẹo: Kết hợp snapshot/serializable transaction nếu cần tính nhất quán tuyệt đối giữa các split queries.",
                InterviewTipEn = "Tip: Wrap split queries in a snapshot transaction when strict cross-query consistency is required."
            },
            new()
            {
                Slug = "transactional-outbox-pattern",
                Topic = FlashcardTopic.ArchitectureCloud,
                Difficulty = DifficultyLevel.Advanced,
                OrderIndex = 26,
                QuestionVi = "Transactional Outbox Pattern giải quyết bài toán dual-write trong Microservices như thế nào?",
                QuestionEn = "How does the Transactional Outbox Pattern solve the dual-write problem in Microservices?",
                QuickHintVi = "Ghi DB + ghi bảng Outbox cùng 1 ACID transaction, relay worker gửi Broker idempotently.",
                QuickHintEn = "Persist entity and outbox event in one ACID transaction; relay worker publishes idempotently.",
                AnswerMarkdownVi = "Thay vì ghi DB xong rồi gọi RabbitMQ/Kafka trực tiếp (dễ mất event nếu tiến trình crash giữa hai bước), ứng dụng ghi bản ghi `OutboxMessage` trong **cùng transaction DB**. Một worker nền gửi event ra broker và đánh dấu đã phát hành; consumer xử lý idempotent.",
                AnswerMarkdownEn = "Instead of writing to PostgreSQL and publishing to RabbitMQ/Kafka separately, write an `OutboxMessage` inside the **same database transaction**. A background relay publishes pending events to the broker, and consumers remain idempotent.",
                InterviewTipVi = "Mẹo: Trong .NET, MassTransit hỗ trợ sẵn Entity Framework Core Outbox!",
                InterviewTipEn = "Tip: In .NET, MassTransit ships first-class EF Core Transactional Outbox support."
            },
            new()
            {
                Slug = "rabbitmq-vs-apache-kafka",
                Topic = FlashcardTopic.ArchitectureCloud,
                Difficulty = DifficultyLevel.Intermediate,
                OrderIndex = 27,
                QuestionVi = "So sánh RabbitMQ và Apache Kafka — khi nào chọn cái nào?",
                QuestionEn = "Compare RabbitMQ and Apache Kafka — when should you pick each?",
                QuickHintVi = "Smart broker / dumb consumer (AMQP routing) vs Dumb broker / smart consumer (replayable log).",
                QuickHintEn = "Smart broker AMQP routing vs replayable append-only commit log.",
                AnswerMarkdownVi = "- **RabbitMQ**: Phù hợp hàng đợi tác vụ (work queues), định tuyến exchange phức tạp, độ trễ thấp, message xóa sau khi ack.\n- **Kafka**: Phù hợp event streaming lưu lượng lớn, lưu log bền vững, nhiều consumer group đọc độc lập và hỗ trợ **replay** lịch sử.",
                AnswerMarkdownEn = "- **RabbitMQ**: Best for task queues, flexible exchange routing, RPC patterns, and low-latency point-to-point delivery where acked messages are removed.\n- **Kafka**: Best for high-throughput event streaming, retention, multiple consumer groups, and historical **event replay**.",
                InterviewTipVi = "Mẹo: NET-Tutos dùng song song cả hai: RabbitMQ cho domain integration events và Kafka cho telemetry streaming!",
                InterviewTipEn = "Tip: Many real systems combine both: RabbitMQ for workflow commands/events and Kafka for high-volume analytics streams."
            },
            new()
            {
                Slug = "grpc-vs-rest-internal-services",
                Topic = FlashcardTopic.ArchitectureCloud,
                Difficulty = DifficultyLevel.Intermediate,
                OrderIndex = 28,
                QuestionVi = "Ưu điểm và nhược điểm của gRPC so với RESTful HTTP/JSON khi giao tiếp giữa các Microservices?",
                QuestionEn = "What are the pros and cons of gRPC versus RESTful HTTP/JSON for service-to-service calls?",
                QuickHintVi = "Contract-first Protobuf, HTTP/2 streaming vs khả năng đọc trực tiếp & hỗ trợ trình duyệt.",
                QuickHintEn = "Contract-first Protobuf & HTTP/2 streaming vs human readability & browser compatibility.",
                AnswerMarkdownVi = "gRPC mạnh về tốc độ tuần tự hóa nhị phân Protobuf, hợp đồng `.proto` chặt chẽ và streaming hai chiều trên HTTP/2. Nhược điểm: khó debug trực tiếp bằng curl/browser nếu không có gRPC-Web hoặc reflection tools.",
                AnswerMarkdownEn = "gRPC excels at compact binary Protobuf serialization, strict `.proto` contracts, and bidirectional HTTP/2 streaming. Trade-off: harder to inspect directly from browsers or curl without gRPC-Web or tooling.",
                InterviewTipVi = "Mẹo: Thường dùng REST/JSON ở cạnh ngoài (Gateway/Client) và gRPC cho giao tiếp nội bộ giữa các service.",
                InterviewTipEn = "Tip: Expose REST/JSON at the public edge and reserve gRPC for low-latency internal service meshes."
            },
            new()
            {
                Slug = "opentelemetry-distributed-tracing",
                Topic = FlashcardTopic.ArchitectureCloud,
                Difficulty = DifficultyLevel.Intermediate,
                OrderIndex = 29,
                QuestionVi = "Distributed Tracing trong OpenTelemetry hoạt động thế nào qua nhiều dịch vụ (.NET `ActivitySource` + W3C `traceparent`)?",
                QuestionEn = "How does OpenTelemetry Distributed Tracing propagate context across services using `.NET ActivitySource` and W3C `traceparent`?",
                QuickHintVi = "TraceId chung, SpanId theo từng bước, HTTP header traceparent, OTLP exporter -> Tempo.",
                QuickHintEn = "Shared TraceId, per-hop SpanId, `traceparent` HTTP header, OTLP export to Tempo.",
                AnswerMarkdownVi = "Mỗi request gốc sinh một `TraceId`. Khi `HttpClient` gọi microservice tiếp theo, .NET tự động đính kèm header W3C **`traceparent`**. Mỗi service tạo một `Activity` (Span) con chia sẻ `TraceId` và gửi về Grafana Tempo qua **OTLP**.",
                AnswerMarkdownEn = "Incoming requests start a root `TraceId`. Outgoing `HttpClient` calls automatically propagate the W3C **`traceparent`** header. Each downstream service creates child `Activity` spans sharing that `TraceId` and exports them via **OTLP** to Grafana Tempo.",
                InterviewTipVi = "Mẹo: Trong .NET, `ActivitySource` và `Meter` có sẵn trong `System.Diagnostics`, không bị khóa chặt vào vendor!",
                InterviewTipEn = "Tip: `.NET` bakes `ActivitySource` and `Meter` directly into `System.Diagnostics`, keeping domain code vendor-neutral."
            },
            new()
            {
                Slug = "csp-nonce-and-owasp-2025",
                Topic = FlashcardTopic.AspNetCoreWebAPI,
                Difficulty = DifficultyLevel.Advanced,
                OrderIndex = 30,
                QuestionVi = "CSP có `nonce` ngăn chặn tấn công XSS hiệu quả hơn `'unsafe-inline'` như thế nào?",
                QuestionEn = "How does a nonce-based Content Security Policy prevent XSS more effectively than `'unsafe-inline'`?",
                QuickHintVi = "Nonce ngẫu nhiên mỗi request, attacker không đoán được thuộc tính nonce.",
                QuickHintEn = "Per-request CSPRNG nonce; injected script tags lack the matching nonce and are blocked.",
                AnswerMarkdownVi = "Mỗi HTTP response sinh một `nonce` ngẫu nhiên 128-bit duy nhất. Trình duyệt chỉ chạy `<script>` có đúng thuộc tính `nonce` khớp header `Content-Security-Policy`, do đó payload XSS chèn vào DOM (`<script>alert(1)</script>`) hoặc inline `onclick=` đều bị chặn hoàn toàn.",
                AnswerMarkdownEn = "Each response generates a fresh 128-bit cryptographic nonce. The browser executes only `<script>` tags carrying that exact nonce attribute, blocking injected `<script>` tags and inline `on*` event handlers even if HTML encoding fails elsewhere.",
                InterviewTipVi = "Mẹo: Không bao giờ tái sử dụng nonce tĩnh hoặc giữ `'unsafe-inline'` khi đã dùng `'nonce-...'` trong CSP Level 3!",
                InterviewTipEn = "Tip: Always pair per-request nonces with removing `'unsafe-inline'` from `script-src` and `script-src-attr`."
            }
        };

        var toAdd = extras.Where(e => !existingSlugs.Contains(e.Slug)).ToList();
        if (toAdd.Count > 0)
        {
            context.InterviewFlashcards.AddRange(toAdd);
            await context.SaveChangesAsync();
        }
    }
}
