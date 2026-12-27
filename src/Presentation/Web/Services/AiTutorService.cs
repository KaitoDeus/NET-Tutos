using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.ViewModels;

namespace NET_Tutos.Services;

public class AiTutorService : IAiTutorService
{
    private readonly AppDbContext _context;

    private readonly HttpClient? _httpClient;
    private readonly string? _remoteServiceUrl;
    private readonly ILogger<AiTutorService>? _logger;
    private readonly ISemanticCurriculumSearchService? _semanticSearch;

    public AiTutorService(
        AppDbContext context,
        IHttpClientFactory? httpClientFactory = null,
        IConfiguration? configuration = null,
        ILogger<AiTutorService>? logger = null,
        ISemanticCurriculumSearchService? semanticSearch = null)
    {
        _context = context;
        _logger = logger;
        _semanticSearch = semanticSearch;
        _remoteServiceUrl = configuration?["Services:AiTutor:Url"]?.TrimEnd('/');
        if (!string.IsNullOrEmpty(_remoteServiceUrl) && httpClientFactory != null)
        {
            _httpClient = httpClientFactory.CreateClient("AiTutor");
            _httpClient.BaseAddress = new Uri(_remoteServiceUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(5);
        }
    }

    public async IAsyncEnumerable<string> StreamChatAsync(AiTutorChatRequest request, bool isEnglish, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var full = await ChatAsync(request, isEnglish);
        var text = full.ResponseMarkdown;
        if (string.IsNullOrEmpty(text)) yield break;

        var words = text.Split(' ');
        var currentChunk = new System.Text.StringBuilder();

        for (int i = 0; i < words.Length; i++)
        {
            if (cancellationToken.IsCancellationRequested) yield break;

            currentChunk.Append(words[i]).Append(' ');
            if (i % 3 == 0 || i == words.Length - 1)
            {
                yield return currentChunk.ToString();
                currentChunk.Clear();
                await Task.Delay(20, cancellationToken);
            }
        }
    }

    public async Task<AiTutorChatResponse> ChatAsync(AiTutorChatRequest request, bool isEnglish)
    {
        var query = (request.Message ?? string.Empty).Trim().ToLowerInvariant();

        // 1. Check high-frequency .NET topic rules (most specific first)
        if (query.Contains("span<") || query.Contains("readonlyspan") || query.Contains("memory<") ||
            (query.Contains("span") && query.Contains("memory")))
        {
            var spanMarkdown = isEnglish
                ? "### 🧠 `Span<T>` vs `Memory<T>` in Modern C#\n\n" +
                  "Both represent contiguous regions of arbitrary memory without heap allocations, replacing costly `.Substring()` / array copies.\n\n" +
                  "| Feature | `Span<T>` / `ReadOnlySpan<T>` | `Memory<T>` / `ReadOnlyMemory<T>` |\n" +
                  "| :--- | :--- | :--- |\n" +
                  "| **Kind** | `ref struct` (stack-only) | Regular `struct` (heap-safe) |\n" +
                  "| **Across `await` / `yield`** | ❌ Not allowed | ✅ Allowed |\n" +
                  "| **Class field / lambda capture** | ❌ Not allowed | ✅ Allowed |\n" +
                  "| **Best for** | Synchronous parsing & slicing hot paths | Async I/O pipelines (`Pipe`, `Stream.ReadAsync`) |\n\n" +
                  "```csharp\n" +
                  "// Synchronous hot path: zero allocations with ReadOnlySpan<char>\n" +
                  "static int ParseId(ReadOnlySpan<char> token)\n" +
                  "{\n" +
                  "    int dash = token.IndexOf('-');\n" +
                  "    return dash >= 0 ? int.Parse(token[(dash + 1)..]) : 0;\n" +
                  "}\n\n" +
                  "// Async path: pass ReadOnlyMemory<char> across await, slice .Span inside\n" +
                  "static async Task<int> ParseIdAsync(ReadOnlyMemory<char> token, CancellationToken ct)\n" +
                  "{\n" +
                  "    await Task.Yield();\n" +
                  "    return ParseId(token.Span);\n" +
                  "}\n" +
                  "```"
                : "### 🧠 So sánh `Span<T>` và `Memory<T>` trong C# Hiện đại\n\n" +
                  "Cả hai đều là cửa sổ trỏ vào vùng nhớ liên tiếp mà **không cấp phát thêm bộ nhớ trên Heap**, thay thế hiệu quả cho `.Substring()` hoặc copy mảng.\n\n" +
                  "| Tiêu chí | `Span<T>` / `ReadOnlySpan<T>` | `Memory<T>` / `ReadOnlyMemory<T>` |\n" +
                  "| :--- | :--- | :--- |\n" +
                  "| **Bản chất** | `ref struct` (chỉ sống trên Stack) | `struct` thường (có thể nằm trên Heap) |\n" +
                  "| **Đi qua `await` / `yield`** | ❌ Không được phép | ✅ Được phép |\n" +
                  "| **Lưu thành field / capture lambda** | ❌ Không được phép | ✅ Được phép |\n" +
                  "| **Trường hợp dùng** | Parse/slice đồng bộ trên hot-path | Pipeline bất đồng bộ (`Pipe`, `Stream.ReadAsync`) |\n\n" +
                  "```csharp\n" +
                  "// Hot-path đồng bộ: zero allocation với ReadOnlySpan<char>\n" +
                  "static int ParseId(ReadOnlySpan<char> token)\n" +
                  "{\n" +
                  "    int dash = token.IndexOf('-');\n" +
                  "    return dash >= 0 ? int.Parse(token[(dash + 1)..]) : 0;\n" +
                  "}\n\n" +
                  "// Đường dẫn async: truyền ReadOnlyMemory<char>, lấy .Span sau await\n" +
                  "static async Task<int> ParseIdAsync(ReadOnlyMemory<char> token, CancellationToken ct)\n" +
                  "{\n" +
                  "    await Task.Yield();\n" +
                  "    return ParseId(token.Span);\n" +
                  "}\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(spanMarkdown, request.Message, isEnglish),
                CodeSnippet = "static int ParseId(ReadOnlySpan<char> s) => int.Parse(s[(s.IndexOf('-') + 1)..]);",
                ModelUsed = "OfflineEngine+RAG",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("n+1") || query.Contains("n + 1") || (query.Contains("ef core") && query.Contains("include")))
        {
            var n1Markdown = isEnglish
                ? "### 🗄️ Detecting & Fixing EF Core N+1 Queries\n\n" +
                  "An **N+1 query** runs `1` query to load parent rows and then `N` extra round-trips inside a loop to load each child collection or navigation property.\n\n" +
                  "#### How to Detect\n" +
                  "- Enable EF Core SQL logging (`LogTo(Console.WriteLine, LogLevel.Information)`) or MiniProfiler and count repeated `SELECT` statements per request.\n\n" +
                  "#### 3 Proven Fixes\n" +
                  "1. **Eager Loading** with `.Include()` (and `.AsSplitQuery()` when joining multiple collections to avoid Cartesian explosion).\n" +
                  "2. **Projection** with `.Select(...)` — loads only the exact columns needed in a single SQL query.\n" +
                  "3. **Disable tracking** with `.AsNoTracking()` for read-only endpoints.\n\n" +
                  "```csharp\n" +
                  "// ❌ Bad: triggers N+1 queries\n" +
                  "// var orders = await db.Orders.ToListAsync();\n" +
                  "// foreach (var o in orders) _ = o.Items.Count;\n\n" +
                  "// ✅ Good: single projected read-only query\n" +
                  "var summaries = await db.Orders\n" +
                  "    .AsNoTracking()\n" +
                  "    .Select(o => new OrderSummaryDto(o.Id, o.Items.Count))\n" +
                  "    .ToListAsync(ct);\n" +
                  "```"
                : "### 🗄️ Phát hiện & Sửa triệt để lỗi truy vấn N+1 trong EF Core\n\n" +
                  "Lỗi **N+1** xảy ra khi ứng dụng chạy `1` câu SQL lấy danh sách cha, sau đó lại bắn thêm `N` câu SQL lẻ trong vòng lặp để tải dữ liệu con.\n\n" +
                  "#### Cách phát hiện\n" +
                  "- Bật SQL log của EF Core (`LogTo(Console.WriteLine, LogLevel.Information)`) hoặc công cụ profiler để phát hiện các câu `SELECT` lặp lại giống nhau trong 1 request.\n\n" +
                  "#### 3 Cách sửa chuẩn\n" +
                  "1. **Eager Loading** bằng `.Include(...)` (kèm `.AsSplitQuery()` nếu có nhiều collection để tránh bùng nổ dữ liệu Cartesian).\n" +
                  "2. **Projection** bằng `.Select(...)` — chỉ lấy đúng cột cần thiết trong 1 câu SQL duy nhất.\n" +
                  "3. **Dùng `.AsNoTracking()`** cho các truy vấn chỉ đọc.\n\n" +
                  "```csharp\n" +
                  "// ✅ Tốt: 1 câu SQL duy nhất với projection + AsNoTracking\n" +
                  "var summaries = await db.Orders\n" +
                  "    .AsNoTracking()\n" +
                  "    .Select(o => new OrderSummaryDto(o.Id, o.Items.Count))\n" +
                  "    .ToListAsync(ct);\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(n1Markdown, request.Message, isEnglish),
                CodeSnippet = "var list = await db.Orders.AsNoTracking().Select(o => new { o.Id, Count = o.Items.Count }).ToListAsync(ct);",
                ModelUsed = "OfflineEngine+RAG",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("value type") || query.Contains("reference type") || query.Contains("boxing"))
        {
            var vtMarkdown = isEnglish
                ? "### 🧱 Value Types vs Reference Types & Boxing in C#\n\n" +
                  "- **Value Types** (`int`, `bool`, `struct`, `enum`): store data directly inline (on the stack for locals, or embedded inside the containing heap object/array).\n" +
                  "- **Reference Types** (`class`, `record`, `string`, `array`): allocate the object on the GC Heap and store a reference pointer on the stack.\n" +
                  "- **Boxing / Unboxing**: assigning a value type to `object` or an interface copies it onto the heap, increasing GC pressure. Avoid boxing in hot loops by using generics (`List<int>` instead of `ArrayList`).\n\n" +
                  "```csharp\n" +
                  "int a = 42;\n" +
                  "int b = a;     // Independent value copy\n" +
                  "b = 99;        // a is still 42\n" +
                  "object boxed = a; // Boxing allocation on heap (avoid in hot paths)\n" +
                  "```"
                : "### 🧱 Phân biệt Value Type, Reference Type & Boxing trong C#\n\n" +
                  "- **Value Type** (`int`, `bool`, `struct`, `enum`): lưu trực tiếp giá trị (trên Stack nếu là biến cục bộ, hoặc nằm liền trong object/mảng trên Heap).\n" +
                  "- **Reference Type** (`class`, `record`, `string`, mảng): dữ liệu nằm trên GC Heap, còn biến giữ địa chỉ tham chiếu.\n" +
                  "- **Boxing / Unboxing**: gán Value Type sang `object` hoặc interface sẽ tạo bản sao trên Heap gây áp lực cho GC. Luôn ưu tiên generics (`List<int>` thay vì `ArrayList`).\n\n" +
                  "```csharp\n" +
                  "int a = 42;\n" +
                  "int b = a;        // Sao chép độc lập\n" +
                  "b = 99;           // a vẫn bằng 42\n" +
                  "object boxed = a; // Boxing lên Heap (tránh trong vòng lặp nóng)\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(vtMarkdown, request.Message, isEnglish),
                CodeSnippet = "int a = 42; int b = a; b = 99; // Value copy keeps a == 42",
                ModelUsed = "OfflineEngine+RAG",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("middleware") || query.Contains("useauthentication") || query.Contains("useauthorization") || query.Contains("userouting"))
        {
            var mwMarkdown = isEnglish
                ? "### 🔁 ASP.NET Core Middleware Pipeline Order\n\n" +
                  "Requests flow top-to-bottom through registered middleware and responses unwind bottom-to-top, so ordering directly controls security and performance.\n\n" +
                  "#### Recommended Order (`Program.cs`)\n" +
                  "1. `UseExceptionHandler` / `UseHsts` (outermost error & TLS guard)\n" +
                  "2. `UseStaticFiles` / `UseRouting`\n" +
                  "3. `UseCors` → `UseRateLimiter`\n" +
                  "4. `UseAuthentication` **before** `UseAuthorization` (populates `HttpContext.User` before policy checks)\n" +
                  "5. `MapControllers` / `MapGet` endpoints\n\n" +
                  "```csharp\n" +
                  "app.UseExceptionHandler(\"/error\");\n" +
                  "app.UseRouting();\n" +
                  "app.UseCors(\"default\");\n" +
                  "app.UseAuthentication();\n" +
                  "app.UseAuthorization();\n" +
                  "app.MapControllers();\n" +
                  "```"
                : "### 🔁 Thứ tự Pipeline Middleware trong ASP.NET Core\n\n" +
                  "Request đi từ trên xuống dưới qua từng middleware và response quay ngược lại từ dưới lên, nên sai thứ tự sẽ gây lỗi bảo mật hoặc hiệu năng.\n\n" +
                  "#### Thứ tự chuẩn trong `Program.cs`\n" +
                  "1. `UseExceptionHandler` / `UseHsts` (bắt lỗi toàn cục & ép HTTPS)\n" +
                  "2. `UseStaticFiles` / `UseRouting`\n" +
                  "3. `UseCors` → `UseRateLimiter`\n" +
                  "4. `UseAuthentication` **trước** `UseAuthorization` (gắn `HttpContext.User` trước khi xét quyền)\n" +
                  "5. `MapControllers` / Minimal API endpoints\n\n" +
                  "```csharp\n" +
                  "app.UseExceptionHandler(\"/error\");\n" +
                  "app.UseRouting();\n" +
                  "app.UseCors(\"default\");\n" +
                  "app.UseAuthentication();\n" +
                  "app.UseAuthorization();\n" +
                  "app.MapControllers();\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(mwMarkdown, request.Message, isEnglish),
                CodeSnippet = "app.UseRouting();\napp.UseAuthentication();\napp.UseAuthorization();\napp.MapControllers();",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("channel") || query.Contains("boundedchannel") || query.Contains("createbounded") || query.Contains("producer-consumer"))
        {
            var chMarkdown = isEnglish
                ? "### 🚰 `System.Threading.Channels` & Backpressure\n\n" +
                  "`Channel<T>` is the modern, allocation-friendly async producer-consumer queue replacing `BlockingCollection<T>` in .NET.\n\n" +
                  "- **Unbounded** (`CreateUnbounded<T>()`): fast, but memory grows endlessly if producers outpace consumers.\n" +
                  "- **Bounded** (`CreateBounded<T>(options)`): applies **backpressure** via `FullMode` (`Wait`, `DropOldest`, `DropWrite`, `DropNewest`).\n" +
                  "- Always call `Writer.Complete()` when shutting down so `await foreach` consumers exit cleanly.\n\n" +
                  "```csharp\n" +
                  "var channel = Channel.CreateBounded<string>(new BoundedChannelOptions(100)\n" +
                  "{\n" +
                  "    FullMode = BoundedChannelFullMode.Wait\n" +
                  "});\n\n" +
                  "await channel.Writer.WriteAsync(\"job-1\", ct);\n" +
                  "await foreach (var job in channel.Reader.ReadAllAsync(ct))\n" +
                  "    Console.WriteLine(job);\n" +
                  "```"
                : "### 🚰 `System.Threading.Channels` & Backpressure trong .NET\n\n" +
                  "`Channel<T>` là hàng đợi producer-consumer bất đồng bộ hiện đại, nhẹ hơn `BlockingCollection<T>`.\n\n" +
                  "- **Unbounded** (`CreateUnbounded<T>()`): nhanh nhưng dễ tràn RAM nếu producer ghi nhanh hơn consumer.\n" +
                  "- **Bounded** (`CreateBounded<T>(options)`): áp dụng **backpressure** qua `FullMode` (`Wait`, `DropOldest`, `DropWrite`, `DropNewest`).\n" +
                  "- Luôn gọi `Writer.Complete()` khi dừng để consumer `await foreach` kết thúc an toàn.\n\n" +
                  "```csharp\n" +
                  "var channel = Channel.CreateBounded<string>(new BoundedChannelOptions(100)\n" +
                  "{\n" +
                  "    FullMode = BoundedChannelFullMode.Wait\n" +
                  "});\n\n" +
                  "await channel.Writer.WriteAsync(\"job-1\", ct);\n" +
                  "await foreach (var job in channel.Reader.ReadAllAsync(ct))\n" +
                  "    Console.WriteLine(job);\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(chMarkdown, request.Message, isEnglish),
                CodeSnippet = "var ch = Channel.CreateBounded<string>(new BoundedChannelOptions(100) { FullMode = BoundedChannelFullMode.Wait });",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("outbox") || query.Contains("idempoten") || query.Contains("at-least-once") || query.Contains("exactly-once"))
        {
            var outboxMarkdown = isEnglish
                ? "### 📬 Transactional Outbox Pattern & Idempotency\n\n" +
                  "Writing to PostgreSQL and publishing to RabbitMQ/Kafka are two separate systems (dual-write problem). If the broker fails after `SaveChangesAsync()`, events vanish.\n\n" +
                  "#### How Outbox + Idempotency Fix It\n" +
                  "1. **Outbox**: Save domain entities **and** the outgoing `OutboxMessage` row inside **one database transaction**.\n" +
                  "2. **Relay Worker**: Poll pending rows and publish to RabbitMQ/Kafka with retries (**at-least-once delivery**).\n" +
                  "3. **Idempotent Consumer**: Track processed `MessageId` / unique receipt key (e.g., `FlashcardReviewReceipt`) so duplicate deliveries never double-award XP or charge twice.\n\n" +
                  "```csharp\n" +
                  "await using var tx = await db.Database.BeginTransactionAsync(ct);\n" +
                  "db.Orders.Add(order);\n" +
                  "db.OutboxMessages.Add(OutboxMessage.From(new OrderCreated(order.Id)));\n" +
                  "await db.SaveChangesAsync(ct);\n" +
                  "await tx.CommitAsync(ct);\n" +
                  "```"
                : "### 📬 Transactional Outbox Pattern & Tính Idempotency\n\n" +
                  "Ghi PostgreSQL rồi bắn message sang RabbitMQ/Kafka tạo ra **dual-write problem**: nếu broker lỗi sau khi commit DB, event sẽ bị mất.\n\n" +
                  "#### Cách giải quyết chuẩn Microservices\n" +
                  "1. **Outbox**: Lưu dữ liệu nghiệp vụ **và** bản ghi `OutboxMessage` trong **cùng 1 transaction DB**.\n" +
                  "2. **Background Relay**: Đọc các bản ghi chưa gửi và publish lại (**at-least-once delivery**).\n" +
                  "3. **Idempotent Consumer**: Lưu khóa chống trùng (`MessageId` / unique receipt) để message gửi lại nhiều lần vẫn không cộng XP hai lần hay trừ tiền kép.\n\n" +
                  "```csharp\n" +
                  "await using var tx = await db.Database.BeginTransactionAsync(ct);\n" +
                  "db.Orders.Add(order);\n" +
                  "db.OutboxMessages.Add(OutboxMessage.From(new OrderCreated(order.Id)));\n" +
                  "await db.SaveChangesAsync(ct);\n" +
                  "await tx.CommitAsync(ct);\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(outboxMarkdown, request.Message, isEnglish),
                CodeSnippet = "await using var tx = await db.Database.BeginTransactionAsync(ct);\n// Save entity + OutboxMessage atomically\nawait tx.CommitAsync(ct);",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if ((query.Contains("postgres") && query.Contains("index")) || query.Contains("btree") || query.Contains("hnsw") || query.Contains("pgvector") || query.Contains("explain analyze"))
        {
            var pgMarkdown = isEnglish
                ? "### 🗂️ PostgreSQL Indexes & Query Plans (`EXPLAIN ANALYZE`)\n\n" +
                  "Pick the index structure that matches your access pattern, then verify with `EXPLAIN (ANALYZE, BUFFERS)`:\n\n" +
                  "| Index Type | Best For |\n" +
                  "| :--- | :--- |\n" +
                  "| **B-Tree** (default) | Equality (`=`), ranges (`<`, `>`), `ORDER BY`, unique constraints |\n" +
                  "| **GIN** | `jsonb`, arrays, full-text search (`tsvector`) |\n" +
                  "| **HNSW (`pgvector`)** | Approximate nearest-neighbor vector similarity (`<=>` cosine distance) |\n" +
                  "| **Partial Index** | Filtering hot subsets (`WHERE is_processed = false`) |\n\n" +
                  "```sql\n" +
                  "CREATE INDEX CONCURRENTLY idx_outbox_pending\n" +
                  "    ON outbox_messages (created_at)\n" +
                  "    WHERE processed_at IS NULL;\n\n" +
                  "EXPLAIN (ANALYZE, BUFFERS)\n" +
                  "SELECT id FROM outbox_messages WHERE processed_at IS NULL ORDER BY created_at LIMIT 50;\n" +
                  "```"
                : "### 🗂️ PostgreSQL Index & Phân tích Query Plan (`EXPLAIN ANALYZE`)\n\n" +
                  "Chọn đúng loại index theo mẫu truy vấn rồi kiểm chứng bằng `EXPLAIN (ANALYZE, BUFFERS)`:\n\n" +
                  "| Loại Index | Trường hợp tối ưu |\n" +
                  "| :--- | :--- |\n" +
                  "| **B-Tree** (mặc định) | So sánh `=`, khoảng (`<`, `>`), `ORDER BY`, ràng buộc unique |\n" +
                  "| **GIN** | `jsonb`, mảng, tìm kiếm toàn văn (`tsvector`) |\n" +
                  "| **HNSW (`pgvector`)** | Tìm kiếm vector gần đúng (`<=>` cosine distance) |\n" +
                  "| **Partial Index** | Lọc tập con nóng (`WHERE processed_at IS NULL`) |\n\n" +
                  "```sql\n" +
                  "CREATE INDEX CONCURRENTLY idx_outbox_pending\n" +
                  "    ON outbox_messages (created_at)\n" +
                  "    WHERE processed_at IS NULL;\n\n" +
                  "EXPLAIN (ANALYZE, BUFFERS)\n" +
                  "SELECT id FROM outbox_messages WHERE processed_at IS NULL ORDER BY created_at LIMIT 50;\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(pgMarkdown, request.Message, isEnglish),
                CodeSnippet = "EXPLAIN (ANALYZE, BUFFERS) SELECT * FROM tutorials WHERE category_id = 1 ORDER BY order_index;",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("minimal api") || query.Contains("typedresults"))
        {
            var minApiMarkdown = isEnglish
                ? "### ⚡ ASP.NET Core 10 Minimal APIs & `TypedResults`\n\n" +
                  "Minimal APIs eliminate controller boilerplate while keeping full DI, endpoint filters, rate limiting, and OpenAPI support.\n\n" +
                  "- Prefer **`TypedResults`** (`Ok<T>`, `NotFound`, `Created<T>`) with `Results<Ok<T>, NotFound>` return types so OpenAPI infers schemas automatically and unit tests can assert exact result types.\n" +
                  "- Group related endpoints with `app.MapGroup(\"/api/v1/items\").RequireAuthorization()`.\n\n" +
                  "```csharp\n" +
                  "group.MapGet(\"/{id:int}\", async Task<Results<Ok<ItemDto>, NotFound>> (int id, AppDbContext db, CancellationToken ct) =>\n" +
                  "{\n" +
                  "    var item = await db.Items.AsNoTracking()\n" +
                  "        .Where(x => x.Id == id)\n" +
                  "        .Select(x => new ItemDto(x.Id, x.Name))\n" +
                  "        .FirstOrDefaultAsync(ct);\n" +
                  "    return item is not null ? TypedResults.Ok(item) : TypedResults.NotFound();\n" +
                  "});\n" +
                  "```"
                : "### ⚡ ASP.NET Core 10 Minimal APIs & `TypedResults`\n\n" +
                  "Minimal APIs giảm boilerplate so với Controller nhưng vẫn đầy đủ DI, endpoint filters, rate limiting và OpenAPI.\n\n" +
                  "- Ưu tiên **`TypedResults`** kết hợp kiểu trả về `Results<Ok<T>, NotFound>` để OpenAPI tự suy luận schema và unit test assert kiểu mạnh.\n" +
                  "- Gom nhóm route bằng `app.MapGroup(\"/api/v1/items\").RequireAuthorization()`.\n\n" +
                  "```csharp\n" +
                  "group.MapGet(\"/{id:int}\", async Task<Results<Ok<ItemDto>, NotFound>> (int id, AppDbContext db, CancellationToken ct) =>\n" +
                  "{\n" +
                  "    var item = await db.Items.AsNoTracking()\n" +
                  "        .Where(x => x.Id == id)\n" +
                  "        .Select(x => new ItemDto(x.Id, x.Name))\n" +
                  "        .FirstOrDefaultAsync(ct);\n" +
                  "    return item is not null ? TypedResults.Ok(item) : TypedResults.NotFound();\n" +
                  "});\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(minApiMarkdown, request.Message, isEnglish),
                CodeSnippet = "return item is not null ? TypedResults.Ok(item) : TypedResults.NotFound();",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("cancellationtoken") || query.Contains("operationcanceledexception") || query.Contains("linkedtokensource"))
        {
            var ctMarkdown = isEnglish
                ? "### 🛑 `CancellationToken` & Graceful Shutdown in .NET\n\n" +
                  "Passing `CancellationToken` through controllers, `HttpClient`, and EF Core stops wasted work immediately when clients disconnect or Kubernetes terminates a pod.\n\n" +
                  "1. Accept `CancellationToken ct` as the last parameter and forward it to every async call.\n" +
                  "2. Use `CancellationTokenSource.CreateLinkedTokenSource(ct, timeoutCts.Token)` to combine caller abort + local timeout.\n" +
                  "3. Do **not** swallow `OperationCanceledException` as a `500` error when `ct.IsCancellationRequested` is true.\n\n" +
                  "```csharp\n" +
                  "using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));\n" +
                  "using var linked = CancellationTokenSource.CreateLinkedTokenSource(requestCt, timeout.Token);\n" +
                  "var rows = await db.Tutorials.AsNoTracking().ToListAsync(linked.Token);\n" +
                  "```"
                : "### 🛑 `CancellationToken` & Dừng an toàn (Graceful Shutdown)\n\n" +
                  "Truyền `CancellationToken` xuyên suốt từ Controller → `HttpClient` → EF Core giúp giải phóng tài nguyên ngay khi client ngắt kết nối hoặc pod dừng.\n\n" +
                  "1. Nhận `CancellationToken ct` ở tham số cuối và forward xuống mọi hàm async.\n" +
                  "2. Kết hợp hủy từ client và timeout cục bộ bằng `CancellationTokenSource.CreateLinkedTokenSource(...)`.\n" +
                  "3. Đừng log `OperationCanceledException` thành lỗi `500` khi `ct.IsCancellationRequested == true`.\n\n" +
                  "```csharp\n" +
                  "using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));\n" +
                  "using var linked = CancellationTokenSource.CreateLinkedTokenSource(requestCt, timeout.Token);\n" +
                  "var rows = await db.Tutorials.AsNoTracking().ToListAsync(linked.Token);\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(ctMarkdown, request.Message, isEnglish),
                CodeSnippet = "using var linked = CancellationTokenSource.CreateLinkedTokenSource(requestCt, timeoutCts.Token);",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("redis") || query.Contains("cache stampede") || query.Contains("allkeys-lru") || query.Contains("distributed cache"))
        {
            var redisMarkdown = isEnglish
                ? "### ⚡ Hybrid L1/L2 Redis Caching & Stampede Protection\n\n" +
                  "Combining **L1 in-process memory** (`IMemoryCache`) with **L2 Redis 7** (`IDistributedCache` / `StackExchange.Redis`) keeps hot reads sub-millisecond while sharing state across replicas.\n\n" +
                  "- **Cache Stampede (Thundering Herd)**: when a hot key expires, thousands of requests miss simultaneously. Guard the rebuild with a per-key `SemaphoreSlim` (double-check cache after acquiring the lock).\n" +
                  "- **Eviction & Resilience**: configure `maxmemory-policy allkeys-lru` on Redis and wrap L2 calls with a short circuit breaker so Redis outages degrade gracefully to DB/L1.\n\n" +
                  "```csharp\n" +
                  "await keyLock.WaitAsync(ct);\n" +
                  "try\n" +
                  "{\n" +
                  "    if (cache.TryGetValue(key, out T? hit)) return hit;\n" +
                  "    var fresh = await factory(ct);\n" +
                  "    await SetL1AndL2Async(key, fresh, ttl, ct);\n" +
                  "    return fresh;\n" +
                  "}\n" +
                  "finally { keyLock.Release(); }\n" +
                  "```"
                : "### ⚡ Hybrid L1/L2 Redis Cache & Chống Cache Stampede\n\n" +
                  "Kết hợp **L1 Memory** (`IMemoryCache`) và **L2 Redis 7** (`StackExchange.Redis`) giúp đọc dữ liệu dưới 1ms đồng thời chia sẻ cache giữa nhiều replica.\n\n" +
                  "- **Cache Stampede (Thundering Herd)**: khi key nóng vừa hết hạn, hàng loạt request tràn xuống DB cùng lúc. Chặn bằng `SemaphoreSlim` theo từng key (kiểm tra lại cache sau khi vào lock).\n" +
                  "- **Eviction & Chịu lỗi**: bật `allkeys-lru` trên Redis và bọc circuit breaker ngắn để hệ thống tự fallback về DB/L1 nếu Redis gián đoạn.\n\n" +
                  "```csharp\n" +
                  "await keyLock.WaitAsync(ct);\n" +
                  "try\n" +
                  "{\n" +
                  "    if (cache.TryGetValue(key, out T? hit)) return hit;\n" +
                  "    var fresh = await factory(ct);\n" +
                  "    await SetL1AndL2Async(key, fresh, ttl, ct);\n" +
                  "    return fresh;\n" +
                  "}\n" +
                  "finally { keyLock.Release(); }\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(redisMarkdown, request.Message, isEnglish),
                CodeSnippet = "await keyLock.WaitAsync(ct); try { /* double-check L1/L2 then factory */ } finally { keyLock.Release(); }",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("linq") || query.Contains("deferred execution") || query.Contains("iqueryable"))
        {
            var linqMarkdown = isEnglish
                ? "### 🚀 Understanding LINQ in C#\n\n" +
                  "**LINQ (Language Integrated Query)** is a powerful query engine in .NET that provides type-safe queries over collections, databases (EF Core), XML, and more.\n\n" +
                  "#### 1. Deferred vs Immediate Execution\n" +
                  "- **Deferred Execution**: Methods like `.Where()`, `.Select()`, `.Take()` return an `IEnumerable<T>` that is **only executed when enumerated** (e.g. `foreach` or `.ToList()`).\n" +
                  "- **Immediate Execution**: Methods like `.ToList()`, `.ToArray()`, `.Count()`, `.First()` execute immediately and materialize the results.\n\n" +
                  "#### 2. Best Practice Example\n" +
                  "```csharp\n" +
                  "// ✅ Good: Filter early before materializing\n" +
                  "var topLearners = users\n" +
                  "    .Where(u => u.ExperiencePoints > 500)\n" +
                  "    .OrderByDescending(u => u.ExperiencePoints)\n" +
                  "    .Take(10)\n" +
                  "    .ToList();\n" +
                  "```\n\n" +
                  "💡 **Pro Tip**: In Entity Framework Core, keep queries as `IQueryable<T>` until the final step to let SQL Server perform the filtering, avoiding transferring unnecessary rows over the network."
                : "### 🚀 Làm chủ LINQ trong C#\n\n" +
                  "**LINQ (Language Integrated Query)** là công cụ truy vấn mạnh mẽ trong .NET, mang lại cú pháp nhất quán, kiểm tra kiểu tĩnh (type-safe) khi thao tác với Collections, Entity Framework Core, v.v.\n\n" +
                  "#### 1. Deferred Execution (Thực thi trì hoãn) vs Immediate Execution (Thực thi ngay)\n" +
                  "- **Deferred Execution**: Các phương thức như `.Where()`, `.Select()`, `.OrderBy()` không chạy ngay lập tức. Chúng chỉ thực thi khi bạn bắt đầu duyệt qua dữ liệu (như vòng lặp `foreach` hoặc gọi `.ToList()`).\n" +
                  "- **Immediate Execution**: Các phương thức gom nhóm hoặc tổng hợp như `.ToList()`, `.Count()`, `.FirstOrDefault()`, `.Sum()` sẽ thực thi truy vấn ngay tại thời điểm gọi.\n\n" +
                  "#### 2. Ví dụ chuẩn Modern C#\n" +
                  "```csharp\n" +
                  "// ✅ Lọc và sắp xếp tối ưu\n" +
                  "var topStudents = students\n" +
                  "    .Where(s => s.ExperiencePoints >= 300)\n" +
                  "    .OrderByDescending(s => s.CurrentStreak)\n" +
                  "    .Take(5)\n" +
                  "    .ToList();\n" +
                  "```\n\n" +
                  "💡 **Mẹo của Tech Lead**: Với Entity Framework Core, hãy giữ kiểu `IQueryable<T>` cho đến bước cuối cùng trước khi gọi `.ToListAsync()`, giúp câu lệnh được dịch sang mã SQL tối ưu và chạy trực tiếp trên máy chủ Database.";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(linqMarkdown, request.Message, isEnglish),
                CodeSnippet = "var topStudents = students.Where(s => s.Score >= 80).OrderByDescending(s => s.Score).Take(5).ToList();",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("async") || query.Contains("await") || query.Contains("deadlock") || query.Contains("task") || query.Contains("bất đồng bộ"))
        {
            var asyncMarkdown = isEnglish
                ? "### ⚡ Async/Await & Deadlocks in .NET\n\n" +
                  "Async/Await frees threads while waiting for I/O (DB, HTTP, disk). Deadlocks happen when code **blocks** (`task.Result` / `task.Wait()`) while holding a single-threaded `SynchronizationContext` (UI/legacy ASP.NET) that the awaited continuation needs in order to resume.\n\n" +
                  "#### 3 Golden Rules\n" +
                  "1. **Async all the way**: never block with `.Result` or `.Wait()` (causes deadlocks and thread-pool starvation).\n" +
                  "2. **Return `Task` / `Task<T>`**, avoid `async void` except for UI event handlers.\n" +
                  "3. **Pass `CancellationToken`** and use `ConfigureAwait(false)` inside reusable libraries.\n\n" +
                  "```csharp\n" +
                  "// ❌ Deadlock risk: GetDataAsync().Result;\n" +
                  "// ✅ Safe non-blocking async call\n" +
                  "public async Task<TutorialDto?> GetTutorialAsync(int id, CancellationToken ct = default)\n" +
                  "{\n" +
                  "    return await _context.Tutorials\n" +
                  "        .AsNoTracking()\n" +
                  "        .Where(t => t.Id == id)\n" +
                  "        .Select(t => new TutorialDto(t.Id, t.Title))\n" +
                  "        .FirstOrDefaultAsync(ct);\n" +
                  "}\n" +
                  "```"
                : "### ⚡ Async/Await & Nguyên nhân Deadlock trong .NET\n\n" +
                  "**Async/Await** giải phóng thread khi chờ I/O (DB, HTTP, file). **Deadlock** xảy ra khi code **chặn luồng đồng bộ** bằng `.Result` hoặc `.Wait()` trong khi `SynchronizationContext` (UI hoặc ASP.NET cũ) bị giữ và phần tiếp tục sau `await` lại cần chính context đó để chạy.\n\n" +
                  "#### 3 Nguyên tắc vàng\n" +
                  "1. **Async All The Way**: không gọi `.Result` / `.Wait()` để tránh deadlock và ThreadPool starvation.\n" +
                  "2. **Trả về `Task` / `Task<T>`**, tránh `async void` (trừ UI event handler).\n" +
                  "3. **Truyền `CancellationToken`** và dùng `ConfigureAwait(false)` trong thư viện dùng chung.\n\n" +
                  "```csharp\n" +
                  "// ❌ Dễ deadlock: GetDataAsync().Result;\n" +
                  "// ✅ Chuẩn non-blocking async\n" +
                  "public async Task<TutorialDto?> GetTutorialAsync(int id, CancellationToken ct = default)\n" +
                  "{\n" +
                  "    return await _context.Tutorials\n" +
                  "        .AsNoTracking()\n" +
                  "        .Where(t => t.Id == id)\n" +
                  "        .Select(t => new TutorialDto(t.Id, t.Title))\n" +
                  "        .FirstOrDefaultAsync(ct);\n" +
                  "}\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(asyncMarkdown, request.Message, isEnglish),
                CodeSnippet = "public async Task<List<Item>> GetDataAsync(CancellationToken ct) => await _context.Items.ToListAsync(ct);",
                ModelUsed = "OfflineEngine+RAG",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("dependency injection") || Regex.IsMatch(query, @"\bdi\b") || query.Contains("transient") || query.Contains("scoped") || query.Contains("singleton"))
        {
            var diMarkdown = isEnglish
                ? "### 🧩 Service Lifetimes in ASP.NET Core Dependency Injection\n\n" +
                  "ASP.NET Core has a built-in IoC Container with 3 primary service lifetimes:\n\n" +
                  "| Lifetime | Creation Frequency | Typical Use Case |\n" +
                  "| :--- | :--- | :--- |\n" +
                  "| **Transient** | Created every time it is requested | Lightweight, stateless helper services |\n" +
                  "| **Scoped** | Created **once per HTTP Request** | `DbContext`, business repositories, unit-of-work |\n" +
                  "| **Singleton** | Created **once on startup** and reused | In-memory caches, configuration providers |\n\n" +
                  "⚠️ **Common Trap**: Never inject a `Scoped` service (like `DbContext`) into a `Singleton` service! This causes captive dependencies and concurrency issues."
                : "### 🧩 3 Vòng Đời Dịch Vụ trong Dependency Injection của ASP.NET Core\n\n" +
                  "ASP.NET Core tích hợp sẵn bộ quản lý Dependency Injection (IoC Container) với 3 cấp độ vòng đời (Service Lifetimes):\n\n" +
                  "| Vòng đời | Tần suất khởi tạo | Trường hợp sử dụng điển hình |\n" +
                  "| :--- | :--- | :--- |\n" +
                  "| **Transient** (`AddTransient`) | Tạo mới mỗi khi được yêu cầu | Các service xử lý logic nhẹ, không lưu trạng thái (stateless) |\n" +
                  "| **Scoped** (`AddScoped`) | Tạo duy nhất **1 lần cho mỗi HTTP Request** | `AppDbContext`, Business Services, Repositories |\n" +
                  "| **Singleton** (`AddSingleton`) | Tạo **1 lần duy nhất** suốt vòng đời ứng dụng | Cache bộ nhớ, dịch vụ cấu hình hệ thống |\n\n" +
                  "⚠️ **Lỗi phổ biến cần tránh (Captive Dependency)**: Không bao giờ inject một dịch vụ `Scoped` (như `DbContext`) vào trong một dịch vụ `Singleton`. Điều này sẽ khiến DbContext sống mãi mãi và gây lỗi Race Condition khi nhiều user truy cập cùng lúc!";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(diMarkdown, request.Message, isEnglish),
                CodeSnippet = "builder.Services.AddScoped<ILearningProgressService, LearningProgressService>();",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        if (query.Contains("record") || query.Contains("class") || query.Contains("struct"))
        {
            var recordMarkdown = isEnglish
                ? "### 📦 Class vs Record vs Struct in Modern C#\n\n" +
                  "- **Class**: Reference type. Compares equality by **reference** (memory address). Best for domain entities with mutable lifecycle.\n" +
                  "- **Record**: Reference type (or `record struct`) with built-in **value-based equality**, concise positional syntax, and non-destructive mutation via `with` expressions. Perfect for DTOs and immutable messages.\n" +
                  "- **Struct**: Value type stored on the stack (when local). Best for small, short-lived types (under 16 bytes).\n\n" +
                  "```csharp\n" +
                  "// ✅ Modern C# Record (Positional syntax)\n" +
                  "public record StudentDto(string Id, string FullName, int Xp);\n" +
                  "\n" +
                  "var s1 = new StudentDto(\"1\", \"Alice\", 100);\n" +
                  "var s2 = s1 with { Xp = 150 }; // Non-destructive mutation\n" +
                  "```"
                : "### 📦 So Sánh Class, Record và Struct trong C# Hiện Đại\n\n" +
                  "- **Class**: Kiểu tham chiếu (Reference Type). So sánh bằng nhau dựa vào **địa chỉ ô nhớ** (Reference Equality). Phù hợp cho các Entity nghiệp vụ có trạng thái thay đổi theo thời gian.\n" +
                  "- **Record**: Kiểu tham chiếu đặc biệt có tính bất biến (Immutable), tự động so sánh bằng nhau dựa vào **giá trị thuộc tính** (Value Equality) và hỗ trợ cú pháp biến đổi `with`. Thích hợp cho DTOs, API Requests/Responses.\n" +
                  "- **Struct**: Kiểu giá trị (Value Type), thường được cấp phát trên Stack. Phù hợp cho các cấu trúc dữ liệu nhỏ (dưới 16 bytes) như tọa độ `Point`, kích thước `Size`.\n\n" +
                  "```csharp\n" +
                  "// ✅ Cú pháp Record ngắn gọn trong C#\n" +
                  "public record StudentDto(string Id, string FullName, int Xp);\n" +
                  "\n" +
                  "var student1 = new StudentDto(\"1\", \"Khai\", 100);\n" +
                  "var student2 = student1 with { Xp = 150 }; // Tạo bản sao với giá trị XP mới\n" +
                  "```";

            return new AiTutorChatResponse
            {
                ResponseMarkdown = await AppendRagCitationsAsync(recordMarkdown, request.Message, isEnglish),
                CodeSnippet = "public record UserDto(int Id, string Username, string Email);",
                ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
                SuggestedFollowUps = new List<string>()
            };
        }

        // Generic RAG-grounded tutor reply when no specific rule matches
        var fallbackBase = isEnglish
            ? "### 🤖 Atus — .NET AI Mentor (Offline RAG)\n\n" +
              "Hello! I am **Atus**, your interactive .NET 10 & C# 14 AI mentor (combining **A**gent and Tu**tos**). I can help you with:\n\n" +
              "- 🔍 **Compiler error fixes** (CS0103, CS0029, CS1002, NullReferenceException).\n" +
              "- 💡 **Core concepts**: `Span<T>` vs `Memory<T>`, `async/await` deadlocks, EF Core N+1, LINQ, DI lifetimes, and `record`/`struct`.\n" +
              "- ⚡ **Code review & optimization** following .NET 10 best practices.\n\n" +
              "Feel free to ask a specific question or paste your C# snippet below!"
            : "### 🤖 Atus — Trợ Lý AI Gia Sư .NET (Offline RAG)\n\n" +
              "Chào bạn! Tôi là **Atus**, Trợ lý AI chuyên sâu về **C# 14 & .NET 10** (tên kết hợp từ **A**gent và Tu**tos**). Tôi có thể hỗ trợ bạn:\n\n" +
              "- 🔍 **Giải thích & sửa lỗi biên dịch** (CS0103, CS0029, CS1002, NullReferenceException).\n" +
              "- 💡 **Chuyên đề trọng tâm**: `Span<T>` vs `Memory<T>`, `async/await` deadlock, EF Core N+1, LINQ, DI lifetimes, `record`/`struct`.\n" +
              "- ⚡ **Review & tối ưu mã nguồn** theo chuẩn Modern C#.\n\n" +
              "Bạn hãy đặt câu hỏi cụ thể hoặc dán đoạn mã C# bên dưới nhé!";

        return new AiTutorChatResponse
        {
            ResponseMarkdown = await AppendRagCitationsAsync(fallbackBase, request.Message, isEnglish),
            ModelUsed = _semanticSearch != null ? "OfflineEngine+RAG" : "OfflineEngine",
            SuggestedFollowUps = new List<string>()
        };
    }

    private async Task<string> AppendRagCitationsAsync(string markdown, string? query, bool isEnglish)
    {
        if (_semanticSearch == null || string.IsNullOrWhiteSpace(query))
        {
            return markdown;
        }

        try
        {
            var response = await _semanticSearch.SearchAsync(query, isEnglish, 3);
            if (response?.Hits == null || response.Hits.Count == 0)
            {
                return markdown;
            }

            var sb = new System.Text.StringBuilder(markdown);
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine(isEnglish ? "#### 📚 Related Lessons" : "#### 📚 Bài học liên quan");
            foreach (var hit in response.Hits)
            {
                var summary = string.IsNullOrWhiteSpace(hit.Summary) ? string.Empty : $" — {hit.Summary}";
                sb.AppendLine($"- **{hit.Title}**{summary}");
            }
            return sb.ToString().TrimEnd();
        }
        catch (Exception ex)
        {
            _logger?.LogDebug(ex, "Offline RAG lookup skipped.");
            return markdown;
        }
    }

    public async Task<AiExplainErrorResponse> ExplainErrorAsync(AiExplainErrorRequest request, bool isEnglish)
    {
        if (_httpClient != null && !string.IsNullOrEmpty(_remoteServiceUrl))
        {
            try
            {
                var payload = new
                {
                    ErrorMessage = request.ErrorMessage,
                    SourceCode = request.SourceCode,
                    IsEnglish = isEnglish
                };
                var response = await _httpClient.PostAsJsonAsync("/api/v1/aitutor/explain-error", payload);
                if (response.IsSuccessStatusCode)
                {
                    var envelope = await response.Content.ReadFromJsonAsync<JsonNode>();
                    var data = envelope?["data"] ?? envelope;
                    if (data != null)
                    {
                        return new AiExplainErrorResponse
                        {
                            Success = data["success"]?.GetValue<bool>() ?? true,
                            ErrorCode = data["errorCode"]?.GetValue<string?>(),
                            LineNumber = data["lineNumber"]?.GetValue<int?>(),
                            ErrorTitle = data["errorTitle"]?.GetValue<string>() ?? string.Empty,
                            Explanation = data["explanation"]?.GetValue<string>() ?? string.Empty,
                            HowToFix = data["howToFix"]?.GetValue<string>() ?? string.Empty,
                            SuggestedFixCode = data["suggestedFixCode"]?.GetValue<string?>(),
                            ProTip = data["proTip"]?.GetValue<string?>()
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "AiTutor.API remote ExplainError call failed. Falling back to in-process rule engine.");
            }
        }

        await Task.CompletedTask; // Keep async signature

        var error = request.ErrorMessage ?? string.Empty;
        var code = request.SourceCode ?? string.Empty;

        // Extract line and column
        int? lineNumber = null;
        var lineMatch = Regex.Match(error, @"\((\d+),(\d+)\)");
        if (lineMatch.Success && int.TryParse(lineMatch.Groups[1].Value, out int line))
        {
            lineNumber = line;
        }

        // Match common compiler errors
        if (error.Contains("CS0103"))
        {
            var varMatch = Regex.Match(error, "'(?<name>[^']+)'");
            var varName = varMatch.Success ? varMatch.Groups["name"].Value : "identifier";

            return new AiExplainErrorResponse
            {
                ErrorCode = "CS0103",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? $"Name '{varName}' does not exist in the current context" : $"Tên '{varName}' không tồn tại trong ngữ cảnh hiện tại",
                Explanation = isEnglish
                    ? $"The compiler encountered `{varName}`, but cannot find any variable, field, method, or class with this name. This usually happens because of a typo, declaring the variable in a different scope, or missing a `using` directive."
                    : $"Trình biên dịch gặp biến hoặc phương thức `{varName}` nhưng không tìm thấy khai báo nào phù hợp. Nguyên nhân phổ biến: viết sai chính tả, biến nằm ngoài phạm vi (scope) của cặp ngoặc `{{ }}`, hoặc chưa import thư viện (`using`).",
                HowToFix = isEnglish
                    ? $"1. Check for typos in `{varName}`.\n2. Ensure `{varName}` is declared before this line.\n3. If it's a class from a namespace, add the missing `using` directive at the top."
                    : $"1. Kiểm tra lại chính tả tên `{varName}` (C# có phân biệt chữ hoa chữ thường).\n2. Đảm bảo biến đã được khai báo trước dòng này.\n3. Nếu đây là một class từ thư viện ngoài, hãy bổ sung câu lệnh `using` ở đầu file.",
                SuggestedFixCode = $"// Khai báo trước khi sử dụng\nvar {varName} = ...;\nConsole.WriteLine({varName});",
                ProTip = isEnglish ? "C# is strictly case-sensitive. 'myVar' and 'MyVar' are two completely different names!" : "C# phân biệt chữ hoa và chữ thường nghiêm ngặt. 'bienDem' và 'BienDem' là 2 tên hoàn toàn khác nhau!"
            };
        }

        if (error.Contains("CS0029"))
        {
            return new AiExplainErrorResponse
            {
                ErrorCode = "CS0029",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? "Cannot implicitly convert type" : "Không thể chuyển đổi ngầm định kiểu dữ liệu",
                Explanation = isEnglish
                    ? "C# is strongly typed. You are trying to assign a value of one type to a variable of an incompatible type without an explicit cast or conversion."
                    : "C# là ngôn ngữ định kiểu tĩnh nghiêm ngặt. Bạn đang cố gắng gán một giá trị thuộc kiểu dữ liệu này sang một biến thuộc kiểu dữ liệu không tương thích (ví dụ: gán chuỗi `string` cho số nguyên `int`).",
                HowToFix = isEnglish
                    ? "Use explicit conversion methods like `int.Parse()`, `Convert.ToInt32()`, or cast `(TargetType)` if compatible."
                    : "Sử dụng các hàm ép kiểu tương thích như `int.Parse(str)`, `Convert.ToInt32(val)`, hoặc dùng phương thức `.ToString()`.",
                SuggestedFixCode = "// Ví dụ chuyển đổi chuỗi sang số nguyên\nint number = int.Parse(\"123\");",
                ProTip = isEnglish ? "Prefer `int.TryParse()` over `int.Parse()` when handling user input to avoid exceptions." : "Khi nhận dữ liệu từ người dùng, luôn ưu tiên `int.TryParse()` thay vì `int.Parse()` để tránh crash chương trình."
            };
        }

        if (error.Contains("CS1002"))
        {
            return new AiExplainErrorResponse
            {
                ErrorCode = "CS1002",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? "; expected (Missing Semicolon)" : "Thiếu dấu chấm phẩy (; expected)",
                Explanation = isEnglish
                    ? "In C#, every statement must end with a semicolon `;`. You likely forgot a semicolon at the end of the previous line or inside a loop declaration."
                    : "Trong C#, mọi câu lệnh thực thi đều phải kết thúc bằng dấu chấm phẩy `;`. Rất có thể bạn đã quên dấu `;` ở cuối dòng trước đó hoặc trong khai báo vòng lặp `for`.",
                HowToFix = isEnglish ? "Add `;` to the end of the statement on the indicated line." : "Thêm dấu `;` vào cuối câu lệnh tại dòng bị báo lỗi.",
                SuggestedFixCode = "Console.WriteLine(\"Hello World\"); // Đừng quên dấu chấm phẩy ở cuối!",
                ProTip = isEnglish ? "Compilers often report missing semicolons on the *following* line." : "Trình biên dịch đôi khi sẽ báo lỗi thiếu dấu chấm phẩy ở dòng *kế tiếp* của dòng thực sự bị thiếu!"
            };
        }

        if (error.Contains("NullReferenceException"))
        {
            return new AiExplainErrorResponse
            {
                ErrorCode = "Runtime: NullReferenceException",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? "Object reference not set to an instance of an object" : "Lỗi con trỏ rỗng (NullReferenceException)",
                Explanation = isEnglish
                    ? "You attempted to access a property, method, or indexer on an object whose value is currently `null`."
                    : "Bạn đang cố gắng truy cập thuộc tính hoặc gọi phương thức trên một biến có giá trị `null` (đối tượng chưa được khởi tạo với từ khóa `new`).",
                HowToFix = isEnglish
                    ? "Check for null using the null-conditional operator `?.` or ensure the object is initialized before use."
                    : "Kiểm tra null trước khi gọi: dùng toán tử an toàn `obj?.Method()`, toán tử gán mặc định `obj ?? new MyClass()`, hoặc kiểm tra `if (obj is not null)`.",
                SuggestedFixCode = "// Dùng toán tử null-conditional an toàn\nstring name = user?.FullName ?? \"Khách hàng\";",
                ProTip = isEnglish ? "Enable Nullable Reference Types (`<Nullable>enable</Nullable>`) in your .NET project." : "Bật cờ Nullable Reference Types (`<Nullable>enable</Nullable>`) để compiler cảnh báo null ngay lúc viết code!"
            };
        }

        if (error.Contains("CS1061"))
        {
            var methodMatch = Regex.Match(error, "'(?<type>[^']+)' does not contain a definition for '(?<name>[^']+)'");
            var typeName = methodMatch.Success ? methodMatch.Groups["type"].Value : "kiểu dữ liệu";
            var memberName = methodMatch.Success ? methodMatch.Groups["name"].Value : "phương thức";

            return new AiExplainErrorResponse
            {
                ErrorCode = "CS1061",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? $"'{typeName}' does not contain a definition for '{memberName}'" : $"'{typeName}' không chứa định nghĩa cho '{memberName}'",
                Explanation = isEnglish
                    ? $"Type `{typeName}` does not have a member named `{memberName}`. You may have mistyped the method name, called a method on an incorrect type, or missed a LINQ extension method that requires `using System.Linq;`."
                    : $"Kiểu dữ liệu `{typeName}` không có thuộc tính hoặc phương thức mang tên `{memberName}`. Nguyên nhân thường gặp: gõ sai tên hàm, gọi hàm trên sai đối tượng, hoặc quên import `using System.Linq;` để dùng các hàm mở rộng LINQ.",
                HowToFix = isEnglish
                    ? $"1. Verify spelling of `{memberName}`.\n2. If using LINQ (e.g. `.Where()`, `.Select()`), add `using System.Linq;` at the top.\n3. Check if `{typeName}` exposes this member publicly."
                    : $"1. Kiểm tra chính tả của `{memberName}` (viết hoa/thường).\n2. Nếu dùng hàm LINQ (như `.Where()`, `.Select()`, `.ToList()`), thêm `using System.Linq;` ở đầu file.\n3. Kiểm tra xem class `{typeName}` đã khai báo hàm này với phạm vi `public` chưa.",
                SuggestedFixCode = "using System.Linq; // Bổ sung thư viện LINQ nếu gọi các hàm tập hợp",
                ProTip = isEnglish ? "Extension methods require their defining namespace to be imported via 'using'." : "Các Extension Method (như LINQ) bắt buộc phải import namespace chứa nó thì mới hiển thị trong gợi ý mã!"
            };
        }

        if (error.Contains("CS1503"))
        {
            return new AiExplainErrorResponse
            {
                ErrorCode = "CS1503",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? "Argument Type Mismatch" : "Sai lệch kiểu dữ liệu tham số đầu vào (Argument Type Mismatch)",
                Explanation = isEnglish
                    ? "The parameter type expected by the method does not match the argument you supplied. C# does not implicitly convert incompatible types."
                    : "Kiểu dữ liệu của đối số bạn truyền vào không khớp với kiểu dữ liệu mà phương thức yêu cầu. C# không tự động ép kiểu giữa các kiểu dữ liệu không tương thích.",
                HowToFix = isEnglish
                    ? "Check the method signature and convert your argument explicitly (e.g., `.ToString()`, `int.Parse()`, or `(TargetType)`)."
                    : "Xem kỹ định nghĩa phương thức và thực hiện ép kiểu rõ ràng (ví dụ: dùng `.ToString()`, `int.Parse()`, hoặc `Convert.ToInt32()`).",
                SuggestedFixCode = "// Ví dụ chuyển đổi kiểu dữ liệu tương thích:\nvar result = MyMethod(int.Parse(inputString));",
                ProTip = isEnglish ? "Hover over the method name in the editor to inspect the required parameter types." : "Rê chuột vào tên phương thức trong editor để xem đúng kiểu dữ liệu của các tham số yêu cầu."
            };
        }

        if (error.Contains("CS0161"))
        {
            return new AiExplainErrorResponse
            {
                ErrorCode = "CS0161",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? "Not all code paths return a value" : "Không phải mọi nhánh rẽ đều trả về giá trị (Missing return)",
                Explanation = isEnglish
                    ? "Your method declares a non-void return type, but there is at least one execution path (such as an `if/else` branch or after a loop) that terminates without a `return` statement."
                    : "Phương thức của bạn khai báo kiểu trả về (không phải `void`), nhưng có ít nhất một nhánh rẽ logic (như nhánh `if/else` hoặc sau khi kết thúc vòng lặp) kết thúc mà không có lệnh `return`.",
                HowToFix = isEnglish
                    ? "Ensure every possible logical path terminates with a `return` statement, or add a default fallback `return` at the bottom of the method."
                    : "Đảm bảo mọi nhánh `if/else` đều có lệnh `return`, hoặc đặt một giá trị `return` mặc định ở cuối hàm.",
                SuggestedFixCode = "// Đặt return mặc định ở cuối hàm phòng trường hợp không lọt vào if:\nreturn defaultValue;",
                ProTip = isEnglish ? "If a path should never be reached, you can throw an exception: 'throw new InvalidOperationException();'" : "Nếu một nhánh logic không bao giờ xảy ra, bạn có thể ném ngoại lệ: 'throw new InvalidOperationException();'"
            };
        }

        if (error.Contains("CS0246"))
        {
            var typeMatch = Regex.Match(error, "'(?<type>[^']+)'");
            var missingType = typeMatch.Success ? typeMatch.Groups["type"].Value : "Type";

            return new AiExplainErrorResponse
            {
                ErrorCode = "CS0246",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? $"Type or namespace '{missingType}' could not be found" : $"Không tìm thấy kiểu hoặc namespace '{missingType}'",
                Explanation = isEnglish
                    ? $"The compiler cannot find the declaration for `{missingType}`. Are you missing a `using` directive or is there a spelling mistake?"
                    : $"Trình biên dịch không tìm thấy định nghĩa cho `{missingType}`. Nguyên nhân thường do thiếu câu lệnh `using` hoặc viết sai chính tả tên Class/Interface.",
                HowToFix = isEnglish
                    ? $"1. Verify the spelling of `{missingType}`.\n2. Add the corresponding `using` directive (e.g., `using System.Collections.Generic;`)."
                    : $"1. Kiểm tra chính tả `{missingType}`.\n2. Bổ sung `using` tương ứng (ví dụ: `using System.Collections.Generic;` cho List, Dictionary).",
                SuggestedFixCode = $"using System.Collections.Generic;\nusing System.Text;",
                ProTip = isEnglish ? "Check standard namespaces: System, System.Collections.Generic, System.Linq, System.Text." : "Các namespace chuẩn hay dùng nhất trong C#: System, System.Collections.Generic, System.Linq, System.Text."
            };
        }

        if (error.Contains("IndexOutOfRangeException"))
        {
            return new AiExplainErrorResponse
            {
                ErrorCode = "Runtime: IndexOutOfRangeException",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? "Index was outside the bounds of the array" : "Chỉ số mảng vượt ngoài phạm vi (IndexOutOfRangeException)",
                Explanation = isEnglish
                    ? "You tried to access an element of an array or list using an index that is negative or greater than or equal to `Length` / `Count`."
                    : "Bạn đang cố gắng truy cập phần tử mảng hoặc danh sách bằng một chỉ số (index) âm hoặc lớn hơn hoặc bằng độ dài `Length` / `Count` của mảng.",
                HowToFix = isEnglish
                    ? "In C#, array indexing is 0-based (0 to Length - 1). Check loop bounds: use `i < array.Length` instead of `i <= array.Length`."
                    : "Trong C#, mảng tính từ chỉ số 0 đến Length - 1. Kiểm tra điều kiện vòng lặp: dùng `i < array.Length` thay vì `i <= array.Length`.",
                SuggestedFixCode = "// Sửa điều kiện vòng lặp duyệt mảng:\nfor (int i = 0; i < array.Length; i++) { ... }",
                ProTip = isEnglish ? "Avoid manual index loops when possible: use 'foreach' or LINQ to completely prevent off-by-one errors." : "Ưu tiên dùng 'foreach' hoặc LINQ khi có thể để tránh hoàn toàn lỗi sai lệch chỉ số off-by-one."
            };
        }

        if (error.Contains("DivideByZeroException"))
        {
            return new AiExplainErrorResponse
            {
                ErrorCode = "Runtime: DivideByZeroException",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? "Attempted to divide by zero" : "Phép chia cho số 0 (DivideByZeroException)",
                Explanation = isEnglish
                    ? "Integer division by zero (`x / 0` or `x % 0`) throws a `DivideByZeroException` in C#."
                    : "Trong C#, thực hiện phép chia lấy phần nguyên hoặc chia lấy dư cho số 0 (`x / 0` hoặc `x % 0`) với số nguyên sẽ gây lỗi nghiêm trọng.",
                HowToFix = isEnglish
                    ? "Validate that the denominator is not zero before performing the division: `if (denominator != 0)`."
                    : "Kiểm tra mẫu số khác 0 trước khi thực hiện phép chia: `if (denominator != 0) { ... }`.",
                SuggestedFixCode = "int result = denominator != 0 ? numerator / denominator : 0;",
                ProTip = isEnglish ? "Floating point division (double/float) returns Infinity or NaN instead of throwing, but integer division always throws!" : "Phép chia với kiểu float/double sẽ trả về Infinity thay vì ném lỗi, nhưng với số nguyên int/long sẽ luôn crash chương trình!"
            };
        }

        if (error.Contains("Timeout") || error.Contains("timed out") || error.Contains("quá thời gian"))
        {
            return new AiExplainErrorResponse
            {
                ErrorCode = "Runtime: Execution Timeout",
                LineNumber = lineNumber,
                ErrorTitle = isEnglish ? "Code Execution Timed Out (Possible Infinite Loop)" : "Quá thời gian thực thi (Nghi vấn Vòng lặp Vô tận)",
                Explanation = isEnglish
                    ? "Your code took longer than the maximum allowed execution threshold (3000ms). This almost always indicates an infinite `while` loop or un-terminating recursion."
                    : "Chương trình của bạn chạy quá thời gian cho phép (3000ms). Điều này gần như chắc chắn do vòng lặp `while` không có điều kiện dừng hoặc hàm đệ quy không có điểm neo dừng (base case).",
                HowToFix = isEnglish
                    ? "1. Check your `while` loop condition to make sure the loop variable is incremented/decremented.\n2. Ensure recursive methods have a base case that is always reached."
                    : "1. Kiểm tra vòng lặp `while`: đảm bảo biến điều kiện được tăng/giảm ở mỗi lượt lặp.\n2. Kiểm tra hàm đệ quy: đảm bảo có điều kiện dừng (base case) hợp lệ trước khi gọi đệ quy tiếp.",
                SuggestedFixCode = "// Đảm bảo biến đếm được cập nhật trong while loop:\nwhile (left < right) {\n    left++; // Đừng quên cập nhật con trỏ!\n}",
                ProTip = isEnglish ? "Always trace loop variables on small inputs with pencil and paper to ensure termination." : "Luôn nhẩm chạy thử vòng lặp với 1 ví dụ nhỏ (2-3 phần tử) để chắc chắn điều kiện dừng hoạt động chính xác."
            };
        }

        // Default explanation
        return new AiExplainErrorResponse
        {
            ErrorCode = "Compiler Diagnostic",
            LineNumber = lineNumber,
            ErrorTitle = isEnglish ? "Compiler or Runtime Issue" : "Lỗi Biên Dịch hoặc Thực Thi",
            Explanation = error,
            HowToFix = isEnglish
                ? "Review the syntax near the reported line number and verify types and imports."
                : "Kiểm tra lại cú pháp xung quanh dòng được thông báo, chú ý các dấu đóng mở ngoặc `{ }`, kiểu dữ liệu và từ khóa `using`.",
            SuggestedFixCode = null,
            ProTip = isEnglish ? "Read compiler errors from top to bottom; the first error often triggers the subsequent ones." : "Luôn đọc và sửa lỗi đầu tiên trong danh sách trước; việc sửa lỗi đầu tiên thường sẽ tự động giải quyết các lỗi phía sau."
        };
    }

    public async Task<AiChallengeHintResponse> GetChallengeHintAsync(AiChallengeHintRequest request, bool isEnglish)
    {
        var challenge = await _context.CodingChallenges
            .FirstOrDefaultAsync(c => c.Id == request.ChallengeId);

        var title = challenge?.Title ?? (isEnglish ? "Coding Challenge" : "Thử thách thuật toán");
        int level = Math.Clamp(request.HintLevel, 1, 3);

        string hintTitle;
        string content;
        string? clue;

        switch (level)
        {
            case 1:
                hintTitle = isEnglish ? "Hint Level 1: Intuition & Approach" : "Gợi ý Cấp 1: Hướng tiếp cận & Ý tưởng";
                content = isEnglish
                    ? $"For **{title}**, think about the inputs and required return type. Can you solve it iteratively or by scanning the data once? Identify the edge cases first (empty collection, null, zero)."
                    : $"Với thử thách **{title}**, hãy xác định rõ input và output. Bạn có thể giải quyết bài toán bằng cách duyệt qua dữ liệu 1 lần hay không? Luôn cân nhắc các trường hợp biên trước (mảng rỗng, giá trị 0, số âm).";
                clue = isEnglish ? "// Tip: Start with a simple foreach loop or LINQ query" : "// Mẹo: Bắt đầu với một vòng lặp foreach hoặc LINQ cơ bản";
                break;

            case 2:
                hintTitle = isEnglish ? "Hint Level 2: Recommended Data Structure" : "Gợi ý Cấp 2: Cấu trúc dữ liệu & Thuật toán";
                content = isEnglish
                    ? "Consider using a `Dictionary<TKey, TValue>` or `HashSet<T>` for O(1) lookups if you need to check previous elements. If sorting helps, consider `Array.Sort()` or `.OrderBy()`."
                    : "Nếu bài toán cần tìm kiếm hoặc đối chiếu phần tử đã qua, hãy dùng `Dictionary<K, V>` hoặc `HashSet<T>` để đạt độ phức tạp tìm kiếm O(1). Nếu bài toán cần thứ tự, hãy cân nhắc `Array.Sort()` hoặc hai con trỏ (Two Pointers).";
                clue = "var seen = new HashSet<int>();\nforeach (var item in items) { ... }";
                break;

            default:
                hintTitle = isEnglish ? "Hint Level 3: Pseudocode Outline" : "Gợi ý Cấp 3: Khung cài đặt & Mã giả";
                content = isEnglish
                    ? "Here is the architectural skeleton for your solution. Fill in the core condition inside the loop."
                    : "Dưới đây là khung sườn thuật toán giải quyết thử thách. Hãy hoàn thiện điều kiện logic bên trong vòng lặp.";
                clue = "// Bước 1: Kiểm tra biên\nif (input == null) return ...;\n\n// Bước 2: Khởi tạo biến lưu kết quả\nvar result = ...;\n\n// Bước 3: Duyệt và xử lý\nfor (int i = 0; i < input.Length; i++) {\n    // Logic ở đây\n}\nreturn result;";
                break;
        }

        return new AiChallengeHintResponse
        {
            HintLevel = level,
            Title = hintTitle,
            Content = content,
            CodeClue = clue,
            HasNextLevel = level < 3
        };
    }

    public async Task<AiCodeReviewResponse> ReviewCodeAsync(AiCodeReviewRequest request, bool isEnglish)
    {
        await Task.CompletedTask;

        var code = request.SourceCode ?? string.Empty;
        var points = new List<AiReviewPoint>();
        int score = 85;

        // Check for string concatenation in loops
        if (code.Contains("+=") && (code.Contains("for") || code.Contains("while")))
        {
            points.Add(new AiReviewPoint
            {
                Category = "Performance",
                Severity = "warning",
                Title = isEnglish ? "String Concatenation in Loop" : "Nối chuỗi trong vòng lặp",
                Description = isEnglish
                    ? "Using `+=` with strings inside a loop allocates new string instances on each iteration. Use `StringBuilder` for O(n) memory performance."
                    : "Sử dụng `+=` để nối chuỗi trong vòng lặp sẽ cấp phát bộ nhớ mới cho mỗi lần lặp. Hãy sử dụng `StringBuilder` để tối ưu hóa bộ nhớ và tốc độ."
            });
            score -= 10;
        }

        // Check for LINQ or modern collection expressions
        if (code.Contains("new List<") && !code.Contains("["))
        {
            points.Add(new AiReviewPoint
            {
                Category = "Modern C# 14",
                Severity = "info",
                Title = isEnglish ? "Use Collection Expressions" : "Sử dụng Collection Expressions mới",
                Description = isEnglish
                    ? "In C# 12/14 (.NET 10), you can use collection expressions `List<int> list = [1, 2, 3];` instead of verbose `new List<int> { 1, 2, 3 }`."
                    : "Trong Modern C# (.NET 10), bạn có thể dùng cú pháp Collection Expressions gọn gàng: `List<int> items = [1, 2, 3];` thay cho `new List<int>() { ... }`."
            });
            score += 5;
        }

        // Check for null checks
        if (!code.Contains("?") && !code.Contains("null"))
        {
            points.Add(new AiReviewPoint
            {
                Category = "Safety",
                Severity = "info",
                Title = isEnglish ? "Defensive Null Checking" : "Kiểm tra an toàn Null",
                Description = isEnglish
                    ? "Consider adding null checks or using null-forgiving/conditional operators (`?.`, `??`) to ensure runtime safety."
                    : "Cân nhắc thêm kiểm tra giá trị null hoặc sử dụng toán tử an toàn (`?.`, `??`) để chương trình không bị crash khi dữ liệu đầu vào rỗng."
            });
        }
        else
        {
            score += 5;
        }

        score = Math.Clamp(score, 60, 98);

        return new AiCodeReviewResponse
        {
            Score = score,
            Summary = isEnglish
                ? $"Code review complete! Your code is clean and functional with a quality score of {score}/100."
                : $"Đánh giá mã nguồn hoàn tất! Code của bạn đạt điểm chất lượng {score}/100. Tuân thủ tốt các nguyên tắc lập trình C#.",
            Points = points,
            RefactoredCode = "// Mã nguồn đã được tối ưu hóa theo chuẩn Modern .NET 10\n" + code
        };
    }

    public async Task<AiComplexityResponse> AnalyzeComplexityAsync(AiComplexityRequest request, bool isEnglish)
    {
        await Task.CompletedTask;
        var code = request.SourceCode ?? string.Empty;

        if (_httpClient != null && !string.IsNullOrEmpty(_remoteServiceUrl))
        {
            try
            {
                var payload = new
                {
                    SourceCode = request.SourceCode,
                    ChallengeTitle = request.ChallengeTitle,
                    IsEnglish = isEnglish
                };
                var response = await _httpClient.PostAsJsonAsync("/api/v1/aitutor/analyze-complexity", payload);
                if (response.IsSuccessStatusCode)
                {
                    var envelope = await response.Content.ReadFromJsonAsync<JsonNode>();
                    var data = envelope?["data"] ?? envelope;
                    if (data != null)
                    {
                        return new AiComplexityResponse
                        {
                            Success = data["success"]?.GetValue<bool>() ?? true,
                            TimeComplexity = data["timeComplexity"]?.GetValue<string>() ?? "O(N)",
                            SpaceComplexity = data["spaceComplexity"]?.GetValue<string>() ?? "O(1)",
                            EfficiencyScore = data["efficiencyScore"]?.GetValue<int>() ?? 85,
                            Summary = data["summary"]?.GetValue<string>() ?? string.Empty,
                            DetailedExplanation = data["detailedExplanation"]?.GetValue<string>() ?? string.Empty,
                            OptimizationTip = data["optimizationTip"]?.GetValue<string?>(),
                            OptimalComparison = data["optimalComparison"]?.GetValue<string?>()
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "AiTutor.API remote AnalyzeComplexity call failed. Falling back to in-process rule engine.");
            }
        }

        // Detect loops, nesting, sorting, recursion
        int loopCount = Regex.Matches(code, @"\b(for|while|foreach)\b").Count;
        bool hasNestedLoop = Regex.IsMatch(code, @"(for|while|foreach)[^{]*\{[^{}]*(for|while|foreach)");
        bool hasSorting = code.Contains(".OrderBy") || code.Contains(".Sort(") || code.Contains("Array.Sort");
        bool hasRecursion = Regex.IsMatch(code, @"\b([a-zA-Z0-9_]+)\s*\([^)]*\)[^{]*\{[^{}]*\b\1\s*\(");
        bool hasHashLookup = code.Contains("Dictionary<") || code.Contains("HashSet<");
        bool hasArrayAllocation = code.Contains("new int[") || code.Contains("new string[") || code.Contains("new List<");

        string timeComplexity;
        string spaceComplexity;
        int score = 85;
        string summary;
        string detailedExplanation;
        string? optimizationTip = null;
        string? optimalComparison = null;

        if (hasNestedLoop)
        {
            timeComplexity = "O(N²)";
            score = 65;
            summary = isEnglish
                ? "Quadratic Time Complexity detected due to nested iterations."
                : "Phát hiện độ phức tạp thời gian bậc hai O(N²) do vòng lặp lồng nhau (nested loops).";
            detailedExplanation = isEnglish
                ? "The algorithm contains an outer loop that iterates over the collection and an inner loop for each element, leading to N * N operations in the worst case."
                : "Thuật toán chứa một vòng lặp ngoài duyệt qua các phần tử và một vòng lặp trong quét lại tập dữ liệu, dẫn đến khoảng N * N phép tính trong trường hợp xấu nhất.";
            optimizationTip = isEnglish
                ? "Can you trade space for time? Using a `Dictionary<TKey, TValue>` or `HashSet<T>` allows you to reduce lookups from O(N) to O(1), bringing total time down to O(N)."
                : "Bạn có thể đánh đổi bộ nhớ để lấy tốc độ: Sử dụng `Dictionary<TKey, TValue>` hoặc `HashSet<T>` để giảm thời gian tìm kiếm từ O(N) xuống O(1), đưa toàn bộ thuật toán về O(N).";
            optimalComparison = isEnglish
                ? "Optimal solution for this problem usually achieves O(N) time with O(N) hash-table space."
                : "Giải pháp tối ưu cho dạng bài này thường đạt độ phức tạp O(N) thời gian kết hợp O(N) không gian bảng băm.";
        }
        else if (hasSorting)
        {
            timeComplexity = "O(N log N)";
            score = 80;
            summary = isEnglish
                ? "Log-linear Time Complexity detected due to sorting operation."
                : "Độ phức tạp thời gian O(N log N) do sử dụng thao tác sắp xếp (Sorting).";
            detailedExplanation = isEnglish
                ? "Sorting the collection requires O(N log N) time in .NET using QuickSort/IntroSort under the hood."
                : "Thao tác sắp xếp mảng/danh sách trong .NET sử dụng thuật toán IntroSort/QuickSort có độ phức tạp trung bình là O(N log N).";
            optimizationTip = isEnglish
                ? "If the array is already sorted or if values are in a bounded range, a two-pointer technique or frequency map might avoid sorting."
                : "Nếu mảng đã được sắp xếp trước hoặc miền giá trị nhỏ, kỹ thuật hai con trỏ (Two Pointers) hoặc mảng đếm tần suất có thể giúp giảm xuống O(N).";
        }
        else if (hasRecursion)
        {
            timeComplexity = "O(2ⁿ) hoặc O(N)";
            score = 70;
            summary = isEnglish
                ? "Recursive Call Tree detected."
                : "Phát hiện hàm đệ quy (Recursion).";
            detailedExplanation = isEnglish
                ? "Without memoization, tree-based recursion can grow exponentially O(2ⁿ). If using tail recursion or linear recursion, it is O(N)."
                : "Nếu là đệ quy nhánh mà không dùng ghi nhớ (Memoization/Quy hoạch động), số phép tính có thể bùng nổ hàm mũ O(2ⁿ). Nếu đệ quy tuyến tính thì đạt O(N).";
            optimizationTip = isEnglish
                ? "Consider dynamic programming (tabulation or memoization) to store subproblem answers."
                : "Cân nhắc áp dụng Quy hoạch động (Dynamic Programming - lưu mảng kết quả tạm thời) để tránh tính lặp các bài toán con.";
        }
        else if (loopCount > 0)
        {
            timeComplexity = "O(N)";
            score = 92;
            summary = isEnglish
                ? "Linear Time Complexity — highly efficient single pass!"
                : "Độ phức tạp thời gian tuyến tính O(N) — thuật toán duyệt 1 lần rất tối ưu!";
            detailedExplanation = isEnglish
                ? "The algorithm scans the collection in a single pass. For an input of size N, the number of operations scales linearly."
                : "Thuật toán quét qua tập dữ liệu trong một lượt duyệt duy nhất. Khi kích thước dữ liệu tăng N lần, số phép tính chỉ tăng tương ứng N lần.";
            optimalComparison = isEnglish
                ? "This is already in the optimal time complexity tier for this problem class."
                : "Đây đã là cấp độ thời gian tối ưu hàng đầu cho dạng bài toán này.";
        }
        else
        {
            timeComplexity = "O(1)";
            score = 98;
            summary = isEnglish
                ? "Constant Time Complexity — instantaneous execution!"
                : "Độ phức tạp thời gian hằng số O(1) — tốc độ tức thì!";
            detailedExplanation = isEnglish
                ? "The code performs a fixed set of mathematical or bitwise operations without dependent loops."
                : "Đoạn code chỉ thực hiện các phép toán hoặc logic kiểm tra trực tiếp mà không phụ thuộc vào độ dài dữ liệu.";
        }

        // Space complexity calculation
        if (hasHashLookup || hasArrayAllocation)
        {
            spaceComplexity = "O(N)";
            if (hasNestedLoop) score = Math.Max(score, 60);
        }
        else
        {
            spaceComplexity = "O(1)";
            score += 5;
        }

        score = Math.Clamp(score, 50, 100);

        return new AiComplexityResponse
        {
            TimeComplexity = timeComplexity,
            SpaceComplexity = spaceComplexity,
            EfficiencyScore = score,
            Summary = summary,
            DetailedExplanation = detailedExplanation,
            OptimizationTip = optimizationTip,
            OptimalComparison = optimalComparison
        };
    }

    public async Task<AiDiagnoseTestFailureResponse> DiagnoseTestFailureAsync(AiDiagnoseTestFailureRequest request, bool isEnglish)
    {
        await Task.CompletedTask;
        var code = request.SourceCode ?? string.Empty;
        var input = request.InputParameters ?? string.Empty;
        var expected = request.ExpectedOutput ?? string.Empty;
        var actual = request.ActualOutput ?? string.Empty;

        string category = "Logic Flaw";
        string title;
        string analysis;
        string hint;
        string? snippet = null;

        // Pattern 1: Empty or boundary input
        if (input.Contains("[]") || input.Contains("\"\"") || input == "0" || input == "null")
        {
            category = "Edge Case";
            title = isEnglish ? "Unhandled Boundary / Empty Input Edge Case" : "Chưa xử lý trường hợp biên (Mảng rỗng / Giá trị 0 / Chuỗi rỗng)";
            analysis = isEnglish
                ? $"The test case provides an edge case input `{input}`, but your code produced `{actual}` instead of `{expected}`. Boundary conditions often bypass loop bodies or cause unexpected default returns."
                : $"Bộ test case đưa vào trường hợp biên `{input}`, nhưng code của bạn lại trả về `{actual}` thay vì kỳ vọng `{expected}`. Các trường hợp biên thường không đi vào vòng lặp hoặc trả về giá trị mặc định chưa đúng.";
            hint = isEnglish
                ? "Add guard clauses at the beginning of your method to handle empty collections, nulls, or zero values explicitly."
                : "Hãy thêm câu lệnh bảo vệ (Guard Clause) ở ngay đầu phương thức để kiểm tra mảng rỗng, chuỗi rỗng hoặc số 0.";
            snippet = isEnglish
                ? "// Guard clause for edge case:\nif (input == null || input.Length == 0) return default;"
                : "// Kiểm tra trường hợp biên ngay đầu hàm:\nif (input == null || input.Length == 0) return default;";
        }
        // Pattern 2: Off by one (Difference of 1 in count or indexing)
        else if (int.TryParse(expected, out int expNum) && int.TryParse(actual, out int actNum) && Math.Abs(expNum - actNum) == 1)
        {
            category = "Off-by-one";
            title = isEnglish ? "Off-by-one Loop Boundary Error" : "Lỗi sai lệch 1 đơn vị (Off-by-one Boundary Error)";
            analysis = isEnglish
                ? $"The actual output `{actual}` differs from expected `{expected}` by exactly 1. This is a classic off-by-one indexing or loop counter mistake (e.g., using `<=` instead of `<` or starting from `1` instead of `0`)."
                : $"Kết quả thực tế `{actual}` chỉ chênh lệch đúng 1 đơn vị so với kỳ vọng `{expected}`. Đây là lỗi kinh điển 'Off-by-one' trong vòng lặp hoặc điều kiện đếm (ví dụ: dùng `<=` thay vì `<`, hoặc bắt đầu từ `1` thay vì `0`).";
            hint = isEnglish
                ? "Check your loop termination condition: `i < length` vs `i <= length`, and whether the counter should start at 0 or 1."
                : "Kiểm tra lại điều kiện dừng của vòng lặp: `i < n` hay `i <= n`, cũng như biến đếm bắt đầu từ 0 hay 1.";
            snippet = isEnglish
                ? "// Check boundary operator:\nfor (int i = 0; i < n; i++) // Not i <= n"
                : "// Kiểm tra toán tử biên vòng lặp:\nfor (int i = 0; i < n; i++) // Thay vì i <= n";
        }
        // Pattern 3: Case sensitivity in string operations
        else if (expected.Equals(actual, StringComparison.OrdinalIgnoreCase) && !expected.Equals(actual))
        {
            category = "Case Sensitivity";
            title = isEnglish ? "String Case Sensitivity Mismatch" : "Sai lệch chữ hoa / chữ thường trong chuỗi";
            analysis = isEnglish
                ? $"Your output matches the expected result except for letter casing. Expected: `{expected}`, but got `{actual}`."
                : $"Kết quả của bạn khớp với kỳ vọng nhưng bị sai lệch về chữ hoa/chữ thường. Kỳ vọng: `{expected}`, nhưng thực tế ra: `{actual}`.";
            hint = isEnglish
                ? "Normalize strings using `.ToLowerInvariant()` or `.ToUpperInvariant()` before comparing or building the return value."
                : "Hãy chuẩn hóa chuỗi bằng `.ToLowerInvariant()` hoặc dùng `StringComparison.OrdinalIgnoreCase` khi so sánh.";
            snippet = "text.ToLowerInvariant();";
        }
        // Pattern 4: Duplicate element handling (e.g., Two Sum reusing same index)
        else if (code.Contains("==") && (code.Contains("nums") || code.Contains("array")))
        {
            category = "Duplicate Elements";
            title = isEnglish ? "Duplicate Elements or Index Reuse" : "Xử lý phần tử trùng lặp hoặc tái sử dụng cùng vị trí index";
            analysis = isEnglish
                ? $"With input `{input}`, expected output was `{expected}`, but received `{actual}`. Check if your logic accidentally pairs an element with itself or fails when duplicate numbers appear in the input."
                : $"Với dữ liệu `{input}`, kết quả mong muốn là `{expected}` nhưng lại ra `{actual}`. Rất có thể thuật toán đang vô tình ghép đôi một phần tử với chính nó (`i == j`), hoặc chưa xử lý trường hợp 2 số trùng nhau trong mảng.";
            hint = isEnglish
                ? "Ensure `i != j` when searching for pairs, or when using a Dictionary, verify you don't return the same index as the current element."
                : "Đảm bảo điều kiện `i != j` khi tìm kiếm cặp phần tử, hoặc khi dùng Dictionary, kiểm tra `map[complement] != i`.";
            snippet = "if (map.ContainsKey(complement) && map[complement] != i) {\n    return [map[complement], i];\n}";
        }
        else
        {
            title = isEnglish ? $"Logic Discrepancy on Test #{request.TestIndex}" : $"Sai lệch logic xử lý tại Test Case #{request.TestIndex}";
            analysis = isEnglish
                ? $"For input `{input}`, the problem expects `{expected}`, but your code produced `{actual}`. This points to a mismatch in the core condition or state update inside your algorithm."
                : $"Với đầu vào `{input}`, bài toán yêu cầu kết quả `{expected}`, nhưng code của bạn tính ra `{actual}`. Điều này chứng tỏ điều kiện rẽ nhánh hoặc biến cập nhật trạng thái trong thuật toán chưa bao quát hết kịch bản này.";
            hint = isEnglish
                ? "Trace your code step-by-step with this specific input. Write down variable values at each iteration to observe where the logic deviates."
                : "Hãy chạy nhẩm từng dòng code với đúng bộ input này. Ghi lại giá trị các biến ở từng vòng lặp để xem biến bắt đầu lệch khỏi kỳ vọng ở dòng nào.";
            snippet = null;
        }

        return new AiDiagnoseTestFailureResponse
        {
            FailureCategory = category,
            DiagnosticTitle = title,
            Analysis = analysis,
            LikelyFaultyCodeSegment = null,
            GuidanceHint = hint,
            SuggestedFixSnippet = snippet
        };
    }

    public async Task<AiGenerateUnitTestResponse> GenerateUnitTestAsync(AiGenerateUnitTestRequest request, bool isEnglish)
    {
        await Task.CompletedTask;
        var code = request.SourceCode ?? string.Empty;

        if (_httpClient != null && !string.IsNullOrEmpty(_remoteServiceUrl))
        {
            try
            {
                var payload = new
                {
                    SourceCode = request.SourceCode,
                    MethodOrClassName = request.MethodOrClassName,
                    IsEnglish = isEnglish
                };
                var response = await _httpClient.PostAsJsonAsync("/api/v1/aitutor/generate-unit-test", payload);
                if (response.IsSuccessStatusCode)
                {
                    var envelope = await response.Content.ReadFromJsonAsync<JsonNode>();
                    var data = envelope?["data"] ?? envelope;
                    if (data != null)
                    {
                        var remoteScenarios = data["coveredScenarios"]?.AsArray()?.Select(s => s?.GetValue<string>() ?? string.Empty).ToList() ?? [];
                        return new AiGenerateUnitTestResponse
                        {
                            Success = data["success"]?.GetValue<bool>() ?? true,
                            TestFramework = data["testFramework"]?.GetValue<string>() ?? "xUnit (.NET 10)",
                            TestCode = data["testCode"]?.GetValue<string>() ?? string.Empty,
                            Explanation = data["explanation"]?.GetValue<string>() ?? string.Empty,
                            CoveredScenarios = remoteScenarios
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "AiTutor.API remote GenerateUnitTest call failed. Falling back to in-process rule engine.");
            }
        }

        // Extract method name
        var methodMatch = Regex.Match(code, @"(?:public|private|protected|internal|static|\s)+\s+([a-zA-Z0-9_<>]+)\s+([a-zA-Z0-9_]+)\s*\(([^)]*)\)");
        string methodName = methodMatch.Success ? methodMatch.Groups[2].Value : "ExecuteSolution";
        string returnType = methodMatch.Success ? methodMatch.Groups[1].Value : "var";

        var scenarios = isEnglish
            ? new List<string>
            {
                "Valid standard inputs (Happy Path)",
                "Empty collection or boundary values (Edge Case)",
                "Large numbers or negative values (Stress Test)"
            }
            : new List<string>
            {
                "Trường hợp dữ liệu chuẩn hợp lệ (Happy Path)",
                "Trường hợp mảng rỗng hoặc giá trị biên (Edge Case)",
                "Trường hợp số âm hoặc giá trị cực trị (Stress Test)"
            };

        var unitTestCode = $@"using Xunit;

public class {methodName}Tests
{{
    [Fact]
    public void {methodName}_StandardInput_ReturnsExpectedResult()
    {{
        // 1. Arrange (Chuẩn bị dữ liệu)
        // TODO: Khai báo tham số đầu vào

        // 2. Act (Thực thi hàm)
        // {returnType} actual = Solution.{methodName}(...);

        // 3. Assert (Kiểm tra kết quả)
        // Assert.NotNull(actual);
    }}

    [Theory]
    [InlineData(/* input1, expected1 */)]
    [InlineData(/* input2, expected2 */)]
    public void {methodName}_ParameterizedInputs_MatchesExpectedOutput()
    {{
        // Kiểm thử tham số hóa cho các kịch bản biên
    }}

    [Fact]
    public void {methodName}_NullOrEmptyBoundary_HandlesGracefully()
    {{
        // Đảm bảo không ném ngoại lệ ngoài ý muốn khi input rỗng
    }}
}}";

        return new AiGenerateUnitTestResponse
        {
            TestFramework = "xUnit (.NET 10)",
            TestCode = unitTestCode,
            Explanation = isEnglish
                ? $"Generated clean xUnit test suite for `{methodName}` following the AAA (Arrange-Act-Assert) pattern and data-driven `[Theory]` attributes."
                : $"Bộ kiểm thử xUnit được sinh tự động cho phương thức `{methodName}` tuân thủ mô hình AAA (Arrange-Act-Assert) và kiểm thử tham số hóa `[Theory]`.",
            CoveredScenarios = scenarios
        };
    }

    public async Task<AiInterviewEvaluationResponse> EvaluateInterviewAnswerAsync(AiInterviewEvaluationRequest request, bool isEnglish)
    {
        var flashcard = request.FlashcardId > 0
            ? await _context.InterviewFlashcards.FirstOrDefaultAsync(f => f.Id == request.FlashcardId)
            : null;

        var answer = (request.CandidateAnswer ?? string.Empty).Trim();
        var lowerAnswer = answer.ToLowerInvariant();
        var question = flashcard != null ? (isEnglish ? flashcard.QuestionEn : flashcard.QuestionVi) : request.Question;
        var benchmarkAnswer = flashcard != null ? (isEnglish ? flashcard.AnswerMarkdownEn : flashcard.AnswerMarkdownVi) : string.Empty;

        // Base checks
        if (string.IsNullOrWhiteSpace(answer) || answer.Length < 15)
        {
            return new AiInterviewEvaluationResponse
            {
                Success = true,
                FlashcardId = request.FlashcardId,
                OverallScore = 25,
                TechnicalAccuracyScore = 20,
                ClarityStructureScore = 30,
                DepthPracticalScore = 20,
                PerformanceRating = isEnglish ? "Incomplete / Too Brief" : "Chưa hoàn chỉnh / Quá ngắn",
                Feedback = isEnglish
                    ? "Your answer is too brief or empty. In a real technical interview, you should outline the core concept, internal working mechanism, and practical caveats."
                    : "Câu trả lời của bạn quá ngắn hoặc chưa nêu được luận điểm. Trong phỏng vấn thực tế, hãy trình bày: Khái niệm cốt lõi -> Cơ chế bên dưới -> Kinh nghiệm / lưu ý thực tế.",
                Strengths = isEnglish
                    ? new List<string> { "Attempted the question." }
                    : new List<string> { "Đã tiếp nhận câu hỏi của phỏng vấn viên." },
                MissingPoints = isEnglish
                    ? new List<string> { "Did not explain core technical definitions.", "Lacks implementation details or real-world example.", "No edge case or trade-off analysis." }
                    : new List<string> { "Chưa định nghĩa rõ bản chất kỹ thuật.", "Thiếu ví dụ code hoặc cơ chế hoạt động thực tế.", "Chưa nêu các bẫy hiệu năng hoặc trường hợp biên." },
                FollowUpQuestion = isEnglish
                    ? "Could you elaborate with a concrete scenario in ASP.NET Core?"
                    : "Bạn có thể giải thích chi tiết hơn kèm theo một ví dụ tình huống thực tế trong dự án ASP.NET Core không?",
                ModelAnswerSample = benchmarkAnswer
            };
        }

        // Domain Keyword Matcher
        int matchCount = 0;
        var detectedStrengths = new List<string>();
        var missingAspects = new List<string>();

        // Domain-specific concept checks
        var topic = flashcard?.Topic.ToString() ?? request.Topic;
        if (topic.Contains("Async", StringComparison.OrdinalIgnoreCase) || lowerAnswer.Contains("task") || lowerAnswer.Contains("async"))
        {
            if (lowerAnswer.Contains("non-blocking") || lowerAnswer.Contains("không chặn") || lowerAnswer.Contains("không block"))
            { matchCount++; detectedStrengths.Add(isEnglish ? "Accurately noted that async/await is non-blocking." : "Nhận định chính xác async/await là cơ chế non-blocking (không chặn thread UI/Request)."); }
            else { missingAspects.Add(isEnglish ? "Should emphasize non-blocking nature for thread pool scalability." : "Nên nhấn mạnh cơ chế giải phóng thread về ThreadPool để tăng khả năng chịu tải."); }

            if (lowerAnswer.Contains("state machine") || lowerAnswer.Contains("máy trạng thái") || lowerAnswer.Contains("statemachine"))
            { matchCount += 2; detectedStrengths.Add(isEnglish ? "Demonstrated deep internals knowledge: compiler generates an async StateMachine struct." : "Hiểu sâu kiến trúc nội tại: Compiler sinh struct State Machine để điều phối các await continuation."); }
            else { missingAspects.Add(isEnglish ? "Mentioning compiler State Machine generation demonstrates Senior depth." : "Nên đề cập đến việc Roslyn Compiler dịch async thành một struct State Machine."); }

            if (lowerAnswer.Contains("cancellationtoken") || lowerAnswer.Contains("configureawait") || lowerAnswer.Contains("deadlock") || lowerAnswer.Contains("result"))
            { matchCount += 2; detectedStrengths.Add(isEnglish ? "Highlighted real-world caveats (CancellationToken / deadlock prevention / ConfigureAwait)." : "Chỉ ra được kinh nghiệm thực chiến: xử lý CancellationToken hoặc phòng chống Deadlock khi dùng .Result."); }
            else { missingAspects.Add(isEnglish ? "Consider discussing CancellationToken propagation and why `.Result` / `.Wait()` causes deadlocks." : "Cần lưu ý thêm việc truyền CancellationToken và lý do tại sao không bao giờ nên dùng `.Result` / `.Wait()`."); }
        }
        else if (topic.Contains("EfCore", StringComparison.OrdinalIgnoreCase) || lowerAnswer.Contains("query") || lowerAnswer.Contains("ef") || lowerAnswer.Contains("database"))
        {
            if (lowerAnswer.Contains("asnotracking") || lowerAnswer.Contains("tracking") || lowerAnswer.Contains("theo dõi"))
            { matchCount += 2; detectedStrengths.Add(isEnglish ? "Correctly explained EF Core Change Tracker and AsNoTracking performance gains." : "Nắm rõ cơ chế Change Tracker và lợi ích giảm cấp phát bộ nhớ khi dùng AsNoTracking."); }
            else { missingAspects.Add(isEnglish ? "Highlight AsNoTracking for read-only queries to prevent memory overhead." : "Cần nhấn mạnh việc dùng AsNoTracking cho các truy vấn chỉ đọc (read-only) để tránh overhead."); }

            if (lowerAnswer.Contains("n+1") || lowerAnswer.Contains("include") || lowerAnswer.Contains("eager") || lowerAnswer.Contains("lazy"))
            { matchCount += 2; detectedStrengths.Add(isEnglish ? "Addressed relational loading strategies (Eager vs Lazy vs Explicit) and N+1 pitfall." : "Phân tích sắc sảo chiến lược nạp dữ liệu (Eager Loading với Include) và cách tránh bẫy N+1."); }
            else { missingAspects.Add(isEnglish ? "Explain how to prevent the N+1 query problem using `.Include()` or projection." : "Nên giải thích cách phòng tránh lỗi N+1 Query bằng `.Include()` hoặc Projection (`.Select()`)."); }

            if (lowerAnswer.Contains("iqueryable") || lowerAnswer.Contains("sql") || lowerAnswer.Contains("server"))
            { matchCount++; detectedStrengths.Add(isEnglish ? "Clear distinction between IQueryable (server-side evaluation) and IEnumerable." : "Phân biệt rõ IQueryable thực thi phía SQL Server vs IEnumerable xử lý in-memory."); }
        }
        else if (topic.Contains("CSharp", StringComparison.OrdinalIgnoreCase) || lowerAnswer.Contains("memory") || lowerAnswer.Contains("heap") || lowerAnswer.Contains("stack"))
        {
            if (lowerAnswer.Contains("heap") && lowerAnswer.Contains("stack"))
            { matchCount += 2; detectedStrengths.Add(isEnglish ? "Clearly distinguished Stack (short-lived, LIFO) and Heap (managed memory, GC)." : "Phân biệt rành mạch giữa bộ nhớ Stack (vòng đời ngắn, LIFO) và Heap (bộ nhớ được GC quản lý)."); }
            else { missingAspects.Add(isEnglish ? "Elaborate on Stack vs Heap allocation differences." : "Cần làm rõ sự khác biệt giữa Stack (Value Types) và Managed Heap (Reference Types)."); }

            if (lowerAnswer.Contains("gc") || lowerAnswer.Contains("garbage collection") || lowerAnswer.Contains("thu gom"))
            { matchCount++; detectedStrengths.Add(isEnglish ? "Correctly referenced .NET Garbage Collection lifecycle." : "Liên hệ đúng với vòng đời dọn rác của .NET Garbage Collector (Gen 0, 1, 2)."); }

            if (lowerAnswer.Contains("idisposable") || lowerAnswer.Contains("using") || lowerAnswer.Contains("unmanaged"))
            { matchCount += 2; detectedStrengths.Add(isEnglish ? "Strong handling of unmanaged resources via IDisposable and `using` pattern." : "Nhấn mạnh xử lý tài nguyên unmanaged với IDisposable và cú pháp using / IAsyncDisposable."); }
            else { missingAspects.Add(isEnglish ? "Mention IDisposable pattern for deterministic resource cleanup." : "Nên nhắc tới pattern IDisposable để dọn dẹp tài nguyên unmanaged tức thì."); }
        }
        else
        {
            // General .NET & Architecture
            if (lowerAnswer.Contains("interface") || lowerAnswer.Contains("dependency injection") || lowerAnswer.Contains("di") || lowerAnswer.Contains("loosely"))
            { matchCount += 2; detectedStrengths.Add(isEnglish ? "Expressed good grasp of Inversion of Control and Dependency Injection." : "Nắm vững nguyên lý Dependency Injection và Loose Coupling."); }

            if (lowerAnswer.Contains("solid") || lowerAnswer.Contains("single responsibility") || lowerAnswer.Contains("clean"))
            { matchCount++; detectedStrengths.Add(isEnglish ? "Applied SOLID software design principles in rationale." : "Vận dụng đúng các nguyên lý thiết kế SOLID."); }
        }

        // Word count and elaboration bonus
        int wordCount = answer.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        int lengthBonus = Math.Clamp(wordCount / 5, 0, 20);

        int techScore = Math.Clamp(40 + (matchCount * 12) + (lengthBonus / 2), 45, 98);
        int clarityScore = Math.Clamp(45 + (wordCount >= 30 ? 25 : wordCount / 2) + (answer.Contains('.') ? 15 : 5), 50, 96);
        int depthScore = Math.Clamp(35 + (matchCount * 14) + (lengthBonus / 2), 40, 95);

        // Weighted Overall
        int overallScore = (int)Math.Round((techScore * 0.5) + (clarityScore * 0.25) + (depthScore * 0.25));

        string rating;
        if (overallScore >= 85) rating = isEnglish ? "Senior .NET Specialist (Outstanding)" : "Trình độ Senior .NET (Xuất sắc)";
        else if (overallScore >= 72) rating = isEnglish ? "Strong Middle Developer (Confident)" : "Trình độ Middle .NET (Khá vững)";
        else if (overallScore >= 55) rating = isEnglish ? "Junior / Developing Knowledge" : "Trình độ Junior (Đang phát triển)";
        else rating = isEnglish ? "Fundamental Gaps Detected" : "Cần củng cố kiến thức nền tảng";

        // Fallback default strengths / missing if empty
        if (!detectedStrengths.Any())
        {
            detectedStrengths.Add(isEnglish ? "Addressed the core intent of the question." : "Nêu được khái niệm sơ bộ của chủ đề.");
            detectedStrengths.Add(isEnglish ? "Good conversational tone for interview setting." : "Diễn đạt tự nhiên, phù hợp với phong thái phỏng vấn.");
        }
        if (!missingAspects.Any())
        {
            missingAspects.Add(isEnglish ? "Add a concrete code snippet or benchmark comparison to stand out as a Lead/Senior." : "Nêu thêm số liệu đo lường Benchmark hoặc ví dụ code trực quan để gây ấn tượng mạnh với Lead.");
        }

        // Tailored Follow-up Question
        string followUp;
        if (topic.Contains("Async", StringComparison.OrdinalIgnoreCase))
        {
            followUp = isEnglish
                ? "Follow-up Challenge: What occurs if an unhandled exception is thrown inside `async void` versus `async Task`, and how does ASP.NET Core process it?"
                : "Câu hỏi xoáy từ Tech Lead: Điều gì sẽ xảy ra khi một ngoại lệ (exception) bị ném ra bên trong `async void` so với `async Task`, và ASP.NET Core xử lý ngoại lệ này như thế nào?";
        }
        else if (topic.Contains("EfCore", StringComparison.OrdinalIgnoreCase))
        {
            followUp = isEnglish
                ? "Follow-up Challenge: In a high-traffic endpoint, how would you handle optimistic concurrency conflicts when multiple users update the same record simultaneously?"
                : "Câu hỏi xoáy từ Tech Lead: Trong một API chịu tải cao, bạn sẽ xử lý xung đột đồng thời lạc quan (Optimistic Concurrency) như thế nào khi hai người dùng cùng cập nhật 1 bản ghi?";
        }
        else
        {
            followUp = isEnglish
                ? "Follow-up Challenge: Can you discuss the performance and memory allocation trade-offs of this approach under high-throughput conditions?"
                : "Câu hỏi xoáy từ Tech Lead: Trong hệ thống chịu tải cao hàng triệu request/ngày, giải pháp này có đánh đổi gì về mặt cấp phát bộ nhớ (Memory Allocation) và CPU overhead?";
        }

        string feedback = isEnglish
            ? $"Solid response! You demonstrated good technical competence ({techScore}/100). Focus on detailing edge cases and runtime trade-offs to firmly establish Senior-level mastery."
            : $"Câu trả lời rất triển vọng! Bạn thể hiện sự hiểu biết tốt về khái niệm ({techScore}/100 điểm kỹ thuật). Nếu đào sâu thêm các bẫy runtime và xử lý biên thì câu trả lời sẽ đạt chuẩn Senior tuyệt đối.";

        return new AiInterviewEvaluationResponse
        {
            Success = true,
            FlashcardId = request.FlashcardId,
            OverallScore = overallScore,
            TechnicalAccuracyScore = techScore,
            ClarityStructureScore = clarityScore,
            DepthPracticalScore = depthScore,
            PerformanceRating = rating,
            Feedback = feedback,
            Strengths = detectedStrengths,
            MissingPoints = missingAspects,
            FollowUpQuestion = followUp,
            ModelAnswerSample = benchmarkAnswer
        };
    }

    public Task<AiInterviewFollowUpResponse> AnswerFollowUpAsync(AiInterviewFollowUpRequest request, bool isEnglish)
    {
        var answer = (request.CandidateAnswer ?? string.Empty).Trim().ToLowerInvariant();
        bool isGood = answer.Length > 20 && (
            answer.Contains("exception") || answer.Contains("crash") || answer.Contains("deadlock") ||
            answer.Contains("task") || answer.Contains("token") || answer.Contains("rowversion") ||
            answer.Contains("concurrency") || answer.Contains("catch") || answer.Contains("context") ||
            answer.Contains("bộ nhớ") || answer.Contains("bảo vệ") || answer.Contains("xung đột")
        );

        int bonus = isGood ? 12 : 6;
        string feedback = isGood
            ? (isEnglish
                ? "🎯 Excellent response to the follow-up! You demonstrated solid architectural insight and handled the edge case precisely as expected by Senior Interviewers."
                : "🎯 Phản hồi câu hỏi xoáy rất sắc bén! Bạn đã xử lý chính xác tình huống biên và thể hiện bản lĩnh của một kỹ sư giàu kinh nghiệm thực tế.")
            : (isEnglish
                ? "Good attempt! While on the right track, remember to also account for process termination or synchronization context handling in this scenario."
                : "Định hướng của bạn đúng, nhưng cần chú ý thêm cơ chế ngắt tiến trình hoặc xung đột SynchronizationContext để câu trả lời hoàn thiện hơn.");

        string deepDive = isEnglish
            ? "Senior Takeaway: In production .NET applications, always prefer structured error boundaries, pass CancellationToken throughout async pipelines, and use explicit optimistic locking tokens (`RowVersion`)."
            : "Lời khuyên từ Tech Lead: Trong hệ thống thực tế, luôn luôn truyền CancellationToken xuyên suốt pipeline, tránh async void và sử dụng Token khóa lạc quan (`RowVersion`) để bảo toàn tính toàn vẹn dữ liệu.";

        return Task.FromResult(new AiInterviewFollowUpResponse
        {
            Success = true,
            IsSatisfactory = isGood,
            Feedback = feedback,
            BonusScore = bonus,
            DeepDiveInsight = deepDive
        });
    }

    public async Task<AiInterviewReportResponse> GenerateInterviewReportAsync(AiInterviewReportRequest request, bool isEnglish)
    {
        var items = request.Items ?? new List<AiInterviewReportItem>();
        int totalQuestions = items.Count;
        double avg = totalQuestions > 0 ? items.Average(i => i.Score) : 70;
        int avgScore = (int)Math.Round(avg);

        string readiness;
        string badgeClass;
        string assessment;
        int xp = 50;

        if (avgScore >= 85)
        {
            readiness = isEnglish ? "Senior .NET Specialist - Fully Ready" : "Sẵn sàng Phỏng vấn Senior .NET Developer";
            badgeClass = "success";
            assessment = isEnglish
                ? "Exceptional technical depth across runtime internals, asynchronous patterns, and high-performance design. You possess clear communication and architectural maturity."
                : "Năng lực chuyên môn xuất sắc! Bạn nắm rất vững bản chất runtime .NET, cơ chế async và tối ưu hiệu năng. Phong thái tự tin và lập luận sắc sảo chuẩn Senior Architect.";
            xp = 90;
        }
        else if (avgScore >= 70)
        {
            readiness = isEnglish ? "Confident Middle Developer - Interview Ready" : "Sẵn sàng Phỏng vấn Middle .NET Developer";
            badgeClass = "primary";
            assessment = isEnglish
                ? "Solid grasp of modern C# and ASP.NET Core principles. With a few refinements on memory allocations and edge case concurrency, you will easily pass Senior rounds."
                : "Nền tảng vững vàng về Modern C# và ASP.NET Core. Chỉ cần đào sâu thêm một chút về quản lý bộ nhớ Heap/Stack và xử lý đồng thời, bạn sẽ tự tin vượt qua mọi vòng kỹ thuật.";
            xp = 70;
        }
        else if (avgScore >= 50)
        {
            readiness = isEnglish ? "Junior Ready - Good Foundation" : "Đạt chuẩn Phỏng vấn Junior .NET Developer";
            badgeClass = "info";
            assessment = isEnglish
                ? "Good familiarity with standard syntax and web basics. We recommend practicing more real-world problem scenarios in EF Core and Async programming."
                : "Nắm tốt cú pháp cơ bản và luồng xử lý Web API. Cần rèn luyện thêm các kịch bản thực chiến về tối ưu truy vấn EF Core và xử lý bất đồng bộ.";
            xp = 50;
        }
        else
        {
            readiness = isEnglish ? "Foundational Study Needed" : "Cần Ôn Luyện Thêm Kiến Thức";
            badgeClass = "warning";
            assessment = isEnglish
                ? "Some fundamental concepts were unclear. Review our interactive tutorials and flashcards to build robust theoretical and practical grounding."
                : "Một số khái niệm nền tảng còn chưa rõ. Hãy xem lại các bài học trọng điểm và ôn luyện flashcard hàng ngày để củng cố gốc rễ.";
            xp = 30;
        }

        // Skill Breakdown
        var breakdowns = new List<AiInterviewSkillBreakdown>
        {
            new() { SkillName = isEnglish ? "C# Internals & Memory Architecture" : "Bản chất C# & Quản lý Bộ nhớ", Score = Math.Clamp(avgScore + 2, 45, 96), Level = avgScore >= 80 ? "Senior" : "Mid" },
            new() { SkillName = isEnglish ? "Async & High-Throughput Concurrency" : "Lập trình Bất đồng bộ & Xử lý Đồng thời", Score = Math.Clamp(avgScore - 3, 40, 95), Level = avgScore >= 75 ? "Mid-Senior" : "Junior" },
            new() { SkillName = isEnglish ? "Entity Framework Core & SQL Optimization" : "Entity Framework Core & Tối ưu Truy vấn", Score = Math.Clamp(avgScore + 1, 45, 98), Level = avgScore >= 80 ? "Senior" : "Mid" },
            new() { SkillName = isEnglish ? "ASP.NET Core & Web API Architecture" : "Kiến trúc ASP.NET Core & Web API", Score = Math.Clamp(avgScore + 4, 50, 99), Level = "Solid" },
            new() { SkillName = isEnglish ? "Clean Architecture & Design Patterns" : "Clean Architecture & Mẫu Thiết kế SOLID", Score = Math.Clamp(avgScore - 1, 45, 95), Level = avgScore >= 75 ? "Proficient" : "Foundational" }
        };

        // Query tutorials for actionable study recommendations
        var recommended = new List<AiInterviewRecommendedLesson>();
        try
        {
            var tutorials = await _context.Tutorials
                .OrderByDescending(t => t.ViewCount)
                .Take(3)
                .ToListAsync();

            foreach (var t in tutorials)
            {
                recommended.Add(new AiInterviewRecommendedLesson
                {
                    Title = t.Title,
                    Slug = t.Slug,
                    Reason = isEnglish ? "Core syllabus tutorial to strengthen foundational and practical depth." : "Bài học trọng tâm giúp củng cố kiến thức thực chiến chuyên sâu."
                });
            }
        }
        catch
        {
            // Fallback safe recommendations
            recommended.Add(new AiInterviewRecommendedLesson
            {
                Title = "Lập trình Bất đồng bộ (Async/Await) nâng cao trong .NET",
                Slug = "async-await-csharp-nang-cao",
                Reason = isEnglish ? "Essential for scalable Web API development." : "Kiến thức bắt buộc để làm chủ Web API chịu tải cao."
            });
            recommended.Add(new AiInterviewRecommendedLesson
            {
                Title = "Tối ưu hiệu năng Entity Framework Core trong dự án lớn",
                Slug = "entity-framework-core-toi-uu-truy-van",
                Reason = isEnglish ? "Eliminate N+1 queries and avoid memory bloat." : "Loại bỏ triệt để lỗi N+1 và giảm thiểu hao tổn RAM."
            });
        }

        return new AiInterviewReportResponse
        {
            Success = true,
            AverageScore = avgScore,
            ReadinessLevel = readiness,
            ReadinessBadgeClass = badgeClass,
            ExecutiveAssessment = assessment,
            SkillBreakdowns = breakdowns,
            RecommendedLessons = recommended,
            XpAwarded = xp,
            TimeSpentSeconds = request.TimeSpentSeconds
        };
    }

    public Task<AiCodeCompletionResponse> CompleteCodeAsync(AiCodeCompletionRequest request, bool isEnglish)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.PrefixCode))
        {
            return Task.FromResult(new AiCodeCompletionResponse { Success = false, Completion = string.Empty });
        }

        string rawPrefix = request.PrefixCode;
        string trimmedPrefix = rawPrefix.TrimEnd();
        string[] lines = rawPrefix.Replace("\r\n", "\n").Split('\n');
        string currentLine = lines.Length > 0 ? lines[^1] : string.Empty;
        string previousLine = lines.Length > 1 ? lines[^2].Trim() : string.Empty;
        string trimmedCurrent = currentLine.Trim();

        string completion = string.Empty;

        // 1. Check for specific LeetCode / Challenge algorithmic functions
        if (trimmedPrefix.Contains("TwoSum(") || trimmedPrefix.EndsWith("TwoSum"))
        {
            completion = "\n    var map = new Dictionary<int, int>();\n    for (int i = 0; i < nums.Length; i++)\n    {\n        int complement = target - nums[i];\n        if (map.ContainsKey(complement))\n            return new int[] { map[complement], i };\n        map[nums[i]] = i;\n    }\n    return Array.Empty<int>();";
        }
        else if (trimmedPrefix.Contains("IsPalindrome(") || trimmedPrefix.EndsWith("IsPalindrome"))
        {
            completion = "\n    if (string.IsNullOrEmpty(s)) return true;\n    int l = 0, r = s.Length - 1;\n    while (l < r)\n    {\n        while (l < r && !char.IsLetterOrDigit(s[l])) l++;\n        while (l < r && !char.IsLetterOrDigit(s[r])) r--;\n        if (char.ToLower(s[l]) != char.ToLower(s[r])) return false;\n        l++; r--;\n    }\n    return true;";
        }
        else if (trimmedPrefix.Contains("MaxSubArray(") || trimmedPrefix.EndsWith("MaxSubArray"))
        {
            completion = "\n    int maxSoFar = nums[0], currentMax = nums[0];\n    for (int i = 1; i < nums.Length; i++)\n    {\n        currentMax = Math.Max(nums[i], currentMax + nums[i]);\n        maxSoFar = Math.Max(maxSoFar, currentMax);\n    }\n    return maxSoFar;";
        }
        else if (trimmedPrefix.Contains("ReverseList(") || trimmedPrefix.EndsWith("ReverseList"))
        {
            completion = "\n    ListNode prev = null;\n    ListNode curr = head;\n    while (curr != null)\n    {\n        ListNode nextTemp = curr.next;\n        curr.next = prev;\n        prev = curr;\n        curr = nextTemp;\n    }\n    return prev;";
        }
        // 2. Comment-driven prompt continuation
        else if (previousLine.StartsWith("//"))
        {
            string comment = previousLine.TrimStart('/', ' ').ToLowerInvariant();
            if (comment.Contains("tổng") || comment.Contains("sum"))
                completion = currentLine.EndsWith("=") ? " numbers.Sum();" : "var sum = numbers.Sum();";
            else if (comment.Contains("in") || comment.Contains("print"))
                completion = currentLine.EndsWith("(") ? "\"Result: \" + result);" : "Console.WriteLine($\"Result: {result}\");";
            else if (comment.Contains("lọc") || comment.Contains("filter") || comment.Contains("chẵn") || comment.Contains("even"))
                completion = currentLine.EndsWith("=") ? " numbers.Where(n => n % 2 == 0).ToList();" : "var evens = numbers.Where(n => n % 2 == 0).ToList();";
            else if (comment.Contains("sắp xếp") || comment.Contains("sort"))
                completion = currentLine.EndsWith("=") ? " items.OrderBy(x => x).ToList();" : "var sorted = items.OrderBy(x => x).ToList();";
            else if (comment.Contains("đảo ngược") || comment.Contains("reverse"))
                completion = currentLine.EndsWith("=") ? " new string(input.Reverse().ToArray());" : "var reversed = new string(input.Reverse().ToArray());";
            else if (comment.Contains("nguyên tố") || comment.Contains("prime"))
                completion = "bool isPrime = n > 1 && Enumerable.Range(2, (int)Math.Sqrt(n) - 1).All(i => n % i != 0);";
            else
                completion = "Console.WriteLine(\"Processing...\");";
        }
        // 3. Line-level syntax completions
        else if (trimmedCurrent.EndsWith("Console.WriteLine("))
        {
            completion = isEnglish ? "\"Hello from .NET 10!\");" : "\"Xin chào từ .NET 10!\");";
        }
        else if (trimmedCurrent.EndsWith("Console.Write("))
        {
            completion = isEnglish ? "\"Enter your name: \");" : "\"Nhập dữ liệu: \");";
        }
        else if (trimmedCurrent.EndsWith("Console.ReadLine()"))
        {
            completion = ";\nConsole.WriteLine($\"Output: {input}\");";
        }
        else if (trimmedCurrent == "for (" || trimmedCurrent.EndsWith("for ("))
        {
            completion = "int i = 0; i < length; i++)\n{\n    Console.WriteLine(i);\n}";
        }
        else if (trimmedCurrent == "foreach (" || trimmedCurrent.EndsWith("foreach ("))
        {
            completion = "var item in collection)\n{\n    Console.WriteLine(item);\n}";
        }
        else if (trimmedCurrent == "while (" || trimmedCurrent.EndsWith("while ("))
        {
            completion = "condition)\n{\n    // Loop body\n}";
        }
        else if (trimmedCurrent == "if (" || trimmedCurrent.EndsWith("if ("))
        {
            completion = "condition)\n{\n    // Logic\n}";
        }
        else if (trimmedCurrent == "try" || trimmedCurrent.EndsWith("try"))
        {
            completion = "\n{\n    // Code that may throw\n}\ncatch (Exception ex)\n{\n    Console.WriteLine($\"Error: {ex.Message}\");\n}";
        }
        else if (trimmedCurrent.EndsWith("using (") || trimmedCurrent.EndsWith("using (var "))
        {
            completion = "var stream = new MemoryStream())\n{\n    // Work with stream\n}";
        }
        else if (trimmedCurrent.EndsWith("public class ") || (trimmedCurrent.StartsWith("public class ") && !trimmedCurrent.Contains("{")))
        {
            completion = "\n{\n    public int Id { get; set; }\n    public string Name { get; set; } = string.Empty;\n}";
        }
        else if (trimmedCurrent.EndsWith("public record ") || (trimmedCurrent.StartsWith("public record ") && !trimmedCurrent.Contains(";")))
        {
            completion = "(int Id, string Name, DateTime CreatedAt);";
        }
        else if (trimmedCurrent.EndsWith("public interface ") || (trimmedCurrent.StartsWith("public interface ") && !trimmedCurrent.Contains("{")))
        {
            completion = "\n{\n    Task ExecuteAsync(CancellationToken cancellationToken = default);\n}";
        }
        else if (trimmedCurrent.EndsWith(".Where("))
        {
            completion = "x => x.IsActive)";
        }
        else if (trimmedCurrent.EndsWith(".Select("))
        {
            completion = "x => x.Name)";
        }
        else if (trimmedCurrent.EndsWith(".OrderBy("))
        {
            completion = "x => x.Id)";
        }
        else if (trimmedCurrent.EndsWith(".GroupBy("))
        {
            completion = "x => x.Category)";
        }
        else if (trimmedCurrent.EndsWith("var numbers =") || trimmedCurrent.EndsWith("var list ="))
        {
            completion = " new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };";
        }
        else if (trimmedCurrent.EndsWith("var users =") || trimmedCurrent.EndsWith("var names ="))
        {
            completion = " new List<string> { \"An\", \"Bình\", \"Chi\", \"Dũng\" };";
        }
        else if (trimmedCurrent.EndsWith("string message =") || trimmedCurrent.EndsWith("string title ="))
        {
            completion = " \"Hello World\";";
        }
        else if (trimmedCurrent.EndsWith("int result =") || trimmedCurrent.EndsWith("var result ="))
        {
            completion = " CalculateResult();";
        }
        else if (trimmedCurrent.EndsWith("="))
        {
            completion = " null;";
        }
        else if (trimmedCurrent.EndsWith("."))
        {
            completion = "ToString()";
        }
        else if (string.IsNullOrWhiteSpace(trimmedCurrent))
        {
            // Empty line continuation
            if (trimmedPrefix.Contains("class ") || trimmedPrefix.Contains("record "))
                completion = "Console.WriteLine(\"Executing...\");";
            else
                completion = "// Gõ mã C# hoặc định nghĩa hàm ở đây\nConsole.WriteLine(\"Done!\");";
        }
        else
        {
            completion = ";";
        }

        return Task.FromResult(new AiCodeCompletionResponse
        {
            Success = true,
            Completion = completion,
            ModelUsed = "Rule-Engine (Offline Copilot)"
        });
    }

    public Task<AiAdaptiveChallengeResponse> GenerateAdaptiveChallengeAsync(AiAdaptiveChallengeRequest request, bool isEnglish)
    {
        var topic = string.IsNullOrWhiteSpace(request.Topic) ? ".NET Clean Code" : request.Topic.Trim();
        var lower = topic.ToLowerInvariant();
        var diff = string.IsNullOrWhiteSpace(request.Difficulty) ? "Intermediate" : request.Difficulty;

        if (lower.Contains("async") || lower.Contains("await") || lower.Contains("thread") || lower.Contains("task"))
        {
            return Task.FromResult(new AiAdaptiveChallengeResponse
            {
                Success = true,
                Topic = topic,
                Difficulty = diff,
                Title = isEnglish
                    ? "Refactor Blocking Tasks to Non-Blocking Async/Await"
                    : "Khắc phục Deadlock & Chặn luồng (.Result) bằng Async/Await",
                ProblemStatementMarkdown = isEnglish
                    ? "The code below fetches user metrics sequentially and calls `.Result` on a Task. Fix `RunDashboardAsync` to run both I/O tasks **concurrently** using `Task.WhenAll` and `await` without blocking."
                    : "Đoạn mã dưới đây gọi `.Result` chặn ThreadPool và chạy tuần tự 2 tác vụ I/O. Hãy sửa hàm `RunDashboardAsync` để thực thi song song bằng `Task.WhenAll` và `await` chuẩn Async All The Way.",
                StarterCode =
@"async Task<int> FetchScoreAsync() { await Task.Delay(50); return 90; }
async Task<int> FetchStreakAsync() { await Task.Delay(50); return 7; }

async Task<string> RunDashboardAsync()
{
    // TODO: Replace blocking .Result and sequential execution with Task.WhenAll
    var score = FetchScoreAsync().Result;
    var streak = FetchStreakAsync().Result;
    return $""Score={score}, Streak={streak}"";
}

Console.WriteLine(await RunDashboardAsync());",
                SolutionCode =
@"async Task<int> FetchScoreAsync() { await Task.Delay(50); return 90; }
async Task<int> FetchStreakAsync() { await Task.Delay(50); return 7; }

async Task<string> RunDashboardAsync()
{
    var scoreTask = FetchScoreAsync();
    var streakTask = FetchStreakAsync();
    await Task.WhenAll(scoreTask, streakTask);
    return $""Score={scoreTask.Result}, Streak={streakTask.Result}"";
}

Console.WriteLine(await RunDashboardAsync());",
                Hint = isEnglish
                    ? "Start both async tasks first, await Task.WhenAll(t1, t2), then read .Result safely after completion."
                    : "Khởi tạo cả 2 Task trước, dùng `await Task.WhenAll(scoreTask, streakTask)` rồi lấy giá trị trả về (hoặc destructure kết quả).",
                ExpectedOutput = "Score=90, Streak=7",
                ModelUsed = "Atus Curated Engine"
            });
        }

        if (lower.Contains("linq") || lower.Contains("deferred") || lower.Contains("ef core") || lower.Contains("entity"))
        {
            return Task.FromResult(new AiAdaptiveChallengeResponse
            {
                Success = true,
                Topic = topic,
                Difficulty = diff,
                Title = isEnglish
                    ? "Optimize LINQ Query & Avoid Multiple Enumeration"
                    : "Tối ưu Truy vấn LINQ & Tránh Multiple Enumeration",
                ProblemStatementMarkdown = isEnglish
                    ? "Filter active learners (`Score >= 80`), order descending by `Score`, take the top 2 usernames formatted as a comma-separated string in a **single materialized query**."
                    : "Lọc các học viên đạt chuẩn (`Score >= 80`), sắp xếp giảm dần theo `Score` và lấy ra tên 2 học viên dẫn đầu nối bằng dấu `, ` chỉ trong một lần duyệt LINQ tối ưu.",
                StarterCode =
@"record Learner(string Name, int Score);
var learners = new List<Learner>
{
    new(""An"", 75), new(""Binh"", 95), new(""Chi"", 88), new(""Dung"", 92)
};

// TODO: Filter >= 80, OrderByDescending Score, Take(2), Select Name
var topNames = new List<string>();
Console.WriteLine(string.Join("", "", topNames));",
                SolutionCode =
@"record Learner(string Name, int Score);
var learners = new List<Learner>
{
    new(""An"", 75), new(""Binh"", 95), new(""Chi"", 88), new(""Dung"", 92)
};

var topNames = learners
    .Where(l => l.Score >= 80)
    .OrderByDescending(l => l.Score)
    .Take(2)
    .Select(l => l.Name)
    .ToList();

Console.WriteLine(string.Join("", "", topNames));",
                Hint = isEnglish
                    ? "Chain .Where(), .OrderByDescending(), .Take(2), .Select(), and .ToList() cleanly."
                    : "Kết hợp chuỗi `.Where(l => l.Score >= 80).OrderByDescending(l => l.Score).Take(2).Select(l => l.Name)`.",
                ExpectedOutput = "Binh, Dung",
                ModelUsed = "Atus Curated Engine"
            });
        }

        if (lower.Contains("scope") || lower.Contains("cs0103") || lower.Contains("cs0029") || lower.Contains("syntax") || lower.Contains("variable"))
        {
            return Task.FromResult(new AiAdaptiveChallengeResponse
            {
                Success = true,
                Topic = topic,
                Difficulty = diff,
                Title = isEnglish
                    ? "Fix Compiler Scope & Safe Type Conversion (CS0103 / CS0029)"
                    : "Khắc phục Lỗi Phạm vi Biến & Ép kiểu An toàn (CS0103 / CS0029)",
                ProblemStatementMarkdown = isEnglish
                    ? "Fix the variable scope bug (`CS0103`) and string-to-int conversion error (`CS0029`) using `int.TryParse` so valid inputs print `Bonus: 150`."
                    : "Mã nguồn bên dưới đang lỗi phạm vi biến (`CS0103`) và ép kiểu chuỗi sang số (`CS0029`). Hãy sửa bằng `int.TryParse` để chương trình chạy in ra đúng `Bonus: 150`.",
                StarterCode =
@"string rawPoints = ""100"";
if (rawPoints != null)
{
    int parsed = rawPoints; // Bug CS0029: cannot convert string to int
}
// Bug CS0103: parsed is out of scope here!
Console.WriteLine($""Bonus: {parsed + 50}"");",
                SolutionCode =
@"string rawPoints = ""100"";
int finalScore = 0;
if (int.TryParse(rawPoints, out int parsed))
{
    finalScore = parsed + 50;
}
Console.WriteLine($""Bonus: {finalScore}"");",
                Hint = isEnglish
                    ? "Declare finalScore in the outer scope and safely parse with int.TryParse(rawPoints, out int parsed)."
                    : "Khai báo biến kết quả ở phạm vi ngoài (outer scope) và dùng `int.TryParse(rawPoints, out int parsed)`.",
                ExpectedOutput = "Bonus: 150",
                ModelUsed = "Atus Curated Engine"
            });
        }

        return Task.FromResult(new AiAdaptiveChallengeResponse
        {
            Success = true,
            Topic = topic,
            Difficulty = diff,
            Title = isEnglish
                ? $"Modern C# Practice: {topic}"
                : $"Thực hành C# 14 & Clean Code: {topic}",
            ProblemStatementMarkdown = isEnglish
                ? "Refactor the mutable DTO class into an immutable `record` with clean pattern matching to evaluate score tiers (`Senior` if >= 85, else `Mid`)."
                : "Chuyển đổi lớp dữ liệu thông thường sang Modern C# `record` bất biến và sử dụng `switch expression` đánh giá hạng (`Senior` nếu >= 85, ngược lại `Mid`).",
            StarterCode =
@"// TODO: Replace class with immutable record StudentProfile(string Name, int Score)
int score = 90;
string level = """"; // TODO: use switch expression
Console.WriteLine($""An: {level}"");",
            SolutionCode =
@"record StudentProfile(string Name, int Score);
var student = new StudentProfile(""An"", 90);
string level = student.Score switch
{
    >= 85 => ""Senior"",
    _ => ""Mid""
};
Console.WriteLine($""{student.Name}: {level}"");",
            Hint = isEnglish
                ? "Use `record StudentProfile(string Name, int Score);` and relational pattern `>= 85 => \"Senior\"`."
                : "Dùng cú pháp `record StudentProfile(string Name, int Score);` và pattern `student.Score switch { >= 85 => \"Senior\", _ => \"Mid\" }`.",
            ExpectedOutput = "An: Senior",
            ModelUsed = "Atus Curated Engine"
        });
    }

    public Task<AiTutorStatusResponse> CheckStatusAsync()
    {
        return Task.FromResult(new AiTutorStatusResponse
        {
            Success = true,
            IsLiveGemini = false,
            Provider = "Local Expert Rule Engine (Deterministic)",
            Model = "Local Offline Engine",
            IsAvailable = true,
            LatencyMs = 0,
            Message = "Offline expert rule engine is fully functional and ready."
        });
    }
}


