using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

public static partial class CurriculumExpansionSeeder
{
    private static IReadOnlyList<ExpandedTutorialSpec> GetPart5() =>
    [
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-identity-claim-va-policy",
            OrderIndex: 26,
            Difficulty: DifficultyLevel.Advanced,
            EstimatedReadingMinutes: 10,
            TitleVi: "ASP.NET Core Identity (8): Phân quyền nâng cao theo Claim và Policy",
            TitleEn: "ASP.NET Core Identity (8): Claims-Based and Policy-Based Authorization",
            SummaryVi: "Vượt qua giới hạn cứng nhắc của Role bằng Claim và Policy: đăng ký AddAuthorizationBuilder, kết hợp điều kiện linh hoạt, áp dụng cho MVC/Minimal API và làm mới cookie xác thực.",
            SummaryEn: "Move beyond rigid roles with claims and policies: register rules with AddAuthorizationBuilder, compose requirements, enforce them on MVC/Minimal APIs, and refresh auth cookies.",
            ContentMarkdownVi: """
## Tại sao Role thôi là chưa đủ?

Phân quyền theo Role (`[Authorize(Roles = "Admin,Editor")]`) nhanh gọn cho hệ thống nhỏ, nhưng khi nghiệp vụ mở rộng sẽ dẫn tới **bùng nổ Role** (ví dụ: `SeniorEditorRegionNorthCanPublish`). **Claim** biểu diễn các thuộc tính cụ thể của người dùng (`Department = "Content"`, `Permission = "Tutorial.Edit"`, `SubscriptionTier = "Pro"`), còn **Policy** gom một hoặc nhiều yêu cầu thành quy tắc bảo mật có tên dễ kiểm thử và tái sử dụng.

## Đăng ký Policy trong .NET 10

Trong .NET 10, `AddAuthorizationBuilder()` cung cấp API nối chuỗi gọn gàng thay cho `AddAuthorization(options => ...)` truyền thống. Tất cả các requirement trong cùng một policy mặc định đều phải thỏa mãn (**logic AND**). Khi cần **logic OR**, hãy dùng `RequireAssertion`.

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanEditTutorial", policy => policy
        .RequireAuthenticatedUser()
        .RequireClaim("Permission", "Tutorial.Edit"))
    .AddPolicy("SeniorStaffOrAdmin", policy => policy
        .RequireAssertion(context =>
            context.User.IsInRole("Admin") ||
            (context.User.HasClaim("Department", "Engineering") &&
             int.TryParse(context.User.FindFirstValue("Years"), out var y) && y >= 3)));

// Apply on an MVC controller/action or Minimal API endpoint
[Authorize(Policy = "CanEditTutorial")]
public class TutorialAdminController : Controller
{
    public IActionResult Edit(int id) => Ok($"Editing tutorial {id}");
}
```

## Áp dụng và lưu ý khi Claim thay đổi

Bạn có thể gắn `[Authorize(Policy = "CanEditTutorial")]` lên Controller/Action, Razor Page hoặc `.RequireAuthorization("CanEditTutorial")` trên Minimal API. Lưu ý quan trọng: với Cookie Authentication, danh sách claim được **chụp ảnh tại thời điểm đăng nhập**. Khi quản trị viên cập nhật claim của user trong DB, cookie cũ chưa tự đổi — cần gọi `SignInManager.RefreshSignInAsync(user)` (hoặc dùng `SecurityStampValidator` với chu kỳ ngắn hơn) để quyền mới có hiệu lực.

> **Mẹo thực tế:** Ưu tiên đặt tên policy theo **năng lực nghiệp vụ** (`CanPublishPost`) thay vì theo tên phòng ban (`MarketingOnly`), và chỉ đưa những claim thiết yếu vào cookie để tránh làm phình HTTP header mỗi request.
""",
            ContentMarkdownEn: """
## Why Roles Alone Break Down

Role-based checks (`[Authorize(Roles = "Admin,Editor")]`) work well for small apps, but real business rules quickly cause **role explosion** (such as `SeniorEditorNorthCanPublish`). **Claims** capture fine-grained user attributes (`Department = "Content"`, `Permission = "Tutorial.Edit"`, `SubscriptionTier = "Pro"`), while **Policies** bundle one or more requirements into a named, testable rule that decouples endpoints from raw role strings.

## Registering Policies in .NET 10

`AddAuthorizationBuilder()` offers a clean fluent API over the older `AddAuthorization(options => ...)` callback. Every requirement attached to a policy must succeed (**AND** semantics). When you need **OR** logic, express it explicitly with `RequireAssertion`.

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanEditTutorial", policy => policy
        .RequireAuthenticatedUser()
        .RequireClaim("Permission", "Tutorial.Edit"))
    .AddPolicy("SeniorStaffOrAdmin", policy => policy
        .RequireAssertion(context =>
            context.User.IsInRole("Admin") ||
            (context.User.HasClaim("Department", "Engineering") &&
             int.TryParse(context.User.FindFirstValue("Years"), out var y) && y >= 3)));

// Apply on an MVC controller/action or Minimal API endpoint
[Authorize(Policy = "CanEditTutorial")]
public class TutorialAdminController : Controller
{
    public IActionResult Edit(int id) => Ok($"Editing tutorial {id}");
}
```

## Enforcement and Stale Cookie Claims

Attach `[Authorize(Policy = "CanEditTutorial")]` to controllers, actions, or Razor Pages, and `.RequireAuthorization("CanEditTutorial")` to Minimal API endpoints. Keep one subtle behavior in mind: cookie authentication **snapshots claims at sign-in**. After updating a user's claims in the database, existing cookies remain stale until you call `SignInManager.RefreshSignInAsync(user)` or wait for `SecurityStampValidator` to re-validate the principal.

> **Practical Tip:** Name policies after **capabilities** (`CanPublishPost`) rather than org charts (`MarketingOnly`), and keep cookie claims minimal—every extra claim adds bytes to every HTTP request header.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-identity-custom-authorization-handler",
            OrderIndex: 27,
            Difficulty: DifficultyLevel.Advanced,
            EstimatedReadingMinutes: 11,
            TitleVi: "ASP.NET Core Identity (9): Custom Authorization Handler và Requirement",
            TitleEn: "ASP.NET Core Identity (9): Custom Authorization Handlers & Requirements",
            SummaryVi: "Triển khai phân quyền theo tài nguyên (resource-based authorization) với IAuthorizationRequirement và AuthorizationHandler<TRequirement, TResource> để kiểm soát quyền sở hữu bài viết.",
            SummaryEn: "Implement resource-based authorization with IAuthorizationRequirement and AuthorizationHandler<TRequirement, TResource> to enforce article ownership and override rules.",
            ContentMarkdownVi: """
## Khi nào cần Custom Authorization Handler?

Attribute `[Authorize(Policy = "...")]` chỉ chạy **trước** khi Action thực thi, lúc đó bạn chưa tải thực thể `Article` từ database nên không thể biết người dùng hiện tại có phải tác giả bài viết hay không. Bài toán kiểm tra quyền phụ thuộc dữ liệu cụ thể gọi là **resource-based authorization**, được giải quyết gọn bằng bộ đôi `IAuthorizationRequirement` và `AuthorizationHandler<TRequirement, TResource>`.

## Định nghĩa Requirement và hai Handler phối hợp

`IAuthorizationRequirement` là đối tượng bất biến mang tham số quy tắc (nếu có). Khi một handler xác nhận đủ điều kiện, hãy gọi `context.Succeed(requirement)`. Nếu không thỏa mãn, **chỉ cần trả về `Task.CompletedTask`** — đừng gọi `context.Fail()`, vì điều đó sẽ chặn luôn các handler dự phòng khác (chẳng hạn handler cho phép `Admin` ghi đè).

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

public sealed record ArticleOwnerRequirement : IAuthorizationRequirement;

public sealed record ArticleRecord(int Id, string AuthorId, bool IsLocked);

public sealed class ArticleOwnerHandler
    : AuthorizationHandler<ArticleOwnerRequirement, ArticleRecord>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ArticleOwnerRequirement requirement,
        ArticleRecord resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!resource.IsLocked && userId is not null && userId == resource.AuthorId)
        {
            context.Succeed(requirement);
        }

