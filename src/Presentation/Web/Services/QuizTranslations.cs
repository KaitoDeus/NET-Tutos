using NET_Tutos.Models.Entities;

namespace NET_Tutos.Services;

public static class QuizTranslations
{
    public record QuizTransItem(string QuestionEn, string OptionAEn, string OptionBEn, string OptionCEn, string OptionDEn, string ExplanationEn);

    private static readonly Dictionary<int, QuizTransItem> ById = new()
    {
        [1] = new(
            "Which component in .NET architecture is responsible for automatic memory management (Garbage Collection) and compiling Intermediate Language (IL) into machine code?",
            "BCL (Base Class Library)",
            "CLR (Common Language Runtime)",
            "MSBuild Tool",
            "SDK CLI",
            "CLR (Common Language Runtime) is the virtual execution environment of .NET, managing Garbage Collection, JIT compilation, and type safety."
        ),
        [2] = new(
            "Which command in the .NET CLI is used to execute a .NET project directly from the command line?",
            "dotnet build",
            "dotnet start",
            "dotnet run",
            "dotnet execute",
            "The 'dotnet run' command builds (if changes detected) and immediately launches the project."
        ),
        [3] = new(
            "In C#, which data type is recommended for financial and monetary calculations to avoid floating-point errors?",
            "float",
            "double",
            "decimal",
            "long",
            "The 'decimal' type provides 128-bit high precision without binary floating-point rounding errors, making it ideal for currency and finance."
        ),
        [4] = new(
            "Why should you use StringBuilder instead of the '+' operator for string concatenation in large loops?",
            "Because '+' produces syntax errors in C#",
            "Because strings in C# are immutable; repeated concatenation creates excessive objects on the heap",
            "Because StringBuilder automatically encodes strings to UTF-32",
            "Because strings only support a maximum length of 256 characters",
            "Strings in C# are immutable. Each '+' concatenation creates a new allocation on the Heap. StringBuilder uses a mutable internal buffer, drastically reducing memory allocations."
        ),
        [5] = new(
            "In C#, which keyword is used in a parent class method to permit child classes to override its behavior?",
            "static",
            "virtual",
            "sealed",
            "const",
            "The 'virtual' keyword marks a base class method as overrideable by derived classes using the 'override' keyword."
        ),
        [6] = new(
            "In LINQ, which of the following methods triggers Immediate Execution of the query?",
            "Where()",
            "Select()",
            "OrderBy()",
            "ToList()",
            "Where, Select, and OrderBy use Deferred Execution. Calling ToList(), ToArray(), FirstOrDefault(), or iterating via foreach triggers immediate query execution."
        ),
        [7] = new(
            "In EF Core, which method optimizes read-only query performance by disabling change tracking?",
            "AsReadOnly()",
            "AsNoTracking()",
            "WithoutTracking()",
            "DisableTracker()",
            "AsNoTracking() instructs EF Core not to track entity modifications in DbContext, significantly saving memory and CPU for read-only queries."
        ),
        [8] = new(
            "In ASP.NET Core Middleware pipeline, what is the correct ordering between Authentication and Authorization?",
            "UseAuthorization() must precede UseAuthentication()",
            "UseAuthentication() must precede UseAuthorization()",
            "These middlewares can be placed in any order",
            "No need to call UseAuthentication() if UseAuthorization() is present",
            "You must first authenticate who the user is (Authentication) before evaluating what permissions they have (Authorization)."
        ),
        [9] = new(
            "In ASP.NET Core, EF Core's DbContext is typically registered with which service lifetime?",
            "Transient",
            "Scoped",
            "Singleton",
            "Static",
            "DbContext is recommended to be registered as Scoped so that each HTTP request receives its own DbContext instance, preventing concurrency conflicts across requests."
        )
    };

