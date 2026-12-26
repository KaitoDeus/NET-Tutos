using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

public static partial class CurriculumExpansionSeeder
{
    private static IReadOnlyList<ExpandedTutorialSpec> GetPart3() =>
    [
        // 1. ADO.NET DataAdapter, DataSet, DataTable
        new ExpandedTutorialSpec(
            CategorySlug: "entity-framework-core",
            Slug: "ado-net-dataadapter-dataset-datatable",
            OrderIndex: 9,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "ADO.NET: DataAdapter, DataSet & DataTable trong .NET 10",
            TitleEn: "ADO.NET: DataAdapter, DataSet & DataTable in .NET 10",
            SummaryVi: "Hiểu mô hình dữ liệu ngắt kết nối (disconnected) với DataTable, DataSet, SqlDataAdapter và biết khi nào nên chọn EF Core hoặc Dapper thay thế.",
            SummaryEn: "Understand the disconnected data model using DataTable, DataSet, and SqlDataAdapter, and learn when EF Core or Dapper is the better choice.",
            ContentMarkdownVi: """
                # ADO.NET: DataAdapter, DataSet & DataTable

                Trước khi ORM trở nên phổ biến, mô hình ngắt kết nối (**disconnected model**) của ADO.NET là cách chuẩn để lấy dữ liệu, đóng kết nối SQL ngay lập tức rồi xử lý trên bộ nhớ. Bạn vẫn sẽ gặp ba kiểu này khi bảo trì hệ thống cũ, xuất báo cáo động hoặc tích hợp với `SqlBulkCopy`.

                ## Vai trò từng thành phần

                - **`DataTable`**: Đại diện cho một bảng trong bộ nhớ gồm `Columns`, `Rows` và `Constraints`. Mỗi `DataRow` theo dõi `RowState` (`Unchanged`, `Added`, `Modified`, `Deleted`).
                - **`DataSet`**: Tập hợp nhiều `DataTable` kèm `DataRelation` (khóa ngoại logic) và khả năng tuần tự hóa XML.
                - **`SqlDataAdapter`**: Cầu nối thực thi `SelectCommand`, tự mở/đóng kết nối trong `Fill()`, rồi đẩy thay đổi ngược về DB qua `Update()` (luôn dùng `Microsoft.Data.SqlClient` thay vì namespace cũ `System.Data.SqlClient`).

                ## Ví dụ thực hành

                ```csharp
                using System.Data;
                using Microsoft.Data.SqlClient;

                // Disconnected query with parameterized SqlDataAdapter
                static DataSet LoadOrders(string connectionString, string customerCode)
                {
                    var dataSet = new DataSet("SalesSnapshot");

                    using var connection = new SqlConnection(connectionString);
                    using var command = new SqlCommand(
                        "SELECT OrderId, CustomerCode, Total FROM Orders WHERE CustomerCode = @code",
                        connection);
                    command.Parameters.Add("@code", SqlDbType.NVarChar, 32).Value = customerCode;

                    using var adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataSet, "Orders"); // Opens and closes connection automatically
                    return dataSet;
                }

                // In-memory demo that runs without a database server
                var table = new DataTable("Orders");
                table.Columns.Add("OrderId", typeof(int));
                table.Columns.Add("Total", typeof(decimal));
                table.Rows.Add(101, 249.50m);
                table.Rows.Add(102, 89.00m);

                var snapshot = new DataSet("SalesSnapshot");
                snapshot.Tables.Add(table);
                Console.WriteLine($"Loaded {snapshot.Tables["Orders"]!.Rows.Count} rows.");
                ```

                ## So sánh với EF Core và Dapper

                | Tiêu chí | `DataTable` / `DataSet` | Dapper | EF Core 10 |
                | :--- | :--- | :--- | :--- |
                | Kiểu dữ liệu | Boxing `object`, lỗi runtime | Strongly-typed POCO | Strongly-typed + LINQ |
                | Bộ nhớ | Nạp toàn bộ vào RAM | Streaming / nhẹ | `AsNoTracking()` rất gọn |
                | Schema động | Tốt (cột thay đổi runtime) | Trung bình | Hạn chế |

                Với API nghiệp vụ mới, hãy ưu tiên **EF Core 10** cho CRUD/domain phức tạp và **Dapper** cho truy vấn đọc tốc độ cao. Chỉ giữ `DataTable` khi cần bảng cột động hoặc đẩy lô lớn qua `SqlBulkCopy.WriteToServerAsync`.

                > **Mẹo thực chiến:** Tránh dựa vào `SqlCommandBuilder` tự sinh câu lệnh `UPDATE/DELETE` trong production; hãy viết câu SQL tham số hóa tường minh và giải phóng `DataSet` ngay sau khi dùng để không giữ bộ nhớ trên LOH.
                """,
            ContentMarkdownEn: """
                # ADO.NET: DataAdapter, DataSet & DataTable

                Before modern ORMs became standard, ADO.NET's **disconnected model** was the primary way to fetch query results, close the SQL connection immediately, and manipulate rows in memory. You still encounter these types in legacy codebases, dynamic reporting engines, and `SqlBulkCopy` ETL pipelines.

                ## Role of each component

                - **`DataTable`**: Represents a single in-memory table with `Columns`, `Rows`, and `Constraints`. Every `DataRow` tracks its `RowState` (`Unchanged`, `Added`, `Modified`, `Deleted`).
                - **`DataSet`**: Holds multiple `DataTable` instances together with optional `DataRelation` links and built-in XML serialization.
                - **`SqlDataAdapter`**: Bridges the database and memory by running `SelectCommand` during `Fill()` and pushing tracked changes back with `Update()`. Always reference `Microsoft.Data.SqlClient` rather than the deprecated `System.Data.SqlClient`.

                ## Runnable example

                ```csharp
                using System.Data;
                using Microsoft.Data.SqlClient;

                // Disconnected query with parameterized SqlDataAdapter
                static DataSet LoadOrders(string connectionString, string customerCode)
                {
                    var dataSet = new DataSet("SalesSnapshot");

                    using var connection = new SqlConnection(connectionString);
                    using var command = new SqlCommand(
                        "SELECT OrderId, CustomerCode, Total FROM Orders WHERE CustomerCode = @code",
                        connection);
                    command.Parameters.Add("@code", SqlDbType.NVarChar, 32).Value = customerCode;

                    using var adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataSet, "Orders"); // Opens and closes connection automatically
                    return dataSet;
                }

                // In-memory demo that runs without a database server
                var table = new DataTable("Orders");
                table.Columns.Add("OrderId", typeof(int));
                table.Columns.Add("Total", typeof(decimal));
                table.Rows.Add(101, 249.50m);
                table.Rows.Add(102, 89.00m);

                var snapshot = new DataSet("SalesSnapshot");
                snapshot.Tables.Add(table);
                Console.WriteLine($"Loaded {snapshot.Tables["Orders"]!.Rows.Count} rows.");
                ```

                ## Choosing EF Core or Dapper instead

                | Dimension | `DataTable` / `DataSet` | Dapper | EF Core 10 |
                | :--- | :--- | :--- | :--- |
                | Type safety | Boxed `object`, runtime casts | Strongly-typed POCOs | Strongly-typed + LINQ |
                | Memory footprint | Buffers all rows in RAM | Lean, supports unbuffered reads | Efficient with `AsNoTracking()` |
                | Dynamic schemas | Strong fit | Moderate | Limited |

                For new services, choose **EF Core 10** for rich domain models and migrations, or **Dapper** for ultra-fast read queries. Reserve `DataTable` for genuinely dynamic columns or staging batches for `SqlBulkCopy.WriteToServerAsync`.

                > **Practical tip:** Avoid relying on `SqlCommandBuilder` to auto-generate production `UPDATE/DELETE` statements; define explicit parameterized commands and dispose large `DataSet` objects promptly to keep heap pressure low.
                """),

        // 2. Request, Response & Safe File Upload
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-request-response-upload-file",
            OrderIndex: 7,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "ASP.NET Core: Request, Response & Upload File An Toàn",
            TitleEn: "ASP.NET Core: Request, Response & Safe File Uploads",
            SummaryVi: "Cách đọc route values, headers, trả về JSON chuẩn và xử lý multipart file upload an toàn chống path traversal cùng file độc hại.",
            SummaryEn: "Read route values and headers, return structured JSON responses, and handle multipart file uploads safely against path traversal and malicious files.",
            ContentMarkdownVi: """
                # ASP.NET Core: Request, Response & Upload File An Toàn

                Mỗi HTTP endpoint trong ASP.NET Core đều xoay quanh việc đọc dữ liệu từ `HttpRequest` và xuất kết quả qua `HttpResponse` (hoặc `IResult` trong Minimal APIs). Với chức năng tải tệp lên (`multipart/form-data`), sơ suất nhỏ có thể dẫn tới lỗ hổng ghi đè tệp hệ thống hoặc DoS bộ nhớ.

                ## Đọc Route, Header và trả JSON

                ASP.NET Core 10 hỗ trợ binding trực tiếp qua attribute `[FromRoute]`, `[FromHeader]` hoặc truy cập `httpContext.Request`. Luôn đặt response status code tường minh (`200`, `201`, `400`, `413`) và ưu tiên `Results.Problem(...)` khi dữ liệu không hợp lệ để thống nhất theo chuẩn RFC 9457.

                ## Nguyên tắc Upload File an toàn

                1. **Giới hạn dung lượng**: Dùng `[RequestSizeLimit]` / `Kestrel.Limits.MaxRequestBodySize` và kiểm tra `file.Length`.
                2. **Không tin tên file hay `ContentType` từ client**: Chỉ cho phép danh sách trắng phần mở rộng (allowlist), kiểm tra **magic bytes** ở đầu luồng.
                3. **Tự sinh tên lưu trữ ngẫu nhiên**: Bỏ đường dẫn gốc, dùng `Guid.CreateVersion7()` làm tên file trên đĩa và lưu ngoài thư mục `wwwroot`.

                ## Ví dụ thực hành (Minimal API)

                ```csharp
                using Microsoft.AspNetCore.Mvc;

                var builder = WebApplication.CreateBuilder(args);
                var app = builder.Build();

                HashSet<string> allowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".pdf" };
                ReadOnlySpan<byte> PngMagic() => [0x89, 0x50, 0x4E, 0x47];

                app.MapPost("/api/tenants/{tenantId}/files", async (
                    [FromRoute] string tenantId,
                    [FromHeader(Name = "X-Trace-Id")] string? traceId,
                    IFormFile file,
                    CancellationToken ct) =>
                {
                    if (file.Length == 0 || file.Length > 5 * 1024 * 1024)
                        return Results.BadRequest(new { error = "File must be between 1 byte and 5 MB." });

                    var extension = Path.GetExtension(Path.GetFileName(file.FileName));
                    if (!allowedExtensions.Contains(extension))
                        return Results.BadRequest(new { error = "Unsupported file extension." });

                    var safeStorageDir = Path.Combine(app.Environment.ContentRootPath, "App_Data", "uploads");
                    Directory.CreateDirectory(safeStorageDir);

                    var safeFileName = $"{Guid.CreateVersion7():N}{extension}";
                    var fullPath = Path.Combine(safeStorageDir, safeFileName);

                    await using var input = file.OpenReadStream();
                    var header = new byte[4];
                    var read = await input.ReadAsync(header, ct);
                    if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase) &&
                        (read < 4 || !header.AsSpan(0, 4).SequenceEqual(PngMagic())))
                    {
                        return Results.BadRequest(new { error = "Invalid PNG file signature." });
                    }

                    await using var output = File.Create(fullPath);
                    await output.WriteAsync(header.AsMemory(0, read), ct);
                    await input.CopyToAsync(output, ct);

                    return Results.Created($"/api/tenants/{tenantId}/files/{safeFileName}", new
                    {
                        tenantId,
                        traceId,
                        storedAs = safeFileName,
                        size = file.Length
                    });
                })
                .WithMetadata(new RequestSizeLimitAttribute(6 * 1024 * 1024))
                .DisableAntiforgery(); // Only for stateless bearer-token APIs; keep enabled for cookie forms

                app.Run();
                ```

                > **Mẹo thực chiến:** Với file lớn hơn 50 MB, hãy stream trực tiếp bằng `MultipartReader` lên object storage (S3/Azure Blob) thay vì buffer qua `IFormFile` để tránh làm đầy thư mục tạm `/tmp`.
                """,
            ContentMarkdownEn: """
                # ASP.NET Core: Request, Response & Safe File Uploads

                Every ASP.NET Core endpoint reads structured input from `HttpRequest` and emits output via `HttpResponse` (or `IResult` in Minimal APIs). When accepting `multipart/form-data` uploads, skipping basic validation can expose your server to path traversal, malicious payloads, or memory exhaustion.

                ## Reading Route Values, Headers & Returning JSON

                ASP.NET Core 10 binds values cleanly with `[FromRoute]` and `[FromHeader]`, or directly from `HttpContext.Request`. Return explicit HTTP status codes (`200`, `201`, `400`, `413`) and use `Results.Problem(...)` on errors so clients receive consistent RFC 9457 payloads.

                ## Safe Upload Checklist

                1. **Enforce strict size limits**: Combine `[RequestSizeLimit]` with `file.Length` checks before touching disk.
                2. **Never trust client filenames or `ContentType`**: Validate extensions against an allowlist and inspect **magic bytes** at the start of the stream.
                3. **Generate server-side storage names**: Discard user-supplied paths, store files under a `Guid.CreateVersion7()` name, and place uploads outside `wwwroot`.

                ## Runnable Example (Minimal API)

                ```csharp
                using Microsoft.AspNetCore.Mvc;

                var builder = WebApplication.CreateBuilder(args);
                var app = builder.Build();

                HashSet<string> allowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".pdf" };
                ReadOnlySpan<byte> PngMagic() => [0x89, 0x50, 0x4E, 0x47];

                app.MapPost("/api/tenants/{tenantId}/files", async (
                    [FromRoute] string tenantId,
                    [FromHeader(Name = "X-Trace-Id")] string? traceId,
                    IFormFile file,
                    CancellationToken ct) =>
                {
                    if (file.Length == 0 || file.Length > 5 * 1024 * 1024)
                        return Results.BadRequest(new { error = "File must be between 1 byte and 5 MB." });

                    var extension = Path.GetExtension(Path.GetFileName(file.FileName));
                    if (!allowedExtensions.Contains(extension))
                        return Results.BadRequest(new { error = "Unsupported file extension." });

                    var safeStorageDir = Path.Combine(app.Environment.ContentRootPath, "App_Data", "uploads");
                    Directory.CreateDirectory(safeStorageDir);

                    var safeFileName = $"{Guid.CreateVersion7():N}{extension}";
                    var fullPath = Path.Combine(safeStorageDir, safeFileName);

                    await using var input = file.OpenReadStream();
                    var header = new byte[4];
                    var read = await input.ReadAsync(header, ct);
                    if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase) &&
                        (read < 4 || !header.AsSpan(0, 4).SequenceEqual(PngMagic())))
                    {
                        return Results.BadRequest(new { error = "Invalid PNG file signature." });
                    }

                    await using var output = File.Create(fullPath);
                    await output.WriteAsync(header.AsMemory(0, read), ct);
                    await input.CopyToAsync(output, ct);

                    return Results.Created($"/api/tenants/{tenantId}/files/{safeFileName}", new
                    {
                        tenantId,
                        traceId,
                        storedAs = safeFileName,
                        size = file.Length
                    });
                })
                .WithMetadata(new RequestSizeLimitAttribute(6 * 1024 * 1024))
                .DisableAntiforgery(); // Only for stateless bearer-token APIs; keep enabled for cookie forms

                app.Run();
                ```

                > **Practical tip:** For uploads larger than 50 MB, stream sections with `MultipartReader` directly to object storage (S3 or Azure Blob) rather than buffering through `IFormFile` on local temp disk.
                """),