        // Do not call Fail() so other handlers (e.g., Admin override) can evaluate.
        return Task.CompletedTask;
    }
}

public sealed class AdminOverrideHandler
    : AuthorizationHandler<ArticleOwnerRequirement, ArticleRecord>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ArticleOwnerRequirement requirement,
        ArticleRecord resource)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

// Registration in Program.cs
// builder.Services.AddSingleton<IAuthorizationHandler, ArticleOwnerHandler>();
// builder.Services.AddSingleton<IAuthorizationHandler, AdminOverrideHandler>();
// builder.Services.AddAuthorizationBuilder()
//     .AddPolicy("EditArticle", p => p.Requirements.Add(new ArticleOwnerRequirement()));
```

## Chọn vòng đời DI phù hợp

Nếu handler không phụ thuộc dịch vụ scoped, đăng ký `AddSingleton<IAuthorizationHandler, ...>()`. Nếu handler cần inject `AppDbContext` hoặc repository scoped để tra cứu thêm quan hệ nhóm/tổ chức, bắt buộc phải đăng ký `AddScoped` để tránh lỗi captive dependency.

> **Mẹo thực tế:** Giữ mỗi handler tập trung vào một lý do cấp quyền duy nhất (chủ sở hữu, cộng tác viên, quản trị viên). Cách tách nhỏ này dễ viết unit test hơn hẳn một hàm `if/else` khổng lồ.
""",
            ContentMarkdownEn: """
## When Custom Handlers Are Required

`[Authorize(Policy = "...")]` runs **before** the action method executes, meaning the target `Article` has not been loaded from the database yet. Rules that depend on runtime entity state—such as verifying authorship, tenant membership, or lock status—call for **resource-based authorization** using `IAuthorizationRequirement` and `AuthorizationHandler<TRequirement, TResource>`.

## Requirement + Composable Handlers

An `IAuthorizationRequirement` is an immutable marker or parameter object. When a handler approves access, it calls `context.Succeed(requirement)`. When its condition is not met, simply return `Task.CompletedTask`. Avoid calling `context.Fail()` unless you intentionally want to veto every other handler registered for that requirement (such as an `Admin` override handler).

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

public sealed record ArticleOwnerRequirement : IAuthorizationRequirement;

public sealed record ArticleRecord(int Id, string AuthorId, bool IsLocked);

public sealed class ArticleOwnerHandler
    : AuthorizationHandler<ArticleOwnerRequirement, ArticleRecord>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ArticleOwnerRequirement requirement,
        ArticleRecord resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!resource.IsLocked && userId is not null && userId == resource.AuthorId)
        {
            context.Succeed(requirement);
        }

        // Do not call Fail() so other handlers (e.g., Admin override) can evaluate.
        return Task.CompletedTask;
    }
}

public sealed class AdminOverrideHandler
    : AuthorizationHandler<ArticleOwnerRequirement, ArticleRecord>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ArticleOwnerRequirement requirement,
        ArticleRecord resource)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

// Registration in Program.cs
// builder.Services.AddSingleton<IAuthorizationHandler, ArticleOwnerHandler>();
// builder.Services.AddSingleton<IAuthorizationHandler, AdminOverrideHandler>();
// builder.Services.AddAuthorizationBuilder()
//     .AddPolicy("EditArticle", p => p.Requirements.Add(new ArticleOwnerRequirement()));
```

## Choosing the Right DI Lifetime

Register stateless handlers with `AddSingleton<IAuthorizationHandler, ...>()`. If a handler injects `AppDbContext` or another scoped service to inspect team memberships or permissions, register it with `AddScoped` so you never capture a scoped dependency inside a singleton.