    private static readonly Dictionary<string, QuizTransItem> ByQuestionText = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Độ phức tạp tra cứu trung bình của Dictionary<TKey, TValue> trong .NET là bao nhiêu?"] = new(
            "What is the average lookup time complexity of Dictionary<TKey, TValue> in .NET?",
            "O(n)", "O(log n)", "O(1)", "O(n log n)",
            "Dictionary uses a hash table internally, giving O(1) average-case lookups."),
        ["Cấu trúc dữ liệu nào trong .NET 6+ được tối ưu sẵn để giải bài toán Top-K hoặc Dijkstra?"] = new(
            "Which built-in .NET 6+ data structure is optimized for Top-K and Dijkstra problems?",
            "LinkedList<T>", "PriorityQueue<TElement, TPriority>", "ObservableCollection<T>", "BitArray",
            "PriorityQueue<TElement, TPriority> uses a binary min-heap providing O(log n) enqueue/dequeue."),
        ["Điểm khác biệt chính giữa Memoization và Tabulation trong Quy hoạch động là gì?"] = new(
            "What is the main difference between Memoization and Tabulation in Dynamic Programming?",
            "Memoization is iterative bottom-up, Tabulation is recursive top-down",
            "Memoization is top-down recursion with caching, Tabulation is iterative bottom-up",
            "Neither caches intermediate results",
            "Tabulation applies only to graphs",
            "Memoization caches recursive subproblems top-down, whereas Tabulation fills a table iteratively bottom-up."),
        ["Lớp nào trong .NET giúp triển khai Singleton thread-safe và khởi tạo lười (lazy) gọn gàng nhất?"] = new(
            "Which .NET type implements a clean, thread-safe lazy Singleton?",
            "Task<T>", "Lazy<T>", "WeakReference<T>", "SpinWait",
            "Lazy<T> defaults to LazyThreadSafetyMode.ExecutionAndPublication for safe single initialization."),
        ["Design Pattern nào cho phép bổ sung logging hoặc caching quanh một service mà không sửa code gốc của service đó?"] = new(
            "Which Design Pattern adds logging or caching around a service without modifying the service's original code?",
            "Singleton", "Decorator", "Prototype", "Builder",
            "Decorator wraps the same interface to intercept calls with cross-cutting behavior."),
        ["Trong kiến trúc CQRS, mục đích chính của việc tách Command và Query là gì?"] = new(
            "In CQRS architecture, what is the primary goal of separating Commands and Queries?",
            "Reduce file count in the project",
            "Separate write (state-changing) and read (query) models to optimize and scale independently",
            "Eliminate relational databases completely",
            "Replace the HTTP protocol",
            "CQRS separates mutations and queries so reads, caching, and writes scale independently."),
        ["Khi nào việc kết hợp Dapper cùng EF Core mang lại lợi ích rõ rệt nhất?"] = new(
            "When does pairing Dapper with EF Core deliver the biggest benefit?",
            "When there is only one tiny settings table",
            "When using EF Core for migrations/complex writes and Dapper for high-throughput SQL reads",
            "When avoiding SQL entirely",
            "When no database is used",
            "Dapper maps raw SQL with minimal overhead, making it ideal for hot read paths alongside EF Core."),
        ["Tính năng nào của EF Core giúp tự động loại bỏ các bản ghi IsDeleted = true khỏi mọi truy vấn LINQ?"] = new(
            "Which EF Core feature automatically excludes IsDeleted = true rows from every LINQ query?",
            "Global Query Filter (HasQueryFilter)", "Explicit Loading", "Change Tracker Snapshot", "Ambient Transaction",
            "HasQueryFilter attaches a model-level predicate applied automatically to queries on that entity."),
        ["Ưu thế cốt lõi của Apache Kafka so với hàng đợi thông điệp RabbitMQ truyền thống là gì?"] = new(
            "What is Apache Kafka's core advantage over traditional RabbitMQ message queues?",
            "Requires no disk storage",
            "Persists an immutable commit log letting multiple consumer groups replay events at high throughput",
            "Automatically compiles C# code",
            "Runs only on Windows",
            "Kafka retains partitioned event logs by offset, supporting replay and horizontal consumer scaling."),
        ["Transactional Outbox Pattern giải quyết vấn đề kinh điển nào trong hệ thống Microservices?"] = new(
            "Which classic Microservices problem does the Transactional Outbox Pattern solve?",
            "CSS layout bugs",
            "Ensuring DB writes and broker event publishing stay atomic without losing events on crashes",
            "Increasing Docker image size",
            "HTTPS encryption",
            "Outbox stores outgoing events inside the same DB transaction before a relay publishes them reliably."),
        ["gRPC trong .NET 10 đạt hiệu năng cao hơn REST/JSON nội bộ chủ yếu nhờ yếu tố nào?"] = new(
            "What primarily makes gRPC in .NET 10 faster than internal REST/JSON calls?",
            "Using XML instead of JSON",
            "HTTP/2 multiplexing combined with binary Protobuf serialization",
            "Running over unverified UDP",
            "Disabling TLS encryption",
            "Binary Protobuf keeps payloads compact while HTTP/2 multiplexes concurrent streams on one connection."),
        ["Trạng thái 'Open' của Circuit Breaker trong Polly nhằm mục đích gì?"] = new(
            "What is the purpose of the 'Open' state in Polly's Circuit Breaker?",
            "Send twice as many requests",
            "Fail fast and temporarily stop calling an unhealthy downstream service to prevent cascading failures",
            "Delete all application logs",
            "Disable authentication",
            "An open circuit gives struggling dependencies time to recover before testing with Half-Open probes."),
        ["Trong CLR .NET, đối tượng có kích thước từ khoảng bao nhiêu byte trở lên sẽ được cấp phát thẳng vào Large Object Heap (LOH)?"] = new(
            "In the .NET CLR, objects starting around what size are allocated directly on the Large Object Heap (LOH)?",
            "8 KB", "32 KB", "85,000 bytes", "10 MB",
            "Objects >= 85,000 bytes bypass Gen 0/1 and land directly on the LOH."),
        ["Tại sao Span<T> không thể dùng trực tiếp làm trường (field) của một class thông thường hoặc xuyên qua await?"] = new(
            "Why cannot Span<T> be stored as a normal class field or kept across an await?",
            "Because Span<T> is an enum",
            "Because Span<T> is a stack-only ref struct ensuring memory safety without heap allocation",
            "Because Span<T> only holds strings",
            "Because the compiler forbids it in public methods",
            "ref structs cannot escape to the heap; use Memory<T> across async boundaries."),
        ["Lợi ích chính của việc sử dụng Multi-stage Dockerfile khi đóng gói ứng dụng .NET 10 là gì?"] = new(
            "What is the primary benefit of a Multi-stage Dockerfile when packaging a .NET 10 app?",
            "Installs Visual Studio into the production container",
            "Separates the build SDK from the lean runtime image, reducing size and attack surface",
            "Runs containers as root by default",
            "Eliminates health probes",
            "Only published artifacts are copied into the runtime stage (Alpine/Chiseled), excluding SDK tools.")
    };

    private static QuizTransItem? FindTranslation(int id, string? questionText)
    {
        if (ById.TryGetValue(id, out var item)) return item;
        if (!string.IsNullOrWhiteSpace(questionText))
        {
            var trimmed = questionText.Trim();
            if (ByQuestionText.TryGetValue(trimmed, out item)) return item;
            var expanded = NET_Tutos.Data.CurriculumQuizExpansionSeeder.FindByQuestionVi(trimmed)
                ?? NET_Tutos.Data.CoreQuizDepthSeeder.FindByQuestionVi(trimmed)
                ?? NET_Tutos.Data.DeepDomainQuizSeeder.FindByQuestionVi(trimmed);
            if (expanded != null)
            {
                return new QuizTransItem(
                    expanded.QuestionEn,
                    expanded.OptionAEn,
                    expanded.OptionBEn,
                    expanded.OptionCEn,
                    expanded.OptionDEn,
                    expanded.ExplanationEn);
            }
        }
        return null;
    }

    public static string GetQuestionText(this QuizQuestion? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.QuestionEn; }
        return q.Question ?? string.Empty;
    }

    public static string GetOptionA(this QuizQuestion? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionAEn; }
        return q.OptionA ?? string.Empty;
    }

    public static string GetOptionB(this QuizQuestion? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionBEn; }
        return q.OptionB ?? string.Empty;
    }

    public static string GetOptionC(this QuizQuestion? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionCEn; }
        return q.OptionC ?? string.Empty;
    }

    public static string GetOptionD(this QuizQuestion? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionDEn; }
        return q.OptionD ?? string.Empty;
    }

    public static string GetExplanation(this QuizQuestion? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.ExplanationEn; }
        return q.Explanation ?? string.Empty;
    }

    public static string GetQuestionText(this NET_Tutos.Models.ViewModels.QuizItemViewModel? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.QuestionId, q.Question); if (item != null) return item.QuestionEn; }
        return q.Question ?? string.Empty;
    }

    public static string GetOptionA(this NET_Tutos.Models.ViewModels.QuizItemViewModel? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.QuestionId, q.Question); if (item != null) return item.OptionAEn; }
        return q.OptionA ?? string.Empty;
    }

    public static string GetOptionB(this NET_Tutos.Models.ViewModels.QuizItemViewModel? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.QuestionId, q.Question); if (item != null) return item.OptionBEn; }
        return q.OptionB ?? string.Empty;
    }

    public static string GetOptionC(this NET_Tutos.Models.ViewModels.QuizItemViewModel? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.QuestionId, q.Question); if (item != null) return item.OptionCEn; }
        return q.OptionC ?? string.Empty;
    }

    public static string GetOptionD(this NET_Tutos.Models.ViewModels.QuizItemViewModel? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.QuestionId, q.Question); if (item != null) return item.OptionDEn; }
        return q.OptionD ?? string.Empty;
    }

    public static string GetExplanation(this NET_Tutos.Models.ViewModels.QuizItemViewModel? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.QuestionId, q.Question); if (item != null) return item.ExplanationEn; }
        return q.Explanation ?? string.Empty;
    }

    public static string GetQuestionText(this NET_Tutos.Models.ViewModels.ExamQuestionItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.QuestionEn; }
        return q.Question ?? string.Empty;
    }

    public static string GetOptionA(this NET_Tutos.Models.ViewModels.ExamQuestionItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionAEn; }
        return q.OptionA ?? string.Empty;
    }

    public static string GetOptionB(this NET_Tutos.Models.ViewModels.ExamQuestionItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionBEn; }
        return q.OptionB ?? string.Empty;
    }

    public static string GetOptionC(this NET_Tutos.Models.ViewModels.ExamQuestionItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionCEn; }
        return q.OptionC ?? string.Empty;
    }

    public static string GetOptionD(this NET_Tutos.Models.ViewModels.ExamQuestionItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionDEn; }
        return q.OptionD ?? string.Empty;
    }

    public static string GetQuestionText(this NET_Tutos.Models.ViewModels.ExamQuestionResultItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.QuestionEn; }
        return q.Question ?? string.Empty;
    }

    public static string GetOptionA(this NET_Tutos.Models.ViewModels.ExamQuestionResultItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionAEn; }
        return q.OptionA ?? string.Empty;
    }

    public static string GetOptionB(this NET_Tutos.Models.ViewModels.ExamQuestionResultItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionBEn; }
        return q.OptionB ?? string.Empty;
    }

    public static string GetOptionC(this NET_Tutos.Models.ViewModels.ExamQuestionResultItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionCEn; }
        return q.OptionC ?? string.Empty;
    }

    public static string GetOptionD(this NET_Tutos.Models.ViewModels.ExamQuestionResultItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.OptionDEn; }
        return q.OptionD ?? string.Empty;
    }

    public static string GetExplanation(this NET_Tutos.Models.ViewModels.ExamQuestionResultItem? q, bool isEn)
    {
        if (q == null) return string.Empty;
        if (isEn) { var item = FindTranslation(q.Id, q.Question); if (item != null) return item.ExplanationEn; }
        return q.Explanation ?? string.Empty;
    }
}