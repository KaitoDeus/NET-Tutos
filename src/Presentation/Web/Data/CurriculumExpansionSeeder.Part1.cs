using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

public static partial class CurriculumExpansionSeeder
{
    private static IReadOnlyList<ExpandedTutorialSpec> GetPart1() =>
    [
        new(
            CategorySlug: "csharp-co-ban",
            Slug: "mang-trong-lap-trinh-csharp",
            OrderIndex: 7,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 10,
            TitleVi: "Cấu trúc Mảng trong C# (Array 1D, Đa chiều, Jagged Array)",
            TitleEn: "Arrays in C# (1D, Multidimensional, Jagged Arrays)",
            SummaryVi: "Nắm vững mảng 1 chiều, mảng hình chữ nhật int[,], mảng răng cưa int[][], collection expressions C# 12+ và tối ưu truy cập bộ nhớ.",
            SummaryEn: "Master 1D arrays, rectangular int[,] arrays, jagged int[][] arrays, C# 12+ collection expressions, and memory layout trade-offs.",
            ContentMarkdownVi: """"
            ### Tại sao cần hiểu rõ cấu trúc mảng?
            Mảng (`Array`) là cấu trúc dữ liệu nền tảng nhất trong .NET, lưu trữ các phần tử cùng kiểu với kích thước cố định trên **Managed Heap**. Nhờ bộ nhớ liên tục, truy cập theo chỉ số `arr[i]` đạt tốc độ **O(1)** và tận dụng tối đa CPU cache.

            ### 1. Mảng 1 chiều (1D Array)
            Từ C# 12 đến C# 14, bạn có thể khởi tạo mảng gọn gàng bằng **collection expression** (`[...]`). Mảng có sẵn chỉ số từ cuối `^1` và toán tử cắt dải `arr[1..3]`. Các tiện ích tĩnh như `Array.Sort`, `Array.Reverse`, `Array.Find` giúp thao tác trực tiếp trên mảng hiện có mà không cấp phát mảng mới.

            ### 2. Mảng hình chữ nhật `int[,]` vs Mảng răng cưa `int[][]`
            - **Mảng 2 chiều hình chữ nhật (`int[,]`)**: Tất cả các hàng có cùng số cột, toàn bộ dữ liệu nằm trong một khối bộ nhớ liền kề. Phù hợp cho ma trận hoặc lưới game.
            - **Mảng răng cưa (`int[][]`)**: Là mảng chứa các mảng con, mỗi hàng có độ dài riêng biệt. Trong CLR, mảng răng cưa thường nhanh hơn ở vòng lặp nóng vì JIT tối ưu kiểm tra biên tốt hơn và tránh phép nhân chỉ số đa chiều.

            ```csharp
            int[] scores = [85, 62, 95, 74, 88];
            Array.Sort(scores);
            int? firstHigh = Array.Find(scores, s => s >= 90);
            Console.WriteLine($"Sorted: {string.Join(", ", scores)} | Last: {scores[^1]} | >=90: {firstHigh}");

            // Rectangular 2D array (fixed rows and columns)
            int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };
            Console.WriteLine($"matrix[1,2] = {matrix[1, 2]}");

            // Jagged array (each row can have a different length)
            int[][] jagged = [[1, 2], [3, 4, 5], [6]];
            Console.WriteLine($"jagged[1].Length = {jagged[1].Length}");

            // Zero-allocation slice view over the existing array
            Span<int> topThree = scores.AsSpan(^3);
            Console.WriteLine($"Top 3 count: {topThree.Length}");
            ```

            > **Mẹo thực chiến:** Khi cần trả về mảng rỗng, dùng `[]` (trình biên dịch hạ xuống `Array.Empty<T>()` dùng chung một instance, không tốn bộ nhớ Heap). Nếu cần thêm/xóa phần tử linh hoạt, chuyển sang `List<T>`; nếu chỉ cần đọc/ghi từng đoạn trên mảng lớn, dùng `Span<T>` để tránh sao chép.
            """",
            ContentMarkdownEn: """"
            ### Why Array Layout Matters
            Arrays are the foundational fixed-size collection in .NET, storing elements of the same type on the **Managed Heap**. Because elements live in contiguous memory, indexed access `arr[i]` runs in **O(1)** time and stays friendly to CPU caches.

            ### 1. Single-Dimensional (1D) Arrays
            Modern C# (12 through 14) lets you initialize arrays cleanly with **collection expressions** (`[...]`). You can index from the end using `^1`, slice ranges, and mutate arrays in place with helpers like `Array.Sort`, `Array.Reverse`, and `Array.Find` without allocating a replacement array.

            ### 2. Rectangular `int[,]` vs Jagged `int[][]`
            - **Rectangular arrays (`int[,]`)**: Every row has the same column count, stored as one flat contiguous block. Great for mathematical matrices or fixed grids.
            - **Jagged arrays (`int[][]`)**: An array of arrays where each row can have its own length. In the CLR, jagged arrays are often faster in hot loops because the JIT eliminates bounds checks more easily and avoids multi-dimensional index math.

            ```csharp
            int[] scores = [85, 62, 95, 74, 88];
            Array.Sort(scores);
            int? firstHigh = Array.Find(scores, s => s >= 90);
            Console.WriteLine($"Sorted: {string.Join(", ", scores)} | Last: {scores[^1]} | >=90: {firstHigh}");

            // Rectangular 2D array (fixed rows and columns)
            int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };
            Console.WriteLine($"matrix[1,2] = {matrix[1, 2]}");

            // Jagged array (each row can have a different length)
            int[][] jagged = [[1, 2], [3, 4, 5], [6]];
            Console.WriteLine($"jagged[1].Length = {jagged[1].Length}");

            // Zero-allocation slice view over the existing array
            Span<int> topThree = scores.AsSpan(^3);
            Console.WriteLine($"Top 3 count: {topThree.Length}");
            ```

            > **Practical Tip:** Return `[]` for empty arrays (the compiler lowers it to the shared `Array.Empty<T>()` singleton with zero heap allocation). Use `List<T>` when the collection must grow dynamically, and prefer `Span<T>` when slicing an existing array without copying.
            """"),

        new(
            CategorySlug: "csharp-co-ban",
            Slug: "bai-tap-chuyen-so-thanh-chu",
            OrderIndex: 8,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 12,
            TitleVi: "Bài tập ứng dụng: Chuyển đổi số thành chữ tiếng Việt & tiếng Anh",
            TitleEn: "Practical Workshop: Converting Numbers to Words (VI & EN)",
            SummaryVi: "Xây dựng thuật toán tách nhóm 3 chữ số để đọc số nguyên sang chữ tiếng Việt và tiếng Anh, xử lý đầy đủ các quy tắc đặc biệt.",
            SummaryEn: "Build a clean 3-digit grouping algorithm that converts integers into natural Vietnamese and English words with full edge-case handling.",
            ContentMarkdownVi: """"
            ### Bài toán và chiến lược phân rã
            Chuyển số tiền trên hóa đơn thành chữ là bài tập thực tế kết hợp **mảng**, **vòng lặp**, **điều kiện biên** và `StringBuilder`. Thay vì xử lý từng chữ số rời rạc, hãy tách số nguyên thành các cụm 3 chữ số từ phải sang trái: đơn vị, `nghìn`, `triệu`, `tỷ`.

            ### Các quy tắc tiếng Việt cần xử lý đúng
            - Số `0` trả về `"không"`; số âm thêm tiền tố `"âm"`.
            - Khi có cụm lớn hơn ở phía trước (`hasHigherGroup`), hàng trăm bằng `0` vẫn đọc `"không trăm"`.
            - Hàng chục bằng `0` nhưng hàng đơn vị khác `0` đọc `"lẻ"` (ví dụ `105` -> `"một trăm lẻ năm"`).
            - Hàng chục bằng `1` đọc `"mười"`, số `5` đi kèm đọc `"lăm"` (`15` -> `"mười lăm"`), còn `1` giữ `"một"` (`11` -> `"mười một"`).
            - Hàng chục >= `2`: `1` đọc `"mốt"` (`21` -> `"hai mươi mốt"`), `5` đọc `"lăm"` (`25` -> `"hai mươi lăm"`).

            ```csharp
            public static class NumberToWordsVi
            {
                private static readonly string[] Digits = ["không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín"];
                private static readonly string[] Scales = ["", "nghìn", "triệu", "tỷ"];

                public static string Convert(long number)
                {
                    if (number == 0) return "không";
                    if (number < 0) return $"âm {Convert(-number)}";

                    List<int> groups = [];
                    while (number > 0)
                    {
                        groups.Add((int)(number % 1000));
                        number /= 1000;
                    }

                    List<string> parts = [];
                    for (int i = groups.Count - 1; i >= 0; i--)
                    {
                        int group = groups[i];
                        if (group == 0) continue;

                        bool hasHigher = i < groups.Count - 1;
                        string text = ReadThreeDigits(group, hasHigher);
                        string scale = Scales[i % Scales.Length];
                        parts.Add(string.IsNullOrEmpty(scale) ? text : $"{text} {scale}");
                    }

                    return string.Join(' ', parts);
                }

                private static string ReadThreeDigits(int n, bool hasHigher)
                {
                    int h = n / 100, t = (n / 10) % 10, u = n % 10;
                    List<string> words = [];

                    if (h > 0 || hasHigher) words.Add($"{Digits[h]} trăm");

                    if (t == 0 && u > 0 && (h > 0 || hasHigher)) words.Add("lẻ");
                    else if (t == 1) words.Add("mười");
                    else if (t >= 2) words.Add($"{Digits[t]} mươi");

                    if (u == 1 && t >= 2) words.Add("mốt");
                    else if (u == 5 && t >= 1) words.Add("lăm");
                    else if (u > 0) words.Add(Digits[u]);

                    return string.Join(' ', words);
                }
            }

            Console.WriteLine(NumberToWordsVi.Convert(1_250_000)); // một triệu hai trăm năm mươi nghìn
            Console.WriteLine(NumberToWordsVi.Convert(1_000_005)); // một triệu không trăm lẻ năm
            ```

            > **Mẹo thực chiến:** Viết ngay bộ unit test kiểm tra các mốc biên `0`, `11`, `15`, `21`, `25`, `105`, `1_000_005`, `1_250_000` và kiểm soát giới hạn `< 1_000_000_000_000` (hoặc mở rộng logic lặp `"tỷ"`) và tránh gọi `-long.MinValue` vì sẽ tràn số.
            """",
            ContentMarkdownEn: """"
            ### Problem Breakdown
            Converting numeric amounts into words is a classic business-logic exercise combining **arrays**, **loops**, **edge-case branching**, and string assembly. Instead of parsing digit by digit, split the integer into 3-digit chunks from right to left and pair each non-zero chunk with its scale (`thousand`, `million`, `billion`).

            ### Key Rules to Handle Cleanly
            - Return `"zero"` for `0` and prefix `"negative "` for negative numbers.
            - Numbers `1`–`19` are irregular (`"eleven"`, `"fifteen"`, `"nineteen"`), so store them in a direct lookup table.
            - Tens `20`–`90` hyphenate with non-zero ones (`"forty-two"`, not `"forty two"`).
            - Skip zero groups so `1_000_005` becomes `"one million five"`, never `"one million zero thousand five"`.

            ```csharp
            public static class NumberToWordsEn
            {
                private static readonly string[] Ones =
                [
                    "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
                    "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen",
                    "seventeen", "eighteen", "nineteen"
                ];
                private static readonly string[] Tens =
                ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];
                private static readonly string[] Scales = ["", "thousand", "million", "billion"];

                public static string Convert(long number)
                {
                    if (number == 0) return "zero";
                    if (number < 0) return $"negative {Convert(-number)}";

                    List<string> parts = [];
                    int scaleIndex = 0;

                    while (number > 0)
                    {
                        int chunk = (int)(number % 1000);
                        if (chunk > 0)
                        {
                            string chunkText = ReadThreeDigits(chunk);
                            string scale = Scales[scaleIndex];
                            parts.Add(string.IsNullOrEmpty(scale) ? chunkText : $"{chunkText} {scale}");
                        }
                        number /= 1000;
                        scaleIndex++;
                    }

                    parts.Reverse();
                    return string.Join(' ', parts);
                }

                private static string ReadThreeDigits(int n)
                {
                    List<string> words = [];
                    int h = n / 100, rem = n % 100;

                    if (h > 0) words.Add($"{Ones[h]} hundred");
                    if (rem >= 20)
                    {
                        int t = rem / 10, u = rem % 10;
                        words.Add(u > 0 ? $"{Tens[t]}-{Ones[u]}" : Tens[t]);
                    }
                    else if (rem > 0)
                    {
                        words.Add(Ones[rem]);
                    }

                    return string.Join(' ', words);
                }
            }

            Console.WriteLine(NumberToWordsEn.Convert(1_250_000)); // one million two hundred fifty thousand
            Console.WriteLine(NumberToWordsEn.Convert(105));       // one hundred five
            ```

            > **Practical Tip:** Add unit tests covering `0`, `11`, `19`, `20`, `42`, `105`, `1_000_005`, and negative values. Guard against `long.MinValue` (negating it overflows) and validate upper bounds if you only support up to billions.
            """"),

        new(
            CategorySlug: "csharp-co-ban",
            Slug: "phuong-thuc-khoi-tao-constructor",
            OrderIndex: 9,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 9,
            TitleVi: "Phương thức khởi tạo (Constructor), Primary Constructor và từ khóa this",
            TitleEn: "Constructors, Primary Constructors, and the 'this' Keyword",
            SummaryVi: "Đảm bảo đối tượng luôn ở trạng thái hợp lệ với constructor có tham số, chuỗi this(), Primary Constructor C# 12+ và static constructor.",
            SummaryEn: "Enforce valid object invariants using parameterized constructors, this() chaining, C# 12+ primary constructors, and static constructors.",
            ContentMarkdownVi: """"
            ### Vai trò của Constructor
            Constructor là phương thức đặc biệt chạy ngay khi bạn tạo đối tượng bằng `new`, có nhiệm vụ thiết lập **bất biến (invariants)** để đối tượng không bao giờ tồn tại ở trạng thái sai lệch. Nếu lớp không khai báo constructor nào, trình biên dịch tự sinh constructor mặc định không tham số.

            ### 1. Constructor chaining với `this(...)`
            Khi có nhiều constructor nạp chồng, dùng `: this(...)` để chuyển hướng về constructor chính thay vì lặp lại logic kiểm tra đầu vào. Điều này giúp giữ mã sạch và bảo trì một nơi duy nhất.

            ### 2. Primary Constructor (C# 12+)
            Primary Constructor cho phép khai báo tham số ngay cạnh tên lớp, rất gọn khi viết service dùng Dependency Injection. Lưu ý: tham số primary constructor **không tự tạo property công khai** như ở `record`, và chỉ được giữ lại thành field ẩn nếu bạn dùng chúng trong thân phương thức.

            ### 3. Static Constructor
            `static MyClass()` không có từ khóa truy cập và không nhận tham số. CLR đảm bảo nó chạy **đúng một lần duy nhất, thread-safe**, ngay trước lần đầu truy cập thành viên tĩnh hoặc tạo instance.

            ```csharp
            public sealed class BankAccount(string owner, decimal initialBalance)
            {
                private static readonly decimal MinOpeningBalance;

                // Runs once per type, thread-safely, before first use
                static BankAccount()
                {
                    MinOpeningBalance = 50_000m;
                }

                public string Owner { get; } = string.IsNullOrWhiteSpace(owner)
                    ? throw new ArgumentException("Owner is required.", nameof(owner))
                    : owner;

                public decimal Balance { get; private set; } = initialBalance >= MinOpeningBalance
                    ? initialBalance
                    : throw new ArgumentOutOfRangeException(nameof(initialBalance));

                // Constructor chaining avoids duplicating validation logic
                public BankAccount(string owner) : this(owner, MinOpeningBalance) { }

                public void Deposit(decimal amount) => Balance += amount;
            }

            var account = new BankAccount("An");
            account.Deposit(100_000m);
            Console.WriteLine($"{account.Owner}: {account.Balance:N0}");
            ```

            > **Mẹo thực chiến:** Tránh ném ngoại lệ khó lường hoặc chạy I/O nặng bên trong `static constructor` — nếu nó lỗi một lần, toàn bộ kiểu dữ liệu sẽ bị khóa với `TypeInitializationException` suốt vòng đời ứng dụng.
            """",
            ContentMarkdownEn: """"
            ### Why Constructors Exist
            A constructor runs automatically during `new` to establish object **invariants** so an instance is never created in an invalid state. If you define no constructors at all, the compiler emits a default parameterless one for you.

            ### 1. Constructor Chaining with `this(...)`
            When overloading constructors, delegate secondary overloads to a single canonical constructor using `: this(...)`. Centralizing validation in one place eliminates duplicate guards and drift.

            ### 2. Primary Constructors (C# 12+)
            Primary constructors move constructor parameters directly onto the class declaration, cutting boilerplate for DI-heavy services and domain classes. Unlike positional `record` types, primary constructor parameters on a regular `class` do **not** generate public properties automatically—and are only captured into hidden fields if referenced inside methods.

            ### 3. Static Constructors
            A `static` constructor takes no parameters and has no access modifier. The CLR guarantees it executes **exactly once and thread-safely** before the first static member access or instance creation.

            ```csharp
            public sealed class BankAccount(string owner, decimal initialBalance)
            {
                private static readonly decimal MinOpeningBalance;

                // Runs once per type, thread-safely, before first use
                static BankAccount()
                {
                    MinOpeningBalance = 50m;
                }

                public string Owner { get; } = string.IsNullOrWhiteSpace(owner)
                    ? throw new ArgumentException("Owner is required.", nameof(owner))
                    : owner;

                public decimal Balance { get; private set; } = initialBalance >= MinOpeningBalance
                    ? initialBalance
                    : throw new ArgumentOutOfRangeException(nameof(initialBalance));

                // Constructor chaining avoids duplicating validation logic
                public BankAccount(string owner) : this(owner, MinOpeningBalance) { }

                public void Deposit(decimal amount) => Balance += amount;
            }

            var account = new BankAccount("Alice");
            account.Deposit(100m);
            Console.WriteLine($"{account.Owner}: {account.Balance:C}");
            ```

            > **Practical Tip:** Keep static constructors tiny and pure—never perform network or file I/O in them. If a static constructor throws, the CLR permanently marks the type unusable with `TypeInitializationException` for the lifetime of the process.
            """"),

        new(
            CategorySlug: "csharp-co-ban",
            Slug: "namespace-trong-csharp-net-core",
            OrderIndex: 10,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 7,
            TitleVi: "Không gian tên (Namespace), Global Using và Quản lý phụ thuộc",
            TitleEn: "Namespaces, Global Using Directives, and Dependency References",
            SummaryVi: "Tổ chức dự án .NET gọn gàng với file-scoped namespace, global using, bí danh kiểu (using alias) và tham chiếu NuGet/Project.",
            SummaryEn: "Organize .NET projects cleanly with file-scoped namespaces, global usings, type aliases, and NuGet/project references.",
            ContentMarkdownVi: """"
            ### Vai trò của Namespace
            `namespace` nhóm các kiểu liên quan lại thành đơn vị logic để tránh xung đột tên (ví dụ `System.IO.File` khác với `MyApp.Storage.File`). Quy ước chuẩn .NET là đồng bộ namespace theo cấu trúc thư mục dự án (ví dụ thư mục `Services/Billing/` -> `MyApp.Services.Billing`).

            ### 1. File-scoped namespace (C# 10+)
            Thay vì bao toàn bộ tệp trong cặp `{ }`, bạn chỉ cần viết `namespace MyApp.Services;` ở đầu tệp. Cách này loại bỏ một cấp thụt lề thừa, giúp diff trên Git gọn hơn đáng kể.

            ### 2. `global using` và Implicit Usings
            Với `.NET 10` (`<ImplicitUsings>enable</ImplicitUsings>`), các namespace phổ biến như `System` hay `System.Linq` được nạp sẵn. Bạn có thể tạo tệp `GlobalUsings.cs` để chia sẻ namespace dùng chung cho toàn dự án.

            ### 3. Using alias & Quản lý phụ thuộc
            Khi hai thư viện trùng tên lớp hoặc bạn muốn đặt tên dễ đọc cho kiểu generic dài, hãy dùng `using Alias = ...;`. Về mặt đóng gói vật lý, namespace **không tự nạp assembly**: bạn phải thêm `<ProjectReference>` (dự án nội bộ) hoặc `<PackageReference>` (gói NuGet) trong `.csproj`.

            ```csharp
            namespace NET_Tutos.Samples.Ordering;

            // Global usings typically live in a dedicated GlobalUsings.cs file:
            // global using System.Text.Json;

            // Alias resolves name collisions or simplifies verbose types
            using OrderMap = System.Collections.Generic.Dictionary<string, decimal>;

            public sealed class OrderLedger
            {
                private readonly OrderMap _totals = [];

                public void Record(string orderCode, decimal amount) => _totals[orderCode] = amount;

                public decimal Total() => _totals.Values.Sum();
            }
            ```

            > **Mẹo thực chiến:** Tránh lạm dụng `global using` cho các namespace hiếm gặp hoặc dễ trùng tên như `System.Drawing`. Chỉ đưa vào `GlobalUsings.cs` những namespace xuất hiện ở hơn 70% tệp trong dự án.
            """",
            ContentMarkdownEn: """"
            ### Why Namespaces Matter
            A `namespace` groups related types logically and prevents naming collisions across libraries (for example, `System.IO.File` vs `MyApp.Storage.File`). In .NET, mirror your physical folder hierarchy so developers can locate any type instantly (`Services/Billing/` maps to `MyApp.Services.Billing`).

            ### 1. File-Scoped Namespaces (C# 10+)
            Replacing block-scoped braces with `namespace MyApp.Services;` removes an entire indentation level across every file, improving readability and keeping code-review diffs minimal.

            ### 2. `global using` and Implicit Usings
            Modern .NET 10 templates enable `<ImplicitUsings>enable</ImplicitUsings>` by default. For project-specific namespaces reused almost everywhere, declare `global using ...;` inside a single `GlobalUsings.cs` file instead of repeating directives at the top of every source file.

            ### 3. Aliases vs Physical Dependencies
            Use `using Alias = ...;` (including C# 12+ aliases for tuples, arrays, or closed generics) to disambiguate colliding names. Remember that namespaces are **logical only**—to access types from another assembly, add a `<ProjectReference>` (solution project) or `<PackageReference>` (NuGet package) in your `.csproj`.

            ```csharp
            namespace NET_Tutos.Samples.Ordering;

            // Global usings typically live in a dedicated GlobalUsings.cs file:
            // global using System.Text.Json;

            // Alias resolves name collisions or simplifies verbose types
            using OrderMap = System.Collections.Generic.Dictionary<string, decimal>;

            public sealed class OrderLedger
            {
                private readonly OrderMap _totals = [];

                public void Record(string orderCode, decimal amount) => _totals[orderCode] = amount;

                public decimal Total() => _totals.Values.Sum();
            }
            ```

            > **Practical Tip:** Resist putting rare or ambiguous namespaces into `GlobalUsings.cs`. Limit global usings to namespaces needed in the vast majority of files in that project so dependencies stay obvious.
            """"),

        new(
            CategorySlug: "csharp-co-ban",
            Slug: "partial-type-va-nested-type",
            OrderIndex: 11,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 8,
            TitleVi: "Partial Type (Lớp phân chia) và Nested Type (Lớp lồng nhau)",
            TitleEn: "Partial Types and Nested Types in C#",
            SummaryVi: "Tách mã tự sinh và logic nghiệp vụ bằng partial class/method cùng Source Generator, và đóng gói helper nội bộ bằng nested type.",
            SummaryEn: "Collaborate cleanly with Source Generators using partial classes and methods, and encapsulate internal helpers via nested types.",
            ContentMarkdownVi: """"
            ### 1. Partial Type & Source Generators
            Từ khóa `partial` cho phép chia định nghĩa một `class`, `struct`, `record` hoặc `interface` ra nhiều tệp `.cs` (nhưng phải **cùng namespace và cùng assembly**). Khi biên dịch, Roslyn gộp chúng lại thành một kiểu duy nhất không tốn chi phí runtime.

            Sức mạnh lớn nhất của `partial` hiện nay là làm việc với **C# Source Generators** như `[GeneratedRegex]` hay `[LoggerMessage]`: bạn chỉ viết chữ ký `partial` trong tệp của mình, còn phần triển khai siêu nhanh được công cụ tự sinh ở tệp khác mà không bao giờ ghi đè mã bạn viết.

            ### 2. Partial Methods & Properties
            Một `partial method` không có access modifier sẽ mặc định là `private void` và bị trình biên dịch lược bỏ nếu không có thân hàm. Nếu khai báo kèm access modifier (`public`/`private`), giá trị trả về hoặc `out`, bạn **bắt buộc** phải cung cấp phần cài đặt. Từ C# 13+, `partial` cũng hỗ trợ cả properties.

            ### 3. Nested Type (Kiểu lồng nhau)
            Khai báo một lớp bên trong lớp khác giúp ẩn chi tiết triển khai (`private sealed class`). Điểm đặc biệt là **nested type truy cập được cả thành viên `private` của lớp bao ngoài** (outer class), rất tiện khi xây dựng iterator, comparer hoặc node của cấu trúc dữ liệu.

            ```csharp
            using System.Text.RegularExpressions;

            // Source Generator supplies the compiled regex body in another partial file
            public partial class InputValidator
            {
                [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
                private static partial Regex EmailRegex();

                public bool IsValidEmail(string input) => EmailRegex().IsMatch(input);

                // Private nested helper hidden from external callers
                private sealed class ValidationState(int attempts)
                {
                    public int Attempts { get; } = attempts;
                }

                public int PreviewAttempts() => new ValidationState(1).Attempts;
            }
            ```

            > **Mẹo thực chiến:** Đừng dùng `partial` để che giấu một "God Class" quá lớn — hãy tách trách nhiệm thành các service riêng. Chỉ dùng `partial` cho ranh giới mã tự sinh (Source Generators, UI designer, EF Core scaffold) và chỉ dùng `nested class` khi kiểu đó không có ý nghĩa nếu đứng độc lập bên ngoài.
            """",
            ContentMarkdownEn: """"
            ### 1. Partial Types and Source Generators
            The `partial` modifier splits a single `class`, `struct`, `record`, or `interface` across multiple `.cs` files within the **same namespace and assembly**. At compile time, Roslyn merges them into one type with zero runtime overhead.

            Today, `partial` powers modern **C# Source Generators** such as `[GeneratedRegex]` and `[LoggerMessage]`. You declare the `partial` signature in hand-written code while the generator emits the high-performance implementation into a separate file that is never overwritten by edits.

            ### 2. Partial Methods and Properties
            An unannotated `partial void` method is implicitly private and stripped if unimplemented. Adding an accessibility modifier, a non-`void` return type, or `out` parameters requires an implementation somewhere in the partial declarations. Since C# 13, properties can also be `partial`.

            ### 3. Nested Types and Visibility
            Nesting a `private sealed class` inside an enclosing type hides internal mechanics (nodes, comparers, state bags) from callers. A nested type can access `private` members of its enclosing type, while still respecting standard encapsulation externally.

            ```csharp
            using System.Text.RegularExpressions;

            // Source Generator supplies the compiled regex body in another partial file
            public partial class InputValidator
            {
                [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
                private static partial Regex EmailRegex();

                public bool IsValidEmail(string input) => EmailRegex().IsMatch(input);

                // Private nested helper hidden from external callers
                private sealed class ValidationState(int attempts)
                {
                    public int Attempts { get; } = attempts;
                }

                public int PreviewAttempts() => new ValidationState(1).Attempts;
            }
            ```

            > **Practical Tip:** Never use `partial` as an excuse to hide a bloated God Class—split responsibilities instead. Reserve `partial` for generated-vs-custom code boundaries, and keep nested types private unless external callers genuinely depend on them.
            """"),

        new(
            CategorySlug: "csharp-co-ban",
            Slug: "kieu-vo-danh-va-kieu-dong-dynamic",
            OrderIndex: 12,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "Kiểu vô danh (Anonymous Type), ValueTuple và Kiểu động (dynamic)",
            TitleEn: "Anonymous Types, ValueTuple, and the 'dynamic' Keyword",
            SummaryVi: "So sánh Anonymous Type với ValueTuple khi gom dữ liệu tạm thời, đồng thời hiểu cơ chế DLR và rủi ro hiệu năng của dynamic.",
            SummaryEn: "Compare Anonymous Types against ValueTuple for ad-hoc data shaping, and understand DLR overhead and runtime risks of dynamic.",
            ContentMarkdownVi: """"
            ### 1. Kiểu vô danh (Anonymous Types)
            Anonymous Type (`new { Name = "An", Age = 28 }`) tạo ra một **class bất biến (immutable)** do trình biên dịch đặt tên nội bộ. Nó ghi đè sẵn `Equals`, `GetHashCode` và `ToString` theo giá trị thuộc tính, đồng thời hỗ trợ biểu thức `with` từ C# 10+. Trường hợp dùng chuẩn nhất là phép chiếu `Select` ngắn hạn trong LINQ.

            ### 2. Anonymous Type vs `ValueTuple`
            - **Anonymous Type**: Là `class` cấp phát trên Heap, **không thể dùng trực tiếp làm kiểu trả về rõ ràng** của method public.
            - **`ValueTuple` (`(string Name, int Age)`)**: Là `struct` trên Stack (không tốn GC), hỗ trợ giải cấu trúc `var (name, age) = ...` và cực kỳ tiện để trả nhiều giá trị từ phương thức.

            ### 3. Kiểu `dynamic` và rủi ro của DLR
            `dynamic` bỏ qua kiểm tra kiểu lúc biên dịch và đẩy việc tìm phương thức sang lúc chạy qua **Dynamic Language Runtime (DLR)**. Nó từng hữu ích khi gọi COM Office cũ, nhưng mang theo ba nhược điểm lớn: **lỗi chỉ nổ lúc runtime** (`RuntimeBinderException`), **chi phí call-site caching/reflection** làm chậm vòng lặp nóng, và **không thân thiện với Native AOT**.

            ```csharp
            // Anonymous type: immutable heap class, ideal for local LINQ projections
            var user = new { Name = "An", Role = "Admin" };
            var renamed = user with { Name = "Binh" };
            Console.WriteLine($"{renamed.Name} ({renamed.Role})");

            // ValueTuple: lightweight stack struct, safe to return from methods
            static (int Min, int Max) GetBounds(ReadOnlySpan<int> values) => (values[0], values[^1]);
            var (min, max) = GetBounds([3, 7, 12]);
            Console.WriteLine($"Range: {min}..{max}");

            // dynamic defers member lookup to runtime (avoid on hot paths and AOT)
            dynamic payload = "Hello .NET 10";
            Console.WriteLine(payload.Length);
            ```

            > **Mẹo thực chiến:** Với API boundary hoặc dữ liệu JSON linh động, hãy ưu tiên `JsonElement`/`JsonNode` thay vì `dynamic`. Khi cần trả nhiều giá trị từ hàm, chọn `ValueTuple`; nếu kiểu đó xuất hiện trong hợp đồng API public, hãy định nghĩa `record`.
            """",
            ContentMarkdownEn: """"
            ### 1. Anonymous Types
            An anonymous type (`new { Name = "Alice", Age = 28 }`) synthesizes an **immutable compiler-generated class** with value-based `Equals`, `GetHashCode`, and `ToString` plus C# 10+ `with` support. Its sweet spot is short-lived projections inside LINQ `Select` queries.

            ### 2. Anonymous Types vs `ValueTuple`
            - **Anonymous Type**: A heap-allocated reference type with an unspeakable name, so it cannot cleanly serve as a public method return type.
            - **`ValueTuple` (`(string Name, int Age)`)**: A stack-allocated value type with zero GC pressure, clean deconstruction (`var (min, max) = ...`), and first-class support as a return type.

            ### 3. `dynamic` and DLR Trade-Offs
            `dynamic` bypasses compile-time type checking and resolves members at runtime via the **Dynamic Language Runtime (DLR)**. Outside legacy COM interop, it carries real costs: typos become runtime `RuntimeBinderException` crashes, call-site caching adds CPU/memory overhead, and dynamic dispatch breaks trimming / **Native AOT**.

            ```csharp
            // Anonymous type: immutable heap class, ideal for local LINQ projections
            var user = new { Name = "Alice", Role = "Admin" };
            var renamed = user with { Name = "Bob" };
            Console.WriteLine($"{renamed.Name} ({renamed.Role})");

            // ValueTuple: lightweight stack struct, safe to return from methods
            static (int Min, int Max) GetBounds(ReadOnlySpan<int> values) => (values[0], values[^1]);
            var (min, max) = GetBounds([3, 7, 12]);
            Console.WriteLine($"Range: {min}..{max}");

            // dynamic defers member lookup to runtime (avoid on hot paths and AOT)
            dynamic payload = "Hello .NET 10";
            Console.WriteLine(payload.Length);
            ```

            > **Practical Tip:** For dynamic JSON payloads, use strongly typed models or `JsonElement`/`JsonNode` instead of `dynamic`. Pick `ValueTuple` for returning multiple values privately, and promote frequently shared shapes into named `record` types.
            """"),

        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "cac-phuong-thuc-mo-rong-extension-methods",
            OrderIndex: 8,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 8,
            TitleVi: "Phương thức mở rộng (Extension Methods) và Extension Members C# 14",
            TitleEn: "Extension Methods and C# 14 Extension Members",
            SummaryVi: "Bổ sung hàm và thuộc tính cho kiểu có sẵn mà không cần kế thừa, hiểu quy tắc ưu tiên overload, C# 14 extension block và nền tảng của LINQ.",
            SummaryEn: "Add methods and properties to existing types without inheritance, master overload resolution rules, C# 14 extension blocks, and LINQ foundations.",
            ContentMarkdownVi: """"
            ### Extension Method là gì?
            Extension method cho phép bạn thêm phương thức mới vào bất kỳ kiểu nào — kể cả kiểu `sealed` như `string` hay interface như `IEnumerable<T>` — mà không sửa mã nguồn gốc. Về bản chất, trình biên dịch chỉ biến `text.Truncate(10)` thành lời gọi tĩnh `StringExtensions.Truncate(text, 10)`.

            ### Quy tắc bắt buộc
            - Phải đặt trong một `static class` không lồng nhau.
            - Với cú pháp kinh điển, tham số đầu tiên mang từ khóa `this`.
            - Extension method **không truy cập được thành viên `private`/`protected`** của kiểu gốc, và nếu kiểu gốc có sẵn instance method cùng chữ ký thì **instance method luôn thắng**.

            ### C# 14 Extension Members & nền tảng LINQ
            **C# 14 (.NET 10)** giới thiệu khối `extension(...)`, cho phép mở rộng không chỉ **phương thức** mà cả **extension properties** và **static extension members** (ví dụ `string.EmptyFallback(...)`). Toàn bộ sức mạnh chuỗi lệnh LINQ (`Where`, `Select`, `OrderBy`) cũng được xây dựng từ extension methods trên `IEnumerable<T>` và `IQueryable<T>`.

            ```csharp
            public static class StringExtensions
            {
                // Classic extension method syntax
                public static bool HasContent(this string? input) => !string.IsNullOrWhiteSpace(input);

                // C# 14 extension block: instance extension property and method
                extension(string source)
                {
                    public bool IsBlank => string.IsNullOrWhiteSpace(source);

                    public string Truncate(int maxLength) =>
                        source.Length <= maxLength ? source : $"{source[..maxLength]}...";
                }

                // C# 14 static extension member on the string type itself
                extension(string)
                {
                    public static string EmptyFallback(string? value) =>
                        string.IsNullOrWhiteSpace(value) ? "(empty)" : value;
                }
            }

            string title = "NET 10 Architecture Guide";
            Console.WriteLine(title.HasContent());               // True
            Console.WriteLine(title.Truncate(6));                // NET 10...
            Console.WriteLine(string.EmptyFallback("   "));      // (empty)
            ```

            > **Mẹo thực chiến:** Đặt extension class trong namespace riêng rõ ràng và chỉ mở rộng những thao tác mang tính tiện ích thuần túy. Đừng viết extension trên kiểu quá rộng như `this object` vì sẽ làm ô nhiễm IntelliSense trên toàn bộ dự án.
            """",
            ContentMarkdownEn: """"
            ### What Extension Methods Solve
            Extension methods let you attach fluent helpers to types you do not own—including `sealed` types like `string` and interfaces like `IEnumerable<T>`. Under the hood, there is zero magic: `title.Truncate(6)` compiles down to a plain static call `StringExtensions.Truncate(title, 6)`.

            ### Core Rules
            - Extensions must live in a top-level `static class`.
            - In classic syntax, the first parameter specifies the receiver with the `this` modifier.
            - Extensions **cannot access `private` or `protected` members**, and an instance method with the same signature always beats an extension method during overload resolution.

            ### C# 14 Extension Members and LINQ Foundations
            **C# 14 (.NET 10)** introduces `extension(...)` blocks, unlocking **extension properties** and **static extension members** directly on the receiver type alongside methods. All of LINQ (`Where`, `Select`, `OrderBy`) relies on this exact mechanism over `IEnumerable<T>` and `IQueryable<T>`.

            ```csharp
            public static class StringExtensions
            {
                // Classic extension method syntax
                public static bool HasContent(this string? input) => !string.IsNullOrWhiteSpace(input);

                // C# 14 extension block: instance extension property and method
                extension(string source)
                {
                    public bool IsBlank => string.IsNullOrWhiteSpace(source);

                    public string Truncate(int maxLength) =>
                        source.Length <= maxLength ? source : $"{source[..maxLength]}...";
                }

                // C# 14 static extension member on the string type itself
                extension(string)
                {
                    public static string EmptyFallback(string? value) =>
                        string.IsNullOrWhiteSpace(value) ? "(empty)" : value;
                }
            }

            string title = "NET 10 Architecture Guide";
            Console.WriteLine(title.HasContent());               // True
            Console.WriteLine(title.Truncate(6));                // NET 10...
            Console.WriteLine(string.EmptyFallback("   "));      // (empty)
            ```

            > **Practical Tip:** Group extensions into cohesive namespaces and keep them side-effect free. Avoid targeting `this object` or overly generic unconstrained types, which clutter IntelliSense across every variable in your codebase.
            """"),

        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "ham-huy-qua-tai-toan-tu-indexer-static",
            OrderIndex: 9,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 11,
            TitleVi: "Hàm hủy (Finalizer), Quá tải toán tử, Indexer và Thành viên tĩnh",
            TitleEn: "Finalizers, Operator Overloading, Indexers, and Static Members",
            SummaryVi: "Phân biệt Finalizer vs IDisposable, quá tải toán tử cho Value Object, tạo indexer this[key] và quản lý trạng thái static an toàn.",
            SummaryEn: "Contrast finalizers with IDisposable, overload operators on value types, build intuitive indexers, and use static members safely.",
            ContentMarkdownVi: """"
            ### 1. Finalizer (`~Class`) vs `IDisposable`
            **Finalizer** chạy không xác định trên luồng Finalizer của GC và làm đối tượng sống sót thêm ít nhất một chu kỳ thu gom bộ nhớ. Do đó, hãy luôn ưu tiên `IDisposable` + `using` cho tài nguyên không được quản lý (file, socket, DB). Chỉ viết finalizer khi lớp trực tiếp giữ handle hệ điều hành thô (tốt hơn nữa là bọc bằng `SafeHandle`) và nhớ gọi `GC.SuppressFinalize(this)` trong `Dispose()`.

            ### 2. Quá tải toán tử (Operator Overloading)
            Các kiểu miền như `Money`, `Vector2D` hay `Percentage` trở nên tự nhiên hơn khi định nghĩa `operator +`, `operator -` (phải là `public static`). Khi quá tải `==`, bạn bắt buộc quá tải cả `!=` và đồng bộ `Equals`/`GetHashCode` — hoặc dùng `readonly record struct` để C# tự sinh phần so sánh.

            ### 3. Indexer & Thành viên Static
            **Indexer** (`public T this[int index]`) cho phép đối tượng truy cập theo cú pháp mảng `cache["k1"]`. Còn thành viên `static` thuộc về bản thân kiểu thay vì từng instance, dùng chung cho toàn tiến trình — rất hợp cho hằng số, cache bất biến hoặc factory method.

            ```csharp
            public readonly record struct Money(decimal Amount, string Currency)
            {
                public static Money operator +(Money a, Money b) =>
                    a.Currency == b.Currency
                        ? new(a.Amount + b.Amount, a.Currency)
                        : throw new InvalidOperationException("Currency mismatch.");
            }

            public sealed class MiniCache<T>
            {
                private readonly Dictionary<string, T> _store = new(StringComparer.OrdinalIgnoreCase);

                public static int DefaultLimit { get; } = 100;

                public T this[string key]
                {
                    get => _store[key];
                    set => _store[key] = value;
                }
            }

            var total = new Money(100m, "USD") + new Money(45m, "USD");
            var cache = new MiniCache<Money> { ["cart"] = total };
            Console.WriteLine($"{cache["CART"]} (limit {MiniCache<Money>.DefaultLimit})");
            ```

            > **Mẹo thực chiến:** Tránh lưu trạng thái có thể thay đổi (mutable) trong biến `static` trên ASP.NET Core vì nhiều request chạy song song sẽ gây race condition. Nếu buộc phải chia sẻ trạng thái, dùng kiểu thread-safe như `ConcurrentDictionary<TKey, TValue>` hoặc DI Singleton.
            """",
            ContentMarkdownEn: """"
            ### 1. Finalizers (`~Class`) vs `IDisposable`
            A **finalizer** runs non-deterministically on the GC finalizer thread and promotes the object into a longer-lived generation, hurting throughput. Always prefer deterministic cleanup via `IDisposable` and `using`. Only write a finalizer when wrapping raw unmanaged handles directly (even better, use `SafeHandle`), and call `GC.SuppressFinalize(this)` inside `Dispose()`.

            ### 2. Operator Overloading
            Domain value types like `Money` or `Vector2D` read cleanly with overloaded `public static` operators (`+`, `-`, `*`). If you overload `==`, you must also overload `!=` and override `Equals`/`GetHashCode`—using a `readonly record struct` generates consistent value equality automatically.

            ### 3. Indexers and Static Members
            An **indexer** (`this[string key]`) exposes array- or dictionary-style access on custom containers. `static` members belong to the type itself rather than an instance, making them ideal for shared constants, pure factories, and stateless helpers.

            ```csharp
            public readonly record struct Money(decimal Amount, string Currency)
            {
                public static Money operator +(Money a, Money b) =>
                    a.Currency == b.Currency
                        ? new(a.Amount + b.Amount, a.Currency)
                        : throw new InvalidOperationException("Currency mismatch.");
            }

            public sealed class MiniCache<T>
            {
                private readonly Dictionary<string, T> _store = new(StringComparer.OrdinalIgnoreCase);

                public static int DefaultLimit { get; } = 100;

                public T this[string key]
                {
                    get => _store[key];
                    set => _store[key] = value;
                }
            }

            var total = new Money(100m, "USD") + new Money(45m, "USD");
            var cache = new MiniCache<Money> { ["cart"] = total };
            Console.WriteLine($"{cache["CART"]} (limit {MiniCache<Money>.DefaultLimit})");
            ```

            > **Practical Tip:** Avoid mutable `static` state in ASP.NET Core services because concurrent requests will introduce race conditions. Use `ConcurrentDictionary<TKey, TValue>` or explicit DI-managed singletons whenever shared state is truly required.
            """"),

        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "lam-viec-voi-file-co-ban",
            OrderIndex: 10,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 9,
            TitleVi: "Làm việc với File cơ bản: File, Directory, Path và Bảo mật đường dẫn",
            TitleEn: "File I/O Basics: File, Directory, Path, and Safe UTF-8 Operations",
            SummaryVi: "Thao tác tệp tin đa nền tảng với Path.Combine, đọc/ghi UTF-8 bất đồng bộ và phòng chống lỗ hổng Path Traversal.",
            SummaryEn: "Perform cross-platform file operations using Path.Combine, async UTF-8 text I/O, and strict path-traversal guards.",
            ContentMarkdownVi: """"
            ### Ba lớp cốt lõi trong `System.IO`
            - **`Path`**: Ghép, tách và chuẩn hóa đường dẫn mà không cần tự nối chuỗi `/` hay `\`. Luôn dùng `Path.Combine` để chạy mượt trên Windows, Linux và macOS.
            - **`Directory`**: Tạo thư mục (`CreateDirectory` vốn idempotent — không lỗi nếu thư mục đã tồn tại) và liệt kê tệp.
            - **`File`**: Đọc/ghi nhanh tệp văn bản nhỏ bằng UTF-8 (`WriteAllTextAsync`, `ReadAllTextAsync`). Với tệp log lớn, dùng `File.ReadLinesAsync` để duyệt từng dòng thay vì nạp toàn bộ vào RAM.

            ### Phòng chống lỗ hổng Path Traversal
            Tuyệt đối không ghép thẳng tên file từ người dùng (`../../etc/passwd` hoặc `..\secret.json`) vào đường dẫn lưu trữ. Hãy chuẩn hóa bằng `Path.GetFullPath`, đảm bảo thư mục gốc kết thúc bằng `Path.DirectorySeparatorChar` (tránh trường hợp `/data/uploads-evil` lọt qua kiểm tra tiền tố `/data/uploads`), rồi kiểm tra `StartsWith`.

            ```csharp
            using System.Text;

            string baseDir = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "nettutos-notes"));
            Directory.CreateDirectory(baseDir);

            static string ResolveSafePath(string rootDir, string fileName)
            {
                string rootWithSep = rootDir.EndsWith(Path.DirectorySeparatorChar)
                    ? rootDir
                    : rootDir + Path.DirectorySeparatorChar;
                string fullPath = Path.GetFullPath(Path.Combine(rootWithSep, fileName));

                if (!fullPath.StartsWith(rootWithSep, StringComparison.OrdinalIgnoreCase))
                    throw new UnauthorizedAccessException("Path traversal detected.");

                return fullPath;
            }

            string target = ResolveSafePath(baseDir, "welcome.txt");
            await File.WriteAllTextAsync(target, "Hello UTF-8 from .NET 10!\nLine 2", Encoding.UTF8);

            await foreach (string line in File.ReadLinesAsync(target, Encoding.UTF8))
            {
                Console.WriteLine(line);
            }
            ```

            > **Mẹo thực chiến:** Trên Linux phân biệt chữ hoa/thường, dùng `OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal` cho kiểm tra tiền tố đường dẫn. Ngoài ra, ưu tiên `try/catch (IOException)` khi đọc thay vì `if (File.Exists(p))` rồi mới đọc (tránh lỗi TOCTOU race condition).
            """",
            ContentMarkdownEn: """"
            ### The Three Core `System.IO` Helpers
            - **`Path`**: Builds and normalizes paths cleanly without hardcoding `/` or `\`. Always use `Path.Combine` so code stays portable across Windows, Linux, and macOS.
            - **`Directory`**: Manages folders (`CreateDirectory` is idempotent and safe when the directory already exists) and enumerates entries.
            - **`File`**: Offers concise UTF-8 async APIs (`WriteAllTextAsync`, `ReadAllTextAsync`) for small files. For larger files, stream line by line with `File.ReadLinesAsync` instead of buffering the entire file in memory.

            ### Preventing Path Traversal
            Never pass raw user-supplied filenames (`../../etc/passwd`) straight into `Path.Combine` and open them. Canonicalize with `Path.GetFullPath`, append `Path.DirectorySeparatorChar` to the base directory (blocking sibling-prefix bypasses like `/uploads-evil` matching `/uploads`), and verify `StartsWith` before touching disk.

            ```csharp
            using System.Text;

            string baseDir = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "nettutos-notes"));
            Directory.CreateDirectory(baseDir);

            static string ResolveSafePath(string rootDir, string fileName)
            {
                string rootWithSep = rootDir.EndsWith(Path.DirectorySeparatorChar)
                    ? rootDir
                    : rootDir + Path.DirectorySeparatorChar;
                string fullPath = Path.GetFullPath(Path.Combine(rootWithSep, fileName));

                var comparison = OperatingSystem.IsWindows()
                    ? StringComparison.OrdinalIgnoreCase
                    : StringComparison.Ordinal;

                if (!fullPath.StartsWith(rootWithSep, comparison))
                    throw new UnauthorizedAccessException("Path traversal detected.");

                return fullPath;
            }

            string target = ResolveSafePath(baseDir, "welcome.txt");
            await File.WriteAllTextAsync(target, "Hello UTF-8 from .NET 10!\nLine 2", Encoding.UTF8);

            await foreach (string line in File.ReadLinesAsync(target, Encoding.UTF8))
            {
                Console.WriteLine(line);
            }
            ```

            > **Practical Tip:** Avoid check-then-act (`if (File.Exists(p))`) in concurrent services because another process may remove the file before you open it (TOCTOU). Open directly and handle `FileNotFoundException` or `IOException` cleanly.
            """"),

        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "stream-filestream-va-memorystream",
            OrderIndex: 11,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 11,
            TitleVi: "Luồng dữ liệu Stream: FileStream, MemoryStream và BufferedStream",
            TitleEn: "Data Streams: FileStream, MemoryStream, and BufferedStream",
            SummaryVi: "Xử lý tệp lớn từng chunk với FileStream bất đồng bộ, await using, MemoryStream và chiến lược đệm BufferedStream.",
            SummaryEn: "Process large payloads in constant memory using async FileStream, await using, MemoryStream, and BufferedStream buffering.",
            ContentMarkdownVi: """"
            ### Tại sao phải dùng Stream thay vì `ReadAllBytes`?
            Đọc cả tệp 2 GB bằng `File.ReadAllBytesAsync` có thể gây `OutOfMemoryException` hoặc làm sập pod Kubernetes. Mô hình **`Stream`** xử lý dữ liệu theo từng khối nhỏ (chunk), giữ mức RAM tiêu thụ ổn định bất kể tệp lớn đến đâu.

            ### Ba lớp Stream thường gặp
            - **`FileStream`**: Đọc/ghi trực tiếp vào đĩa. Nên bật `FileOptions.Asynchronous | FileOptions.SequentialScan` khi truyền tải tuần tự tệp lớn.
            - **`MemoryStream`**: Lưu tạm byte trong RAM (hữu ích khi nén/tạo PDF nhỏ hoặc test đơn vị). Nhớ đặt lại `Position = 0` sau khi ghi xong trước khi đọc lại!
            - **`BufferedStream`**: Bọc ngoài các stream chưa có bộ đệm nội bộ để gom nhiều thao tác đọc/ghi nhỏ thành ít lần gọi hệ điều hành (syscall) hơn. (Lưu ý `FileStream` hiện đại đã có sẵn buffer nội bộ nên thường không cần bọc thêm `BufferedStream`).

            ### Đóng tài nguyên bằng `await using`
            Sử dụng `await using` (`IAsyncDisposable`) để xả buffer (flush) và giải phóng file handle mà không block thread trong luồng `async`.

            ```csharp
            using System.Buffers;
            using System.Text;

            // Stage data inside a MemoryStream and rewind before reading
            await using var source = new MemoryStream(Encoding.UTF8.GetBytes("Streamed payload in chunks!"));
            string outputPath = Path.Combine(Path.GetTempPath(), "chunked-demo.bin");

            await using (var target = new FileStream(
                outputPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81_920,
                options: FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                // Rent a reusable buffer from ArrayPool to avoid LOH allocations
                byte[] buffer = ArrayPool<byte>.Shared.Rent(16);
                try
                {
                    int bytesRead;
                    while ((bytesRead = await source.ReadAsync(buffer.AsMemory(0, 16))) > 0)
                    {
                        await target.WriteAsync(buffer.AsMemory(0, bytesRead));
                    }
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(buffer);
                }
            }

            Console.WriteLine($"Wrote {new FileInfo(outputPath).Length} bytes asynchronously.");
            ```

            > **Mẹo thực chiến:** Khi sao chép thẳng từ stream này sang stream khác mà không biến đổi dữ liệu, chỉ cần gọi `await source.CopyToAsync(target, ct)`. Với `MemoryStream`, tránh gọi `ToArray()` nhiều lần vì nó tạo bản sao mới mỗi lần; hãy đọc qua `TryGetBuffer` khi có thể.
            """",
            ContentMarkdownEn: """"
            ### Why Streaming Beats `ReadAllBytes`
            Loading a 2 GB upload with `File.ReadAllBytesAsync` spikes heap memory and can trigger `OutOfMemoryException` in containerized services. **`Stream`** pipelines process bytes incrementally in fixed-size chunks, keeping RAM usage flat regardless of payload size.

            ### Common Stream Implementations
            - **`FileStream`**: Reads and writes directly on disk. Pass `FileOptions.Asynchronous | FileOptions.SequentialScan` when streaming large files sequentially.
            - **`MemoryStream`**: Buffers bytes in RAM for small intermediate payloads or unit tests. Always rewind `Position = 0` after writing before you read back.
            - **`BufferedStream`**: Wraps an unbuffered stream to coalesce many tiny reads/writes into fewer OS syscalls. (Modern `FileStream` already buffers internally, so wrapping it twice is rarely beneficial.)

            ### Async Disposal with `await using`
            Prefer `await using` (`IAsyncDisposable`) inside async workflows so final buffer flushes happen asynchronously instead of blocking thread-pool threads.

            ```csharp
            using System.Buffers;
            using System.Text;

            // Stage data inside a MemoryStream and rewind before reading
            await using var source = new MemoryStream(Encoding.UTF8.GetBytes("Streamed payload in chunks!"));
            string outputPath = Path.Combine(Path.GetTempPath(), "chunked-demo.bin");

            await using (var target = new FileStream(
                outputPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81_920,
                options: FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                // Rent a reusable buffer from ArrayPool to avoid repeated heap allocations
                byte[] buffer = ArrayPool<byte>.Shared.Rent(16);
                try
                {
                    int bytesRead;
                    while ((bytesRead = await source.ReadAsync(buffer.AsMemory(0, 16))) > 0)
                    {
                        await target.WriteAsync(buffer.AsMemory(0, bytesRead));
                    }
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(buffer);
                }
            }

            Console.WriteLine($"Wrote {new FileInfo(outputPath).Length} bytes asynchronously.");
            ```

            > **Practical Tip:** When you do not transform bytes in transit, simply call `await source.CopyToAsync(target, cancellationToken)`. On `MemoryStream`, avoid repeated `ToArray()` calls since each copies the buffer—use `TryGetBuffer` when read-only span/segment access suffices.
            """"),

        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "sortedlist-va-sorteddictionary",
            OrderIndex: 12,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "SortedList<TKey, TValue> và SortedDictionary<TKey, TValue>",
            TitleEn: "SortedList<TKey, TValue> vs SortedDictionary<TKey, TValue>",
            SummaryVi: "So sánh cấu trúc mảng đôi vs cây đỏ-đen (Red-Black Tree), độ phức tạp Big-O và mức tiêu thụ bộ nhớ để chọn đúng collection có thứ tự.",
            SummaryEn: "Compare two-array SortedList against Red-Black Tree SortedDictionary across Big-O speed, memory footprint, and access patterns.",
            ContentMarkdownVi: """"
            ### Khi nào cần collection tự sắp xếp theo Key?
            Khác với `Dictionary<TKey, TValue>` (không đảm bảo thứ tự khi duyệt), cả `SortedList<TKey, TValue>` và `SortedDictionary<TKey, TValue>` đều luôn duy trì phần tử theo thứ tự tăng dần của khóa (hoặc theo `IComparer<TKey>` tùy chỉnh). Tuy nhiên, cấu trúc dữ liệu bên trong hoàn toàn khác nhau:

            | Tiêu chí | `SortedList<K, V>` | `SortedDictionary<K, V>` |
            | :--- | :--- | :--- |
            | Cấu trúc nội bộ | 2 mảng liên tục (`keys[]`, `values[]`) | Cây nhị phân cân bằng **Red-Black Tree** |
            | Bộ nhớ | **Thấp hơn**, thân thiện cache | Cao hơn (mỗi node có 3 con trỏ + màu) |
            | Tìm kiếm theo Key | **O(log n)** (Binary Search) | **O(log n)** |
            | Thêm/Xóa ngẫu nhiên | **O(n)** (dịch chuyển mảng) | **O(log n)** |
            | Truy cập theo vị trí | `Keys[i]` / `Values[i]` trong **O(1)** | Không hỗ trợ trực tiếp |

            ### Quy tắc chọn nhanh
            - Chọn **`SortedList`** khi nạp dữ liệu **một lần (hoặc gần như đã sắp xếp sẵn)** rồi đọc/duyệt rất nhiều, hoặc cần truy cập phần tử theo chỉ số thứ `i`.
            - Chọn **`SortedDictionary`** khi **thêm/xóa ngẫu nhiên liên tục** trên tập dữ liệu lớn.

            ```csharp
            // SortedList: compact memory, fast reads, O(1) index access via Values[i]
            var rates = new SortedList<int, string>
            {
                [300] = "Standard",
                [100] = "Economy",
                [200] = "Plus"
            };
            Console.WriteLine($"First tier: {rates.Keys[0]} -> {rates.Values[0]}");

            // SortedDictionary: O(log n) inserts/removals via a Red-Black Tree
            var leaderboard = new SortedDictionary<int, string>(Comparer<int>.Create((a, b) => b.CompareTo(a)))
            {
                [1200] = "An",
                [1850] = "Binh",
                [1500] = "Chi"
            };
            foreach (var (score, player) in leaderboard)
            {
                Console.WriteLine($"{player}: {score}");
            }
            ```

            > **Mẹo thực chiến:** Nếu bạn chỉ cần thứ tự khi hiển thị cuối cùng (chứ không cần giữ sắp xếp liên tục sau từng thao tác ghi), `Dictionary<TKey, TValue>` (O(1) ghi/đọc) kết hợp sắp xếp một lần lúc xuất (`OrderBy`) thường nhanh hơn cả hai lớp trên đáng kể.
            """",
            ContentMarkdownEn: """"
            ### Keeping Keys Automatically Ordered
            Unlike `Dictionary<TKey, TValue>` (hash-based and unordered), both `SortedList<TKey, TValue>` and `SortedDictionary<TKey, TValue>` continuously maintain entries sorted by key (using default comparison or a custom `IComparer<TKey>`). Their internal data structures drive very different performance profiles:

            | Aspect | `SortedList<K, V>` | `SortedDictionary<K, V>` |
            | :--- | :--- | :--- |
            | Backing structure | Two contiguous arrays (`keys[]`, `values[]`) | Balanced **Red-Black Tree** |
            | Memory overhead | **Lower**, cache-friendly | Higher (per-node pointers + color byte) |
            | Lookup by key | **O(log n)** (binary search) | **O(log n)** |
            | Random insert / remove | **O(n)** (array element shifting) | **O(log n)** |
            | Positional indexing | `Keys[i]` / `Values[i]` in **O(1)** | Not supported |

            ### Practical Selection Rule
            - Pick **`SortedList`** when you populate data **mostly upfront (or pre-sorted)**, read/iterate heavily, care about memory density, or need index-based access.
            - Pick **`SortedDictionary`** when the dataset sees **frequent random insertions and deletions** at scale.

            ```csharp
            // SortedList: compact memory, fast reads, O(1) index access via Values[i]
            var rates = new SortedList<int, string>
            {
                [300] = "Standard",
                [100] = "Economy",
                [200] = "Plus"
            };
            Console.WriteLine($"First tier: {rates.Keys[0]} -> {rates.Values[0]}");

            // SortedDictionary: O(log n) inserts/removals via a Red-Black Tree
            var leaderboard = new SortedDictionary<int, string>(Comparer<int>.Create((a, b) => b.CompareTo(a)))
            {
                [1200] = "Alice",
                [1850] = "Bob",
                [1500] = "Carol"
            };
            foreach (var (score, player) in leaderboard)
            {
                Console.WriteLine($"{player}: {score}");
            }
            ```

            > **Practical Tip:** If you only need sorted output occasionally rather than after every mutation, inserting into a `Dictionary<TKey, TValue>` (O(1) average) and sorting once on read via `OrderBy` usually beats both sorted collections in throughput.
            """")
    ];
}