> **Practical Tip:** Keep each handler focused on a single authorization path (owner, collaborator, admin). Small single-purpose handlers compose cleanly and are trivial to unit-test in isolation.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-identity-iauthorizationservice",
            OrderIndex: 28,
            Difficulty: DifficultyLevel.Advanced,
            EstimatedReadingMinutes: 9,
            TitleVi: "ASP.NET Core Identity (10): Kiểm tra quyền động với IAuthorizationService",
            TitleEn: "ASP.NET Core Identity (10): Dynamic In-Code Checks with IAuthorizationService",
            SummaryVi: "Gọi IAuthorizationService.AuthorizeAsync trực tiếp trong Controller và Razor View để bảo vệ tài nguyên thực tế, phân biệt Challenge() và Forbid() chính xác.",
            SummaryEn: "Invoke IAuthorizationService.AuthorizeAsync directly inside controllers and Razor views to enforce resource-level rules and return proper Challenge() vs Forbid() responses.",
            ContentMarkdownVi: """
## Kết nối Handler với Controller và Giao diện

Sau khi viết xong `ArticleOwnerHandler`, bước tiếp theo là gọi kiểm tra quyền tại đúng nơi đã có đối tượng tài nguyên trong bộ nhớ. `IAuthorizationService` cung cấp phương thức `AuthorizeAsync(ClaimsPrincipal user, object? resource, string policyName)` trả về `AuthorizationResult` chứa cờ `Succeeded` và thông tin `Failure` phục vụ ghi log.

## Sử dụng trong Controller và Razor View

Trong Controller, cần phân biệt rõ hai trường hợp thất bại: nếu người dùng **chưa đăng nhập**, trả về `Challenge()` (chuyển tới trang đăng nhập hoặc HTTP 401); nếu **đã đăng nhập nhưng thiếu quyền**, trả về `Forbid()` (HTTP 403). Trong Razor View, inject trực tiếp dịch vụ để ẩn hoặc hiện nút thao tác mà không lặp lại logic nghiệp vụ.

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public sealed class ArticlesController(IAuthorizationService authService) : Controller
{
    [HttpGet("/articles/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var article = await LoadArticleAsync(id, ct);
        if (article is null)
        {
            return NotFound();
        }

        var authResult = await authService.AuthorizeAsync(User, article, "EditArticle");
        if (!authResult.Succeeded)
        {
            return User.Identity?.IsAuthenticated == true
                ? Forbid()
                : Challenge();
        }

        return View(article);
    }

    private static Task<ArticleRecord?> LoadArticleAsync(int id, CancellationToken _) =>
        Task.FromResult<ArticleRecord?>(new ArticleRecord(id, "user-42", IsLocked: false));
}

/* Razor View (Details.cshtml):
@inject IAuthorizationService AuthService
@if ((await AuthService.AuthorizeAsync(User, Model, "EditArticle")).Succeeded)
{
    <a asp-action="Edit" asp-route-id="@Model.Id" class="btn btn-primary">Edit</a>
}
*/
```

## Đồng bộ giữa UI và Backend

Bạn cũng có thể dùng `OperationAuthorizationRequirement` (tạo bộ `Operations.Create`, `Read`, `Update`, `Delete`) để tránh tạo hàng loạt chuỗi policy gần giống nhau. Và tuyệt đối nhớ rằng ẩn nút trên file `.cshtml` chỉ cải thiện UX — kẻ tấn công vẫn có thể gửi POST/DELETE trực tiếp nếu action backend quên gọi `AuthorizeAsync`.

> **Mẹo thực tế:** Khi hiển thị danh sách 20–50 bài viết, tránh gọi handler có truy vấn DB bên trong vòng lặp `@foreach` (lỗi N+1). Hãy nạp sẵn quyền hoặc giới hạn kiểm tra bằng dữ liệu đã có trên DTO.
""",
            ContentMarkdownEn: """
## Connecting Handlers to Controllers and Views

Once a custom handler is registered, invoke it wherever the concrete entity is available. `IAuthorizationService.AuthorizeAsync(ClaimsPrincipal user, object? resource, string policyName)` evaluates all matching handlers and returns an `AuthorizationResult` containing `Succeeded` plus optional `Failure` reasons for auditing.

## Imperative Checks in Controllers and Razor Views

In a controller action, distinguish the two failure outcomes accurately: return `Challenge()` when the caller is **unauthenticated** (redirect to login or HTTP 401), and `Forbid()` when the caller is **signed in without permission** (HTTP 403). Inside `.cshtml` views, inject `IAuthorizationService` to toggle action buttons using the exact same policy.

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public sealed class ArticlesController(IAuthorizationService authService) : Controller
{
    [HttpGet("/articles/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var article = await LoadArticleAsync(id, ct);
        if (article is null)
        {
            return NotFound();
        }

        var authResult = await authService.AuthorizeAsync(User, article, "EditArticle");
        if (!authResult.Succeeded)
        {
            return User.Identity?.IsAuthenticated == true
                ? Forbid()
                : Challenge();
        }

        return View(article);
    }

    private static Task<ArticleRecord?> LoadArticleAsync(int id, CancellationToken _) =>
        Task.FromResult<ArticleRecord?>(new ArticleRecord(id, "user-42", IsLocked: false));
}

/* Razor View (Details.cshtml):
@inject IAuthorizationService AuthService
@if ((await AuthService.AuthorizeAsync(User, Model, "EditArticle")).Succeeded)
{
    <a asp-action="Edit" asp-route-id="@Model.Id" class="btn btn-primary">Edit</a>
}
*/
```

## Keeping UI and API Gates Aligned

For CRUD workflows, pair `IAuthorizationService` with `OperationAuthorizationRequirement` instances (`Operations.Create`, `Read`, `Update`, `Delete`) rather than proliferating near-identical policy strings. Never rely on hiding a button in Razor as a security boundary—always enforce the same `AuthorizeAsync` call inside every state-changing POST, PUT, or DELETE action.

> **Practical Tip:** When rendering a table of 20–50 items, avoid running a DB-backed handler inside a `@foreach` loop (N+1 queries). Project editable flags in a single query or use an in-memory handler with data already loaded on the DTO.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-mvc-routing-chuyen-sau",
            OrderIndex: 29,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "Định tuyến chuyên sâu trong ASP.NET Core MVC (Convention vs Attribute Routing)",
            TitleEn: "Advanced Routing in ASP.NET Core MVC: Convention vs Attribute Routing",
            SummaryVi: "So sánh định tuyến theo quy ước và thuộc tính, sử dụng route constraints, sinh URL song ngữ an toàn với LinkGenerator/Tag Helpers và chuẩn hóa SEO slug.",
            SummaryEn: "Compare conventional and attribute routing, apply route constraints correctly, generate bilingual links with LinkGenerator/Tag Helpers, and structure SEO-friendly slug URLs.",
            ContentMarkdownVi: """
## Convention Routing và Attribute Routing khác nhau thế nào?

**Convention routing** (`app.MapControllerRoute`) định nghĩa mẫu URL tập trung tại `Program.cs`, phù hợp cho trang quản trị hoặc controller đồng nhất (`{controller=Home}/{action=Index}/{id?}`). **Attribute routing** (`[Route]`, `[HttpGet]`) đặt URL ngay trên Controller/Action, là lựa chọn chuẩn cho URL thân thiện SEO, song ngữ (`/vi/bai-viet/...`, `/en/posts/...`) và REST API. Lưu ý: khi Controller hoặc Action gắn `[Route]`, nó sẽ **tách khỏi** convention route thông thường.

## Route Constraints và sinh URL động

Route constraint như `{id:int:min(1)}` hay `{lang:regex(^(vi|en)$)}` giúp **phân biệt route trùng mẫu** (disambiguation). Khi tham số không khớp constraint, hệ thống trả về `404 Not Found` thay vì ném lỗi binding. Tuyệt đối không dùng route constraint thay thế validation nghiệp vụ hoàn toàn — hãy vẫn kiểm tra đầu vào ở action/service.

```csharp
using Microsoft.AspNetCore.Mvc;

[Route("{lang:regex(^(vi|en)$)}/posts")]
public sealed class PostsController(LinkGenerator links) : Controller
{
    [HttpGet("")]
    public IActionResult Index(string lang, int page = 1) =>
        Ok(new { lang, page });

    [HttpGet("{slug:regex(^[a-z0-9-]+$)}-{id:int:min(1)}", Name = "PostDetails")]
    public IActionResult Details(string lang, string slug, int id)
    {
        var canonical = links.GetPathByName(
            HttpContext,
            routeName: "PostDetails",
            values: new { lang, slug, id });

        return Ok(new { lang, slug, id, canonical });
    }
}

// Program.cs fallback conventional route for admin or utility pages:
// app.MapControllerRoute(
//     name: "default",
//     pattern: "{controller=Home}/{action=Index}/{id?}")
//     .WithStaticAssets();
```

## Tránh hard-code chuỗi URL

Thay vì nối chuỗi `"/en/posts/" + slug`, hãy dùng Tag Helper (`asp-route="PostDetails"`, `asp-route-lang="en"`, `asp-route-slug="@item.Slug"`, `asp-route-id="@item.Id"`) hoặc `LinkGenerator`. Khi đổi cấu trúc URL sau này, toàn bộ liên kết nội bộ và `<link rel="canonical">` sẽ cập nhật đồng bộ.

> **Mẹo thực tế:** Giữ URL chữ thường, không có dấu gạch chéo cuối dư thừa và tránh nhiều URL trỏ cùng một nội dung mà không có thẻ `canonical` hoặc redirect `301` về slug chuẩn.
""",
            ContentMarkdownEn: """
## Convention vs Attribute Routing

**Conventional routing** (`app.MapControllerRoute`) defines centralized URL templates in `Program.cs`, which suits uniform admin dashboards and standard CRUD pages (`{controller=Home}/{action=Index}/{id?}`). **Attribute routing** (`[Route]`, `[HttpGet]`) colocates URLs with controllers and actions—ideal for SEO slugs, bilingual prefixes (`/vi/bai-viet/...`, `/en/posts/...`), and REST APIs. Remember that applying `[Route]` removes that controller or action from conventional matching.

## Route Constraints and Safe Link Generation

Constraints such as `{id:int:min(1)}` or `{lang:regex(^(vi|en)$)}` exist for **route disambiguation**. A non-matching segment returns `404 Not Found` rather than triggering a model-binding error. Still, treat constraints as routing filters rather than your only input validation layer.

