using Microsoft.EntityFrameworkCore;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

/// <summary>
/// Idempotently seeds 40 additional bilingual (VI/EN) quiz questions across
/// ASP.NET Core, EF Core, Microservices, Concurrency, Security, DSA, and DevOps
/// (expanding the live bank from 121 to 161 questions).
/// </summary>
public static partial class DeepDomainQuizSeeder
{
    private static readonly Lazy<IReadOnlyList<ExpandedQuizSpec>> AllSpecsLazy = new(() =>
    [
        .. BuildPart1Specs(),
        .. BuildPart2Specs()
    ]);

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

    private static IReadOnlyList<ExpandedQuizSpec> BuildPart1Specs() =>
    [
        new(
            "xac-thuc-phan-quyen-aspnet-core-jwt-bearer-identity-rbac",
            DifficultyLevel.Intermediate,
            "Thuộc tính nào trên JWT xác định máy chủ phát hành token và thường được kiểm tra qua `ValidateIssuer`?",
            "`sub`", "`iss`", "`jti`", "`aud`", "B",
            "Claim `iss` (Issuer) cho biết hệ thống phát hành token; bật `ValidateIssuer = true` giúp chặn token giả từ nguồn khác.",
            "Which JWT claim identifies the token issuer and is checked via `ValidateIssuer`?",
            "`sub`", "`iss`", "`jti`", "`aud`",
            "The `iss` (Issuer) claim identifies who issued the JWT; validating it rejects tokens minted by untrusted issuers."),
        new(
            "xac-thuc-phan-quyen-aspnet-core-jwt-bearer-identity-rbac",
            DifficultyLevel.Advanced,
            "Vì sao Refresh Token thường được lưu dạng băm (hash) kèm cơ chế rotation trong cơ sở dữ liệu?",
            "Để giảm kích thước JSON trên header `Authorization`.",
            "Để nếu DB lộ hoặc token cũ bị đánh cắp, kẻ tấn công không dùng lại được và hệ thống phát hiện reuse.",
            "Vì JWT không thể chứa thời gian hết hạn.",
            "Để bỏ qua kiểm tra HTTPS.", "B",
            "Lưu hash + rotation (cấp token mới và vô hiệu token cũ sau mỗi lần dùng) ngăn replay và bảo vệ tài khoản ngay cả khi bị rò rỉ DB.",
            "Why are refresh tokens typically stored hashed with rotation enabled in the database?",
            "To shrink the `Authorization` header size.",
            "So leaked DB rows cannot be replayed and reused stolen tokens can be detected and revoked.",
            "Because JWTs cannot include expiration times.",
            "To bypass HTTPS requirements.",
            "Hashing plus single-use rotation limits blast radius after a DB leak and lets the server detect token reuse."),
        new(
            "transactions-concurrency-control-repository-pattern-ef-core",
            DifficultyLevel.Advanced,
            "Trong EF Core, cơ chế Optimistic Concurrency thường phát hiện ghi đè xung đột nhờ loại cột nào?",
            "Cột `[Timestamp]` / rowversion (`IsConcurrencyToken()`).",
            "Cột `CreatedAt` không có index.",
            "Khóa ngoại nullable.",
            "Cột `nvarchar(max)`.", "A",
            "EF Core kèm giá trị rowversion/concurrency token cũ vào mệnh đề `WHERE` của `UPDATE`/`DELETE`; nếu 0 dòng bị ảnh hưởng sẽ ném `DbUpdateConcurrencyException`.",
            "In EF Core, which column pattern powers Optimistic Concurrency conflict detection?",
            "A `[Timestamp]` / rowversion column (or `IsConcurrencyToken()`).",
            "An unindexed `CreatedAt` column.",
            "A nullable foreign key.",
            "An `nvarchar(max)` column.",
            "EF Core appends the original token to the `UPDATE`/`DELETE` `WHERE` clause and throws `DbUpdateConcurrencyException` when zero rows match."),
        new(
            "transactions-concurrency-control-repository-pattern-ef-core",
            DifficultyLevel.Intermediate,
            "Khi bắt gặp `DbUpdateConcurrencyException` trong API đặt hàng, hướng xử lý an toàn nhất là gì?",
            "Bỏ qua exception và trả về `200 OK`.",
            "Tải lại trạng thái mới nhất từ DB, giải quyết xung đột theo nghiệp vụ (client/database wins) hoặc trả `409 Conflict`.",
            "Xóa toàn bộ bảng trong transaction.",
            "Tắt khóa chính tạm thời.", "B",
            "Trả `409 Conflict` hoặc merge theo quy tắc nghiệp vụ rõ ràng giúp tránh bán âm tồn kho hay mất cập nhật.",
            "What is the safest response when handling `DbUpdateConcurrencyException` in an order API?",
            "Swallow the exception and return `200 OK`.",
            "Reload current DB values, resolve according to business rules, or return `409 Conflict`.",
            "Truncate the table inside the transaction.",
            "Temporarily disable the primary key.",
            "Returning `409 Conflict` or applying an explicit conflict-resolution policy prevents lost updates and overselling."),
        new(
            "thiet-ke-quan-he-du-lieu-ef-core-fluent-api",
            DifficultyLevel.Intermediate,
            "Trong EF Core Fluent API, hành vi `DeleteBehavior.Restrict` khác `Cascade` như thế nào?",
            "`Restrict` chặn xóa bản ghi cha nếu vẫn còn bản ghi con tham chiếu; `Cascade` tự động xóa luôn các con.",
            "`Restrict` chỉ chạy trên SQLite.",
            "`Cascade` không tạo ràng buộc khóa ngoại.",
            "Cả hai xóa toàn bộ dữ liệu giống nhau.", "A",
            "`Restrict` (hoặc `NoAction`) bảo vệ dữ liệu nghiệp vụ quan trọng khỏi bị xóa dây chuyền ngoài ý muốn.",
            "How does `DeleteBehavior.Restrict` differ from `Cascade` in EF Core Fluent API?",
            "`Restrict` blocks deleting a parent while dependent children exist; `Cascade` automatically deletes children.",
            "`Restrict` only works on SQLite.",
            "`Cascade` skips foreign-key constraints.",
            "Both delete rows identically.",
            "`Restrict` protects critical child records from accidental cascading deletion."),
        new(
            "efcore-interceptors-soft-delete-audit-logging-multitenancy",
            DifficultyLevel.Advanced,
            "Khi kết hợp `HasQueryFilter` cho Soft Delete và Multi-tenancy trên cùng entity trong EF Core, cần lưu ý điều gì?",
            "Mỗi lần gọi `HasQueryFilter` sẽ ghi đè filter trước, vì vậy cần gộp chung cả hai điều kiện trong **một** biểu thức lambda.",
            "EF Core tự động OR hai điều kiện lại với nhau.",
            "Không được dùng `Guid` cho `TenantId`.",
            "Phải tắt hoàn toàn `AsNoTracking()`.", "A",
            "Gọi `HasQueryFilter` hai lần trên cùng entity sẽ chỉ giữ biểu thức cuối; hãy gộp `e => !e.IsDeleted && e.TenantId == currentTenantId`.",
            "What must you watch out for when combining Soft Delete and Multi-tenancy `HasQueryFilter` calls on one EF Core entity?",
            "Later `HasQueryFilter` calls overwrite earlier ones, so combine both predicates in a single lambda expression.",
            "EF Core automatically ORs multiple filters together.",
            "`TenantId` cannot be a `Guid`.",
            "`AsNoTracking()` must be disabled.",
            "EF Core stores one global query filter per entity type, so combine `!e.IsDeleted && e.TenantId == ...` in one filter."),
        new(
            "ket-hop-efcore-va-dapper-micro-orm-high-throughput",
            DifficultyLevel.Intermediate,
            "Rủi ro bảo mật lớn nhất khi tự ghép chuỗi SQL với Dapper là gì và cách phòng tránh?",
            "Chậm khi dùng `async`; khắc phục bằng `Task.Run`.",
            "SQL Injection; luôn truyền tham số ẩn danh (`new { id }`) để Dapper tạo parameterized query.",
            "Không ánh xạ được `DateTime`.",
            "Mất index của PostgreSQL.", "B",
            "Không bao giờ nội suy chuỗi `$\"... WHERE id = {id}\"` vào SQL; luôn dùng `@id` kèm anonymous object tham số.",
            "What is the biggest security risk when writing raw SQL in Dapper, and how do you prevent it?",
            "Slow async calls; wrap in `Task.Run`.",
            "SQL injection; always bind values via anonymous parameter objects (`new { id }`).",
            "`DateTime` mapping failures.",
            "Dropping PostgreSQL indexes.",
            "Never interpolate user input into SQL strings; pass `@param` placeholders and parameter objects so SQL stays parameterized."),
        new(
            "kien-truc-microservices-bounded-contexts-yarp-gateway",
            DifficultyLevel.Intermediate,
            "Trong YARP API Gateway, header `X-Correlation-ID` giúp ích gì khi debug hệ thống microservices?",
            "Tăng tốc nén Gzip gấp 3 lần.",
            "Theo dõi xuyên suốt 1 request từ Gateway qua nhiều microservice trong log và OpenTelemetry traces.",
            "Thay thế cơ chế JWT Bearer.",
            "Tự động mở rộng PostgreSQL read replica.", "B",
            "Cùng một `X-Correlation-ID` xuyên suốt mọi log/span giúp khoanh vùng lỗi nhanh chóng trong kiến trúc phân tán.",
            "How does `X-Correlation-ID` help inside a YARP API Gateway microservices stack?",
            "It triples Gzip compression speed.",
            "It traces one request across the gateway and downstream services in logs and OpenTelemetry spans.",
            "It replaces JWT Bearer authentication.",
            "It auto-scales PostgreSQL read replicas.",
            "Propagating a correlation ID links logs and distributed traces across every hop of a single user request."),
        new(
            "kien-truc-microservices-bounded-contexts-yarp-gateway",
            DifficultyLevel.Advanced,
            "Vì sao mỗi microservice theo DDD thường sở hữu database/schema riêng (Database-per-Service)?",
            "Để mọi service JOIN chéo bảng trực tiếp dễ hơn.",
            "Để giảm coupling triển khai, cô lập lỗi và cho phép mỗi bounded context chọn mô hình lưu trữ phù hợp.",
            "Vì PostgreSQL không hỗ trợ quá 5 bảng.",
            "Để bỏ qua hoàn toàn message broker.", "B",
            "Tách sở hữu dữ liệu giúp triển khai độc lập; dữ liệu liên service đồng bộ qua API hoặc event (RabbitMQ/Kafka).",
            "Why do DDD microservices typically follow the Database-per-Service pattern?",
            "To make cross-service SQL JOINs easier.",
            "To avoid deployment coupling, isolate faults, and let each bounded context own its schema.",
            "Because PostgreSQL caps schemas at five tables.",
            "To remove message brokers.",
            "Private ownership keeps schemas decoupled so teams evolve services independently via APIs or events."),
        new(
            "event-driven-architecture-rabbitmq-kafka-trieu-request",
            DifficultyLevel.Advanced,
            "Trong Apache Kafka, làm thế nào để tăng tốc xử lý song song cho một Consumer Group?",
            "Tăng số consumer lên gấp 10 lần số partition.",
            "Tăng số partition của topic sao cho >= số consumer instance (mỗi partition giao cho tối đa 1 consumer trong cùng group).",
            "Tắt offset commit hoàn toàn.",
            "Đổi serialization sang XML.", "B",
            "Đơn vị song song của Kafka là **partition**; consumer thừa hơn số partition trong cùng group sẽ đứng chờ (idle).",
            "How do you scale parallel throughput for an Apache Kafka Consumer Group?",
            "Spawn 10x more consumers than partitions.",
            "Increase topic partitions to match active consumers (each partition maps to one consumer per group).",
            "Disable offset commits completely.",
            "Switch payloads to XML.",
            "A Kafka partition is assigned to at most one consumer per group, so partition count bounds parallelism."),
        new(
            "masstransit-microservices-pub-sub-dlq-outbox-pattern",
            DifficultyLevel.Intermediate,
            "Vai trò của Dead Letter Queue (DLQ / `_error` queue) trong MassTransit + RabbitMQ là gì?",
            "Xóa ngay lập tức mọi event thành công.",
            "Cô lập message xử lý lỗi sau khi hết số lần retry để không chặn các message hợp lệ và cho phép điều tra/replay.",
            "Thay thế cơ sở dữ liệu chính.",
            "Tự động tạo chứng chỉ TLS.", "B",
            "Poison messages được chuyển sang `_error` queue giúp pipeline tiếp tục thông suốt và đội vận hành có thể replay sau khi sửa bug.",
            "What is the role of a Dead Letter Queue (`_error` queue) in MassTransit + RabbitMQ?",
            "Immediately deletes successful messages.",
            "Isolates poison messages after retries exhaust so valid traffic continues and failures can be inspected/replayed.",
            "Replaces the primary database.",
            "Provisions TLS certificates automatically.",
            "Moving permanently failing messages to an error queue prevents head-of-line blocking and preserves them for replay."),
        new(
            "inter-service-grpc-protobuf-streaming-dotnet10",
            DifficultyLevel.Intermediate,
            "Khi nào nên ưu tiên **Server Streaming gRPC** hơn gọi unary REST lặp lại (polling)?",
            "Khi client cần tải 1 trang HTML tĩnh.",
            "Khi server cần đẩy luồng dữ liệu liên tục (logs, telemetry, kết quả tiến trình) qua 1 kết nối HTTP/2 duy nhất.",
            "Khi gọi từ trình duyệt cũ không hỗ trợ HTTP/2.",
            "Khi không cần schema rõ ràng.", "B",
            "Server streaming giúp giảm overhead polling và độ trễ bằng cách mở một stream liên tục từ server về client.",
            "When should you prefer gRPC Server Streaming over repeated unary REST polling?",
            "When serving static HTML pages.",
            "When pushing continuous updates (telemetry, logs, progress) over a single HTTP/2 connection.",
            "When calling from clients without HTTP/2 support.",
            "When avoiding typed schemas.",
            "Server streaming eliminates polling overhead by delivering incremental messages over one long-lived HTTP/2 stream."),
        new(
            "distributed-resilience-polly-circuit-breaker-backoff",
            DifficultyLevel.Intermediate,
            "Vì sao Exponential Backoff khi retry HTTP luôn nên kết hợp thêm **Jitter** ngẫu nhiên?",
            "Để mã hóa payload JSON.",
            "Để tránh hàng nghìn client đồng loạt retry cùng một mốc thời gian (thundering herd) khi server vừa hồi phục.",
            "Để tắt timeout của `HttpClient`.",
            "Để giảm số dòng code trong DI.", "B",
            "Jitter phân tán thời điểm retry giúp downstream không bị đánh sập lần thứ hai ngay khi vừa sống lại.",
            "Why should Exponential Backoff HTTP retries always include random **jitter**?",
            "To encrypt JSON payloads.",
            "To prevent synchronized retry spikes (thundering herd) from overwhelming a recovering service.",
            "To disable `HttpClient` timeouts.",
            "To shorten DI registrations.",
            "Random jitter spreads retry waves over time so recovering dependencies are not flooded simultaneously."),
        new(
            "distributed-observability-opentelemetry-prometheus-grafana",
            DifficultyLevel.Intermediate,
            "Sự khác biệt giữa Metric `Counter` và `Gauge` trong Prometheus / OpenTelemetry là gì?",
            "`Counter` chỉ tăng (hoặc reset khi restart) như tổng request; `Gauge` có thể tăng hoặc giảm như RAM/CPU/lag hiện tại.",
            "`Gauge` chỉ dùng cho lỗi `500`.",
            "`Counter` tự động xóa dữ liệu mỗi 5 giây.",
            "Không có khác biệt nào.", "A",
            "Dùng `rate(counter[5m])` để đo tốc độ tăng theo thời gian và dùng `Gauge` cho trạng thái tức thời.",
            "What distinguishes a `Counter` from a `Gauge` metric in Prometheus / OpenTelemetry?",
            "A `Counter` monotonically increases (e.g., total requests), whereas a `Gauge` rises and falls (e.g., active connections, queue lag).",
            "A `Gauge` only tracks HTTP 500 errors.",
            "A `Counter` resets every 5 seconds.",
            "They behave identically.",
            "Apply `rate()` to cumulative Counters and read Gauges directly for point-in-time values."),
        new(
            "distributed-observability-opentelemetry-prometheus-grafana",
            DifficultyLevel.Advanced,
            "Vì sao không nên gắn `userId` hoặc `email` làm label trong Prometheus metrics?",
            "Vì Prometheus cấm chữ thường.",
            "Gây bùng nổ cardinality (high-cardinality labels), làm tràn RAM và chậm truy vấn PromQL nghiêm trọng.",
            "Vì Grafana chỉ vẽ được 2 màu.",
            "Vì OTLP không hỗ trợ chuỗi UTF-8.", "B",
            "Mỗi tổ hợp label tạo ra 1 time-series riêng; thông tin định danh cao nên đưa vào Traces/Logs thay vì Metrics.",
            "Why should you avoid placing `userId` or `email` inside Prometheus metric labels?",
            "Prometheus forbids lowercase characters.",
            "Unbounded label cardinality explodes time-series count, exhausting memory and slowing PromQL queries.",
            "Grafana supports only two colors.",
            "OTLP rejects UTF-8 strings.",
            "Reserve high-cardinality identifiers for distributed traces and structured logs, keeping metric labels bounded."),
        new(
            "logging-caching-toi-uu-hieu-nang-web-api-serilog-redis",
            DifficultyLevel.Intermediate,
            "Trong Serilog, vì sao nên viết `Log.Information(\"User {UserId} bought {Count}\", id, count)` thay vì string interpolation `$\"...\"`?",
            "Vì interpolation không hỗ trợ tiếng Việt.",
            "Message template tạo **structured logging** (lưu thuộc tính `UserId`, `Count` tách biệt để lọc/tìm trên Seq/Elasticsearch) và tránh cấp phát khi log level tắt.",
            "Vì Serilog bắt buộc dùng XML.",
            "Để ghi mật khẩu dạng plain text.", "B",
            "Structured message templates giúp truy vấn log nhanh gấp nhiều lần và tối ưu CPU/RAM khi mức log không được bật.",
            "Why prefer Serilog message templates (`\"User {UserId}\"`) over C# string interpolation (`$\"User {id}\"`)?",
            "Interpolation lacks Unicode support.",
            "Templates emit structured searchable properties and avoid string allocation when the log level is disabled.",
            "Serilog requires XML formatting.",
            "To log raw passwords.",
            "Structured templates preserve typed fields for log aggregators and defer formatting when filtered out."),
        new(
            "logging-caching-toi-uu-hieu-nang-web-api-serilog-redis",
            DifficultyLevel.Advanced,
            "Khi lưu key cache phân tán trên Redis, chiến lược nào giúp tránh rò rỉ dữ liệu cũ (stale cache) khi cập nhật DB?",
            "Không bao giờ đặt TTL cho key.",
            "Đặt TTL hợp lý kết hợp chủ động invalidate (`RemoveAsync`) sau khi transaction DB commit thành công.",
            "Dùng chung 1 key duy nhất cho mọi bảng.",
            "Tắt chính sách eviction trên Redis.", "B",
            "Kết hợp invalidation chủ động + TTL dự phòng đảm bảo nhất quán tốt mà vẫn an toàn nếu mất 1 sự kiện xóa cache.",
            "Which distributed Redis strategy best prevents serving stale data after database writes?",
            "Never set a TTL.",
            "Combine explicit key invalidation after DB commit with a bounded fallback TTL.",
            "Share a single cache key for all tables.",
            "Disable eviction policies.",
            "Active invalidation keeps reads fresh while TTL caps staleness if an invalidation call fails."),
        new(
            "reflection-attributes-source-generators-csharp",
            DifficultyLevel.Advanced,
            "Ưu điểm lớn nhất của C# Source Generators so với Runtime Reflection (`GetMethods` / `Activator`) là gì?",
            "Cho phép sửa file `.csproj` lúc người dùng click nút.",
            "Sinh code C# tĩnh ngay lúc biên dịch → nhanh hơn lúc chạy, zero reflection overhead và tương thích Native AOT/trimming.",
            "Không cần trình biên dịch Roslyn.",
            "Chỉ chạy trên .NET Framework 4.8.", "B",
            "Source Generators (như `System.Text.Json` source gen hay regex `[GeneratedRegex]`) chuyển chi phí khám phá kiểu sang compile-time.",
            "What is the primary advantage of C# Source Generators over runtime Reflection?",
            "They edit `.csproj` files at runtime.",
            "They emit static C# at compile time, eliminating reflection overhead and staying Native AOT/trim-friendly.",
            "They bypass Roslyn completely.",
            "They only target .NET Framework 4.8.",
            "Compile-time code generation improves startup performance and supports trimming and Native AOT."),
        new(
            "quan-ly-bo-nho-gc-clr-internals-gen0-gen1-gen2-loh",
            DifficultyLevel.Advanced,
            "Hiện tượng nào xảy ra khi ứng dụng liên tục cấp phát và bỏ đi các mảng `byte[]` lớn hơn 85 KB (LOH)?",
            "CLR chuyển sang chạy Python.",
            "Phân mảnh LOH (Large Object Heap fragmentation) và kích hoạt Full GC (Gen 2) tốn kém → khắc phục bằng `ArrayPool<byte>.Shared`.",
            "Biến tự động chuyển sang stack.",
            "Không ảnh hưởng hiệu năng.", "B",
            "Mặc định LOH ít được compact; tái sử dụng bộ đệm lớn qua `ArrayPool<T>` giảm mạnh áp lực Gen 2 GC.",
            "What happens when an app repeatedly allocates and discards `byte[]` buffers >= 85 KB on the LOH?",
            "The CLR switches to Python.",
            "LOH fragmentation triggers costly Gen 2 collections; reuse buffers via `ArrayPool<byte>.Shared`.",
            "Large arrays automatically move to the stack.",
            "There is no performance impact.",
            "Renting and returning large buffers from `ArrayPool<T>` prevents frequent LOH allocations and Gen 2 pauses."),
        new(
            "high-performance-csharp-span-memory-ref-struct-arraypool",
            DifficultyLevel.Advanced,
            "Khi thuê bộ đệm bằng `ArrayPool<byte>.Shared.Rent(minLength)`, điều gì cần nhớ về kích thước mảng trả về và `Return()`?",
            "Mảng trả về có thể **dài hơn** `minLength`, và phải luôn trả lại trong khối `finally` (chỉ slice đúng `0..minLength`).",
            "Không cần gọi `Return()` vì GC tự thu hồi ngay.",
            "Mảng luôn ngắn hơn `minLength`.",
            "`Rent()` luôn zero-fill dữ liệu cũ mặc định.", "A",
            "Chỉ xử lý `buffer.AsSpan(0, bytesRead)` và trả `pool.Return(buffer)` trong `finally` (dùng `clearArray: true` nếu chứa dữ liệu nhạy cảm).",
            "What must you remember when renting buffers from `ArrayPool<byte>.Shared.Rent(minLength)`?",
            "The returned array may be larger than `minLength`, may contain stale bytes, and must be returned in a `finally` block.",
            "Never call `Return()` because GC does it instantaneously.",
            "The array is always shorter than `minLength`.",
            "`Rent()` guarantees exact length and zero-fills every time.",
            "Always slice strictly to the used length and return buffers inside `finally` (with `clearArray: true` for secrets).")
    ];
}
