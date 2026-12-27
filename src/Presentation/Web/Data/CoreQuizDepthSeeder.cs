using Microsoft.EntityFrameworkCore;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

/// <summary>
/// Idempotently adds 20 deeper bilingual (VI/EN) quiz questions across core and
/// advanced C#/.NET tutorials without modifying the 52-spec CurriculumQuizExpansionSeeder.
/// </summary>
public static class CoreQuizDepthSeeder
{
    private static readonly Lazy<IReadOnlyList<ExpandedQuizSpec>> AllSpecsLazy = new(BuildSpecs);

    private static readonly Lazy<Dictionary<string, ExpandedQuizSpec>> SpecsByQuestionViLazy = new(() =>
        AllSpecsLazy.Value
            .GroupBy(s => s.QuestionVi.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase));

    public static IReadOnlyList<ExpandedQuizSpec> GetAllSpecs() => AllSpecsLazy.Value;

    public static ExpandedQuizSpec? FindByQuestionVi(string? questionText) =>
        !string.IsNullOrWhiteSpace(questionText) &&
        SpecsByQuestionViLazy.Value.TryGetValue(questionText.Trim(), out var spec)
            ? spec
            : null;

    public static async Task SeedAsync(AppDbContext context)
    {
        var tutorialIdsBySlug = await context.Tutorials
            .Select(t => new { t.Id, t.Slug })
            .ToDictionaryAsync(t => t.Slug, t => t.Id, StringComparer.OrdinalIgnoreCase);

        var existingKeys = (await context.QuizQuestions
            .Where(q => q.TutorialId.HasValue)
            .Select(q => new { q.TutorialId, q.Question })
            .ToListAsync())
            .Select(x => $"{x.TutorialId}|{x.Question.Trim()}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var added = 0;
        foreach (var spec in GetAllSpecs())
        {
            if (!tutorialIdsBySlug.TryGetValue(spec.TutorialSlug, out var tutorialId))
            {
                continue;
            }

            var dedupKey = $"{tutorialId}|{spec.QuestionVi.Trim()}";
            if (existingKeys.Contains(dedupKey))
            {
                continue;
            }

            context.QuizQuestions.Add(new QuizQuestion
            {
                TutorialId = tutorialId,
                Question = spec.QuestionVi,
                OptionA = spec.OptionAVi,
                OptionB = spec.OptionBVi,
                OptionC = spec.OptionCVi,
                OptionD = spec.OptionDVi,
                CorrectOption = spec.CorrectOption,
                Explanation = spec.ExplanationVi,
                Difficulty = spec.Difficulty
            });
            existingKeys.Add(dedupKey);
            added++;
        }

        if (added > 0)
        {
            await context.SaveChangesAsync();
        }
    }

    private static IReadOnlyList<ExpandedQuizSpec> BuildSpecs() =>
    [
        new(
            "tong-quan-he-sinh-thai-dotnet-cai-dat-moi-truong",
            DifficultyLevel.Beginner,
            "Vai trò của tệp `.csproj` trong dự án .NET 10 SDK-style là gì?",
            "Chỉ lưu lịch sử commit Git của nhóm phát triển.",
            "Khai báo TargetFramework, gói NuGet (`PackageReference`), tham chiếu dự án và cờ biên dịch như `Nullable`.",
            "Thay thế hoàn toàn trình biên dịch Roslyn khi chạy `dotnet run`.",
            "Lưu dữ liệu bảng PostgreSQL dưới dạng nhị phân.",
            "B",
            "Tệp `.csproj` SDK-style khai báo cấu hình build cho MSBuild như `<TargetFramework>net10.0</TargetFramework>`, `<Nullable>enable</Nullable>`, `<PackageReference>` và `<ProjectReference>`.",
            "What is the role of the `.csproj` file in a .NET 10 SDK-style project?",
            "It only stores Git commit history for the team.",
            "It declares the target framework, NuGet `PackageReference` entries, project references, and compiler settings like `Nullable`.",
            "It replaces the Roslyn compiler when running `dotnet run`.",
            "It stores PostgreSQL table data in binary format.",
            "An SDK-style `.csproj` configures MSBuild with `<TargetFramework>net10.0</TargetFramework>`, `<Nullable>enable</Nullable>`, `<PackageReference>`, and `<ProjectReference>`."),

        new(
            "cu-phap-csharp-nen-tang-bien-kieu-du-lieu-luong-dieu-khien",
            DifficultyLevel.Beginner,
            "Khác biệt chính giữa từ khóa `var` và `dynamic` trong C# là gì?",
            "`var` được suy luận kiểu tĩnh lúc biên dịch; `dynamic` hoãn kiểm tra kiểu tới runtime.",
            "`var` có thể đổi kiểu dữ liệu của biến ở dòng sau.",
            "`dynamic` nhanh hơn `var` trong mọi vòng lặp số học.",
            "Cả hai đều không hỗ trợ IntelliSense trong IDE.",
            "A",
            "`var` vẫn là kiểu tĩnh (strong-typed) do compiler suy luận ngay khi biên dịch, trong khi `dynamic` sử dụng DLR lúc chạy và dễ phát sinh `RuntimeBinderException`.",
            "What is the key difference between `var` and `dynamic` in C#?",
            "`var` is statically inferred at compile time; `dynamic` defers type checking until runtime.",
            "`var` lets a variable change its type on later assignments.",
            "`dynamic` is faster than `var` in tight numeric loops.",
            "Neither supports IDE IntelliSense.",
            "`var` remains strongly typed via compile-time inference, whereas `dynamic` resolves members at runtime via the DLR and risks `RuntimeBinderException`."),

        new(
            "cau-truc-du-lieu-xu-ly-chuoi-list-dictionary-stringbuilder",
            DifficultyLevel.Beginner,
            "Vì sao nên dùng `StringBuilder` thay vì nối chuỗi bằng `+=` trong vòng lặp lớn?",
            "Vì `StringBuilder` chạy trực tiếp trên SQLite.",
            "Vì `string` là bất biến (immutable), nối `+=` lặp lại tạo nhiều bản sao tạm trên Heap gây áp lực GC.",
            "Vì `string` không thể lưu ký tự Unicode tiếng Việt.",
            "Vì `StringBuilder` luôn có kích thước tối đa 16 byte.",
            "B",
            "Mỗi lần nối `s += x`, CLR phải cấp phát một `string` mới và sao chép toàn bộ nội dung cũ (chi phí tổng O(n²)); `StringBuilder` tái sử dụng bộ đệm ký tự nên đạt O(n).",
            "Why should you prefer `StringBuilder` over `+=` string concatenation in large loops?",
            "Because `StringBuilder` executes inside SQLite.",
            "Because `string` is immutable, repeated `+=` allocates many intermediate copies on the Heap and increases GC pressure.",
            "Because `string` cannot hold Unicode characters.",
            "Because `StringBuilder` is capped at 16 bytes.",
            "Strings are immutable in .NET, so repeated `+=` copies prior content every iteration (O(n²)). `StringBuilder` writes into a mutable buffer in amortized O(n) time."),

        new(
            "4-tru-cot-lap-trinh-huong-doi-tuong-oop-trong-csharp",
            DifficultyLevel.Intermediate,
            "Khi nào phương thức của lớp con ghi đè (override) đúng tính đa hình trong C#?",
            "Khi dùng từ khóa `new` để che khuất phương thức của lớp cha.",
            "Khi lớp cha khai báo phương thức `private`.",
            "Khi lớp cha đánh dấu `virtual`/`abstract` và lớp con dùng `override`.",
            "Khi đổi tên phương thức ở lớp con.",
            "C",
            "Đa hình runtime (dynamic dispatch) chỉ hoạt động với `virtual`/`abstract` ở lớp cha và `override` ở lớp con. Từ khóa `new` chỉ che khuất (method hiding) theo kiểu tĩnh của biến.",
            "When does a derived class method participate in true runtime polymorphism in C#?",
            "When it uses the `new` keyword to hide the base member.",
            "When the base method is marked `private`.",
            "When the base method is `virtual`/`abstract` and the derived method uses `override`.",
            "When the derived method uses a different name.",
            "True dynamic dispatch requires `virtual`/`abstract` on the base member and `override` on the derived member; `new` performs static method hiding."),

        new(
            "interface-va-generics-trong-csharp-hien-dai",
            DifficultyLevel.Intermediate,
            "Ràng buộc `where T : class, new()` trong Generic C# yêu cầu điều gì ở kiểu `T`?",
            "`T` phải là struct có ít nhất 2 trường.",
            "`T` phải là reference type và có constructor công khai không tham số.",
            "`T` phải kế thừa từ `Exception`.",
            "`T` không được cài đặt interface nào.",
            "B",
            "Ràng buộc `class` đảm bảo `T` là kiểu tham chiếu, còn `new()` cho phép khởi tạo `new T()` bên trong hàm/lớp generic một cách an toàn kiểu.",
            "What does the generic constraint `where T : class, new()` require of type `T` in C#?",
            "`T` must be a struct with at least two fields.",
            "`T` must be a reference type with a public parameterless constructor.",
            "`T` must inherit from `Exception`.",
            "`T` cannot implement any interfaces.",
            "The `class` constraint requires a reference type and `new()` guarantees a public parameterless constructor so generic code can safely call `new T()`."),

        new(
            "linq-language-integrated-query-va-lambda-expressions",
            DifficultyLevel.Intermediate,
            "Điều gì xảy ra nếu bạn duyệt `IEnumerable<T>` trả về từ `.Where(...)` hai lần liên tiếp?",
            "Biểu thức lọc sẽ tự động cache vào Redis.",
            "Nó sẽ báo lỗi biên dịch CS0103.",
            "Truy vấn có thể được thực thi lại hai lần do deferred execution (dễ gây lặp query DB hoặc tốn CPU).",
            "Lần duyệt thứ hai luôn trả về danh sách rỗng.",
            "C",
            "LINQ `Where`/`Select` dùng thực thi trì hoãn; nếu cần duyệt nhiều lần trên cùng dữ liệu, hãy materialize một lần bằng `.ToList()` hoặc `.ToArray()`.",
            "What happens if you iterate an `IEnumerable<T>` returned by `.Where(...)` twice?",
            "Results are automatically cached in Redis.",
            "The compiler fails with CS0103.",
            "The query executes twice because of deferred execution (potentially causing duplicate DB calls or extra CPU work).",
            "The second iteration is always empty.",
            "Deferred LINQ operators re-evaluate on each enumeration. Materialize once with `.ToList()` or `.ToArray()` when iterating multiple times."),

        new(
            "lap-trinh-bat-dong-bo-async-await-trong-dotnet",
            DifficultyLevel.Intermediate,
            "Khi viết thư viện dùng chung trong .NET, mục đích của `.ConfigureAwait(false)` là gì?",
            "Tăng gấp đôi số lõi CPU.",
            "Bỏ qua ngoại lệ nếu Task thất bại.",
            "Không ép phần tiếp tục sau `await` phải quay về `SynchronizationContext` cũ, giúp giảm overhead và tránh deadlock.",
            "Biến phương thức `async` thành chạy đồng bộ hoàn toàn.",
            "C",
            "`ConfigureAwait(false)` cho phép continuation chạy trên ThreadPool bất kỳ, tránh kẹt `SynchronizationContext` khi caller lỡ gọi `.Result`/`.Wait()`.",
            "What is the purpose of `.ConfigureAwait(false)` in reusable .NET libraries?",
            "It doubles the number of CPU cores.",
            "It swallows exceptions thrown by the awaited Task.",
            "It avoids capturing the caller's `SynchronizationContext`, reducing overhead and preventing deadlocks.",
            "It converts an `async` method into synchronous code.",
            "Using `ConfigureAwait(false)` lets the continuation resume on any ThreadPool thread, avoiding `SynchronizationContext` deadlocks if a caller blocks."),

        new(
            "entity-framework-core-code-first-dbcontext-migrations",
            DifficultyLevel.Intermediate,
            "Tác dụng của `.AsNoTracking()` trên truy vấn đọc trong EF Core là gì?",
            "Xóa toàn bộ dữ liệu sau khi đọc.",
            "Tắt Change Tracker cho các entity trả về, giảm RAM và tăng tốc truy vấn chỉ đọc.",
            "Buộc EF Core luôn chạy câu lệnh UPDATE.",
            "Vô hiệu hóa tham số hóa SQL.",
            "B",
            "Với API GET/báo cáo không sửa entity, `.AsNoTracking()` tránh lưu snapshot trong Change Tracker giúp giảm đáng kể bộ nhớ và CPU.",
            "What does `.AsNoTracking()` do on read-only EF Core queries?",
            "Deletes the rows after reading them.",
            "Disables change tracking for returned entities, lowering memory use and speeding up read-only queries.",
            "Forces EF Core to issue an UPDATE statement.",
            "Disables SQL parameterization.",
            "When results won't be mutated and saved back, `.AsNoTracking()` skips snapshot creation inside the Change Tracker for faster, leaner reads."),

        new(
            "kien-truc-aspnet-core-mvc-programcs-middleware-controller",
            DifficultyLevel.Intermediate,
            "Trong pipeline middleware ASP.NET Core, vì sao thứ tự `app.UseAuthentication()` và `app.UseAuthorization()` lại quan trọng?",
            "Vì `UseAuthorization` phải chạy trước để tạo cookie.",
            "Vì `UseAuthentication` xác định danh tính `HttpContext.User` trước khi `UseAuthorization` kiểm tra quyền truy cập.",
            "Hai middleware này có thể đảo chỗ thoải mái.",
            "Chỉ cần một trong hai khi dùng HTTPS.",
            "B",
            "`UseAuthentication` giải mã cookie/JWT để gắn ClaimsPrincipal vào `HttpContext.User`; nếu `UseAuthorization` chạy trước thì luôn đánh giá là người dùng ẩn danh.",
            "Why does middleware order matter for `app.UseAuthentication()` and `app.UseAuthorization()` in ASP.NET Core?",
            "`UseAuthorization` must run first to create cookies.",
            "`UseAuthentication` populates `HttpContext.User` so `UseAuthorization` can evaluate roles and policies against the identified user.",
            "Their order has no behavioral effect.",
            "Only one is needed when HTTPS is enabled.",
            "`UseAuthentication` sets `HttpContext.User` from cookies or JWTs; running `UseAuthorization` before it evaluates requests as anonymous."),

        new(
            "xay-dung-restful-web-api-chuan-voi-aspnet-core",
            DifficultyLevel.Beginner,
            "Mã trạng thái HTTP nào chuẩn nhất khi API `POST` tạo thành công một tài nguyên mới kèm header `Location`?",
            "200 OK",
            "201 Created",
            "302 Found",
            "409 Conflict",
            "B",
            "Trong REST API, `201 Created` (via `CreatedAtAction` / `Results.Created`) báo tài nguyên đã được tạo và chỉ rõ URI mới trong header `Location`.",
            "Which HTTP status code is standard when a REST `POST` successfully creates a new resource with a `Location` header?",
            "200 OK",
            "201 Created",
            "302 Found",
            "409 Conflict",
            "Returning `201 Created` (e.g., via `CreatedAtAction` or `Results.Created`) signals creation and supplies the new resource URI in `Location`."),

        new(
            "dependency-injection-va-nguyen-ly-solid-trong-aspnet-core",
            DifficultyLevel.Intermediate,
            "Lỗi 'Captive Dependency' trong ASP.NET Core DI xảy ra khi nào?",
            "Khi đăng ký hai interface cùng lúc.",
            "Khi một service `Singleton` phụ thuộc trực tiếp vào service có vòng đời `Scoped` như `AppDbContext`.",
            "Khi dùng `AddTransient` cho helper stateless.",
            "Khi gọi `builder.Build()` hai lần.",
            "B",
            "`Singleton` sống suốt vòng đời app; giữ tham chiếu tới `Scoped` (`DbContext`) làm đối tượng không được dispose đúng request và dễ gây race condition.",
            "When does a 'Captive Dependency' bug occur in ASP.NET Core DI?",
            "When registering two interfaces together.",
            "When a `Singleton` service directly depends on a `Scoped` service such as `AppDbContext`.",
            "When registering a stateless helper as `Transient`.",
            "When calling `builder.Build()` twice.",
            "A `Singleton` lives for the app lifetime, trapping a `Scoped` dependency like `DbContext` across concurrent requests and causing disposal/threading bugs."),

        new(
            "phuong-thuc-va-tham-so-trong-csharp-ref-out-in-params",
            DifficultyLevel.Intermediate,
            "Sự khác nhau bắt buộc giữa tham số `ref` và `out` trong C# là gì?",
            "`ref` phải được khởi tạo trước khi truyền vào hàm; `out` bắt buộc phải được gán giá trị bên trong hàm trước khi return.",
            "`out` không được dùng với kiểu `int`.",
            "`ref` chỉ dùng trong hàm `static`.",
            "Không có khác biệt nào ở mức compiler.",
            "A",
            "Với `ref`, caller chịu trách nhiệm khởi tạo biến; với `out`, callee chịu trách nhiệm gán biến trước mọi nhánh return (rất phổ biến trong mẫu `TryParse`).",
            "What is the mandatory difference between `ref` and `out` parameters in C#?",
            "`ref` arguments must be initialized before the call; `out` parameters must be assigned inside the method before returning.",
            "`out` cannot be used with `int`.",
            "`ref` only works on `static` methods.",
            "There is no compiler-enforced difference.",
            "Callers must initialize `ref` arguments, whereas callees must definitely assign `out` parameters before returning (as seen in `TryParse`)."),

        new(
            "xu-ly-ngoai-le-chuyen-sau-try-catch-exception-filters",
            DifficultyLevel.Intermediate,
            "Vì sao dùng `throw;` tốt hơn `throw ex;` bên trong khối `catch`?",
            "`throw ex;` nhanh hơn nhưng dùng nhiều RAM hơn.",
            "`throw;` giữ nguyên stack trace gốc của lỗi, còn `throw ex;` ghi đè stack trace tại dòng ném lại.",
            "`throw;` chỉ hoạt động trên Linux.",
            "`throw ex;` tự động ghi log vào file.",
            "B",
            "Ghi đè stack trace bằng `throw ex;` làm mất vị trí lỗi thật khi debug trên production; hãy luôn dùng `throw;` để rethrow nguyên bản.",
            "Why is `throw;` preferred over `throw ex;` inside a `catch` block?",
            "`throw ex;` is faster but uses more RAM.",
            "`throw;` preserves the original stack trace, whereas `throw ex;` resets it to the rethrow line.",
            "`throw;` only works on Linux.",
            "`throw ex;` automatically logs to disk.",
            "Resetting the stack trace via `throw ex;` destroys the original fault location in production diagnostics. Always use bare `throw;` to rethrow."),

        new(
            "value-types-reference-types-struct-enum-nullable",
            DifficultyLevel.Intermediate,
            "Khi nào xảy ra hiện tượng Boxing trong C#?",
            "Khi gọi `string.Format` với một biến `string`.",
            "Khi gán một Value Type (như `int`, `struct`) vào `object` hoặc một interface mà nó cài đặt.",
            "Khi tạo mảng `int[]`.",
            "Khi dùng `Math.Max(a, b)`.",
            "B",
            "Boxing sao chép giá trị từ Stack (hoặc inline) lên Managed Heap bên trong một wrapper object, tăng cấp phát và áp lực GC trong vòng lặp nóng.",
            "When does boxing happen in C#?",
            "When calling `string.Format` with a `string`.",
            "When assigning a value type (e.g., `int`, `struct`) to `object` or an implemented interface.",
            "When creating an `int[]` array.",
            "When calling `Math.Max(a, b)`.",
            "Boxing wraps a value type inside a newly allocated heap object, increasing GC allocations if triggered inside hot loops."),

        new(
            "delegate-event-action-func-trong-csharp",
            DifficultyLevel.Intermediate,
            "Khác biệt giữa `Action<int, string>` và `Func<int, string>` trong C# là gì?",
            "`Action<int, string>` không trả về giá trị (`void`); `Func<int, string>` nhận `int` và trả về `string`.",
            "`Func` không thể chứa lambda expression.",
            "`Action` luôn trả về `bool`.",
            "Cả hai hoàn toàn giống nhau.",
            "A",
            "Trong `Func<..., TResult>`, tham số kiểu cuối cùng luôn là kiểu trả về; còn `Action<...>` luôn đại diện cho delegate trả về `void`.",
            "What is the difference between `Action<int, string>` and `Func<int, string>` in C#?",
            "`Action<int, string>` returns `void`; `Func<int, string>` accepts an `int` and returns a `string`.",
            "`Func` cannot hold lambda expressions.",
            "`Action` always returns `bool`.",
            "They are identical.",
            "The last generic parameter of `Func<..., TResult>` is always the return type, whereas `Action<...>` always returns `void`."),

        new(
            "modern-csharp-records-pattern-matching-switch-expressions",
            DifficultyLevel.Intermediate,
            "Biểu thức `var updated = user with { Level = 5 };` trên `record` thực hiện thao tác gì?",
            "Sửa trực tiếp thuộc tính `Level` của `user` cũ.",
            "Tạo một bản sao mới với `Level = 5` mà giữ nguyên đối tượng `user` gốc (non-destructive mutation).",
            "Xóa các trường khác của `user` về `null`.",
            "Ghi trực tiếp thay đổi xuống database.",
            "B",
            "Biểu thức `with` giúp làm việc với DTO/domain object bất biến (immutable) an toàn và ngắn gọn hơn mà không gây tác dụng phụ.",
            "What does `var updated = user with { Level = 5 };` do on a C# `record`?",
            "Mutates `user.Level` in place.",
            "Creates a shallow copy with `Level = 5` while leaving `user` unchanged (non-destructive mutation).",
            "Resets all other properties to `null`.",
            "Persists the change straight to the database.",
            "The `with` expression clones the record with selected overrides so immutable DTOs remain free of unintended side effects."),

        new(
            "quan-ly-bo-nho-gc-idisposable-span-memory",
            DifficultyLevel.Advanced,
            "Vì sao `Span<T>` không thể được dùng làm tham số cục bộ sống xuyên qua biểu thức `await`?",
            "Vì `Span<T>` chỉ hỗ trợ kiểu `byte`.",
            "Vì `Span<T>` là `ref struct` (stack-only) nên không thể lưu vào async state machine trên Heap; cần dùng `Memory<T>` thay thế.",
            "Vì `await` không hỗ trợ generics.",
            "Vì `Span<T>` là class trừu tượng.",
            "B",
            "Trình biên dịch đưa biến cục bộ xuyên qua `await` vào state machine nằm trên Heap; do `ref struct` không được sống trên Heap, hãy truyền `Memory<T>` và đọc `.Span` sau `await`.",
            "Why can't a `Span<T>` local live across an `await` boundary in C#?",
            "`Span<T>` only supports `byte` elements.",
            "`Span<T>` is a stack-only `ref struct` and cannot be hoisted into the heap-allocated async state machine; use `Memory<T>` instead.",
            "`await` forbids generic types.",
            "`Span<T>` is an abstract class.",
            "Async state machines can live on the heap, where `ref struct` instances are forbidden. Pass `Memory<T>` across `await` and slice `.Span` synchronously."),

        new(
            "da-luong-song-song-task-parallel-library-channels-cancellation",
            DifficultyLevel.Advanced,
            "Ưu điểm của `Channel.CreateBounded<T>(...)` so với `CreateUnbounded<T>()` trong hệ thống producer-consumer là gì?",
            "Tắt hoàn toàn cơ chế `async/await`.",
            "Áp dụng backpressure giới hạn bộ nhớ khi producer ghi nhanh hơn consumer đọc.",
            "Lưu tự động mọi message vào SQL Server.",
            "Loại bỏ nhu cầu xử lý lỗi.",
            "B",
            "Bounded channel ngăn RAM tăng vô hạn khi burst traffic bằng cách áp dụng chế độ `FullMode` (`Wait`, `DropOldest`, `DropWrite`, `DropNewest`).",
            "What advantage does `Channel.CreateBounded<T>(...)` offer over `CreateUnbounded<T>()` in producer-consumer pipelines?",
            "It disables `async/await` entirely.",
            "It enforces backpressure and bounds memory when producers outpace consumers.",
            "It automatically persists messages to SQL Server.",
            "It eliminates exception handling.",
            "A bounded channel prevents unbounded memory growth during traffic bursts via `BoundedChannelFullMode` (`Wait`, `DropOldest`, `DropWrite`, `DropNewest`)."),

        new(
            "toi-uu-truy-van-hieu-nang-ef-core-asnotracking-loading",
            DifficultyLevel.Advanced,
            "Khi eager-load nhiều collection navigation độc lập trong EF Core, tùy chọn nào giúp tránh Cartesian explosion?",
            "`.AsSplitQuery()`",
            "`.IgnoreQueryFilters()`",
            "`.EnsureDeleted()`",
            "`.ExecuteDelete()`",
            "A",
            "`.AsSplitQuery()` tách 1 câu JOIN khổng lồ thành nhiều câu SELECT riêng biệt theo từng collection, giảm mạnh số dòng trùng lặp truyền qua mạng.",
            "Which EF Core option prevents Cartesian explosion when eager-loading multiple independent collection navigations?",
            "`.AsSplitQuery()`",
            "`.IgnoreQueryFilters()`",
            "`.EnsureDeleted()`",
            "`.ExecuteDelete()`",
            "`.AsSplitQuery()` splits a large multi-JOIN query into separate SELECT queries per collection, avoiding duplicated parent data over the wire."),

        new(
            "minimal-apis-aspnet-core-high-performance-endpoints",
            DifficultyLevel.Intermediate,
            "Vì sao `TypedResults.Ok(data)` thường được ưa chuộng hơn `Results.Ok(data)` trong Minimal APIs?",
            "Vì `TypedResults` trả kiểu mạnh (`Ok<T>`), giúp OpenAPI/Swagger suy luận schema tự động và unit test assert kiểu dễ dàng.",
            "Vì `Results.Ok` không hỗ trợ JSON.",
            "Vì `TypedResults` tự động cache kết quả vào Redis.",
            "Vì `TypedResults` chỉ chạy được trên Windows.",
            "A",
            "`TypedResults` trả về kiểu cụ thể thay vì `IResult`, vừa giàu thông tin metadata cho OpenAPI vừa dễ kiểm chứng trực tiếp trong unit test mà không cần mock HTTP context.",
            "Why is `TypedResults.Ok(data)` generally preferred over `Results.Ok(data)` in ASP.NET Core Minimal APIs?",
            "`TypedResults` returns strongly typed results (`Ok<T>`), enabling automatic OpenAPI metadata inference and cleaner unit testing.",
            "`Results.Ok` cannot serialize JSON.",
            "`TypedResults` caches responses in Redis automatically.",
            "`TypedResults` only runs on Windows.",
            "`TypedResults` exposes concrete result types instead of opaque `IResult`, improving OpenAPI schema generation and unit-test assertions.")
    ];
}