```csharp
using Microsoft.AspNetCore.Mvc;

[Route("{lang:regex(^(vi|en)$)}/posts")]
public sealed class PostsController(LinkGenerator links) : Controller
{
    [HttpGet("")]
    public IActionResult Index(string lang, int page = 1) =>
        Ok(new { lang, page });

    [HttpGet("{slug:regex(^[a-z0-9-]+$)}-{id:int:min(1)}", Name = "PostDetails")]
    public IActionResult Details(string lang, string slug, int id)
    {
        var canonical = links.GetPathByName(
            HttpContext,
            routeName: "PostDetails",
            values: new { lang, slug, id });

        return Ok(new { lang, slug, id, canonical });
    }
}

// Program.cs fallback conventional route for admin or utility pages:
// app.MapControllerRoute(
//     name: "default",
//     pattern: "{controller=Home}/{action=Index}/{id?}")
//     .WithStaticAssets();
```

## Stop Hard-Coding Route Paths

Instead of concatenating `"/en/posts/" + slug`, generate URLs via Razor Tag Helpers (`asp-route="PostDetails"`, `asp-route-lang="en"`, `asp-route-slug="@item.Slug"`, `asp-route-id="@item.Id"`) or `LinkGenerator`. If you later reshape the URL hierarchy, internal links and `<link rel="canonical">` tags stay accurate automatically.

> **Practical Tip:** Keep URLs lowercase, hyphen-separated, and canonical. If an article slug changes, issue a `301` redirect to the current slug so search equity and bookmarks stay intact.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-mvc-tich-hop-ef-identity",
            OrderIndex: 30,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "Tích hợp EF Core và Identity vào mô hình ASP.NET Core MVC",
            TitleEn: "Integrating EF Core and Identity into ASP.NET Core MVC",
            SummaryVi: "Kế thừa IdentityDbContext<ApplicationUser>, cấu hình AddIdentity kết hợp EF Core 10, seed vai trò idempotent và inject dịch vụ sạch với C# primary constructor.",
            SummaryEn: "Extend IdentityDbContext<ApplicationUser>, wire AddIdentity with EF Core 10, seed roles idempotently, and inject services cleanly using C# primary constructors.",
            ContentMarkdownVi: """
## Kết nối AppDbContext với Identity

Để quản lý người dùng cùng dữ liệu nghiệp vụ trong chung một cơ sở dữ liệu và hỗ trợ transaction thống nhất, hãy kế thừa `IdentityDbContext<ApplicationUser>` thay vì `DbContext` thường. **Quy tắc bắt buộc:** luôn gọi `base.OnModelCreating(builder);` trong `OnModelCreating` nếu bạn override phương thức này, nếu không khóa chính và index của các bảng `AspNet*` sẽ không được cấu hình.

## Đăng ký dịch vụ và seed Role an toàn

Khác với `AddDefaultIdentity<TUser>` (ẩn `RoleManager` trừ khi gọi thêm `.AddRoles<IdentityRole>()`), `AddIdentity<ApplicationUser, IdentityRole>` bật sẵn cả quản lý vai trò. Luôn seed vai trò theo kiểu **idempotent** (kiểm tra `RoleExistsAsync` trước khi tạo) và **tuyệt đối không hard-code mật khẩu Admin** trong mã nguồn — hãy đọc từ User Secrets hoặc biến môi trường.

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public sealed class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ArticleRecord> Articles => Set<ArticleRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Configures AspNet* keys and indexes
        builder.Entity<ArticleRecord>().HasKey(a => a.Id);
    }
}

public sealed class MyArticlesController(
    AppDbContext db,
    UserManager<ApplicationUser> userManager) : Controller
{
    [Authorize(Roles = "Admin,Author")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = userManager.GetUserId(User);
        var items = await db.Articles
            .AsNoTracking()
            .Where(a => a.AuthorId == userId)
            .ToListAsync(ct);

        return View(items);
    }
}
```

## Thứ tự Middleware bắt buộc

Trong `Program.cs`, hãy đảm bảo `app.UseAuthentication();` luôn đứng **trước** `app.UseAuthorization();` và cả hai nằm sau `UseRouting()` (nếu bạn gọi tường minh). Với truy vấn chỉ đọc trên MVC Controller, thêm `.AsNoTracking()` để giảm bộ nhớ change tracker.

> **Mẹo thực tế:** Khi khởi tạo ứng dụng trong môi trường production có nhiều container, hãy chạy migration/seeding qua tác vụ release chuyên biệt thay vì để nhiều instance cùng gọi `MigrateAsync()` song song lúc khởi động.
""",
            ContentMarkdownEn: """
## Unifying Domain Entities and Identity

To store user accounts alongside application tables inside a single database and participate in shared transactions, inherit from `IdentityDbContext<ApplicationUser>` instead of plain `DbContext`. **Critical rule:** whenever you override `OnModelCreating`, call `base.OnModelCreating(builder);` first so Identity's `AspNet*` composite keys and indexes are properly mapped.

## Registering Identity and Idempotent Role Seeding

Unlike `AddDefaultIdentity<TUser>` (which omits roles unless you chain `.AddRoles<IdentityRole>()`), `AddIdentity<ApplicationUser, IdentityRole>` wires both user and role managers out of the box. Seed roles **idempotently** (`RoleExistsAsync` before `CreateAsync`), and never commit hardcoded admin passwords—source them from User Secrets or environment variables.

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public sealed class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ArticleRecord> Articles => Set<ArticleRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Configures AspNet* keys and indexes
        builder.Entity<ArticleRecord>().HasKey(a => a.Id);
    }
}

public sealed class MyArticlesController(
    AppDbContext db,
    UserManager<ApplicationUser> userManager) : Controller
{
    [Authorize(Roles = "Admin,Author")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = userManager.GetUserId(User);
        var items = await db.Articles
            .AsNoTracking()
            .Where(a => a.AuthorId == userId)
            .ToListAsync(ct);

        return View(items);
    }
}
```

## Middleware Ordering and Read Performance

In `Program.cs`, always place `app.UseAuthentication();` **before** `app.UseAuthorization();` (and after `UseRouting()` if declared explicitly). On read-only MVC controller actions, chain `.AsNoTracking()` and forward `CancellationToken ct` so EF Core skips change-tracker overhead and aborts cleanly if a client disconnects.

> **Practical Tip:** In multi-instance production deployments, execute migrations and role seeding as a single pre-deploy step rather than letting multiple containers race inside `Program.cs` at startup.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-mvc-binding-validation-csrf",
            OrderIndex: 31,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "Model Binding, Validation và Phòng chống tấn công CSRF trong MVC",
            TitleEn: "Model Binding, Validation, and CSRF Protection in ASP.NET Core MVC",
            SummaryVi: "Ngăn chặn over-posting bằng ViewModel/Bind allowlist, kiểm tra ModelState kết hợp mô hình PRG, và chống CSRF cho cả Form truyền thống lẫn AJAX header RequestVerificationToken.",
            SummaryEn: "Prevent over-posting with ViewModels and Bind allowlists, validate ModelState with PRG redirects, and block CSRF on both HTML forms and AJAX requests using RequestVerificationToken.",
            ContentMarkdownVi: """
## Ngăn chặn Over-Posting khi Model Binding

Model Binder tự động ánh xạ dữ liệu từ **Form, Route và Query String** vào tham số Action. Nếu bạn bind trực tiếp vào entity EF Core (ví dụ `Product` hoặc `ApplicationUser`), kẻ tấn công có thể chèn thêm trường ẩn như `IsAdmin=true` hoặc `Price=0`. Cách phòng thủ chuẩn nhất là tạo **ViewModel/DTO chuyên biệt** chỉ chứa trường người dùng được phép sửa, hoặc dùng allowlist `[Bind("Name,Price")]`.

## Validation và mẫu PRG (Post-Redirect-Get)

