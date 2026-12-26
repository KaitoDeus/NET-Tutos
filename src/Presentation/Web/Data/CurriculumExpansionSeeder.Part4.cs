using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

public static partial class CurriculumExpansionSeeder
{
    private static IReadOnlyList<ExpandedTutorialSpec> GetPart4() =>
    [
        // 16. Partial Views
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-partial-page-partial-view",
            OrderIndex: 16,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 7,
            TitleVi: "Tái sử dụng giao diện với Partial Page và Partial View",
            TitleEn: "Reusing UI Snippets with Partial Pages and Partial Views",
            SummaryVi: "Tách các khối HTML lặp lại thành tệp _Partial.cshtml, truyền view model tường minh qua thẻ <partial> và tránh phụ thuộc chặt vào dữ liệu trang cha.",
            SummaryEn: "Extract repeating HTML blocks into _Partial.cshtml files, pass explicit view models with the <partial> Tag Helper, and avoid tight coupling to parent pages.",
            ContentMarkdownVi: """
                ## Partial View là gì và khi nào nên dùng?

                **Partial View** (tệp `.cshtml` thường bắt đầu bằng dấu gạch dưới như `_CourseCard.cshtml`) giúp bạn tách những đoạn giao diện lặp lại — thẻ khóa học, khối phân trang, hộp thoại xác nhận — ra một tệp dùng chung để giữ mã Razor tuân thủ nguyên tắc DRY. Trong ASP.NET Core hiện đại, cách gọi được khuyến nghị là Tag Helper `<partial name="_CourseCard" model="item" />` vì nó chạy bất đồng bộ giống `PartialAsync`, giúp tránh deadlock so với `Html.Partial` đồng bộ cũ.

                ## Giới hạn phạm vi View Model (Model Scoping)

                Một lỗi phổ biến là để Partial View dùng chung model thực thể EF Core của trang cha hoặc đọc ngầm từ `ViewData["Title"]`. Khi đổi tên khóa trong `ViewData` hoặc chỉnh sửa trang cha, các Partial View sẽ lỗi âm thầm tại runtime. Thay vào đó, hãy định nghĩa một `record` view model nhỏ gọn chỉ chứa đúng dữ liệu giao diện cần hiển thị, và truyền tường minh qua thuộc tính `model` (hoặc `for`). Nếu cần truyền thêm cờ cấu hình như `ShowPrice`, hãy tạo một `ViewDataDictionary` cục bộ thay vì ghi đè `ViewData` của trang cha.

                ```csharp
                using Microsoft.AspNetCore.Mvc.RazorPages;

                public sealed record CourseCardVm(
                    int Id,
                    string Title,
                    string Level,
                    int DurationMinutes);

                public sealed class CatalogModel : PageModel
                {
                    public IReadOnlyList<CourseCardVm> Courses { get; private set; } = [];

                    public void OnGet()
                    {
                        // Project only the fields required by the partial view
                        Courses =
                        [
                            new(1, "ASP.NET Core Razor Pages", "Beginner", 45),
                            new(2, "EF Core 10 Query Tuning", "Intermediate", 60)
                        ];
                    }
                }
                ```

                ```html
                @* Pages/Shared/_CourseCard.cshtml *@
                @model CourseCardVm
                <article class="card shadow-sm h-100">
                    <div class="card-body">
                        <h3 class="h6 mb-1">@Model.Title</h3>
                        <p class="text-muted small mb-0">@Model.Level - @Model.DurationMinutes min</p>
                    </div>
                </article>

                @* Usage inside Catalog.cshtml *@
                @foreach (var course in Model.Courses)
                {
                    <partial name="_CourseCard" model="course" />
                }
                ```

                > **Mẹo thực chiến:** Giữ Partial View hoàn toàn "thuần hiển thị" (không inject `DbContext` hay gọi HTTP API bên trong `.cshtml`). Nếu một widget lặp lại trên nhiều trang và cần tự truy vấn dữ liệu (như menu danh mục hay giỏ hàng mini), hãy nâng cấp nó lên **ViewComponent** thay vì ép Partial View gánh logic backend.
                """,
            ContentMarkdownEn: """
                ## What Is a Partial View and When Should You Use One?

                A **Partial View** (a `.cshtml` template usually prefixed with an underscore, such as `_CourseCard.cshtml`) extracts repeated markup — course cards, confirmation dialogs, or status banners — into a single reusable file so your UI stays DRY. In modern ASP.NET Core, always prefer the `<partial name="_CourseCard" model="item" />` Tag Helper. Unlike the legacy synchronous `@Html.Partial()`, `<partial>` renders asynchronously under the hood, preventing thread-pool starvation and subtle deadlocks.

                ## Explicit View-Model Scoping

                Teams often hurt maintainability by binding partials directly to large EF Core entities or reading magic keys from `ViewData`. Renaming a key on one parent page can silently break every partial that depends on it. Define a small, immutable `record` view model containing strictly the fields the snippet renders, and pass it explicitly via `model` (or `for`, which preserves model-expression metadata for forms). When you must supply display flags like `ShowBadge`, instantiate a scoped `ViewDataDictionary` rather than mutating the parent page's dictionary.

                ```csharp
                using Microsoft.AspNetCore.Mvc.RazorPages;

                public sealed record CourseCardVm(
                    int Id,
                    string Title,
                    string Level,
                    int DurationMinutes);

                public sealed class CatalogModel : PageModel
                {
                    public IReadOnlyList<CourseCardVm> Courses { get; private set; } = [];

                    public void OnGet()
                    {
                        // Project only the fields required by the partial view
                        Courses =
                        [
                            new(1, "ASP.NET Core Razor Pages", "Beginner", 45),
                            new(2, "EF Core 10 Query Tuning", "Intermediate", 60)
                        ];
                    }
                }
                ```

                ```html
                @* Pages/Shared/_CourseCard.cshtml *@
                @model CourseCardVm
                <article class="card shadow-sm h-100">
                    <div class="card-body">
                        <h3 class="h6 mb-1">@Model.Title</h3>
                        <p class="text-muted small mb-0">@Model.Level - @Model.DurationMinutes min</p>
                    </div>
                </article>

                @* Usage inside Catalog.cshtml *@
                @foreach (var course in Model.Courses)
                {
                    <partial name="_CourseCard" model="course" />
                }
                ```

                > **Practical tip:** Keep Partial Views strictly presentational — never inject `DbContext` or trigger database calls inside a partial template. The moment a shared widget needs to fetch its own data across multiple pages (such as a navigation menu or mini-cart), promote it to a **ViewComponent** to decouple it from every parent `PageModel`.
                """
        ),