        // 3. Session & Cookies
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-session-va-cookie",
            OrderIndex: 8,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "ASP.NET Core: Quản lý Cookie An Toàn & Session với Redis",
            TitleEn: "ASP.NET Core: Secure Cookies & Redis-Backed Sessions",
            SummaryVi: "Cấu hình HTTP Cookies với HttpOnly, Secure, SameSite và triển khai ISession phân tán bằng Redis cho ứng dụng chạy nhiều instance.",
            SummaryEn: "Configure HTTP Cookies with HttpOnly, Secure, and SameSite flags, and back ISession with Redis for multi-instance deployments.",
            ContentMarkdownVi: """
                # ASP.NET Core: Cookie An Toàn & Session với Redis

                HTTP là giao thức không trạng thái (stateless). Để nhớ tùy chọn người dùng hoặc giỏ hàng giữa các request, ASP.NET Core cung cấp hai cơ chế bổ trợ: **HTTP Cookie** (lưu nhỏ gọn tại trình duyệt) và **Session (`ISession`)** (lưu phía server, chỉ gửi session ID qua cookie).

                ## Ba cờ bảo mật bắt buộc cho Cookie

                - **`HttpOnly = true`**: Ngăn JavaScript (`document.cookie`) đọc cookie, giảm thiểu rủi ro đánh cắp qua XSS.
                - **`Secure = true`**: Chỉ truyền cookie qua kết nối HTTPS mã hóa.
                - **`SameSite = SameSiteMode.Lax` (hoặc `Strict`)**: Chặn trình duyệt gửi cookie kèm các request POST cross-site trái phép, phòng chống CSRF.

                ## Cấu hình Redis cho `ISession`

                Mặc định `AddDistributedMemoryCache()` chỉ lưu trên RAM của một container. Khi scale ngang nhiều replica, hãy thay bằng `AddStackExchangeRedisCache()` để mọi instance dùng chung kho session. Đừng quên đặt `app.UseSession()` sau `UseRouting()` và trước các endpoint.

                ## Ví dụ thực hành

                ```csharp
                using Microsoft.AspNetCore.Http;

                var builder = WebApplication.CreateBuilder(args);

                builder.Services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
                    options.InstanceName = "nettutos:session:";
                });

                builder.Services.AddSession(options =>
                {
                    options.IdleTimeout = TimeSpan.FromMinutes(30);
                    options.Cookie.Name = "__Host-AppSession";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.Cookie.IsEssential = true;
                });

                var app = builder.Build();
                app.UseRouting();
                app.UseSession();

                app.MapGet("/prefs/theme/{theme}", (string theme, HttpContext ctx) =>
                {
                    var normalized = theme is "dark" or "light" ? theme : "light";
                    ctx.Response.Cookies.Append("ui-theme", normalized, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Lax,
                        MaxAge = TimeSpan.FromDays(30)
                    });
                    return Results.Ok(new { theme = normalized });
                });

                app.MapPost("/cart/count", async (HttpContext ctx) =>
                {
                    await ctx.Session.LoadAsync();
                    var current = ctx.Session.GetInt32("CartCount") ?? 0;
                    ctx.Session.SetInt32("CartCount", current + 1);
                    await ctx.Session.CommitAsync();
                    return Results.Ok(new { cartCount = current + 1 });
                });

                app.Run();
                ```

                > **Mẹo thực chiến:** Gọi `LoadAsync()` / `CommitAsync()` giúp tránh I/O đồng bộ lên Redis dưới tải cao, và tiền tố cookie `__Host-` ép trình duyệt chỉ chấp nhận cookie qua HTTPS đúng host gốc (bắt buộc kèm `Path=/`, không set `Domain`).
                """,
            ContentMarkdownEn: """
                # ASP.NET Core: Secure Cookies & Redis-Backed Sessions

                HTTP is stateless by design. To preserve user preferences or shopping-cart state across requests, ASP.NET Core offers **HTTP Cookies** (tiny payloads stored in the browser) and **Session (`ISession`)** (state stored on the server, referenced only by an opaque session ID cookie).

                ## Three Essential Cookie Flags

                - **`HttpOnly = true`**: Blocks JavaScript (`document.cookie`) access, limiting XSS token theft.
                - **`Secure = true`**: Ensures cookies travel exclusively over HTTPS.
                - **`SameSite = SameSiteMode.Lax` (or `Strict`)**: Prevents browsers from attaching cookies to unwanted cross-site requests, mitigating CSRF.

                ## Backing `ISession` with Redis

                `AddDistributedMemoryCache()` keeps sessions inside a single process. In horizontally scaled deployments, switch to `AddStackExchangeRedisCache()` so every replica shares the same session store. Always place `app.UseSession()` after `UseRouting()` and before mapped endpoints execute.

                ## Runnable Example

                ```csharp
                using Microsoft.AspNetCore.Http;

                var builder = WebApplication.CreateBuilder(args);

                builder.Services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
                    options.InstanceName = "nettutos:session:";
                });

                builder.Services.AddSession(options =>
                {
                    options.IdleTimeout = TimeSpan.FromMinutes(30);
                    options.Cookie.Name = "__Host-AppSession";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.Cookie.IsEssential = true;
                });

                var app = builder.Build();
                app.UseRouting();
                app.UseSession();

                app.MapGet("/prefs/theme/{theme}", (string theme, HttpContext ctx) =>
                {
                    var normalized = theme is "dark" or "light" ? theme : "light";
                    ctx.Response.Cookies.Append("ui-theme", normalized, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Lax,
                        MaxAge = TimeSpan.FromDays(30)
                    });
                    return Results.Ok(new { theme = normalized });
                });

                app.MapPost("/cart/count", async (HttpContext ctx) =>
                {
                    await ctx.Session.LoadAsync();
                    var current = ctx.Session.GetInt32("CartCount") ?? 0;
                    ctx.Session.SetInt32("CartCount", current + 1);
                    await ctx.Session.CommitAsync();
                    return Results.Ok(new { cartCount = current + 1 });
                });

                app.Run();
                ```

                > **Practical tip:** Calling `LoadAsync()` and `CommitAsync()` avoids synchronous Redis I/O under high concurrency. The `__Host-` prefix forces browsers to enforce HTTPS, `Path=/`, and no `Domain` attribute.
                """),

        // 4. Configuration & Options Pattern
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-configuration-options-pattern",
            OrderIndex: 9,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "ASP.NET Core: Configuration & Options Pattern Chuẩn Production",
            TitleEn: "ASP.NET Core: Configuration & the Options Pattern",
            SummaryVi: "Phân biệt IOptions, IOptionsSnapshot, IOptionsMonitor và kiểm tra cấu hình ngay khi khởi động với ValidateDataAnnotations + ValidateOnStart.",
            SummaryEn: "Compare IOptions, IOptionsSnapshot, and IOptionsMonitor, and fail fast at startup with ValidateDataAnnotations and ValidateOnStart.",
            ContentMarkdownVi: """
                # ASP.NET Core: Configuration & Options Pattern

                Đọc cấu hình trực tiếp bằng chuỗi khóa như `config["Payments:Timeout"]` rất dễ gõ sai và chỉ phát hiện lỗi khi code chạy vào nhánh đó. **Options Pattern** ánh xạ từng section trong `appsettings.json` hoặc biến môi trường (phân cách bằng hai dấu gạch dưới `__`) vào lớp C# có kiểu rõ ràng và kiểm tra ngay lúc boot ứng dụng.

                ## Phân biệt 3 interface cốt lõi

                | Interface | Vòng đời DI | Tự nạp lại khi file đổi? | Phù hợp nhất |
                | :--- | :--- | :--- | :--- |
                | `IOptions<T>` | Singleton | Không | Cấu hình tĩnh, đọc 1 lần |
                | `IOptionsSnapshot<T>` | Scoped | Có (theo từng request) | Web request cần giá trị nhất quán suốt vòng đời |
                | `IOptionsMonitor<T>` | Singleton | Có (kèm sự kiện `OnChange`) | `BackgroundService`, singleton service |

                ## Ví dụ thực hành với `ValidateOnStart`

                ```csharp
                using System.ComponentModel.DataAnnotations;
                using Microsoft.Extensions.Options;

                var builder = WebApplication.CreateBuilder(args);

                builder.Services
                    .AddOptions<PaymentOptions>()
                    .BindConfiguration(PaymentOptions.SectionName)
                    .ValidateDataAnnotations()
                    .Validate(o => o.MaxRetryCount <= 5 || o.TimeoutSeconds >= 10,
                        "High retry counts require TimeoutSeconds >= 10.")
                    .ValidateOnStart(); // Fails fast before serving traffic

                var app = builder.Build();

                app.MapGet("/config-check", (
                    IOptions<PaymentOptions> staticOpts,
                    IOptionsSnapshot<PaymentOptions> requestOpts,
                    IOptionsMonitor<PaymentOptions> liveOpts) => Results.Ok(new
                {
                    endpoint = staticOpts.Value.BaseUrl,
                    timeout = requestOpts.Value.TimeoutSeconds,
                    retries = liveOpts.CurrentValue.MaxRetryCount
                }));

                app.Run();

                public sealed class PaymentOptions
                {
                    public const string SectionName = "Payments";

                    [Required, Url]
                    public string BaseUrl { get; set; } = "https://payments.example.internal";

                    [Range(1, 120)]
                    public int TimeoutSeconds { get; set; } = 15;

                    [Range(0, 10)]
                    public int MaxRetryCount { get; set; } = 3;
                }
                ```

                > **Mẹo thực chiến:** Trong container/Kubernetes, ghi đè section `Payments:TimeoutSeconds` bằng biến môi trường `Payments__TimeoutSeconds=30`, và luôn bật `ValidateOnStart()` để pipeline deploy phát hiện thiếu cấu hình trước khi readiness probe chuyển xanh.
                """,
            ContentMarkdownEn: """
                # ASP.NET Core: Configuration & the Options Pattern

                Scattering magic keys like `config["Payments:Timeout"]` across services invites typos and delays failures until runtime. The **Options Pattern** binds sections from `appsettings.json` or environment variables (using `__` as the hierarchy separator) into strongly-typed classes validated at startup.

                ## Comparing the Three Core Interfaces

                | Interface | DI Lifetime | Reloads on Change? | Best For |
                | :--- | :--- | :--- | :--- |
                | `IOptions<T>` | Singleton | No | Static settings read once |
                | `IOptionsSnapshot<T>` | Scoped | Yes (per request) | HTTP requests needing a consistent view |
                | `IOptionsMonitor<T>` | Singleton | Yes (with `OnChange`) | `BackgroundService` and singleton services |

                ## Runnable Example with `ValidateOnStart`

                ```csharp
                using System.ComponentModel.DataAnnotations;
                using Microsoft.Extensions.Options;

                var builder = WebApplication.CreateBuilder(args);

                builder.Services
                    .AddOptions<PaymentOptions>()
                    .BindConfiguration(PaymentOptions.SectionName)
                    .ValidateDataAnnotations()
                    .Validate(o => o.MaxRetryCount <= 5 || o.TimeoutSeconds >= 10,
                        "High retry counts require TimeoutSeconds >= 10.")
                    .ValidateOnStart(); // Fails fast before serving traffic

                var app = builder.Build();

                app.MapGet("/config-check", (
                    IOptions<PaymentOptions> staticOpts,
                    IOptionsSnapshot<PaymentOptions> requestOpts,
                    IOptionsMonitor<PaymentOptions> liveOpts) => Results.Ok(new
                {
                    endpoint = staticOpts.Value.BaseUrl,
                    timeout = requestOpts.Value.TimeoutSeconds,
                    retries = liveOpts.CurrentValue.MaxRetryCount
                }));

                app.Run();

                public sealed class PaymentOptions
                {
                    public const string SectionName = "Payments";

                    [Required, Url]
                    public string BaseUrl { get; set; } = "https://payments.example.internal";

                    [Range(1, 120)]
                    public int TimeoutSeconds { get; set; } = 15;

                    [Range(0, 10)]
                    public int MaxRetryCount { get; set; } = 3;
                }
                ```

                > **Practical tip:** In containers and Kubernetes, override `Payments:TimeoutSeconds` with `Payments__TimeoutSeconds=30`, and always pair `ValidateDataAnnotations()` with `ValidateOnStart()` so misconfigured deployments fail before passing readiness checks.
                """),

        // 5. Automated Email with IEmailSender & MailKit
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-gui-mail-tu-dong",
            OrderIndex: 10,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "ASP.NET Core: Gửi Email Tự Động với IEmailSender & MailKit",
            TitleEn: "ASP.NET Core: Automated Email with IEmailSender & MailKit",
            SummaryVi: "Thiết kế abstraction IEmailSender, gửi SMTP mã hóa STARTTLS bằng MailKit và bảo mật thông tin đăng nhập qua biến môi trường.",
            SummaryEn: "Design a clean IEmailSender abstraction, send STARTTLS-encrypted SMTP mail with MailKit, and manage credentials through environment variables.",
            ContentMarkdownVi: """
                # ASP.NET Core: Gửi Email Tự Động với IEmailSender & MailKit

                Microsoft khuyến nghị **không** dùng `System.Net.Mail.SmtpClient` cho ứng dụng mới vì thiếu hỗ trợ giao thức bảo mật hiện đại và hiệu năng kém. Thay vào đó, hãy bọc logic gửi thư sau interface **`IEmailSender`** và cài đặt bằng **MailKit** (`MailKit` + `MimeKit`).

                ## Nguyên tắc thiết kế

                - **Tách abstraction**: Controller/service chỉ gọi `IEmailSender.SendAsync(...)`, giúp dễ mock trong unit test hoặc chuyển từ SMTP sang AWS SES / SendGrid mà không sửa nghiệp vụ.
                - **Bắt buộc mã hóa TLS**: Kết nối cổng `587` dùng `SecureSocketOptions.StartTls` (hoặc `465` với `SslOnConnect`). Tuyệt đối không dùng `None` ở production.
                - **Không hardcode secret**: Nạp `SmtpOptions` từ User Secrets (dev) hoặc biến môi trường / secret vault (production), ví dụ `Smtp__Password`.

                ## Ví dụ thực hành (MailKit)

                ```csharp
                using MailKit.Net.Smtp;
                using MailKit.Security;
                using Microsoft.Extensions.Options;
                using MimeKit;

                public interface IEmailSender
                {
                    Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default);
                }

                public sealed class SmtpOptions
                {
                    public string Host { get; init; } = "smtp.example.com";
                    public int Port { get; init; } = 587;
                    public string Username { get; init; } = "";
                    public string Password { get; init; } = "";
                    public string FromAddress { get; init; } = "no-reply@example.com";
                    public string FromName { get; init; } = "NET-Tutos";
                }

                public sealed class MailKitEmailSender(IOptions<SmtpOptions> options) : IEmailSender
                {
                    public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default)
                    {
                        var cfg = options.Value;
                        var message = new MimeMessage();
                        message.From.Add(new MailboxAddress(cfg.FromName, cfg.FromAddress));
                        message.To.Add(MailboxAddress.Parse(toEmail));
                        message.Subject = subject;
                        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

                        using var client = new SmtpClient();
                        client.Timeout = 10_000;
                        await client.ConnectAsync(cfg.Host, cfg.Port, SecureSocketOptions.StartTls, ct);

                        if (!string.IsNullOrEmpty(cfg.Username))
                            await client.AuthenticateAsync(cfg.Username, cfg.Password, ct);

                        await client.SendAsync(message, ct);
                        await client.DisconnectAsync(quit: true, ct);
                    }
                }
                ```

                > **Mẹo thực chiến:** Đừng gửi SMTP trực tiếp trên HTTP request của người dùng vì dễ timeout. Hãy đẩy thông điệp vào `Channel<EmailJob>` (hoặc message broker) để `BackgroundService` xử lý kèm retry backoff.
                """,
            ContentMarkdownEn: """
                # ASP.NET Core: Automated Email with IEmailSender & MailKit

                Microsoft advises against using `System.Net.Mail.SmtpClient` in new applications because it lacks modern protocol support. Instead, decouple business code behind an **`IEmailSender`** abstraction and implement SMTP delivery with **MailKit** (`MailKit` + `MimeKit`).

                ## Design Principles

                - **Program to an interface**: Handlers depend only on `IEmailSender.SendAsync(...)`, making unit testing trivial and allowing painless migration to API providers like SES or Postmark later.
                - **Enforce TLS encryption**: Use `SecureSocketOptions.StartTls` on port `587` (or `SslOnConnect` on port `465`). Never disable TLS in production.
                - **Externalize secrets**: Bind `SmtpOptions` from `dotnet user-secrets` locally and environment variables or a secret store in production (for example, `Smtp__Password`).

                ## Runnable Example (MailKit)

                ```csharp
                using MailKit.Net.Smtp;
                using MailKit.Security;
                using Microsoft.Extensions.Options;
                using MimeKit;

                public interface IEmailSender
                {
                    Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default);
                }

                public sealed class SmtpOptions
                {
                    public string Host { get; init; } = "smtp.example.com";
                    public int Port { get; init; } = 587;
                    public string Username { get; init; } = "";
                    public string Password { get; init; } = "";
                    public string FromAddress { get; init; } = "no-reply@example.com";
                    public string FromName { get; init; } = "NET-Tutos";
                }

                public sealed class MailKitEmailSender(IOptions<SmtpOptions> options) : IEmailSender
                {
                    public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default)
                    {
                        var cfg = options.Value;
                        var message = new MimeMessage();
                        message.From.Add(new MailboxAddress(cfg.FromName, cfg.FromAddress));
                        message.To.Add(MailboxAddress.Parse(toEmail));
                        message.Subject = subject;
                        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

                        using var client = new SmtpClient();
                        client.Timeout = 10_000;
                        await client.ConnectAsync(cfg.Host, cfg.Port, SecureSocketOptions.StartTls, ct);

                        if (!string.IsNullOrEmpty(cfg.Username))
                            await client.AuthenticateAsync(cfg.Username, cfg.Password, ct);

                        await client.SendAsync(message, ct);
                        await client.DisconnectAsync(quit: true, ct);
                    }
                }
                ```

                > **Practical tip:** Avoid blocking HTTP requests on SMTP handshakes. Enqueue email jobs into a `Channel<EmailJob>` or message broker and dispatch them from a `BackgroundService` with retry backoff.
                """),

        // 6. Gulp, Sass & SCSS Asset Pipeline
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-gulp-sass-scss-build",
            OrderIndex: 11,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 8,
            TitleVi: "ASP.NET Core: Pipeline Build SCSS với Gulp & Tích hợp MSBuild",
            TitleEn: "ASP.NET Core: SCSS Asset Pipelines with Gulp & MSBuild",
            SummaryVi: "Biên dịch SCSS sang CSS tối ưu, gộp/nén asset, gắn vào MSBuild và cân nhắc dùng CSS Variables hiện đại thay thế cho dự án gọn nhẹ.",
            SummaryEn: "Compile SCSS to minified CSS, wire builds into MSBuild, and evaluate modern native CSS variables as a zero-tooling alternative.",
            ContentMarkdownVi: """
                # ASP.NET Core: Build SCSS với Gulp & MSBuild

                Trong các dự án MVC hoặc Razor Pages có hệ thống giao diện lớn, pipeline **SCSS → CSS** giúp chia nhỏ stylesheet thành partial, tái sử dụng mixin và nén (minify) đầu ra vào `wwwroot/css/`.

                ## Cấu hình biên dịch và gắn vào MSBuild

                Dùng **Dart Sass** (`sass` qua npm) hoặc Gulp task (`gulp-sass` + `gulp-clean-css`) để xuất CSS nén kèm source map trong môi trường dev:

                ```javascript
                // gulpfile.js
                import gulp from "gulp";
                import * as dartSass from "sass";
                import gulpSass from "gulp-sass";
                import cleanCss from "gulp-clean-css";

                const sass = gulpSass(dartSass);

                export function styles() {
                  return gulp.src("Styles/site.scss")
                    .pipe(sass().on("error", sass.logError))
                    .pipe(cleanCss())
                    .pipe(gulp.dest("wwwroot/css"));
                }
                ```

                Trong `.csproj`, gọi task tự động trước khi build (có điều kiện để máy không có Node vẫn biết rõ nguyên nhân hoặc bỏ qua bằng cờ):

                ```xml
                <Target Name="BuildStyles" BeforeTargets="Build" Condition="'$(SkipAssets)' != 'true'">
                  <Exec Command="npx gulp styles" Condition="Exists('node_modules')" />
                </Target>
                ```

                ## Tích hợp Static Assets trong .NET 10

                ```csharp
                var builder = WebApplication.CreateBuilder(args);
                builder.Services.AddRazorPages();

                var app = builder.Build();
                app.UseHttpsRedirection();

                // Serves fingerprinted, pre-compressed static files from wwwroot
                app.MapStaticAssets();
                app.MapRazorPages().WithStaticAssets();

                app.Run();
                ```

                ## Khi nào không cần Gulp/Sass?

                CSS hiện đại trên mọi trình duyệt lớn đã hỗ trợ **CSS Custom Properties** (`--brand: #0f766e`), **native nesting** (`& .child { ... }`) và `@layer`. Nếu bạn chỉ cần theme biến màu và chia vài file CSS, hãy bỏ hẳn Node/Gulp để giảm độ phức tạp build và CI.

                > **Mẹo thực chiến:** Kết hợp `MapStaticAssets()` (hoặc `asp-append-version="true"`) để mọi file CSS mới đều tự gắn fingerprint hash, giúp trình duyệt không giữ bản cache cũ sau khi deploy.
                """,
            ContentMarkdownEn: """
                # ASP.NET Core: SCSS Asset Pipelines with Gulp & MSBuild

                In larger MVC or Razor Pages applications, an **SCSS → CSS** build pipeline keeps stylesheets modular using partials and mixins while shipping minified bundles into `wwwroot/css/`.

                ## Gulp Task and MSBuild Integration

                Pair **Dart Sass** (`sass` on npm) with `gulp-sass` and `gulp-clean-css` to compile and minify stylesheets cleanly:

                ```javascript
                // gulpfile.js
                import gulp from "gulp";
                import * as dartSass from "sass";
                import gulpSass from "gulp-sass";
                import cleanCss from "gulp-clean-css";

                const sass = gulpSass(dartSass);

                export function styles() {
                  return gulp.src("Styles/site.scss")
                    .pipe(sass().on("error", sass.logError))
                    .pipe(cleanCss())
                    .pipe(gulp.dest("wwwroot/css"));
                }
                ```

                Hook the task into MSBuild inside your `.csproj` so compiling the solution refreshes compiled CSS automatically:

                ```xml
                <Target Name="BuildStyles" BeforeTargets="Build" Condition="'$(SkipAssets)' != 'true'">
                  <Exec Command="npx gulp styles" Condition="Exists('node_modules')" />
                </Target>
                ```

                ## Serving Assets in .NET 10

                ```csharp
                var builder = WebApplication.CreateBuilder(args);
                builder.Services.AddRazorPages();

                var app = builder.Build();
                app.UseHttpsRedirection();

                // Serves fingerprinted, pre-compressed static files from wwwroot
                app.MapStaticAssets();
                app.MapRazorPages().WithStaticAssets();

                app.Run();
                ```

                ## Modern Zero-Tooling Alternative

                Modern browsers natively support **CSS Custom Properties** (`--brand: #0f766e`), **CSS nesting**, and `@layer`. For small and medium apps, pure CSS often replaces Sass and Gulp entirely, cutting Node.js maintenance out of your CI pipeline.

                > **Practical tip:** Always pair compiled assets with `MapStaticAssets()` (or `asp-append-version="true"`) so filenames carry content hashes and browsers fetch updated styles immediately after deployment.
                """),

        // 7. LibMan Client-Side Library Management
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-libman-quan-ly-thu-vien",
            OrderIndex: 12,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 7,
            TitleVi: "ASP.NET Core: Quản lý Thư viện Frontend với LibMan",
            TitleEn: "ASP.NET Core: Client-Side Libraries with LibMan",
            SummaryVi: "Dùng libman.json để ghim phiên bản thư viện CSS/JS tĩnh không cần npm, hiểu Subresource Integrity (SRI) và lợi ích với Content Security Policy.",
            SummaryEn: "Pin static CSS/JS library versions with libman.json without npm, and understand Subresource Integrity (SRI) and CSP trade-offs.",
            ContentMarkdownVi: """
                # ASP.NET Core: Quản lý Thư viện với LibMan

                Nếu ứng dụng MVC/Razor Pages chỉ cần vài thư viện tĩnh như Bootstrap hoặc Chart.js và bạn không muốn quản lý `package.json` cùng hàng trăm gói npm, **Library Manager (LibMan)** là công cụ nhẹ của hệ sinh thái .NET dùng một tệp khai báo duy nhất: `libman.json`.

                ## Khai báo và ghim phiên bản trong `libman.json`

                Luôn ghim **exact version** (không dùng dải phiên bản mơ hồ) và chỉ kéo đúng file cần thiết bằng `files`:

                ```json
                {
                  "version": "3.0",
                  "defaultProvider": "cdnjs",
                  "libraries": [
                    {
                      "library": "bootstrap@5.3.3",
                      "destination": "wwwroot/lib/bootstrap/",
                      "files": [
                        "css/bootstrap.min.css",
                        "js/bootstrap.bundle.min.js"
                      ]
                    }
                  ]
                }
                ```

                Chạy lệnh `libman restore` (từ tool `Microsoft.Web.LibraryManager.Cli`) hoặc thêm package `Microsoft.Web.LibraryManager.Build` để tự tải khi build.

                ## Bảo mật với SRI & CSP

                Khi tải script/CSS từ **CDN ngoài**, luôn gắn **Subresource Integrity (`integrity="sha384-..."`)** và `crossorigin="anonymous"` để trình duyệt từ chối file bị sửa đổi. Ngược lại, **self-host** qua LibMan vào `wwwroot/lib/` giúp bạn đặt header `Content-Security-Policy` chặt chẽ hơn mà không cần tin cậy domain bên thứ ba.

                ```csharp
                var builder = WebApplication.CreateBuilder(args);
                builder.Services.AddRazorPages();
                var app = builder.Build();

                app.Use(async (ctx, next) =>
                {
                    // Self-hosted LibMan assets work cleanly under script-src/style-src 'self'
                    ctx.Response.Headers.ContentSecurityPolicy =
                        "default-src 'self'; script-src 'self'; style-src 'self'; object-src 'none';";
                    await next();
                });

                app.MapStaticAssets();
                app.MapRazorPages().WithStaticAssets();
                app.Run();
                ```

                > **Mẹo thực chiến:** Trong Docker/CI có thể mất internet, hãy commit thư mục `wwwroot/lib/` đã ghim hoặc bật cache build để đảm bảo build luôn tái lập (reproducible).
                """,
            ContentMarkdownEn: """
                # ASP.NET Core: Client-Side Libraries with LibMan

                When an MVC or Razor Pages app only needs a couple of static libraries like Bootstrap or Chart.js, **Library Manager (LibMan)** avoids maintaining a full npm toolchain by declaring vendor files in a single `libman.json` manifest.

                ## Pinning Exact Versions in `libman.json`

                Always pin **exact versions** and restrict `files` to the specific bundles your app references:

                ```json
                {
                  "version": "3.0",
                  "defaultProvider": "cdnjs",
                  "libraries": [
                    {
                      "library": "bootstrap@5.3.3",
                      "destination": "wwwroot/lib/bootstrap/",
                      "files": [
                        "css/bootstrap.min.css",
                        "js/bootstrap.bundle.min.js"
                      ]
                    }
                  ]
                }
                ```

                Run `libman restore` using the `Microsoft.Web.LibraryManager.Cli` global tool, or reference `Microsoft.Web.LibraryManager.Build` to restore libraries automatically during MSBuild.

                ## Subresource Integrity (SRI) & CSP Considerations

                If you ever load scripts or stylesheets from an external CDN, add **Subresource Integrity (`integrity="sha384-..."`)** and `crossorigin="anonymous"` so browsers reject tampered payloads. Self-hosting pinned files through LibMan goes one step further: your **Content Security Policy** can stay locked to `'self'` without trusting external origins.

                ```csharp
                var builder = WebApplication.CreateBuilder(args);
                builder.Services.AddRazorPages();
                var app = builder.Build();

                app.Use(async (ctx, next) =>
                {
                    // Self-hosted LibMan assets work cleanly under script-src/style-src 'self'
                    ctx.Response.Headers.ContentSecurityPolicy =
                        "default-src 'self'; script-src 'self'; style-src 'self'; object-src 'none';";
                    await next();
                });

                app.MapStaticAssets();
                app.MapRazorPages().WithStaticAssets();
                app.Run();
                ```

                > **Practical tip:** For deterministic Docker and CI builds with restricted outbound network access, commit the pinned `wwwroot/lib/` assets (or restore them in a dedicated cached stage) and review upgrades explicitly.
                """),

        // 8. Razor Pages Setup & Routing
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-khoi-tao-va-route",
            OrderIndex: 13,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 8,
            TitleVi: "Razor Pages: Khởi tạo, Cấu trúc & Route Templates",
            TitleEn: "Razor Pages: Setup, Folder Structure & Route Templates",
            SummaryVi: "Làm quen mô hình page-focused với @page, route constraints, PageModel handlers và cấu hình MapRazorPages trong .NET 10.",
            SummaryEn: "Learn the page-focused model with @page directives, route constraints, PageModel handlers, and MapRazorPages in .NET 10.",
            ContentMarkdownVi: """
                # Razor Pages: Khởi tạo & Routing

                **Razor Pages** là mô hình web hướng trang (page-focused) tích hợp sẵn trong ASP.NET Core. Mỗi trang gồm hai tệp đặt cạnh nhau trong thư mục `Pages/`: giao diện `.cshtml` và lớp xử lý `.cshtml.cs` (`PageModel`), rất gọn gàng cho CRUD form, portal nội bộ hoặc trang tài liệu.

                ## Cấu hình tối thiểu trong `Program.cs`

                ```csharp
                var builder = WebApplication.CreateBuilder(args);

                builder.Services.AddRazorPages(options =>
                {
                    // Optional custom route alias for an existing page
                    options.Conventions.AddPageRoute("/Docs/Detail", "guide/{category}/{id:int}");
                });

                var app = builder.Build();

                app.UseHttpsRedirection();
                app.UseRouting();
                app.MapStaticAssets();
                app.MapRazorPages().WithStaticAssets();

                app.Run();
                ```

                ## Chỉ thị `@page` & Route Constraints

                Mặc định đường dẫn URL khớp theo đường dẫn file (ví dụ `Pages/Docs/Detail.cshtml` → `/Docs/Detail`). Bạn có thể mở rộng ngay trên dòng đầu bằng **route template** và ràng buộc kiểu (**constraint**):

                ```html
                @page "{category:alpha}/{id:int:min(1)?}"
                @model MyApp.Pages.Docs.DetailModel

                <h1>@Model.Category - Bài #@Model.ArticleId</h1>
                <a asp-page="/Docs/Detail" asp-route-category="dotnet" asp-route-id="5">Xem bài mẫu</a>
                ```

                ```csharp
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                namespace MyApp.Pages.Docs;

                public sealed class DetailModel : PageModel
                {
                    public string Category { get; private set; } = "general";
                    public int ArticleId { get; private set; }

                    public IActionResult OnGet(string category, int? id)
                    {
                        Category = category;
                        ArticleId = id ?? 1;
                        return Page();
                    }
                }
                ```

                Dấu `?` sau `:min(1)` biến `id` thành tham số tùy chọn; nếu URL sai định dạng (ví dụ `/docs/dotnet/abc`), router trả về `404` ngay trước khi gọi `OnGet`.

                > **Mẹo thực chiến:** Luôn sinh liên kết bằng tag helper `asp-page` + `asp-route-*` thay vì nối chuỗi URL thủ công để đổi route template không làm gãy link.
                """,
            ContentMarkdownEn: """
                # Razor Pages: Setup & Routing

                **Razor Pages** is ASP.NET Core's page-focused UI framework. Each page pairs a markup file (`.cshtml`) with its code-behind `PageModel` (`.cshtml.cs`) under the `Pages/` folder, making forms, dashboards, and content portals simpler to organize than full MVC controllers.

                ## Minimal `Program.cs` Wiring

                ```csharp
                var builder = WebApplication.CreateBuilder(args);

                builder.Services.AddRazorPages(options =>
                {
                    // Optional custom route alias for an existing page
                    options.Conventions.AddPageRoute("/Docs/Detail", "guide/{category}/{id:int}");
                });

                var app = builder.Build();

                app.UseHttpsRedirection();
                app.UseRouting();
                app.MapStaticAssets();
                app.MapRazorPages().WithStaticAssets();

                app.Run();
                ```

                ## `@page` Directives & Route Constraints

                By default, URLs mirror file paths (`Pages/Docs/Detail.cshtml` maps to `/Docs/Detail`). Add a **route template** and **constraints** directly after `@page`:

                ```html
                @page "{category:alpha}/{id:int:min(1)?}"
                @model MyApp.Pages.Docs.DetailModel

                <h1>@Model.Category - Article #@Model.ArticleId</h1>
                <a asp-page="/Docs/Detail" asp-route-category="dotnet" asp-route-id="5">Open sample</a>
                ```

                ```csharp
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                namespace MyApp.Pages.Docs;

                public sealed class DetailModel : PageModel
                {
                    public string Category { get; private set; } = "general";
                    public int ArticleId { get; private set; }

                    public IActionResult OnGet(string category, int? id)
                    {
                        Category = category;
                        ArticleId = id ?? 1;
                        return Page();
                    }
                }
                ```

                The trailing `?` makes `id` optional, while `:int:min(1)` rejects non-numeric or non-positive values with `404` before `OnGet` ever executes.

                > **Practical tip:** Prefer `asp-page` and `asp-route-*` tag helpers over hardcoded URL strings so route template refactors never break internal navigation.
                """),

        // 9. Razor Syntax & XSS Safety
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "cu-phap-trong-trang-razor-page",
            OrderIndex: 14,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 8,
            TitleVi: "Cú pháp Razor Page & Phòng chống XSS bằng HTML Encoding",
            TitleEn: "Razor Page Syntax & XSS Safety via HTML Encoding",
            SummaryVi: "Nắm chắc @, @{ }, @if, @foreach, cơ chế tự động mã hóa HTML và tránh rủi ro XSS từ @Html.Raw.",
            SummaryEn: "Master @, @{ }, @if, @foreach, automatic HTML encoding, and safe alternatives to @Html.Raw for XSS prevention.",
            ContentMarkdownVi: """
                # Cú pháp Razor Page & An toàn XSS

                Razor kết hợp tự nhiên giữa C# và HTML chỉ bằng ký tự chuyển ngữ **`@`**. Điểm mạnh quan trọng nhất của Razor là **tự động HTML-encode** mọi biểu thức khi xuất ra trang, giúp chặn phần lớn lỗ hổng XSS phản chiếu/lưu trữ.

                ## Các cấu trúc cú pháp thường dùng

                - **`@Model.Name`**: Biểu thức ngầm định (tự encode `<script>` thành `&lt;script&gt;`).
                - **`@(price * qty)`**: Biểu thức tường minh khi có toán tử hoặc cần tách khỏi ký tự liền kề. Dùng `@@` để in ký tự `@` nguyên bản.
                - **`@{ ... }`**: Khối lệnh C# khai báo biến cục bộ (không tự in ra HTML).
                - **`@if` / `@foreach`**: Điều khiển luồng hiển thị trực tiếp danh sách từ `PageModel`.

                ```html
                @model OrdersModel
                @{
                    decimal total = Model.Items.Sum(i => i.Price * i.Qty);
                    var badgeClass = total > 100 ? "badge-vip" : "badge-std";
                }

                <span class="@badgeClass">Total: @(total.ToString("C2"))</span>

                @if (Model.Items.Count == 0)
                {
                    <p>No items found.</p>
                }
                else
                {
                    <ul>
                    @foreach (var item in Model.Items)
                    {
                        <li>@item.Name — @item.Qty</li>
                    }
                    </ul>
                }
                ```

                ## Vì sao phải cẩn trọng với `@Html.Raw(...)`?

                `@Html.Raw(userInput)` bỏ qua cơ chế encode mặc định và thực thi nguyên văn HTML/script độc hại. Nếu cần xử lý chuỗi bên C# (ví dụ trả về fragment hoặc nhúng vào ngữ cảnh HTML/JavaScript), hãy dùng **`HtmlEncoder`** / **`JavaScriptEncoder`**:

                ```csharp
                using System.Text.Encodings.Web;

                string untrustedComment = "<img src=x onerror=\"alert(1)\">";

                // Razor applies HtmlEncoder.Default automatically under the hood
                string safeHtml = HtmlEncoder.Default.Encode(untrustedComment);
                string safeJsLiteral = JavaScriptEncoder.Default.Encode(untrustedComment);

                Console.WriteLine(safeHtml);      // &lt;img src=x onerror=&quot;alert(1)&quot;&gt;
                Console.WriteLine(safeJsLiteral); // \u003Cimg src=x onerror=\u0022alert(1)\u0022\u003E
                ```

                > **Mẹo thực chiến:** Chỉ dùng `@Html.Raw` cho nội dung tĩnh do chính team kiểm soát hoặc HTML đã đi qua thư viện sanitize đáng tin cậy (ví dụ allowlist thẻ an toàn), tuyệt đối không dùng cho input người dùng.
                """,
            ContentMarkdownEn: """
                # Razor Page Syntax & XSS Safety

                Razor blends C# and HTML seamlessly through the **`@`** transition character. Its most valuable security default is **automatic HTML encoding**: any expression emitted into markup has special characters escaped, blocking most reflected and stored XSS attacks out of the box.

                ## Core Syntax Building Blocks

                - **`@Model.Name`**: Implicit expression (auto-encodes `<script>` as `&lt;script&gt;`).
                - **`@(price * qty)`**: Explicit expression for calculations or disambiguating adjacent text. Use `@@` to emit a literal `@`.
                - **`@{ ... }`**: C# code block for local variables (produces no HTML output by itself).
                - **`@if` / `@foreach`**: Inline control flow over data exposed by your `PageModel`.

                ```html
                @model OrdersModel
                @{
                    decimal total = Model.Items.Sum(i => i.Price * i.Qty);
                    var badgeClass = total > 100 ? "badge-vip" : "badge-std";
                }

                <span class="@badgeClass">Total: @(total.ToString("C2"))</span>

                @if (Model.Items.Count == 0)
                {
                    <p>No items found.</p>
                }
                else
                {
                    <ul>
                    @foreach (var item in Model.Items)
                    {
                        <li>@item.Name — @item.Qty</li>
                    }
                    </ul>
                }
                ```

                ## Avoiding XSS with `@Html.Raw(...)`

                `@Html.Raw(userInput)` disables encoding and renders untrusted markup verbatim, allowing arbitrary script execution. When encoding values manually inside C# services or inline scripts, use **`HtmlEncoder`** or **`JavaScriptEncoder`**:

                ```csharp
                using System.Text.Encodings.Web;

                string untrustedComment = "<img src=x onerror=\"alert(1)\">";

                // Razor applies HtmlEncoder.Default automatically under the hood
                string safeHtml = HtmlEncoder.Default.Encode(untrustedComment);
                string safeJsLiteral = JavaScriptEncoder.Default.Encode(untrustedComment);

                Console.WriteLine(safeHtml);      // &lt;img src=x onerror=&quot;alert(1)&quot;&gt;
                Console.WriteLine(safeJsLiteral); // \u003Cimg src=x onerror=\u0022alert(1)\u0022\u003E
                ```

                > **Practical tip:** Reserve `@Html.Raw` strictly for trusted static strings or HTML verified by a dedicated allowlist sanitizer—never pass raw user input into it.
                """),

        // 10. Razor Layout & RenderBody
        new ExpandedTutorialSpec(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-layout-va-renderbody",
            OrderIndex: 15,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 8,
            TitleVi: "Razor Layout: _Layout, @RenderBody(), @RenderSectionAsync & _ViewStart",
            TitleEn: "Razor Layouts: _Layout, @RenderBody(), @RenderSectionAsync & _ViewStart",
            SummaryVi: "Tái sử dụng khung giao diện chung bằng _Layout.cshtml, chèn nội dung trang con với @RenderBody(), section tùy chọn và cấu hình qua _ViewStart.cshtml.",
            SummaryEn: "Share consistent page shells via _Layout.cshtml, inject view content with @RenderBody(), add optional sections, and set defaults in _ViewStart.cshtml.",
            ContentMarkdownVi: """
                # Razor Layout: `_Layout`, `@RenderBody()` & Sections

                Thay vì lặp lại thẻ `<html>`, navbar và footer trên mọi trang, Razor dùng **Layout Page** (`Pages/Shared/_Layout.cshtml`) làm bộ khung dùng chung. Trang con chỉ tập trung vào nội dung chính và những script/style riêng biệt.

                ## 3 mảnh ghép chính

                1. **`_ViewStart.cshtml`**: Tự động chạy trước mọi trang cùng thư mục (và thư mục con) để gán `Layout = "_Layout";`. Trang đặc biệt (như trang in ấn hoặc login tối giản) có thể ghi đè `Layout = null;` hoặc đổi layout khác.
                2. **`@RenderBody()`**: Vị trí duy nhất trong layout nơi nội dung HTML của trang con được chèn vào.
                3. **`@await RenderSectionAsync("Scripts", required: false)`**: Cho phép từng trang con tiêm CSS hoặc JavaScript riêng ở đúng vị trí `<head>` / cuối `<body>`. Đặt `required: false` để tránh lỗi với những trang không khai báo `@section`.

                ```html
                @* Pages/Shared/_Layout.cshtml *@
                <!DOCTYPE html>
                <html lang="vi">
                <head>
                    <meta charset="utf-8" />
                    <title>@ViewData["Title"] - NET-Tutos</title>
                    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
                    @await RenderSectionAsync("Styles", required: false)
                </head>
                <body>
                    <header><a asp-page="/Index">NET-Tutos</a></header>
                    <main>@RenderBody()</main>
                    <footer>© @DateTime.UtcNow.Year NET-Tutos</footer>
                    @await RenderSectionAsync("Scripts", required: false)
                </body>
                </html>
                ```

                ```html
                @* Pages/_ViewStart.cshtml *@
                @{ Layout = "_Layout"; }
                ```

                ## Khởi chạy ứng dụng & View Imports

                Đảm bảo tệp `Pages/_ViewImports.cshtml` có `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` để `asp-page` và `asp-append-version` hoạt động trên cả layout lẫn trang con:

                ```csharp
                var builder = WebApplication.CreateBuilder(args);
                builder.Services.AddRazorPages();

                var app = builder.Build();
                app.UseHttpsRedirection();
                app.UseRouting();

                // Delivers versioned CSS/JS referenced by asp-append-version
                app.MapStaticAssets();
                app.MapRazorPages().WithStaticAssets();

                app.Run();
                ```

                > **Mẹo thực chiến:** Bạn có thể đặt thêm `_ViewStart.cshtml` riêng trong `Pages/Admin/` để toàn bộ trang quản trị tự động chuyển sang `_AdminLayout` mà không cần sửa từng file `.cshtml`.
                """,
            ContentMarkdownEn: """
                # Razor Layouts: `_Layout`, `@RenderBody()` & Sections

                Instead of duplicating `<html>`, navigation bars, and footers across every page, Razor centralizes your shared chrome inside a **Layout Page** (`Pages/Shared/_Layout.cshtml`). Individual pages supply only their main markup and optional page-specific assets.

                ## The Three Core Pieces

                1. **`_ViewStart.cshtml`**: Executes before every page in the same folder tree to set `Layout = "_Layout";`. Special pages (such as print views) can override with `Layout = null;` or point to another layout.
                2. **`@RenderBody()`**: Called exactly once inside the layout to mark where the child page's primary HTML renders.
                3. **`@await RenderSectionAsync("Scripts", required: false)`**: Optional named slots allowing child pages to inject CSS in `<head>` or JS before `</body>`. Always set `required: false` unless every page must supply that section.

                ```html
                @* Pages/Shared/_Layout.cshtml *@
                <!DOCTYPE html>
                <html lang="en">
                <head>
                    <meta charset="utf-8" />
                    <title>@ViewData["Title"] - NET-Tutos</title>
                    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
                    @await RenderSectionAsync("Styles", required: false)
                </head>
                <body>
                    <header><a asp-page="/Index">NET-Tutos</a></header>
                    <main>@RenderBody()</main>
                    <footer>© @DateTime.UtcNow.Year NET-Tutos</footer>
                    @await RenderSectionAsync("Scripts", required: false)
                </body>
                </html>
                ```

                ```html
                @* Pages/_ViewStart.cshtml *@
                @{ Layout = "_Layout"; }
                ```

                ## Bootstrapping Static Assets & Tag Helpers

                Include `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` in `Pages/_ViewImports.cshtml` so `asp-page` and `asp-append-version` work in both layouts and views:

                ```csharp
                var builder = WebApplication.CreateBuilder(args);
                builder.Services.AddRazorPages();

                var app = builder.Build();
                app.UseHttpsRedirection();
                app.UseRouting();

                // Delivers versioned CSS/JS referenced by asp-append-version
                app.MapStaticAssets();
                app.MapRazorPages().WithStaticAssets();

                app.Run();
                ```

                > **Practical tip:** Drop a nested `_ViewStart.cshtml` inside `Pages/Admin/` to switch every admin page onto `_AdminLayout` automatically without repeating `Layout = ...` in each file.
                """)
    ];
}