Luôn kiểm tra `ModelState.IsValid` trước khi ghi dữ liệu. Nếu lỗi, trả lại chính `View(model)` kèm thông báo lỗi. Khi thành công, hãy chuyển hướng `RedirectToAction(...)` để người dùng nhấn F5 không gửi trùng request tạo dữ liệu.

## Chống giả mạo request (CSRF)

Thẻ `<form asp-action="Create" method="post">` trong Razor tự chèn thẻ ẩn `__RequestVerificationToken`. Phía server xác thực bằng `[ValidateAntiForgeryToken]` (hoặc bật toàn cục qua filter `AutoValidateAntiforgeryTokenAttribute`). Với request AJAX/fetch, gửi token qua header `RequestVerificationToken`.

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

public sealed class ProductCreateInput : IValidatableObject
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100_000)]
    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (DiscountPrice is not null && DiscountPrice >= Price)
        {
            yield return new ValidationResult(
                "Discount price must be lower than regular price.",
                [nameof(DiscountPrice)]);
        }
    }
}

public sealed class ProductsController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Price,DiscountPrice")] ProductCreateInput input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        // Persist mapped domain entity, never the input directly
        return RedirectToAction(nameof(Index)); // PRG pattern
    }

    public IActionResult Index() => View();
}

// Program.cs: accept anti-forgery token from AJAX header
// builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");
```

> **Mẹo thực tế:** Client-side validation (jQuery/HTML5) chỉ giúp phản hồi nhanh hơn cho người dùng bình thường — luôn coi server-side `ModelState` và anti-forgery token là tuyến phòng thủ bắt buộc cho mọi action POST/PUT/DELETE.
""",
            ContentMarkdownEn: """
## Stopping Over-Posting During Model Binding

ASP.NET Core's model binder maps incoming **form fields, route values, and query strings** onto action parameters. Binding directly to an EF Core entity (like `ApplicationUser` or `Product`) lets attackers inject unintended fields such as `IsAdmin=true` or `Price=0`. Always accept a dedicated **ViewModel/DTO** exposing only editable properties, or explicitly restrict binding with an allowlist like `[Bind("Name,Price")]`.

## Validation and Post-Redirect-Get (PRG)

Verify `ModelState.IsValid` before persisting state; implement `IValidatableObject` for cross-field rules. On validation failure, return `View(input)` to preserve user entries. On success, return `RedirectToAction(...)` so pressing refresh never resubmits a duplicate POST.

## Defending Against CSRF

Razor's `<form asp-action="Create" method="post">` automatically emits a hidden `__RequestVerificationToken`. Pair it with `[ValidateAntiForgeryToken]` on the action—or apply `AutoValidateAntiforgeryTokenAttribute` globally for all unsafe HTTP methods. For `fetch`/AJAX mutations, configure the header name and send the token in `RequestVerificationToken`.

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

public sealed class ProductCreateInput : IValidatableObject
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100_000)]
    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (DiscountPrice is not null && DiscountPrice >= Price)
        {
            yield return new ValidationResult(
                "Discount price must be lower than regular price.",
                [nameof(DiscountPrice)]);
        }
    }
}

public sealed class ProductsController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Price,DiscountPrice")] ProductCreateInput input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        // Persist mapped domain entity, never the input directly
        return RedirectToAction(nameof(Index)); // PRG pattern
    }

    public IActionResult Index() => View();
}

// Program.cs: accept anti-forgery token from AJAX header
// builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");
```

> **Practical Tip:** Treat browser-side validation strictly as a UX convenience. Server-side `ModelState` validation plus anti-forgery verification remain mandatory for every state-mutating endpoint.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-mvc-du-an-danh-muc-blog",
            OrderIndex: 32,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 11,
            TitleVi: "Xây dựng Website (1): Thiết kế CSDL và Module Quản lý Danh mục Blog",
            TitleEn: "Real-World Project (1): Database Design & Blog Category Tree Module",
            SummaryVi: "Mô hình hóa cây danh mục cha-con tự tham chiếu trong EF Core 10, cấu hình DeleteBehavior.Restrict, đánh unique index cho Slug và dựng cây chỉ với một truy vấn duy nhất.",
            SummaryEn: "Model a self-referencing hierarchical category tree in EF Core 10, configure DeleteBehavior.Restrict, enforce unique slugs, and assemble the tree in a single query.",
            ContentMarkdownVi: """
## Thiết kế thực thể Danh mục tự tham chiếu (Self-Referencing)

Website blog thực tế thường cần danh mục nhiều cấp (`Backend → .NET → ASP.NET Core`). Trong EF Core, chúng ta biểu diễn cấu trúc cây bằng khóa ngoại nullable `ParentId` trỏ lại chính bảng `BlogCategories`. Hãy đặt **unique index** trên `Slug` để đảm bảo mỗi đường dẫn danh mục là duy nhất, và cấu hình `OnDelete(DeleteBehavior.Restrict)` để tránh lỗi vòng lặp cascade delete trên SQL Server cũng như tránh vô tình xóa cả nhánh con.

## Dựng cây trong bộ nhớ — tránh N+1 query

Thay vì gọi đệ quy truy vấn DB cho từng nhánh con, hãy tải toàn bộ danh mục bằng **một truy vấn `AsNoTracking()` duy nhất**, sau đó nhóm theo `ParentId` bằng `ToLookup()` để xây dựng cây `CategoryNode` cực nhanh. Khi người dùng cập nhật `ParentId`, luôn kiểm tra chống **chu trình** (không cho chọn chính nó hoặc hậu duệ của nó làm danh mục cha).

```csharp
using Microsoft.EntityFrameworkCore;

public sealed class BlogCategory
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public int OrderIndex { get; set; }
    public int? ParentId { get; set; }
    public BlogCategory? Parent { get; set; }
    public ICollection<BlogCategory> Children { get; set; } = [];
}

public sealed record CategoryNode(int Id, string Name, string Slug, List<CategoryNode> Children);

public static class CategoryTreeBuilder
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<BlogCategory>();
        entity.HasIndex(c => c.Slug).IsUnique();
        entity.HasOne(c => c.Parent)
              .WithMany(c => c.Children)
              .HasForeignKey(c => c.ParentId)
              .OnDelete(DeleteBehavior.Restrict);
    }

    public static List<CategoryNode> Build(IReadOnlyList<BlogCategory> flat)
    {
        var lookup = flat
            .OrderBy(c => c.OrderIndex)
            .ThenBy(c => c.Name)
            .ToLookup(c => c.ParentId);

        List<CategoryNode> BuildLevel(int? parentId) =>
            [.. lookup[parentId].Select(c => new CategoryNode(c.Id, c.Name, c.Slug, BuildLevel(c.Id)))];

        return BuildLevel(null);
    }

    public static bool WouldCreateCycle(
        IReadOnlyDictionary<int, int?> parentMap, int categoryId, int? candidateParentId)
    {
        var current = candidateParentId;
        while (current is not null)
        {
            if (current.Value == categoryId) return true;
            current = parentMap.GetValueOrDefault(current.Value);
        }
        return false;
    }
}
```

> **Mẹo thực tế:** Khi xóa một danh mục trong Controller CRUD, hãy kiểm tra rõ ràng còn danh mục con hoặc bài viết gắn kèm hay không để trả về thông báo dễ hiểu thay vì để database ném exception khóa ngoại thô.
""",
            ContentMarkdownEn: """
## Self-Referencing Category Entities

Real-world blogs need multi-level taxonomies (`Backend → .NET → ASP.NET Core`). Model this in EF Core with a nullable self-referencing foreign key `ParentId` pointing back to `BlogCategories`. Add a **unique index** on `Slug` so category URLs never collide, and use `OnDelete(DeleteBehavior.Restrict)` to prevent SQL Server multiple-cascade-path errors and accidental subtree wipes.

## Building the Tree in One Query

Avoid recursive database calls per node. Load the flat list with **one `AsNoTracking()` query**, group by `ParentId` with `ToLookup()`, and recursively build lightweight `CategoryNode` DTOs in memory. On edits, always validate that reassigning `ParentId` cannot introduce a cycle (setting a category's parent to itself or any descendant).

```csharp
using Microsoft.EntityFrameworkCore;

public sealed class BlogCategory
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public int OrderIndex { get; set; }
    public int? ParentId { get; set; }
    public BlogCategory? Parent { get; set; }
    public ICollection<BlogCategory> Children { get; set; } = [];
}

public sealed record CategoryNode(int Id, string Name, string Slug, List<CategoryNode> Children);

public static class CategoryTreeBuilder
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<BlogCategory>();
        entity.HasIndex(c => c.Slug).IsUnique();
        entity.HasOne(c => c.Parent)
              .WithMany(c => c.Children)
              .HasForeignKey(c => c.ParentId)
              .OnDelete(DeleteBehavior.Restrict);
    }

    public static List<CategoryNode> Build(IReadOnlyList<BlogCategory> flat)
    {
        var lookup = flat
            .OrderBy(c => c.OrderIndex)
            .ThenBy(c => c.Name)
            .ToLookup(c => c.ParentId);

        List<CategoryNode> BuildLevel(int? parentId) =>
            [.. lookup[parentId].Select(c => new CategoryNode(c.Id, c.Name, c.Slug, BuildLevel(c.Id)))];

        return BuildLevel(null);
    }

    public static bool WouldCreateCycle(
        IReadOnlyDictionary<int, int?> parentMap, int categoryId, int? candidateParentId)
    {
        var current = candidateParentId;
        while (current is not null)
        {
            if (current.Value == categoryId) return true;
            current = parentMap.GetValueOrDefault(current.Value);
        }
        return false;
    }
}
```

> **Practical Tip:** Before deleting a category, check explicitly whether child categories or linked posts still exist so you can return a clear domain error instead of surfacing a raw foreign-key exception.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-mvc-quan-ly-bai-viet-post",
            OrderIndex: 33,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 11,
            TitleVi: "Xây dựng Website (3): Quản lý Bài viết Blog, Tag M:N và Lịch xuất bản",
            TitleEn: "Real-World Project (3): Blog Post Management, M:N Tags & Publish Scheduling",
            SummaryVi: "Thiết kế quan hệ nhiều-nhiều BlogPost–BlogTag trong EF Core 10, sinh slug bỏ dấu tiếng Việt, lên lịch xuất bản theo UTC và phòng Stored XSS giữa Markdown vs HTML WYSIWYG.",
            SummaryEn: "Model M:N BlogPost–BlogTag relationships in EF Core 10, generate diacritic-free slugs, schedule publishing in UTC, and prevent Stored XSS with Markdown vs sanitized HTML.",
            ContentMarkdownVi: """