        // 17. ViewComponent
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-viewcomponent",
            OrderIndex: 17,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "Đóng gói logic giao diện độc lập với ViewComponent",
            TitleEn: "Self-Contained UI Modules with ViewComponents",
            SummaryVi: "Xây dựng ViewComponent bất đồng bộ kết hợp Dependency Injection để tự truy vấn dữ liệu và nhúng gọn gàng bằng Tag Helper <vc:...>.",
            SummaryEn: "Build async ViewComponents with Dependency Injection to fetch their own data and invoke them cleanly using the <vc:...> Tag Helper syntax.",
            ContentMarkdownVi: """
                ## Vì sao cần ViewComponent thay vì Partial View?

                Partial View chỉ phù hợp khi trang cha đã có sẵn dữ liệu. Với những thành phần xuất hiện trong `_Layout.cshtml` — như thanh menu danh mục, thông báo chưa đọc hoặc giỏ hàng mini — việc ép mọi `PageModel` phải nạp lại cùng một dữ liệu sẽ gây lặp mã và dễ bỏ sót. **ViewComponent** giải quyết triệt để vấn đề này: nó gồm một lớp C# nhỏ có thể inject dịch vụ qua DI và một tệp view `.cshtml` tách biệt. Khác với Controller, ViewComponent không tham gia routing, không thực hiện model binding từ HTTP request và không tự xử lý POST form.

                ## Cấu trúc lớp và cách gọi `<vc:...>`

                Một ViewComponent hợp lệ kế thừa `ViewComponent` (hoặc gắn `[ViewComponent]`), tận dụng **primary constructor** của C# 14 để nhận service, và cài đặt phương thức `InvokeAsync(...)` trả về `Task<IViewComponentResult>`. Lưu ý rằng ASP.NET Core không tự truyền `CancellationToken` vào tham số `InvokeAsync`, vì vậy hãy lấy token từ `HttpContext.RequestAborted`. View mặc định được đặt tại `Pages/Components/{Tên}/Default.cshtml` (hoặc `Views/Shared/Components/{Tên}/Default.cshtml`). Sau khi đăng ký `@addTagHelper *, TênAssembly` trong `_ViewImports.cshtml`, bạn có thể gọi trực tiếp bằng cú pháp kebab-case `<vc:category-menu max-items="6" />`.

                ```csharp
                using Microsoft.AspNetCore.Mvc;

                public sealed record CategoryNavItem(string Name, string Slug);

                public interface ICategoryCatalog
                {
                    Task<IReadOnlyList<CategoryNavItem>> GetTopAsync(int take, CancellationToken ct);
                }

                public sealed class CategoryMenuViewComponent(ICategoryCatalog catalog) : ViewComponent
                {
                    public async Task<IViewComponentResult> InvokeAsync(int maxItems = 6)
                    {
                        var clamped = Math.Clamp(maxItems, 1, 20);
                        // Use HttpContext.RequestAborted since InvokeAsync has no ambient CancellationToken parameter
                        var items = await catalog.GetTopAsync(clamped, HttpContext.RequestAborted);
                        return View(items);
                    }
                }
                ```

                ```html
                @* Pages/_ViewImports.cshtml *@
                @addTagHelper *, MyWebApp

                @* Invoke inside _Layout.cshtml *@
                <vc:category-menu max-items="6" />
                ```

                > **Mẹo thực chiến:** Tránh truy vấn thẳng `AppDbContext` nếu widget có thể dùng cache; hãy inject một service như `ICategoryCatalog` (kèm `IMemoryCache` hoặc `HybridCache` của .NET 10) để các trang công khai không phải chạy lại cùng một câu `SELECT` trên mọi request.
                """,
            ContentMarkdownEn: """
                ## Why Choose ViewComponent Over a Partial View?

                Partial Views shine when the parent page already holds the data. However, layout-wide widgets — category menus, unread notification badges, or shopping-cart counters — appear on dozens of pages, and asking every `PageModel` to populate them causes duplication and bugs. A **ViewComponent** acts like a self-contained mini-controller with its own C# class, Dependency Injection support, and isolated `.cshtml` template. Unlike a full controller, it does not participate in HTTP routing, request model binding, or antiforgery filters.

                ## Writing the Class and Invoking `<vc:...>`

                Inherit from `ViewComponent` (or decorate with `[ViewComponent]`), use a C# 14 primary constructor to inject dependencies, and implement `InvokeAsync(...)` returning `Task<IViewComponentResult>`. Because ASP.NET Core does not automatically inject a `CancellationToken` parameter into `InvokeAsync`, read `HttpContext.RequestAborted` directly when forwarding cancellation to async queries. Place the default template under `Pages/Components/{Name}/Default.cshtml` (or `Views/Shared/Components/{Name}/Default.cshtml`). Once `@addTagHelper *, YourAssemblyName` is declared in `_ViewImports.cshtml`, you can invoke the component with clean kebab-case markup: `<vc:category-menu max-items="6" />`.

                ```csharp
                using Microsoft.AspNetCore.Mvc;

                public sealed record CategoryNavItem(string Name, string Slug);

                public interface ICategoryCatalog
                {
                    Task<IReadOnlyList<CategoryNavItem>> GetTopAsync(int take, CancellationToken ct);
                }

                public sealed class CategoryMenuViewComponent(ICategoryCatalog catalog) : ViewComponent
                {
                    public async Task<IViewComponentResult> InvokeAsync(int maxItems = 6)
                    {
                        var clamped = Math.Clamp(maxItems, 1, 20);
                        // Use HttpContext.RequestAborted since InvokeAsync has no ambient CancellationToken parameter
                        var items = await catalog.GetTopAsync(clamped, HttpContext.RequestAborted);
                        return View(items);
                    }
                }
                ```

                ```html
                @* Pages/_ViewImports.cshtml *@
                @addTagHelper *, MyWebApp

                @* Invoke inside _Layout.cshtml *@
                <vc:category-menu max-items="6" />
                ```

                > **Practical tip:** Prefer injecting a focused service like `ICategoryCatalog` backed by .NET 10 `HybridCache` or `IMemoryCache` rather than hitting `AppDbContext` directly inside a layout component. That prevents every single page request from executing an identical sidebar query.
                """
        ),

        // 18. Custom TagHelper
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-taghelper-custom",
            OrderIndex: 18,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "Tag Helpers tích hợp và Tự viết Custom Tag Helper",
            TitleEn: "Built-in Tag Helpers and Authoring Custom Tag Helpers",
            SummaryVi: "Tận dụng Tag Helpers tích hợp thân thiện với HTML và tự xây dựng Custom Tag Helper để tự động chèn nonce cho Content Security Policy (CSP).",
            SummaryEn: "Leverage HTML-first built-in Tag Helpers and author a custom TagHelper to automatically inject Content Security Policy (CSP) nonces into script tags.",
            ContentMarkdownVi: """
                ## Tag Helpers tích hợp: Giữ Razor thuần HTML

                **Tag Helper** cho phép mã C# phía server biến đổi trực tiếp các phần tử HTML quen thuộc ngay khi Razor render. Những Tag Helper tích hợp như `asp-page`, `asp-route-id`, `asp-for`, `asp-validation-for` hay `asp-append-version` giúp bạn không phải viết chuỗi `@Html.ActionLink` khó đọc, đồng thời giữ nguyên tô màu cú pháp, autocomplete CSS và kiểm tra kiểu tĩnh ở thời điểm biên dịch.

                ## Tự viết Custom Tag Helper chèn CSP Nonce

                Khi dự án áp dụng **Content Security Policy (CSP)** nghiêm ngặt để chặn XSS, mọi thẻ `<script>` nội tuyến đều cần thuộc tính `nonce="..."` khớp với header phản hồi. Thay vì gõ thủ công `@Context.Items["CspNonce"]` khắp nơi, hãy viết một `CspNonceTagHelper` kế thừa `TagHelper`. Sử dụng `[HtmlTargetElement("script", Attributes = "asp-add-nonce")]` để giới hạn đúng thẻ cần xử lý, inject `ViewContext` với `[ViewContext]` và `[HtmlAttributeNotBound]`, rồi ghi thuộc tính `nonce` vào `output.Attributes` đồng thời xóa cờ `asp-add-nonce` để HTML đầu ra sạch sẽ. Nhớ dùng `ProcessAsync` nếu bên trong có thao tác bất đồng bộ, và đăng ký `@addTagHelper *, TênAssembly` trong `_ViewImports.cshtml`.

                ```csharp
                using Microsoft.AspNetCore.Mvc.Rendering;
                using Microsoft.AspNetCore.Mvc.ViewFeatures;
                using Microsoft.AspNetCore.Razor.TagHelpers;

                [HtmlTargetElement("script", Attributes = "asp-add-nonce")]
                [HtmlTargetElement("style", Attributes = "asp-add-nonce")]
                public sealed class CspNonceTagHelper : TagHelper
                {
                    public const string NonceItemKey = "CspNonce";

                    [ViewContext]
                    [HtmlAttributeNotBound]
                    public ViewContext ViewContext { get; set; } = default!;

                    public override void Process(TagHelperContext context, TagHelperOutput output)
                    {
                        // Always strip the server-only trigger attribute from rendered HTML
                        output.Attributes.RemoveAll("asp-add-nonce");

                        if (ViewContext.HttpContext.Items.TryGetValue(NonceItemKey, out var value)
                            && value is string nonce
                            && !string.IsNullOrWhiteSpace(nonce))
                        {
                            output.Attributes.SetAttribute("nonce", nonce);
                        }
                    }
                }
                ```

                ```html
                @* Rendered output becomes <script nonce="...">. *@
                <script asp-add-nonce>
                    console.info("CSP-compliant inline bootstrap");
                </script>
                ```

                > **Mẹo thực chiến:** Luôn đặt `Attributes = "..."` cụ thể trên `[HtmlTargetElement]` thay vì áp dụng đại trà cho mọi thẻ `<div>` hay `<script>`. Razor sẽ bỏ qua các phần tử không khớp, giảm chi phí runtime và tránh vô tình sửa nhầm markup của thư viện bên thứ ba.
                """,
            ContentMarkdownEn: """
                ## Built-in Tag Helpers: HTML-First Razor

                **Tag Helpers** let server-side C# code participate in creating and modifying standard HTML elements during Razor rendering. Built-in attributes such as `asp-page`, `asp-route-id`, `asp-for`, `asp-validation-for`, and `asp-append-version` replace clunky C# helper calls while keeping markup readable, CSS tooling happy, and model bindings strongly typed at compile time.

                ## Authoring a Custom CSP Nonce TagHelper

                Strict **Content Security Policy (CSP)** headers block inline scripts unless every tag carries a matching per-request `nonce`. Instead of repeating `@Context.Items["CspNonce"]` across every view, author a custom `CspNonceTagHelper`. Decorate the class with `[HtmlTargetElement("script", Attributes = "asp-add-nonce")]` so Razor invokes it only on opted-in elements. Bind `ViewContext` using `[ViewContext]` plus `[HtmlAttributeNotBound]`, read the nonce generated by your middleware, attach it via `output.Attributes.SetAttribute`, and strip `asp-add-nonce` so no internal directive leaks into the browser DOM. Register the assembly once in `_ViewImports.cshtml` with `@addTagHelper *, YourAssemblyName`.

                ```csharp
                using Microsoft.AspNetCore.Mvc.Rendering;
                using Microsoft.AspNetCore.Mvc.ViewFeatures;
                using Microsoft.AspNetCore.Razor.TagHelpers;

                [HtmlTargetElement("script", Attributes = "asp-add-nonce")]
                [HtmlTargetElement("style", Attributes = "asp-add-nonce")]
                public sealed class CspNonceTagHelper : TagHelper
                {
                    public const string NonceItemKey = "CspNonce";

                    [ViewContext]
                    [HtmlAttributeNotBound]
                    public ViewContext ViewContext { get; set; } = default!;

                    public override void Process(TagHelperContext context, TagHelperOutput output)
                    {
                        // Always strip the server-only trigger attribute from rendered HTML
                        output.Attributes.RemoveAll("asp-add-nonce");

                        if (ViewContext.HttpContext.Items.TryGetValue(NonceItemKey, out var value)
                            && value is string nonce
                            && !string.IsNullOrWhiteSpace(nonce))
                        {
                            output.Attributes.SetAttribute("nonce", nonce);
                        }
                    }
                }
                ```

                ```html
                @* Rendered output becomes <script nonce="...">. *@
                <script asp-add-nonce>
                    console.info("CSP-compliant inline bootstrap");
                </script>
                ```

                > **Practical tip:** Always narrow `[HtmlTargetElement]` with an explicit `Attributes` filter rather than targeting every `<script>` or `<div>` globally. Razor skips unmatched elements quickly, keeping rendering fast and preventing unintended mutation of third-party markup.
                """
        ),

        // 19. HtmlHelper
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-lop-htmlhelper",
            OrderIndex: 19,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 7,
            TitleVi: "Sử dụng HtmlHelper và so sánh với Tag Helper hiện đại",
            TitleEn: "HtmlHelper APIs vs Modern Tag Helpers",
            SummaryVi: "Hiểu các phương thức HtmlHelper truyền thống, cách tạo extension method an toàn với IHtmlContent và TagBuilder, và lý do nên ưu tiên Tag Helper.",
            SummaryEn: "Understand classic HtmlHelper APIs, write XSS-safe extensions with IHtmlContent and TagBuilder, and know when Tag Helpers are the better choice.",
            ContentMarkdownVi: """
                ## HtmlHelper truyền thống trong các dự án .NET

                Trước khi Tag Helper ra đời, **HtmlHelper** (`IHtmlHelper`) là cách chính để sinh phần tử form và liên kết từ biểu thức strongly-typed: `@Html.LabelFor(m => m.Email)`, `@Html.TextBoxFor(m => m.Email)`, `@Html.DropDownListFor(...)` hay `@Html.ValidationMessageFor(...)`. Hiện nay bạn vẫn thường gặp chúng khi bảo trì các ứng dụng ASP.NET MVC cũ được nâng cấp lên .NET 10, hoặc khi cần gọi nhanh các API chưa có Tag Helper tương ứng (như `@Html.DisplayNameFor` cho tiêu đề cột bảng).

                ## `IHtmlContent`, mã hóa an toàn và phòng XSS

                Mọi phương thức helper trả về **`IHtmlContent`** (thay vì `string`) sẽ được Razor ghi thẳng ra luồng phản hồi mà không escape thêm lần nữa — vì vậy bản thân helper phải tự mã hóa mọi dữ liệu không tin cậy. **Không bao giờ** nối chuỗi HTML từ dữ liệu người dùng rồi bọc bằng `Html.Raw(...)`, vì đó là nguồn gây lỗi XSS trực tiếp. Cách chuẩn mực là dùng `TagBuilder`: `InnerHtml.Append(...)` và `Attributes.Add(...)` tự động HTML-encode giá trị đầu vào. So với Tag Helper, `HtmlHelper` khó kết hợp CSS class linh hoạt hơn (phải dùng anonymous object `new { @class = "..." }`), nên với giao diện mới hãy ưu tiên Tag Helper.

                ```csharp
                using Microsoft.AspNetCore.Html;
                using Microsoft.AspNetCore.Mvc.Rendering;

                public static class StatusBadgeHtmlExtensions
                {
                    public static IHtmlContent StatusBadge(this IHtmlHelper html, string label, bool isPublished)
                    {
                        var tag = new TagBuilder("span");
                        tag.AddCssClass("badge");
                        tag.AddCssClass(isPublished ? "text-bg-success" : "text-bg-secondary");

                        // Append automatically HTML-encodes untrusted text to prevent XSS
                        tag.InnerHtml.Append(label);
                        return tag;
                    }
                }
                ```

                ```html
                @* Classic HtmlHelper vs modern Tag Helper *@
                @Html.TextBoxFor(m => m.Title, new { @class = "form-control" })
                <input asp-for="Title" class="form-control" />

                @* Safe custom IHtmlContent usage *@
                @Html.StatusBadge(Model.StatusText, Model.IsPublished)
                ```

                > **Mẹo thực chiến:** Nếu bạn buộc phải hiển thị HTML do người dùng nhập (ví dụ trình soạn thảo rich text), hãy làm sạch nó ở server bằng thư viện chuyên dụng theo allowlist (như HtmlSanitizer) trước khi lưu hoặc truyền qua `Html.Raw`.
                """,
            ContentMarkdownEn: """
                ## Classic HtmlHelper in .NET Applications

                Before Tag Helpers arrived, **`IHtmlHelper`** was the standard API for generating strongly-typed form controls and links: `@Html.LabelFor(m => m.Email)`, `@Html.TextBoxFor(...)`, `@Html.DropDownListFor(...)`, and `@Html.ValidationMessageFor(...)`. You will still encounter these methods daily when maintaining upgraded MVC codebases, and a few utilities — notably `@Html.DisplayNameFor` for table headers — remain genuinely handy in Razor Pages.

                ## `IHtmlContent`, Encoding, and Tag Helpers

                Razor writes any **`IHtmlContent`** return value directly to the output stream without double-escaping it, so custom helpers are responsible for encoding untrusted input safely. Never concatenate raw HTML strings with user data and wrap them in `Html.Raw(...)`, as that creates an immediate Cross-Site Scripting (XSS) flaw. Instead, assemble markup using `TagBuilder`: methods like `InnerHtml.Append(...)` and `Attributes.Add(...)` HTML-encode values automatically. For new forms and navigation links, prefer **Tag Helpers** over `HtmlHelper` because they avoid awkward anonymous attribute objects (`new { @class = "..." }`), integrate cleanly with CSS tooling, and read like standard HTML.

                ```csharp
                using Microsoft.AspNetCore.Html;
                using Microsoft.AspNetCore.Mvc.Rendering;

                public static class StatusBadgeHtmlExtensions
                {
                    public static IHtmlContent StatusBadge(this IHtmlHelper html, string label, bool isPublished)
                    {
                        var tag = new TagBuilder("span");
                        tag.AddCssClass("badge");
                        tag.AddCssClass(isPublished ? "text-bg-success" : "text-bg-secondary");

                        // Append automatically HTML-encodes untrusted text to prevent XSS
                        tag.InnerHtml.Append(label);
                        return tag;
                    }
                }
                ```

                ```html
                @* Classic HtmlHelper vs modern Tag Helper *@
                @Html.TextBoxFor(m => m.Title, new { @class = "form-control" })
                <input asp-for="Title" class="form-control" />

                @* Safe custom IHtmlContent usage *@
                @Html.StatusBadge(Model.StatusText, Model.IsPublished)
                ```

                > **Practical tip:** When rendering genuinely formatted user input (such as rich-text editor output), sanitize it server-side with a strict allowlist HTML sanitizer before ever passing it to `Html.Raw`.
                """
        ),

        // 20. PageModel OnGet / OnPost
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-pagemodel-onget-onpost",
            OrderIndex: 20,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "PageModel Code-Behind và các Handler OnGet, OnPost",
            TitleEn: "PageModel Architecture and OnGet/OnPost Handlers",
            SummaryVi: "Tổ chức logic trang bằng PageModel, sử dụng OnGetAsync/OnPostAsync, Named Handlers (asp-page-handler) và mẫu Post-Redirect-Get chống gửi lặp.",
            SummaryEn: "Structure Razor Pages logic with PageModel, implement OnGetAsync/OnPostAsync and Named Handlers (asp-page-handler), and apply the PRG pattern.",
            ContentMarkdownVi: """
                ## Kiến trúc Code-Behind và quy ước đặt tên Handler

                Trong Razor Pages, mỗi trang gồm tệp giao diện `.cshtml` và lớp code-behind `.cshtml.cs` kế thừa **`PageModel`**. Cách gom nhóm này tăng độ kết dính (cohesion): thay vì chia logic vào ba thư mục `Controllers`/`Views`/`ViewModels`, mọi thao tác của một màn hình nằm cạnh nhau. ASP.NET Core tự động định tuyến HTTP verb theo quy ước: `GET` gọi `OnGet` / `OnGetAsync`, `POST` gọi `OnPost` / `OnPostAsync`. Với các handler có thể trả về mã 404 hoặc redirect, hãy dùng kiểu trả về `Task<IActionResult>` thay vì `Task`.

                ## Named Handlers và mẫu Post-Redirect-Get (PRG)

                Một trang chi tiết thường cần nhiều nút hành động (như Xuất bản hoặc Lưu trữ). Hãy tạo **Named Handler** theo mẫu `OnPost{Tên}Async` và gắn `asp-page-handler="{Tên}"` trên nút `<button>` hoặc `<form>`. URL sẽ tự động kèm `?handler=Publish` và ASP.NET Core vẫn bật sẵn kiểm tra anti-forgery token cho mọi request `POST`. Cuối cùng, sau khi thay đổi dữ liệu thành công, đừng trả về `Page()` vì người dùng nhấn F5 sẽ gửi lại biểu mẫu; hãy áp dụng mẫu **Post-Redirect-Get (PRG)** bằng `RedirectToPage(...)` kết hợp thuộc tính `[TempData]` để hiển thị thông báo flash đúng một lần.

                ```csharp
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                public interface IArticleWorkflow
                {
                    Task<string?> GetTitleAsync(int id, CancellationToken ct);
                    Task SetPublishedAsync(int id, bool published, CancellationToken ct);
                }

                public sealed class ArticleDetailsModel(IArticleWorkflow workflow) : PageModel
                {
                    public string Title { get; private set; } = string.Empty;

                    [TempData]
                    public string? StatusMessage { get; set; }

                    public async Task<IActionResult> OnGetAsync(int id, CancellationToken ct)
                    {
                        var title = await workflow.GetTitleAsync(id, ct);
                        if (title is null) return NotFound();
                        Title = title;
                        return Page();
                    }

                    public async Task<IActionResult> OnPostPublishAsync(int id, CancellationToken ct)
                    {
                        await workflow.SetPublishedAsync(id, published: true, ct);
                        StatusMessage = "Article published.";
                        // Post-Redirect-Get prevents duplicate POST submissions on browser refresh
                        return RedirectToPage(new { id });
                    }

                    public async Task<IActionResult> OnPostArchiveAsync(int id, CancellationToken ct)
                    {
                        await workflow.SetPublishedAsync(id, published: false, ct);
                        StatusMessage = "Article moved to archive.";
                        return RedirectToPage(new { id });
                    }
                }
                ```

                > **Mẹo thực chiến:** Nếu một `PageModel` cần gọi nhiều hơn 3–4 handler hoặc phình quá 200 dòng, hãy tách quy tắc nghiệp vụ xuống application service và giữ `PageModel` chỉ làm nhiệm vụ điều phối HTTP, kiểm tra model và chọn kết quả trả về.
                """,
            ContentMarkdownEn: """
                ## Code-Behind Cohesion and Handler Conventions

                Every Razor Page pairs a `.cshtml` template with a `.cshtml.cs` class inheriting from **`PageModel`**. Keeping markup and behavior side by side raises cohesion compared with spreading a single screen across separate `Controllers` and `Views` trees. ASP.NET Core dispatches HTTP verbs by convention: `GET` executes `OnGet` or `OnGetAsync`, and `POST` executes `OnPost` or `OnPostAsync`. Return `Task<IActionResult>` whenever a handler may branch to `NotFound()`, `RedirectToPage()`, or `Page()`.

                ## Named Handlers and Post-Redirect-Get (PRG)

                Real-world pages often expose multiple actions, such as Publish and Archive buttons on an article editor. Declare **Named Handlers** using the pattern `OnPost{Name}Async` and trigger them from markup with `asp-page-handler="{Name}"` (which appends `?handler=Publish`). Razor Pages automatically validates antiforgery tokens on every `POST` handler, including named ones. After mutating state, never return `Page()` directly — refreshing the browser would re-submit the form. Apply the **Post-Redirect-Get (PRG)** pattern by returning `RedirectToPage(...)`, using a `[TempData]` property for one-time flash messages that survive the redirect.

                ```csharp
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                public interface IArticleWorkflow
                {
                    Task<string?> GetTitleAsync(int id, CancellationToken ct);
                    Task SetPublishedAsync(int id, bool published, CancellationToken ct);
                }

                public sealed class ArticleDetailsModel(IArticleWorkflow workflow) : PageModel
                {
                    public string Title { get; private set; } = string.Empty;

                    [TempData]
                    public string? StatusMessage { get; set; }

                    public async Task<IActionResult> OnGetAsync(int id, CancellationToken ct)
                    {
                        var title = await workflow.GetTitleAsync(id, ct);
                        if (title is null) return NotFound();
                        Title = title;
                        return Page();
                    }

                    public async Task<IActionResult> OnPostPublishAsync(int id, CancellationToken ct)
                    {
                        await workflow.SetPublishedAsync(id, published: true, ct);
                        StatusMessage = "Article published.";
                        // Post-Redirect-Get prevents duplicate POST submissions on browser refresh
                        return RedirectToPage(new { id });
                    }

                    public async Task<IActionResult> OnPostArchiveAsync(int id, CancellationToken ct)
                    {
                        await workflow.SetPublishedAsync(id, published: false, ct);
                        StatusMessage = "Article moved to archive.";
                        return RedirectToPage(new { id });
                    }
                }
                ```

                > **Practical tip:** Keep `PageModel` handlers thin — focused on HTTP concerns, validation, and selecting a result. If a single page accumulates more than a handful of handlers, push domain logic into dedicated services so it stays easy to unit test.
                """
        ),

        // 21. Model Binding
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-model-binding-tu-dong",
            OrderIndex: 21,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "Cơ chế Model Binding tự động và chống Over-Posting",
            TitleEn: "Automated Model Binding and Preventing Over-Posting",
            SummaryVi: "Nắm rõ thứ tự nguồn dữ liệu Form/Route/Query, cách dùng [BindProperty], [FromHeader] và ngăn chặn lỗ hổng over-posting bằng DTO riêng biệt.",
            SummaryEn: "Master Form/Route/Query value-provider precedence, [BindProperty] and [FromHeader], and eliminate over-posting vulnerabilities with dedicated DTOs.",
            ContentMarkdownVi: """
                ## Thứ tự nguồn dữ liệu và `[BindProperty]`

                **Model Binding** chuyển đổi dữ liệu thô từ HTTP request thành các đối tượng C# có kiểu rõ ràng mà không cần đọc thủ công `Request.Form["..."]`. Theo mặc định, ASP.NET Core duyệt các value provider theo thứ tự ưu tiên: **Form values → Route values → Query string**. Với Razor Pages, gắn **`[BindProperty]`** lên thuộc tính công khai để bind trên các request `POST` (hoặc đặt `SupportsGet = true` cho tham số lọc trên `GET`). Nếu cần lấy dữ liệu từ HTTP header hoặc ép rõ nguồn để tránh nhập nhằng, hãy sử dụng `[FromHeader]`, `[FromRoute]` hoặc `[FromQuery]`.

                ## Phòng chống tấn công Over-Posting (Mass Assignment)

                Lỗ hổng **over-posting** xảy ra khi bạn gắn `[BindProperty]` trực tiếp lên một entity EF Core như `User` hoặc `Order`. Dù trên biểu mẫu HTML không hiển thị ô nhập `IsAdmin` hay `Balance`, kẻ tấn công vẫn có thể tự thêm trường `IsAdmin=true` vào body POST bằng `curl` hoặc DevTools, và Model Binder sẽ vui vẻ ghi thẳng vào entity. Cách phòng thủ đáng tin cậy nhất là luôn tạo một **input DTO riêng** chỉ chứa đúng các thuộc tính người dùng được phép chỉnh sửa, rồi ánh xạ tường minh sang entity đã nạp từ cơ sở dữ liệu.

                ```csharp
                using System.ComponentModel.DataAnnotations;
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                public sealed class UpdateProfileInput
                {
                    [Required, StringLength(80)]
                    public string DisplayName { get; set; } = string.Empty;

                    [StringLength(300)]
                    public string? Bio { get; set; }
                }

                public sealed class ProfileEditModel : PageModel
                {
                    // Bind only an allowlisted DTO — never bind an EF Core entity directly
                    [BindProperty]
                    public UpdateProfileInput Input { get; set; } = new();

                    [BindProperty(SupportsGet = true)]
                    public string Tab { get; set; } = "general";

                    public void OnGet([FromQuery] string? notice) => _ = notice;

                    public IActionResult OnPost(
                        [FromRoute] int id,
                        [FromHeader(Name = "X-Correlation-Id")] string? correlationId)
                    {
                        if (!ModelState.IsValid) return Page();

                        // Copy only Input.DisplayName and Input.Bio onto the tracked entity
                        _ = (id, correlationId);
                        return RedirectToPage(new { tab = Tab });
                    }
                }
                ```

                > **Mẹo thực chiến:** Hạn chế dùng `SupportsGet = true` cho dữ liệu nhạy cảm như mật khẩu hoặc token, vì query string luôn bị ghi lại trong log proxy, lịch sử trình duyệt và header `Referer`.
                """,
            ContentMarkdownEn: """
                ## Value-Provider Precedence and `[BindProperty]`

                **Model Binding** maps inbound HTTP data onto strongly-typed C# properties and handler parameters without manual `Request.Form` parsing. By default, ASP.NET Core evaluates value providers in this order: **Form values → Route values → Query string**. In Razor Pages, decorate a public property with **`[BindProperty]`** to opt into binding on `POST` requests; add `SupportsGet = true` only for safe query filters such as search terms or active tabs. To eliminate ambiguity or read request headers, apply explicit attributes like `[FromRoute]`, `[FromQuery]`, or `[FromHeader]`.

                ## Preventing Over-Posting (Mass Assignment)

                **Over-posting** occurs when developers put `[BindProperty]` directly on an EF Core entity such as `User` or `Order`. Even if your Razor form omits an `IsAdmin` or `UnitPrice` input, an attacker can append `IsAdmin=true` using `curl` or browser DevTools, and Model Binding dutifully populates it. Relying on `[BindNever]` is brittle because future columns become writable by accident. Always bind to a dedicated **input DTO** exposing strictly the fields a user is allowed to edit, then copy those validated values onto the entity loaded from the database.

                ```csharp
                using System.ComponentModel.DataAnnotations;
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                public sealed class UpdateProfileInput
                {
                    [Required, StringLength(80)]
                    public string DisplayName { get; set; } = string.Empty;

                    [StringLength(300)]
                    public string? Bio { get; set; }
                }

                public sealed class ProfileEditModel : PageModel
                {
                    // Bind only an allowlisted DTO — never bind an EF Core entity directly
                    [BindProperty]
                    public UpdateProfileInput Input { get; set; } = new();

                    [BindProperty(SupportsGet = true)]
                    public string Tab { get; set; } = "general";

                    public void OnGet([FromQuery] string? notice) => _ = notice;

                    public IActionResult OnPost(
                        [FromRoute] int id,
                        [FromHeader(Name = "X-Correlation-Id")] string? correlationId)
                    {
                        if (!ModelState.IsValid) return Page();

                        // Copy only Input.DisplayName and Input.Bio onto the tracked entity
                        _ = (id, correlationId);
                        return RedirectToPage(new { tab = Tab });
                    }
                }
                ```

                > **Practical tip:** Never enable `SupportsGet = true` on sensitive fields such as secrets or reset tokens — query strings routinely leak into reverse-proxy logs, browser history, and `Referer` headers.
                """
        ),

        // 22. HTML Form and Validation
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-html-form-va-validation",
            OrderIndex: 22,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 9,
            TitleVi: "HTML Form, Data Annotations và ModelState Validation",
            TitleEn: "HTML Forms, Data Annotations, and ModelState Validation",
            SummaryVi: "Kiểm tra tính hợp lệ hai lớp với Data Annotations, IValidatableObject, ModelState.IsValid phía server và jQuery Validation Unobtrusive phía client.",
            SummaryEn: "Enforce two-layer validation using Data Annotations, IValidatableObject, server-side ModelState.IsValid checks, and unobtrusive client-side feedback.",
            ContentMarkdownVi: """
                ## Kết hợp Server-side và Client-side Validation

                Trong Razor Pages, **Data Annotations** (`[Required]`, `[StringLength]`, `[EmailAddress]`, `[Range]`, `[Compare]`) đóng vai trò một nguồn chân lý duy nhất cho cả hai lớp kiểm tra. Ở phía trình duyệt, Tag Helper `asp-for` tự sinh các thuộc tính `data-val-*`; khi trang nhúng `_ValidationScriptsPartial`, thư viện jQuery Validation Unobtrusive sẽ báo lỗi tức thì mà không cần tải lại trang. Tuy nhiên, validation phía client chỉ phục vụ trải nghiệm người dùng — bất kỳ ai cũng có thể tắt JavaScript hoặc gửi request trực tiếp — vì vậy **`ModelState.IsValid`** phía server luôn là tuyến phòng thủ bắt buộc.

                ## Quy tắc chéo trường với `IValidatableObject`

                Với những ràng buộc liên quan đến nhiều thuộc tính (ví dụ ngày kết thúc phải sau ngày bắt đầu, hoặc mật khẩu không được trùng email), hãy triển khai giao diện **`IValidatableObject`** ngay trên input model. Khi xử lý các lỗi phụ thuộc cơ sở dữ liệu như email đã tồn tại, gọi `ModelState.AddModelError(...)` trước khi trả về `Page()`. Trên giao diện, kết hợp `asp-validation-summary="ModelOnly"` để hiện lỗi tổng quát và `<span asp-validation-for="...">` cạnh từng ô nhập liệu.

                ```csharp
                using System.ComponentModel.DataAnnotations;
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                public sealed class RegisterInput : IValidatableObject
                {
                    [Required, EmailAddress, StringLength(120)]
                    public string Email { get; set; } = string.Empty;

                    [Required, StringLength(100, MinimumLength = 10)]
                    public string Password { get; set; } = string.Empty;

                    [Compare(nameof(Password))]
                    public string ConfirmPassword { get; set; } = string.Empty;

                    public IEnumerable<ValidationResult> Validate(ValidationContext context)
                    {
                        if (Password.Equals(Email, StringComparison.OrdinalIgnoreCase))
                        {
                            yield return new ValidationResult(
                                "Password must not match your email address.",
                                [nameof(Password)]);
                        }
                    }
                }

                public sealed class RegisterModel : PageModel
                {
                    [BindProperty]
                    public RegisterInput Input { get; set; } = new();

                    public IActionResult OnPost()
                    {
                        if (!ModelState.IsValid) return Page();

                        // Example server-only uniqueness check
                        if (Input.Email.EndsWith("@blocked.example", StringComparison.OrdinalIgnoreCase))
                        {
                            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.Email)}", "Email domain is not allowed.");
                            return Page();
                        }

                        return RedirectToPage("Confirmation");
                    }
                }
                ```

                > **Mẹo thực chiến:** Khi trả về `Page()` do lỗi validation, đừng quên nạp lại dữ liệu phụ trợ (như danh sách dropdown `SelectList`) vì HTTP là stateless — dữ liệu chỉ có trong `OnGetAsync` sẽ bị trống ở lần render lại.
                """,
            ContentMarkdownEn: """
                ## Combining Server-Side and Client-Side Validation

                In Razor Pages, **Data Annotations** (`[Required]`, `[StringLength]`, `[EmailAddress]`, `[Range]`, `[Compare]`) act as a single source of truth for both browser and server checks. On the client, the `asp-for` Tag Helper emits `data-val-*` attributes; including `_ValidationScriptsPartial` activates jQuery Validation Unobtrusive for instant feedback without a round-trip. Still, client-side validation is strictly a UX enhancement — attackers bypass JavaScript effortlessly — so checking **`ModelState.IsValid`** on the server is non-negotiable before touching the database.

                ## Cross-Field Rules with `IValidatableObject`

                When a constraint spans multiple properties (such as ensuring an end date follows a start date or preventing a password from matching an email address), implement **`IValidatableObject`** on your input DTO. For business rules that require external lookups — like duplicate-email checks — call `ModelState.AddModelError(...)` with the exact property key and return `Page()`. Pair `<div asp-validation-summary="ModelOnly">` for form-level messages with `<span asp-validation-for="...">` next to individual inputs so screen readers and users immediately see what needs fixing.

                ```csharp
                using System.ComponentModel.DataAnnotations;
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                public sealed class RegisterInput : IValidatableObject
                {
                    [Required, EmailAddress, StringLength(120)]
                    public string Email { get; set; } = string.Empty;

                    [Required, StringLength(100, MinimumLength = 10)]
                    public string Password { get; set; } = string.Empty;

                    [Compare(nameof(Password))]
                    public string ConfirmPassword { get; set; } = string.Empty;

                    public IEnumerable<ValidationResult> Validate(ValidationContext context)
                    {
                        if (Password.Equals(Email, StringComparison.OrdinalIgnoreCase))
                        {
                            yield return new ValidationResult(
                                "Password must not match your email address.",
                                [nameof(Password)]);
                        }
                    }
                }

                public sealed class RegisterModel : PageModel
                {
                    [BindProperty]
                    public RegisterInput Input { get; set; } = new();

                    public IActionResult OnPost()
                    {
                        if (!ModelState.IsValid) return Page();

                        // Example server-only uniqueness check
                        if (Input.Email.EndsWith("@blocked.example", StringComparison.OrdinalIgnoreCase))
                        {
                            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.Email)}", "Email domain is not allowed.");
                            return Page();
                        }

                        return RedirectToPage("Confirmation");
                    }
                }
                ```

                > **Practical tip:** Whenever you return `Page()` after a validation failure, repopulate supporting UI collections (such as dropdown `SelectList` items). Because HTTP is stateless, lists loaded only in `OnGetAsync` will be empty on re-render.
                """
        ),

        // 23. File Upload with IFormFile
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-upload-file-iformfile",
            OrderIndex: 23,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "Upload file an toàn với IFormFile",
            TitleEn: "Secure File Uploads with IFormFile",
            SummaryVi: "Bảo vệ endpoint upload IFormFile bằng allowlist phần mở rộng/MIME, kiểm tra magic bytes, giới hạn dung lượng và đổi tên ngẫu nhiên bằng GUID.",
            SummaryEn: "Harden IFormFile upload endpoints using extension and MIME allowlists, magic-byte checks, size limits, and GUID-randomized storage names.",
            ContentMarkdownVi: """
                ## Nguyên tắc bảo mật cốt lõi khi nhận `IFormFile`

                Để nhận tệp từ trình duyệt, biểu mẫu HTML bắt buộc khai báo `enctype="multipart/form-data"` và trang Code-Behind bind thuộc tính **`IFormFile?`**. Tuy nhiên, đây là một trong những bề mặt tấn công nguy hiểm nhất trong ứng dụng web. Tuyệt đối **không tin tưởng** `file.FileName` (dễ chứa ký tự `../` gây path traversal hoặc đuôi `.exe`/`.html`) hay `file.ContentType` (client có thể giả mạo tùy ý).

                ## Quy trình kiểm tra 4 lớp trước khi lưu

                Một endpoint upload ảnh đại diện an toàn cần tối thiểu 4 bước: (1) Giới hạn dung lượng ở cả request (`[RequestSizeLimit]`) lẫn kiểm tra `file.Length` (từ chối file rỗng); (2) Kiểm tra **allowlist** nghiêm ngặt cho phần mở rộng chuẩn hóa và MIME type; (3) Đọc vài byte đầu (**magic bytes**) để xác thực chữ ký nhị phân thực sự là PNG hoặc JPEG; (4) Sinh tên lưu trữ ngẫu nhiên bằng `Guid.NewGuid():N` và lưu **ngoài `wwwroot`** (hoặc bucket object storage), sau đó trả tệp qua controller có kiểm tra quyền cùng header `X-Content-Type-Options: nosniff`.

                ```csharp
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                [RequestSizeLimit(2 * 1024 * 1024)] // Hard 2 MB cap
                public sealed class UploadAvatarModel(IWebHostEnvironment env) : PageModel
                {
                    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ".png", ".jpg", ".jpeg"
                    };

                    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
                    {
                        "image/png", "image/jpeg"
                    };

                    [BindProperty]
                    public IFormFile? Avatar { get; set; }

                    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
                    {
                        if (Avatar is null || Avatar.Length is <= 0 or > 2 * 1024 * 1024)
                        {
                            ModelState.AddModelError(nameof(Avatar), "File must be between 1 byte and 2 MB.");
                            return Page();
                        }

                        var ext = Path.GetExtension(Avatar.FileName);
                        if (!AllowedExtensions.Contains(ext) || !AllowedContentTypes.Contains(Avatar.ContentType))
                        {
                            ModelState.AddModelError(nameof(Avatar), "Only PNG and JPEG images are allowed.");
                            return Page();
                        }

                        await using var input = Avatar.OpenReadStream();
                        var header = new byte[8];
                        var read = await input.ReadAsync(header, ct);
                        var isPng = read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
                        var isJpeg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                        if (!isPng && !isJpeg)
                        {
                            ModelState.AddModelError(nameof(Avatar), "File content signature does not match an image.");
                            return Page();
                        }

                        input.Position = 0;
                        // Store outside wwwroot with a server-generated filename
                        var uploadRoot = Path.Combine(env.ContentRootPath, "App_Data", "uploads");
                        Directory.CreateDirectory(uploadRoot);
                        var safeName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
                        await using var output = System.IO.File.Create(Path.Combine(uploadRoot, safeName));
                        await input.CopyToAsync(output, ct);

                        return RedirectToPage("Profile");
                    }
                }
                ```

                > **Mẹo thực chiến:** Trong phương thức `async`, hãy dùng `byte[] header = new byte[8];` thay vì `stackalloc` để tránh lỗi CS4012 qua biên `await`; với tệp rất lớn (hàng trăm MB), nên chuyển sang streaming `MultipartReader` hoặc pre-signed URL lên cloud storage.
                """,
            ContentMarkdownEn: """
                ## Core Security Rules for `IFormFile`

                Accepting file uploads requires `enctype="multipart/form-data"` on the `<form>` tag and an **`IFormFile?`** property on your `PageModel`. Because uploads represent a high-risk attack surface, never trust client-supplied values: `file.FileName` can contain path-traversal sequences (`../`) or dangerous extensions (`.html`, `.exe`), and `file.ContentType` is trivially spoofed.

                ## Four-Layer Validation Before Writing to Disk

                A hardened upload handler enforces four checks in sequence: (1) cap request size using `[RequestSizeLimit]` and explicitly reject empty or oversized `file.Length` values; (2) check both the normalized extension and declared MIME type against a strict **allowlist**; (3) inspect the leading **magic bytes** to verify the file header really matches PNG or JPEG; and (4) generate a random filename with `Guid.NewGuid():N`, storing the file **outside `wwwroot`** (or in object storage) and serving downloads with `X-Content-Type-Options: nosniff`. Remember to use a heap-allocated `byte[]` buffer (not `stackalloc`) across `await` boundaries.

                ```csharp
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;

                [RequestSizeLimit(2 * 1024 * 1024)] // Hard 2 MB cap
                public sealed class UploadAvatarModel(IWebHostEnvironment env) : PageModel
                {
                    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ".png", ".jpg", ".jpeg"
                    };

                    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
                    {
                        "image/png", "image/jpeg"
                    };

                    [BindProperty]
                    public IFormFile? Avatar { get; set; }

                    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
                    {
                        if (Avatar is null || Avatar.Length is <= 0 or > 2 * 1024 * 1024)
                        {
                            ModelState.AddModelError(nameof(Avatar), "File must be between 1 byte and 2 MB.");
                            return Page();
                        }

                        var ext = Path.GetExtension(Avatar.FileName);
                        if (!AllowedExtensions.Contains(ext) || !AllowedContentTypes.Contains(Avatar.ContentType))
                        {
                            ModelState.AddModelError(nameof(Avatar), "Only PNG and JPEG images are allowed.");
                            return Page();
                        }

                        await using var input = Avatar.OpenReadStream();
                        var header = new byte[8];
                        var read = await input.ReadAsync(header, ct);
                        var isPng = read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
                        var isJpeg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                        if (!isPng && !isJpeg)
                        {
                            ModelState.AddModelError(nameof(Avatar), "File content signature does not match an image.");
                            return Page();
                        }

                        input.Position = 0;
                        // Store outside wwwroot with a server-generated filename
                        var uploadRoot = Path.Combine(env.ContentRootPath, "App_Data", "uploads");
                        Directory.CreateDirectory(uploadRoot);
                        var safeName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
                        await using var output = System.IO.File.Create(Path.Combine(uploadRoot, safeName));
                        await input.CopyToAsync(output, ct);

                        return RedirectToPage("Profile");
                    }
                }
                ```

                > **Practical tip:** Never buffer huge files (hundreds of MB) with `IFormFile` in memory or temp disk inside a web request; switch to streaming multipart parsing via `MultipartReader` or issue pre-signed URLs for direct client uploads to cloud storage.
                """
        ),

        // 24. CRUD with EF Core 10
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-crud-voi-ef-core",
            OrderIndex: 24,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 11,
            TitleVi: "Xây dựng CRUD hoàn chỉnh với EF Core 10 trong Razor Pages",
            TitleEn: "Complete Async CRUD with EF Core 10 in Razor Pages",
            SummaryVi: "Triển khai đầy đủ Index, Create, Edit và Delete bất đồng bộ bằng EF Core 10 với AsNoTracking, DTO projection và xử lý xung đột concurrency.",
            SummaryEn: "Implement full async Index, Create, Edit, and Delete flows using EF Core 10 with AsNoTracking, DTO projections, and optimistic concurrency handling.",
            ContentMarkdownVi: """
                ## Tối ưu thao tác đọc với `AsNoTracking` và Projection

                Một bộ màn hình CRUD chuẩn trong Razor Pages gồm `Index`, `Details`, `Create`, `Edit` và `Delete`. Với các truy vấn chỉ đọc (`OnGetAsync` của danh sách hoặc chi tiết), hãy luôn kết hợp **`AsNoTracking()`** cùng **`.Select(...)`** để chiếu thẳng sang DTO ngay trong câu SQL. Cách này vừa loại bỏ chi phí change-tracker của EF Core 10, vừa ngăn ngừa việc vô tình rò rỉ cột nhạy cảm hoặc tải thừa quan hệ lớn. Đừng quên truyền `CancellationToken` vào mọi lệnh `ToListAsync`, `FirstOrDefaultAsync` và `SaveChangesAsync`.

                ## Cập nhật và Xóa an toàn trong thực tế

                Khi chỉnh sửa dữ liệu, tránh attach thẳng entity bind từ form vì dễ gặp lỗi over-posting và mất kiểm soát các cột không gửi lên. Thay vào đó, hãy nạp entity đang được theo dõi (`FirstOrDefaultAsync`), gán lại đúng các trường từ DTO, rồi bọc `SaveChangesAsync` trong khối bắt **`DbUpdateConcurrencyException`** nếu bảng có cột concurrency token (`rowversion`). Đối với thao tác xóa đơn giản không phụ thuộc domain event hay SaveChanges interceptor, **`ExecuteDeleteAsync`** của EF Core cho phép thực thi một lệnh `DELETE` duy nhất mà không cần nạp entity lên bộ nhớ trước.

                ```csharp
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;
                using Microsoft.EntityFrameworkCore;

                public sealed class ProductEntity
                {
                    public int Id { get; set; }
                    public string Name { get; set; } = string.Empty;
                    public decimal Price { get; set; }
                    public byte[] RowVersion { get; set; } = [];
                }

                public sealed record ProductRowDto(int Id, string Name, decimal Price);
                public sealed record ProductEditDto(string Name, decimal Price);

                public sealed class ProductsModel(AppDbContext db) : PageModel
                {
                    public IReadOnlyList<ProductRowDto> Items { get; private set; } = [];

                    [BindProperty]
                    public ProductEditDto Input { get; set; } = new(string.Empty, 0);

                    public async Task OnGetAsync(CancellationToken ct)
                    {
                        Items = await db.Set<ProductEntity>()
                            .AsNoTracking()
                            .OrderBy(p => p.Name)
                            .Select(p => new ProductRowDto(p.Id, p.Name, p.Price))
                            .ToListAsync(ct);
                    }

                    public async Task<IActionResult> OnPostEditAsync(int id, CancellationToken ct)
                    {
                        if (!ModelState.IsValid) return Page();

                        var entity = await db.Set<ProductEntity>().FirstOrDefaultAsync(p => p.Id == id, ct);
                        if (entity is null) return NotFound();

                        entity.Name = Input.Name.Trim();
                        entity.Price = Input.Price;

                        try
                        {
                            await db.SaveChangesAsync(ct);
                        }
                        catch (DbUpdateConcurrencyException)
                        {
                            ModelState.AddModelError(string.Empty, "This record was modified by another user.");
                            return Page();
                        }

                        return RedirectToPage();
                    }

                    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
                    {
                        // Single SQL DELETE round-trip when no interceptors/domain events are needed
                        await db.Set<ProductEntity>()
                            .Where(p => p.Id == id)
                            .ExecuteDeleteAsync(ct);
                        return RedirectToPage();
                    }
                }
                ```

                > **Mẹo thực chiến:** Trên màn hình `Edit`, nếu bạn dùng `ExecuteDeleteAsync` cho các bảng có audit log hoặc soft-delete interceptor, hãy nhớ rằng bulk operations bỏ qua EF Core change tracker và `SaveChanges` interceptors — khi đó hãy quay lại dùng `Remove` + `SaveChangesAsync`.
                """,
            ContentMarkdownEn: """
                ## Fast Read Paths with `AsNoTracking` and Projection

                A complete Razor Pages CRUD suite typically spans `Index`, `Details`, `Create`, `Edit`, and `Delete`. On read-only handlers (`OnGetAsync` for lists or detail screens), always pair **`AsNoTracking()`** with a **`.Select(...)`** projection straight into a lightweight DTO. EF Core 10 translates that projection directly into SQL columns, cutting change-tracker memory overhead while guaranteeing unused or sensitive columns never leave the database. Forward `CancellationToken` to every async call (`ToListAsync`, `FirstOrDefaultAsync`, `SaveChangesAsync`) so canceled browser navigations release database resources promptly.

                ## Safe Updates and Single-Round-Trip Deletes

                On edits, never attach an entity bound straight from form data — doing so risks over-posting and unintended overwrites. Instead, load the tracked entity via `FirstOrDefaultAsync`, assign only the allowlisted DTO properties, and guard `SaveChangesAsync` against **`DbUpdateConcurrencyException`** when a concurrency token (`rowversion`) is configured. For straightforward deletes that do not require change-tracker interceptors or domain events, **`ExecuteDeleteAsync`** issues a single SQL `DELETE` statement without fetching the row into memory first.

                ```csharp
                using Microsoft.AspNetCore.Mvc;
                using Microsoft.AspNetCore.Mvc.RazorPages;
                using Microsoft.EntityFrameworkCore;

                public sealed class ProductEntity
                {
                    public int Id { get; set; }
                    public string Name { get; set; } = string.Empty;
                    public decimal Price { get; set; }
                    public byte[] RowVersion { get; set; } = [];
                }

                public sealed record ProductRowDto(int Id, string Name, decimal Price);
                public sealed record ProductEditDto(string Name, decimal Price);

                public sealed class ProductsModel(AppDbContext db) : PageModel
                {
                    public IReadOnlyList<ProductRowDto> Items { get; private set; } = [];

                    [BindProperty]
                    public ProductEditDto Input { get; set; } = new(string.Empty, 0);

                    public async Task OnGetAsync(CancellationToken ct)
                    {
                        Items = await db.Set<ProductEntity>()
                            .AsNoTracking()
                            .OrderBy(p => p.Name)
                            .Select(p => new ProductRowDto(p.Id, p.Name, p.Price))
                            .ToListAsync(ct);
                    }

                    public async Task<IActionResult> OnPostEditAsync(int id, CancellationToken ct)
                    {
                        if (!ModelState.IsValid) return Page();

                        var entity = await db.Set<ProductEntity>().FirstOrDefaultAsync(p => p.Id == id, ct);
                        if (entity is null) return NotFound();

                        entity.Name = Input.Name.Trim();
                        entity.Price = Input.Price;

                        try
                        {
                            await db.SaveChangesAsync(ct);
                        }
                        catch (DbUpdateConcurrencyException)
                        {
                            ModelState.AddModelError(string.Empty, "This record was modified by another user.");
                            return Page();
                        }

                        return RedirectToPage();
                    }

                    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
                    {
                        // Single SQL DELETE round-trip when no interceptors/domain events are needed
                        await db.Set<ProductEntity>()
                            .Where(p => p.Id == id)
                            .ExecuteDeleteAsync(ct);
                        return RedirectToPage();
                    }
                }
                ```

                > **Practical tip:** Remember that `ExecuteDeleteAsync` and `ExecuteUpdateAsync` bypass the EF Core change tracker and `SaveChanges` interceptors. Stick with `Remove` + `SaveChangesAsync` whenever soft-delete filters or audit-log interceptors must run.
                """
        ),

        // 25. Pagination LINQ & Bootstrap
        new(
            CategorySlug: "aspnet-core-mvc-api",
            Slug: "aspnet-razor-phan-trang-linq-bootstrap",
            OrderIndex: 25,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "Phân trang dữ liệu LINQ (Offset vs Keyset) và Bootstrap UI",
            TitleEn: "LINQ Pagination (Offset vs Keyset) with Bootstrap UI",
            SummaryVi: "So sánh phân trang Offset (Skip/Take) và Keyset cursor với EF Core LINQ, đảm bảo thứ tự ổn định và dựng thanh phân trang Bootstrap 5 accessible.",
            SummaryEn: "Compare Offset (Skip/Take) and Keyset cursor pagination in LINQ, guarantee deterministic ordering, and render accessible Bootstrap 5 pagination controls.",
            ContentMarkdownVi: """
                ## Phân trang Offset (`Skip` / `Take`) và thứ tự tất định

                Với bảng quản trị quy mô nhỏ đến vừa, **offset pagination** rất trực quan: đếm tổng dòng bằng `CountAsync`, tính `totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)`, ép `page` vào khoảng hợp lệ `[1, totalPages]`, rồi cắt lát bằng `.Skip((page - 1) * pageSize).Take(pageSize)`. Quy tắc vàng là luôn có **thứ tự sắp xếp tất định (deterministic)** bằng tie-breaker duy nhất — ví dụ `.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id)`. Nếu thiếu `Id`, hai bản ghi cùng thời điểm có thể bị lặp hoặc biến mất khi chuyển trang.

                ## Keyset Pagination cho bảng dữ liệu lớn

                Nhược điểm của `OFFSET` là khi người dùng nhảy tới trang sâu (`OFFSET 100000`), SQL Server hay PostgreSQL vẫn phải quét và vứt bỏ 100.000 dòng trước đó. Với feed hoặc bảng hàng triệu dòng, hãy chuyển sang **keyset (cursor) pagination**: lưu cặp `(lastCreatedAt, lastId)` của dòng cuối cùng rồi lọc `WHERE` trực tiếp trên composite index `(CreatedAt DESC, Id DESC)`. Chi phí tra cứu giữ ở mức ổn định `O(log N)` bất kể độ sâu trang, dù đổi lại bạn không thể nhảy trực tiếp tới số trang bất kỳ. Trên giao diện, thanh phân trang Bootstrap 5 nên gắn `aria-label`, `aria-current="page"` và khóa nút Previous/Next bằng lớp `disabled`.

                ```csharp
                using Microsoft.EntityFrameworkCore;

                public sealed record PagedResult<T>(
                    IReadOnlyList<T> Items,
                    int PageNumber,
                    int PageSize,
                    int TotalCount)
                {
                    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
                    public bool HasPrevious => PageNumber > 1;
                    public bool HasNext => PageNumber < TotalPages;
                }

                public sealed record ArticleItem(int Id, DateTime CreatedAt, string Title);

                public static class PaginationQueries
                {
                    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
                        IQueryable<T> orderedQuery,
                        int pageNumber,
                        int pageSize,
                        CancellationToken ct)
                    {
                        pageSize = Math.Clamp(pageSize, 1, 100);
                        var total = await orderedQuery.CountAsync(ct);
                        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
                        var safePage = Math.Clamp(pageNumber, 1, totalPages);

                        var items = await orderedQuery
                            .Skip((safePage - 1) * pageSize)
                            .Take(pageSize)
                            .ToListAsync(ct);

                        return new PagedResult<T>(items, safePage, pageSize, total);
                    }

                    // Keyset (cursor) query: O(log N) with composite index on (CreatedAt DESC, Id DESC)
                    public static Task<List<ArticleItem>> GetNextKeysetPageAsync(
                        IQueryable<ArticleItem> source,
                        DateTime? lastCreatedAt,
                        int? lastId,
                        int pageSize,
                        CancellationToken ct)
                    {
                        var query = source;
                        if (lastCreatedAt.HasValue && lastId.HasValue)
                        {
                            query = query.Where(a =>
                                a.CreatedAt < lastCreatedAt.Value
                                || (a.CreatedAt == lastCreatedAt.Value && a.Id < lastId.Value));
                        }

                        return query
                            .OrderByDescending(a => a.CreatedAt)
                            .ThenByDescending(a => a.Id)
                            .Take(Math.Clamp(pageSize, 1, 100))
                            .ToListAsync(ct);
                    }
                }
                ```

                ```html
                <nav aria-label="Article pagination">
                    <ul class="pagination justify-content-center mb-0">
                        <li class="page-item @(Model.Result.HasPrevious ? "" : "disabled")">
                            <a class="page-link" asp-route-pageNumber="@(Model.Result.PageNumber - 1)">Previous</a>
                        </li>
                        <li class="page-item active" aria-current="page">
                            <span class="page-link">@Model.Result.PageNumber / @Model.Result.TotalPages</span>
                        </li>
                        <li class="page-item @(Model.Result.HasNext ? "" : "disabled")">
                            <a class="page-link" asp-route-pageNumber="@(Model.Result.PageNumber + 1)">Next</a>
                        </li>
                    </ul>
                </nav>
                ```

                > **Mẹo thực chiến:** Ở trang admin có tổng số dòng nhỏ hơn 50.000, hãy dùng offset pagination kèm giới hạn `pageSize <= 100` để tránh tấn công cạn RAM; với luồng dữ liệu vô hạn hoặc lịch sử log lớn, luôn ưu tiên keyset pagination.
                """,
            ContentMarkdownEn: """
                ## Offset Pagination (`Skip` / `Take`) and Deterministic Ordering

                For small to medium admin tables, **offset pagination** is clean and familiar: compute `CountAsync`, derive `totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)`, clamp the requested `page` into `[1, totalPages]`, and slice rows with `.Skip((page - 1) * pageSize).Take(pageSize)`. One crucial rule is **deterministic ordering** — always append a unique tie-breaker such as `.ThenByDescending(a => a.Id)` after `.OrderByDescending(a => a.CreatedAt)`. Without a unique tie-breaker, rows sharing the same timestamp can shift between queries, causing duplicates or missing items across pages.

                ## Keyset Pagination for Large Datasets

                Offset paging degrades at deep pages: `OFFSET 100000` still forces SQL Server or PostgreSQL to scan and discard 100,000 rows before returning 20. For activity feeds or multi-million-row tables, switch to **keyset (cursor) pagination**. Pass the last seen `(lastCreatedAt, lastId)` tuple into a `WHERE` filter backed by a composite index on `(CreatedAt DESC, Id DESC)`. Reads stay close to `O(log N)` regardless of depth, trading away arbitrary page-number jumps. On the UI, render Bootstrap 5 `<ul class="pagination">` with `aria-label`, `aria-current="page"`, and `disabled` states on boundary links.

                ```csharp
                using Microsoft.EntityFrameworkCore;

                public sealed record PagedResult<T>(
                    IReadOnlyList<T> Items,
                    int PageNumber,
                    int PageSize,
                    int TotalCount)
                {
                    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
                    public bool HasPrevious => PageNumber > 1;
                    public bool HasNext => PageNumber < TotalPages;
                }

                public sealed record ArticleItem(int Id, DateTime CreatedAt, string Title);

                public static class PaginationQueries
                {
                    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
                        IQueryable<T> orderedQuery,
                        int pageNumber,
                        int pageSize,
                        CancellationToken ct)
                    {
                        pageSize = Math.Clamp(pageSize, 1, 100);
                        var total = await orderedQuery.CountAsync(ct);
                        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
                        var safePage = Math.Clamp(pageNumber, 1, totalPages);

                        var items = await orderedQuery
                            .Skip((safePage - 1) * pageSize)
                            .Take(pageSize)
                            .ToListAsync(ct);

                        return new PagedResult<T>(items, safePage, pageSize, total);
                    }

                    // Keyset (cursor) query: O(log N) with composite index on (CreatedAt DESC, Id DESC)
                    public static Task<List<ArticleItem>> GetNextKeysetPageAsync(
                        IQueryable<ArticleItem> source,
                        DateTime? lastCreatedAt,
                        int? lastId,
                        int pageSize,
                        CancellationToken ct)
                    {
                        var query = source;
                        if (lastCreatedAt.HasValue && lastId.HasValue)
                        {
                            query = query.Where(a =>
                                a.CreatedAt < lastCreatedAt.Value
                                || (a.CreatedAt == lastCreatedAt.Value && a.Id < lastId.Value));
                        }

                        return query
                            .OrderByDescending(a => a.CreatedAt)
                            .ThenByDescending(a => a.Id)
                            .Take(Math.Clamp(pageSize, 1, 100))
                            .ToListAsync(ct);
                    }
                }
                ```

                ```html
                <nav aria-label="Article pagination">
                    <ul class="pagination justify-content-center mb-0">
                        <li class="page-item @(Model.Result.HasPrevious ? "" : "disabled")">
                            <a class="page-link" asp-route-pageNumber="@(Model.Result.PageNumber - 1)">Previous</a>
                        </li>
                        <li class="page-item active" aria-current="page">
                            <span class="page-link">@Model.Result.PageNumber / @Model.Result.TotalPages</span>
                        </li>
                        <li class="page-item @(Model.Result.HasNext ? "" : "disabled")">
                            <a class="page-link" asp-route-pageNumber="@(Model.Result.PageNumber + 1)">Next</a>
                        </li>
                    </ul>
                </nav>
                ```

                > **Practical tip:** Always clamp `pageSize` on the server (for example `<= 100`) regardless of query parameters so no caller can request `?pageSize=1000000` and exhaust server memory. Use offset paging for bounded admin tables and keyset paging for infinite feeds or large audit logs.
                """
        )
    ];
}