## Quan hệ nhiều-nhiều Tag và trạng thái xuất bản

Trong EF Core 10, `BlogPost` và `BlogTag` có thể liên kết **nhiều-nhiều (M:N)** bằng skip navigation (`ICollection<BlogTag> Tags`), giúp schema gọn nhẹ mà không cần tạo lớp trung gian thủ công (chỉ tách bảng join riêng khi cần thêm cột phụ như `OrderIndex`). Với lịch xuất bản, hãy lưu `PublishedAt` dạng **UTC** (`DateTimeOffset`) và truy vấn bài công khai bằng `Status == Published && PublishedAt <= now` — nhờ đó bài hẹn giờ sẽ tự hiển thị đúng khoảnh khắc mà không lệ thuộc chặt vào chu kỳ chạy của background job.

## Sinh Slug tiếng Việt chuẩn và chống XSS

Để biến `"Học .NET 10 Cơ Bản!"` thành `"hoc-net-10-co-ban"`, cần chuẩn hóa Unicode `FormD`, bỏ dấu tổ hợp (`NonSpacingMark`), ánh xạ riêng ký tự `đ/Đ` thành `d` rồi gộp dấu gạch ngang.

```csharp
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

public enum PostStatus { Draft = 0, Scheduled = 1, Published = 2 }

public sealed class BlogTag
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public ICollection<BlogPost> Posts { get; set; } = [];
}

public sealed class BlogPost
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Slug { get; set; }
    public required string ContentMarkdown { get; set; }
    public PostStatus Status { get; set; } = PostStatus.Draft;
    public DateTimeOffset? PublishedAt { get; set; }
    public ICollection<BlogTag> Tags { get; set; } = [];
}

public static partial class SlugHelper
{
    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex InvalidChars();

    [GeneratedRegex(@"[\s-]+")]
    private static partial Regex WhitespaceOrHyphens();

    public static string Generate(string title)
    {
        var normalized = title.Trim().ToLowerInvariant()
            .Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }

        var cleaned = InvalidChars().Replace(sb.ToString().Normalize(NormalizationForm.FormC), "");
        return WhitespaceOrHyphens().Replace(cleaned, "-").Trim('-');
    }
}
```

## Markdown an toàn hay HTML WYSIWYG?

Nếu dùng trình soạn thảo WYSIWYG (như Summernote), **tuyệt đối không** in trực tiếp `@Html.Raw(post.Content)` vì nguy cơ **Stored XSS** (`<script>`, `onerror=...`). Hãy lọc HTML **phía server** bằng thư viện allowlist như `Ganss.Xss.HtmlSanitizer`. Với blog kỹ thuật, lưu **Markdown** và render qua Markdig kèm `.DisableHtml()` vừa gọn sạch, dễ diff trong Git, vừa giảm mạnh bề mặt tấn công.

> **Mẹo thực tế:** Chuẩn hóa tên tag trước khi lưu (trim + slug unique) để tránh sinh trùng các tag như `"C#"`, `"c# "` và `"C-Sharp"` gây phân mảnh trang lọc.
""",
            ContentMarkdownEn: """
## Many-to-Many Tags and Publish Scheduling

EF Core 10 supports implicit **many-to-many** skip navigations between `BlogPost` and `BlogTag` (`ICollection<BlogTag> Tags`), keeping your domain model clean (only introduce an explicit join entity when attaching extra metadata such as `SortOrder`). Store `PublishedAt` as **UTC** (`DateTimeOffset`) and filter public reads with `Status != PostStatus.Draft && PublishedAt <= now`, ensuring scheduled posts appear at the exact moment—even without a tight polling job.

## Diacritic-Safe Slugs

Using `[GeneratedRegex]` produces fast, allocation-friendly slugification. Normalize to `FormD`, strip `NonSpacingMark` characters, map `đ/Đ` explicitly (since Unicode decomposition does not split `đ`), and collapse repeated hyphens.

```csharp
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

public enum PostStatus { Draft = 0, Scheduled = 1, Published = 2 }

public sealed class BlogTag
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public ICollection<BlogPost> Posts { get; set; } = [];
}

public sealed class BlogPost
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Slug { get; set; }
    public required string ContentMarkdown { get; set; }
    public PostStatus Status { get; set; } = PostStatus.Draft;
    public DateTimeOffset? PublishedAt { get; set; }
    public ICollection<BlogTag> Tags { get; set; } = [];
}

public static partial class SlugHelper
{
    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex InvalidChars();

    [GeneratedRegex(@"[\s-]+")]
    private static partial Regex WhitespaceOrHyphens();

    public static string Generate(string title)
    {
        var normalized = title.Trim().ToLowerInvariant()
            .Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }

        var cleaned = InvalidChars().Replace(sb.ToString().Normalize(NormalizationForm.FormC), "");
        return WhitespaceOrHyphens().Replace(cleaned, "-").Trim('-');
    }
}
```

## Safe Markdown vs WYSIWYG HTML

If you store HTML from a WYSIWYG editor (such as Summernote), **never** render raw `@Html.Raw(post.Content)` unsanitized—that exposes readers to **Stored XSS** (`<script>`, `onerror=...`). Always sanitize **on the server** using an allowlist library such as `Ganss.Xss.HtmlSanitizer`. For developer blogs, storing **Markdown** and rendering with Markdig `.DisableHtml()` offers cleaner diffs and a far smaller attack surface.

> **Practical Tip:** Deduplicate tags via a unique normalized slug so `"dotnet"`, `"DotNet "`, and `"dotnet\t"` always resolve to the same tag record.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-mvc-trang-chu-blog-tim-kiem",
            OrderIndex: 34,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "Xây dựng Website (4): Trang chủ Blog, SEO, Tìm kiếm, Phân trang và Redis Cache",
            TitleEn: "Real-World Project (4): Blog Home, SEO Metadata, Search, Pagination & Redis Caching",
            SummaryVi: "Xây dựng trang chủ/chi tiết blog chuẩn SEO (canonical, Open Graph, JSON-LD), lọc & phân trang ổn định, kết hợp Redis/HybridCache để giảm tải DB và chống cache stampede.",
            SummaryEn: "Build SEO-ready blog home and detail views (canonical, Open Graph, JSON-LD), deterministic search/pagination, and Redis/HybridCache caching without entity serialization bugs.",
            ContentMarkdownVi: """
## Truy vấn lọc, tìm kiếm và phân trang ổn định

Trang chủ blog thường kết hợp nhiều bộ lọc tùy chọn (`q`, `categorySlug`, `page`, `pageSize`). Hãy luôn giới hạn `pageSize` (ví dụ tối đa `50`), chỉ lọc trên các bài đã xuất bản (`PublishedAt <= now`), thêm `.ThenByDescending(p => p.Id)` để tránh trượt/lặp bản ghi giữa các trang, và dùng `.AsNoTracking()` kèm projection trực tiếp sang DTO. Lưu ý: `Contains(q)` dịch thành `LIKE '%q%'` không dùng tốt B-tree index ở quy mô lớn — khi dữ liệu phình lên hàng trăm nghìn bài, hãy chuyển sang PostgreSQL `tsvector`/`pg_trgm` hoặc SQL Server Full-Text Search.

## Bộ thẻ SEO trên trang chi tiết

Trên `Details.cshtml`, truyền đầy đủ metadata qua ViewModel: `<title>`, `<meta name="description">`, `<link rel="canonical">`, các thẻ Open Graph (`og:title`, `og:description`, `og:image`, `og:url`) và block JSON-LD `@type: "Article"` để công cụ tìm kiếm hiểu rõ tác giả cùng ngày xuất bản.

## Cache bằng HybridCache / Redis

Với các trang đọc nhiều như trang chủ blog, cache **DTO đã serialize** (không bao giờ cache entity EF Core đang bị tracking). Trong .NET 10, `HybridCache` tích hợp sẵn L1 (bộ nhớ) + L2 (Redis `IDistributedCache`) và tự chống **cache stampede** khi cache hết hạn đúng lúc lưu lượng tăng đột biến.

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

public sealed record PostSummaryDto(int Id, string Title, string Slug, DateTimeOffset PublishedAt);
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

public sealed class BlogQueryService(AppDbContext db, HybridCache cache)
{
    public async Task<PagedResult<PostSummaryDto>> GetLatestAsync(
        string? keyword, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var normalized = keyword?.Trim().ToLowerInvariant() ?? "";
        var key = $"blog:list:q={normalized}:p={page}:s={pageSize}";

        return await cache.GetOrCreateAsync(
            key,
            async token =>
            {
                var now = DateTimeOffset.UtcNow;
                var query = db.Set<BlogPost>()
                    .AsNoTracking()
                    .Where(p => p.Status != PostStatus.Draft && p.PublishedAt <= now);

                if (normalized.Length > 0)
                    query = query.Where(p => p.Title.ToLower().Contains(normalized));

                var total = await query.CountAsync(token);
                var items = await query
                    .OrderByDescending(p => p.PublishedAt)
                    .ThenByDescending(p => p.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new PostSummaryDto(p.Id, p.Title, p.Slug, p.PublishedAt!.Value))
                    .ToListAsync(token);

                return new PagedResult<PostSummaryDto>(items, page, pageSize, total);
            },
            new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(3) },
            tags: ["blog-posts"],
            cancellationToken: ct);
    }
}
```

> **Mẹo thực tế:** Gắn `tags: ["blog-posts"]` để khi Admin xuất bản hoặc sửa bài, bạn chỉ cần gọi `cache.RemoveByTagAsync("blog-posts")` thay vì quét xóa key bằng lệnh `KEYS *` nguy hiểm trên Redis.
""",
            ContentMarkdownEn: """
## Deterministic Search and Pagination

Blog listings typically combine optional parameters (`q`, `categorySlug`, `page`, `pageSize`). Always clamp `pageSize` (for example, max `50`), filter down to already-published posts (`PublishedAt <= now`), add a deterministic tie-breaker (`.ThenByDescending(p => p.Id)`) so rows never duplicate or vanish between pages, and project directly to DTOs with `.AsNoTracking()`. Note that `Contains(q)` compiles to `LIKE '%q%'`, which bypasses standard B-tree indexes—at scale, upgrade to PostgreSQL `tsvector`/`pg_trgm` or SQL Server Full-Text Search.

## SEO Metadata on Detail Views

Populate `<title>`, `<meta name="description">`, `<link rel="canonical">`, Open Graph properties (`og:title`, `og:description`, `og:image`, `og:url`), and a structured JSON-LD `Article` block so search crawlers and social link previews reflect authoritative metadata.

## Caching DTOs with HybridCache + Redis

Cache **serialized DTOs**—never tracked EF Core entities. In .NET 10, `HybridCache` unifies L1 memory and L2 Redis (`IDistributedCache`) while automatically preventing **cache stampedes** when hot keys expire under concurrent load.

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

public sealed record PostSummaryDto(int Id, string Title, string Slug, DateTimeOffset PublishedAt);
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

public sealed class BlogQueryService(AppDbContext db, HybridCache cache)
{
    public async Task<PagedResult<PostSummaryDto>> GetLatestAsync(
        string? keyword, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var normalized = keyword?.Trim().ToLowerInvariant() ?? "";
        var key = $"blog:list:q={normalized}:p={page}:s={pageSize}";

        return await cache.GetOrCreateAsync(
            key,
            async token =>
            {
                var now = DateTimeOffset.UtcNow;
                var query = db.Set<BlogPost>()
                    .AsNoTracking()
                    .Where(p => p.Status != PostStatus.Draft && p.PublishedAt <= now);

                if (normalized.Length > 0)
                    query = query.Where(p => p.Title.ToLower().Contains(normalized));

                var total = await query.CountAsync(token);
                var items = await query
                    .OrderByDescending(p => p.PublishedAt)
                    .ThenByDescending(p => p.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new PostSummaryDto(p.Id, p.Title, p.Slug, p.PublishedAt!.Value))
                    .ToListAsync(token);

                return new PagedResult<PostSummaryDto>(items, page, pageSize, total);
            },
            new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(3) },
            tags: ["blog-posts"],
            cancellationToken: ct);
    }
}
```

> **Practical Tip:** Tag cached entries (`tags: ["blog-posts"]`) so publishing or editing an article can invalidate cleanly via `cache.RemoveByTagAsync("blog-posts")`—never scan production Redis with `KEYS *`.
"""),

        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-core-mvc-gio-hang-cart-session",
            OrderIndex: 35,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 11,
            TitleVi: "Xây dựng Website (5): Module Giỏ hàng (Cart) lưu trữ JSON trong Session",
            TitleEn: "Real-World Project (5): Shopping Cart Module with JSON Session Storage",
            SummaryVi: "Lưu giỏ hàng JSON an toàn trong ISession bằng extension method có kiểu mạnh, cấu hình cookie bảo mật và luôn tính lại giá/tồn kho phía server khi hiển thị lẫn checkout.",
            SummaryEn: "Persist strongly-typed JSON shopping carts inside ISession, harden session cookies, and recalculate authoritative prices and stock server-side on display and checkout.",
            ContentMarkdownVi: """
## Cấu hình Session an toàn

`ISession` trong ASP.NET Core chỉ lưu mảng byte/chuỗi nên cần đóng gói cặp extension method `GetJson<T>` / `SetJson<T>` bằng `System.Text.Json`. Trong môi trường dev có thể dùng `AddDistributedMemoryCache()`, nhưng khi triển khai nhiều instance production bắt buộc chuyển sang **Redis** (`AddStackExchangeRedisCache`) để không mất giỏ hàng khi request đổi node. Hãy đặt cookie `HttpOnly = true`, `IsEssential = true`, `SameSite = SameSiteMode.Lax` và gọi `app.UseSession()` trước endpoint mapping.

## Quy tắc bảo mật tối thượng: Không bao giờ tin giá từ Client hoặc Session cũ

Chỉ nên lưu dữ liệu tối thiểu trong session: `ProductId` và `Quantity`. **Không bao giờ** tin đơn giá, mức giảm giá hay tổng tiền do trình duyệt gửi lên — kể cả giá lưu snapshot trong session cũng có thể lỗi thời nếu sản phẩm vừa đổi giá. Khi hiển thị giỏ hàng và đặc biệt lúc tạo đơn hàng (**checkout**), bắt buộc truy vấn lại giá thực tế và kiểm tra tồn kho từ database bên trong một transaction.

```csharp
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

public sealed record CartLine(int ProductId, int Quantity);

public static class SessionJsonExtensions
{
    public static void SetJson<T>(this ISession session, string key, T value) =>
        session.SetString(key, JsonSerializer.Serialize(value));

    public static T? GetJson<T>(this ISession session, string key) =>
        session.GetString(key) is { Length: > 0 } json
            ? JsonSerializer.Deserialize<T>(json)
            : default;
}

public interface IProductPriceReader
{
    Task<IReadOnlyDictionary<int, decimal>> GetPricesAsync(
        IReadOnlyCollection<int> productIds, CancellationToken ct);
}

public sealed class CartController(IProductPriceReader priceReader) : Controller
{
    private const string CartKey = "shopping_cart_v1";

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddItem(int productId, int quantity)
    {
        if (productId <= 0 || quantity is < 1 or > 99)
            return BadRequest("Invalid product or quantity.");

        var cart = HttpContext.Session.GetJson<List<CartLine>>(CartKey) ?? [];
        var idx = cart.FindIndex(x => x.ProductId == productId);
        if (idx >= 0)
            cart[idx] = cart[idx] with { Quantity = Math.Min(99, cart[idx].Quantity + quantity) };
        else
            cart.Add(new CartLine(productId, quantity));

        HttpContext.Session.SetJson(CartKey, cart);
        return RedirectToAction(nameof(Summary));
    }

    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        // Always recalculate totals from authoritative DB prices
        var cart = HttpContext.Session.GetJson<List<CartLine>>(CartKey) ?? [];
        var prices = await priceReader.GetPricesAsync([.. cart.Select(x => x.ProductId)], ct);
        var total = cart.Sum(line => prices.GetValueOrDefault(line.ProductId) * line.Quantity);
        return Ok(new { Items = cart, ServerCalculatedTotal = total });
    }
}
```

> **Mẹo thực tế:** Đưa mã phiên bản vào session key (`shopping_cart_v1`), chặn `quantity` vượt ngưỡng hợp lý, xử lý nhẹ nhàng khi sản phẩm trong giỏ đã ngừng bán và chỉ xóa session giỏ hàng **sau khi** đơn hàng đã commit thành công vào DB.
""",
            ContentMarkdownEn: """
## Hardening Session Storage

Because `ISession` stores raw bytes and strings, wrap it with typed `GetJson<T>` and `SetJson<T>` helpers backed by `System.Text.Json`. `AddDistributedMemoryCache()` is fine for single-node development, but production clusters should use **Redis** (`AddStackExchangeRedisCache`) so carts survive restarts and load balancing. Configure `HttpOnly = true`, `IsEssential = true`, `SameSite = SameSiteMode.Lax`, `CookieSecurePolicy.Always` in production, and register `app.UseSession()` before endpoint mapping.

## Golden Security Rule: Never Trust Client or Cached Prices

Store only minimal state in the cart session: `ProductId` and `Quantity`. **Never** accept unit prices, discounts, or grand totals submitted by the browser—and never assume a price snapshotted in session hours ago is still valid. Whenever rendering the cart summary and especially during **checkout**, reload authoritative prices and stock counts from the database inside a transaction.

```csharp
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

public sealed record CartLine(int ProductId, int Quantity);

public static class SessionJsonExtensions
{
    public static void SetJson<T>(this ISession session, string key, T value) =>
        session.SetString(key, JsonSerializer.Serialize(value));

    public static T? GetJson<T>(this ISession session, string key) =>
        session.GetString(key) is { Length: > 0 } json
            ? JsonSerializer.Deserialize<T>(json)
            : default;
}

public interface IProductPriceReader
{
    Task<IReadOnlyDictionary<int, decimal>> GetPricesAsync(
        IReadOnlyCollection<int> productIds, CancellationToken ct);
}

public sealed class CartController(IProductPriceReader priceReader) : Controller
{
    private const string CartKey = "shopping_cart_v1";

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddItem(int productId, int quantity)
    {
        if (productId <= 0 || quantity is < 1 or > 99)
            return BadRequest("Invalid product or quantity.");

        var cart = HttpContext.Session.GetJson<List<CartLine>>(CartKey) ?? [];
        var idx = cart.FindIndex(x => x.ProductId == productId);
        if (idx >= 0)
            cart[idx] = cart[idx] with { Quantity = Math.Min(99, cart[idx].Quantity + quantity) };
        else
            cart.Add(new CartLine(productId, quantity));

        HttpContext.Session.SetJson(CartKey, cart);
        return RedirectToAction(nameof(Summary));
    }

    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        // Always recalculate totals from authoritative DB prices
        var cart = HttpContext.Session.GetJson<List<CartLine>>(CartKey) ?? [];
        var prices = await priceReader.GetPricesAsync([.. cart.Select(x => x.ProductId)], ct);
        var total = cart.Sum(line => prices.GetValueOrDefault(line.ProductId) * line.Quantity);
        return Ok(new { Items = cart, ServerCalculatedTotal = total });
    }
}
```

> **Practical Tip:** Version your session key (`shopping_cart_v1`), validate sensible quantity bounds, handle discontinued products gracefully during checkout, and clear the cart only **after** the order transaction commits.
""")
    ];
}
