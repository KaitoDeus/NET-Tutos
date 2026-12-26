using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

public static partial class CurriculumExpansionSeeder
{
    private static IReadOnlyList<ExpandedTutorialSpec> GetPart2() =>
    [
        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "queue-hang-doi-va-stack-ngan-xep",
            OrderIndex: 13,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 9,
            TitleVi: "Hàng đợi Queue<T> (FIFO) và Ngăn xếp Stack<T> (LIFO)",
            TitleEn: "Queues (FIFO Queue<T>) and Stacks (LIFO Stack<T>)",
            SummaryVi: "Làm chủ Queue<T> theo cơ chế FIFO và Stack<T> theo cơ chế LIFO, sử dụng TryDequeue/TryPop an toàn và hiểu cấu trúc bộ đệm vòng bên trong .NET.",
            SummaryEn: "Master FIFO Queue<T> and LIFO Stack<T>, use safe TryDequeue/TryPop APIs, and understand the circular buffer internals in .NET.",
            ContentMarkdownVi: """
                # Hàng đợi `Queue<T>` (FIFO) và Ngăn xếp `Stack<T>` (LIFO)

                Khi xử lý dữ liệu theo thứ tự đến trước hoặc hoàn tác thao tác gần nhất, `List<T>` thường kém hiệu quả vì việc xóa ở đầu danh sách tốn chi phí **O(n)** do phải dời phần tử. Trong .NET 10, `Queue<T>` và `Stack<T>` giải quyết đúng hai mô hình truy cập phổ biến nhất với độ phức tạp trung bình **O(1)**.

                ## 1. `Queue<T>` và cơ chế bộ đệm vòng (Circular Buffer)

                `Queue<T>` hoạt động theo nguyên tắc **FIFO** (*First-In, First-Out* — vào trước, ra trước), lý tưởng cho hàng đợi yêu cầu, tác vụ nền hay duyệt đồ thị theo chiều rộng (BFS).

                Bên trong, .NET lưu phần tử trong một mảng `T[]` kèm hai chỉ số `_head` và `_tail`. Khi `_tail` chạm cuối mảng mà đầu mảng vẫn còn chỗ trống, nó tự **quay vòng** về chỉ số `0` thay vì dời dữ liệu. Chỉ khi mảng đầy hoàn toàn, `Queue<T>` mới cấp phát mảng lớn hơn và sao chép lại.

                ## 2. `Stack<T>` và mô hình LIFO

                `Stack<T>` hoạt động theo nguyên tắc **LIFO** (*Last-In, First-Out* — vào sau, ra trước), phù hợp với tính năng Undo/Redo, duyệt cây theo chiều sâu (DFS) và kiểm tra dấu ngoặc hợp lệ. Dữ liệu nằm liên tục trong một mảng `T[]`, thao tác `Push` và `Pop` chỉ tăng hoặc giảm chỉ số `_size` ở đỉnh ngăn xếp.

                ## 3. Luôn ưu tiên `TryDequeue`, `TryPop` và `TryPeek`

                Gọi `Dequeue()` hoặc `Pop()` trên tập rỗng sẽ ném `InvalidOperationException`. Trong mã sản xuất, hãy dùng `TryDequeue(out var item)` và `TryPop(out var item)` để gộp bước kiểm tra rỗng và lấy phần tử thành một lệnh gọn gàng, an toàn.

                ```csharp
                var tickets = new Queue<string>(capacity: 4);
                tickets.Enqueue("Ticket #101");
                tickets.Enqueue("Ticket #102");

                while (tickets.TryDequeue(out var ticket))
                {
                    Console.WriteLine($"Processing {ticket}");
                }

                Console.WriteLine($"Balanced '{{[()]}}': {AreBracketsBalanced("{[()]}")}");
                Console.WriteLine($"Balanced '{{[(])}}': {AreBracketsBalanced("{[(])}")}");

                static bool AreBracketsBalanced(ReadOnlySpan<char> input)
                {
                    var stack = new Stack<char>();
                    foreach (var ch in input)
                    {
                        switch (ch)
                        {
                            case '(' or '[' or '{':
                                stack.Push(ch);
                                break;
                            case ')' when !stack.TryPop(out var openParen) || openParen != '(':
                            case ']' when !stack.TryPop(out var openBracket) || openBracket != '[':
                            case '}' when !stack.TryPop(out var openBrace) || openBrace != '{':
                                return false;
                        }
                    }

                    return stack.Count == 0;
                }
                ```

                > **Mẹo thực tế:** Cả `Queue<T>` và `Stack<T>` đều **không an toàn đa luồng** (*thread-safe*). Khi nhiều producer và consumer cùng chạy song song trong ASP.NET Core, hãy chuyển sang `System.Threading.Channels.Channel<T>` (hỗ trợ backpressure bất đồng bộ) hoặc `ConcurrentQueue<T>`.
                """,
            ContentMarkdownEn: """
                # Queues (`Queue<T>`) and Stacks (`Stack<T>`)

                When work must be processed in arrival order or reversed from the most recent action, `List<T>` falls short because removing from index `0` costs **O(n)** due to element shifting. In .NET 10, `Queue<T>` and `Stack<T>` model these exact access patterns with amortized **O(1)** operations.

                ## 1. `Queue<T>` and Circular Buffer Internals

                `Queue<T>` follows **FIFO** (*First-In, First-Out*), making it a natural fit for background job buffers, message pipelines, and breadth-first search (BFS).

                Under the hood, .NET stores items in a contiguous `T[]` array tracked by `_head` and `_tail` indices. When `_tail` reaches the end of the backing array while slots vacated by dequeues remain free at the front, it **wraps around** to index `0` instead of shifting elements. Allocation and resizing only occur when the buffer is genuinely full.

                ## 2. `Stack<T>` and LIFO Semantics

                `Stack<T>` follows **LIFO** (*Last-In, First-Out*), ideal for Undo/Redo history, depth-first traversal (DFS), and expression or bracket validation. Because pushes and pops only touch the top index `_size` of its backing array, memory stays compact and CPU cache friendly.

                ## 3. Prefer `TryDequeue`, `TryPop`, and `TryPeek`

                Calling `Dequeue()` or `Pop()` on an empty collection throws `InvalidOperationException`. Production code should favor `TryDequeue(out var item)` and `TryPop(out var item)` to combine emptiness checks and removal into one clear, exception-free call.

                ```csharp
                var tickets = new Queue<string>(capacity: 4);
                tickets.Enqueue("Ticket #101");
                tickets.Enqueue("Ticket #102");

                while (tickets.TryDequeue(out var ticket))
                {
                    Console.WriteLine($"Processing {ticket}");
                }

                Console.WriteLine($"Balanced '{{[()]}}': {AreBracketsBalanced("{[()]}")}");
                Console.WriteLine($"Balanced '{{[(])}}': {AreBracketsBalanced("{[(])}")}");

                static bool AreBracketsBalanced(ReadOnlySpan<char> input)
                {
                    var stack = new Stack<char>();
                    foreach (var ch in input)
                    {
                        switch (ch)
                        {
                            case '(' or '[' or '{':
                                stack.Push(ch);
                                break;
                            case ')' when !stack.TryPop(out var openParen) || openParen != '(':
                            case ']' when !stack.TryPop(out var openBracket) || openBracket != '[':
                            case '}' when !stack.TryPop(out var openBrace) || openBrace != '{':
                                return false;
                        }
                    }

                    return stack.Count == 0;
                }
                ```

                > **Practical tip:** Neither `Queue<T>` nor `Stack<T>` is thread-safe. For concurrent producer-consumer workflows in ASP.NET Core, use `System.Threading.Channels.Channel<T>` (for async backpressure) or `ConcurrentQueue<T>` rather than wrapping `Queue<T>` in ad-hoc locks.
                """),

        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "linkedlist-danh-sach-lien-ket",
            OrderIndex: 14,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "Danh sách liên kết đôi: LinkedList<T> và LinkedListNode<T>",
            TitleEn: "Doubly Linked Lists: LinkedList<T> and LinkedListNode<T>",
            SummaryVi: "Hiểu cơ chế chèn và xóa O(1) của LinkedList<T>, ứng dụng xây dựng bộ nhớ đệm LRU và đánh giá trade-off về CPU cache locality.",
            SummaryEn: "Understand O(1) insertion and removal with LinkedList<T>, build an LRU cache foundation, and evaluate CPU cache locality trade-offs.",
            ContentMarkdownVi: """
                # Danh sách liên kết đôi: `LinkedList<T>` và `LinkedListNode<T>`

                `LinkedList<T>` trong .NET là danh sách liên kết đôi (*doubly linked list*), nơi mỗi nút `LinkedListNode<T>` giữ giá trị `Value` cùng hai tham chiếu `Previous` và `Next`. Nhờ cấu trúc này, việc chèn hoặc gỡ một nút diễn ra trong thời gian **O(1)** mà không cần sao chép mảng.

                ## 1. Khi nào thao tác thực sự đạt O(1)?

                Các phương thức `AddFirst`, `AddLast`, `AddBefore(node, value)`, `AddAfter(node, value)` và `Remove(node)` chỉ mất **O(1)** khi bạn **đã nắm sẵn tham chiếu** `LinkedListNode<T>`. Ngược lại, `Find(value)` hay `Remove(value)` vẫn phải duyệt tuần tự từ đầu với chi phí **O(n)**.

                ## 2. Ứng dụng kinh điển: Nền tảng LRU Cache

                Khi kết hợp `Dictionary<TKey, LinkedListNode<...>>` (tra cứu O(1)) với `LinkedList<...>` (duy trì thứ tự vừa truy cập ở đầu và ít dùng nhất ở cuối), bạn có ngay bộ nhớ đệm **LRU** (*Least Recently Used*) với cả `Get` lẫn `Put` đều đạt **O(1)**.

                ## 3. Đánh đổi về hiệu năng CPU Cache Locality

                Trên phần cứng hiện đại, `LinkedList<T>` hiếm khi nhanh hơn `List<T>` cho bài toán duyệt hoặc lưu trữ thông thường. Mỗi nút là một **object riêng biệt trên heap**, gây tốn bộ nhớ, tăng áp lực Garbage Collector và làm **cache miss** vì các nút nằm rải rác trong RAM. Ngược lại, `List<T>` lưu liền kề nên CPU nạp trước (*prefetch*) cực kỳ hiệu quả.

                ```csharp
                var cache = new LruCache<string, int>(capacity: 2);
                cache.Put("a", 1);
                cache.Put("b", 2);
                _ = cache.TryGet("a", out _); // Promotes "a" to most recently used.
                cache.Put("c", 3);            // Evicts "b".

                Console.WriteLine($"Has b: {cache.TryGet("b", out _)}");
                Console.WriteLine($"Has a: {cache.TryGet("a", out var valA)} ({valA})");

                public sealed class LruCache<TKey, TValue> where TKey : notnull
                {
                    private readonly int _capacity;
                    private readonly LinkedList<(TKey Key, TValue Value)> _order = [];
                    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _map = [];

                    public LruCache(int capacity)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
                        _capacity = capacity;
                    }

                    public bool TryGet(TKey key, out TValue? value)
                    {
                        if (!_map.TryGetValue(key, out var node))
                        {
                            value = default;
                            return false;
                        }

                        _order.Remove(node);
                        _order.AddFirst(node);
                        value = node.Value.Value;
                        return true;
                    }

                    public void Put(TKey key, TValue value)
                    {
                        if (_map.TryGetValue(key, out var existing))
                        {
                            existing.Value = (key, value);
                            _order.Remove(existing);
                            _order.AddFirst(existing);
                            return;
                        }

                        if (_map.Count >= _capacity && _order.Last is { } oldest)
                        {
                            _order.RemoveLast();
                            _map.Remove(oldest.Value.Key);
                        }

                        var created = _order.AddFirst((key, value));
                        _map[key] = created;
                    }
                }
                ```

                > **Mẹo thực tế:** Chỉ chọn `LinkedList<T>` khi bạn giữ node reference trực tiếp (như LRU cache, timer wheel hoặc trình soạn thảo chèn giữa liên tục). Trong hơn 90% trường hợp duyệt tuần tự, `List<T>` thắng áp đảo nhờ cache locality và ít cấp phát bộ nhớ.
                """,
            ContentMarkdownEn: """
                # Doubly Linked Lists: `LinkedList<T>` and `LinkedListNode<T>`

                `LinkedList<T>` in .NET is a doubly linked list where each `LinkedListNode<T>` stores a `Value` along with `Previous` and `Next` references. Re-linking neighbors lets you insert or remove nodes in **O(1)** time without shifting an array.

                ## 1. When Is It Actually O(1)?

                `AddFirst`, `AddLast`, `AddBefore(node, value)`, `AddAfter(node, value)`, and `Remove(node)` run in **O(1)** only when you **already hold the `LinkedListNode<T>` reference**. Searching with `Find(value)` or calling `Remove(value)` still scans sequentially in **O(n)** time.

                ## 2. Classic Use Case: LRU Cache Foundation

                Pairing `Dictionary<TKey, LinkedListNode<...>>` (O(1) lookup) with `LinkedList<...>` (tracking recency from head to tail) yields an **LRU** (*Least Recently Used*) cache where both `TryGet` and `Put` run in **O(1)**. Note how `Remove(node)` followed by `AddFirst(node)` reuses the existing node without allocating.

                ## 3. The CPU Cache Locality Caveat

                On modern CPUs, `LinkedList<T>` is rarely faster than `List<T>` for general storage or iteration. Every node is a separate **heap object**, adding pointer overhead, GC tracking cost, and frequent **cache misses** because nodes are scattered across memory. `List<T>` stores values contiguously, enabling fast hardware prefetching.

                ```csharp
                var cache = new LruCache<string, int>(capacity: 2);
                cache.Put("a", 1);
                cache.Put("b", 2);
                _ = cache.TryGet("a", out _); // Promotes "a" to most recently used.
                cache.Put("c", 3);            // Evicts "b".

                Console.WriteLine($"Has b: {cache.TryGet("b", out _)}");
                Console.WriteLine($"Has a: {cache.TryGet("a", out var valA)} ({valA})");

                public sealed class LruCache<TKey, TValue> where TKey : notnull
                {
                    private readonly int _capacity;
                    private readonly LinkedList<(TKey Key, TValue Value)> _order = [];
                    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _map = [];

                    public LruCache(int capacity)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
                        _capacity = capacity;
                    }

                    public bool TryGet(TKey key, out TValue? value)
                    {
                        if (!_map.TryGetValue(key, out var node))
                        {
                            value = default;
                            return false;
                        }

                        _order.Remove(node);
                        _order.AddFirst(node);
                        value = node.Value.Value;
                        return true;
                    }

                    public void Put(TKey key, TValue value)
                    {
                        if (_map.TryGetValue(key, out var existing))
                        {
                            existing.Value = (key, value);
                            _order.Remove(existing);
                            _order.AddFirst(existing);
                            return;
                        }

                        if (_map.Count >= _capacity && _order.Last is { } oldest)
                        {
                            _order.RemoveLast();
                            _map.Remove(oldest.Value.Key);
                        }

                        var created = _order.AddFirst((key, value));
                        _map[key] = created;
                    }
                }
                ```

                > **Practical tip:** Reserve `LinkedList<T>` for algorithms that hold node references directly (such as LRU caches or timer wheels). For everyday collections and iteration, benchmark `List<T>` first—contiguous memory almost always wins.
                """),

        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "observablecollection-trong-csharp-net",
            OrderIndex: 15,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 8,
            TitleVi: "Tập hợp thông báo thay đổi: ObservableCollection<T>",
            TitleEn: "Change-Notifying Collections: ObservableCollection<T>",
            SummaryVi: "Triển khai INotifyCollectionChanged với ObservableCollection<T> để đồng bộ danh sách dữ liệu tự động lên giao diện .NET MAUI và WPF.",
            SummaryEn: "Use ObservableCollection<T> and INotifyCollectionChanged to synchronize dynamic lists automatically with .NET MAUI and WPF bindings.",
            ContentMarkdownVi: """
                # Tập hợp thông báo thay đổi: `ObservableCollection<T>`

                Nếu gắn một `List<T>` vào `CollectionView` trong .NET MAUI hay `ListView` trong WPF, việc gọi `Add()` hoặc `Remove()` sẽ không làm giao diện tự cập nhật vì control không biết danh sách vừa đổi. `ObservableCollection<T>` (thuộc `System.Collections.ObjectModel`) khắc phục triệt để điều đó nhờ triển khai `INotifyCollectionChanged` và `INotifyPropertyChanged`.

                ## 1. Các loại sự kiện `NotifyCollectionChangedAction`

                Mỗi lần tập hợp bị biến đổi, sự kiện `CollectionChanged` phát ra kèm thông tin `Action`:

                - **`Add` / `Remove`**: thêm hoặc xóa phần tử (`NewItems`, `OldItems`).
                - **`Replace`**: gán lại qua indexer (`items[0] = ...`).
                - **`Move`**: hoán đổi vị trí mà không hủy rồi tạo lại item trên UI.
                - **`Reset`**: gọi `Clear()`, buộc UI dựng lại toàn bộ danh sách.

                ## 2. Phân biệt thay đổi danh sách và thay đổi thuộc tính phần tử

                `ObservableCollection<T>` chỉ theo dõi cấu trúc **của chính danh sách**. Nếu bạn sửa thuộc tính `Name` bên trong một object đang nằm trong danh sách, giao diện sẽ **không** biết cho tới khi kiểu `T` cũng triển khai `INotifyPropertyChanged` (thường tạo nhanh bằng `ObservableObject` và `[ObservableProperty]` trong CommunityToolkit.Mvvm).

                ```csharp
                using System.Collections.ObjectModel;
                using System.Collections.Specialized;

                var tasks = new ObservableCollection<string>();
                tasks.CollectionChanged += (_, e) =>
                {
                    var detail = e.Action switch
                    {
                        NotifyCollectionChangedAction.Add => $"Added '{e.NewItems?[0]}' at {e.NewStartingIndex}",
                        NotifyCollectionChangedAction.Remove => $"Removed '{e.OldItems?[0]}' from {e.OldStartingIndex}",
                        NotifyCollectionChangedAction.Replace => $"Replaced '{e.OldItems?[0]}' with '{e.NewItems?[0]}'",
                        NotifyCollectionChangedAction.Move => $"Moved from {e.OldStartingIndex} to {e.NewStartingIndex}",
                        _ => "Collection reset"
                    };
                    Console.WriteLine($"[{e.Action}] {detail}");
                };

                tasks.Add("Design schema");
                tasks.Add("Write tests");
                tasks.Move(1, 0);
                tasks[0] = "Write unit & integration tests";
                tasks.Remove("Design schema");
                tasks.Clear();
                ```

                > **Mẹo thực tế:** Khi nạp hàng trăm phần tử từ API trên MAUI/WPF, gọi `Add()` trong vòng lặp sẽ bắn hàng trăm sự kiện layout và gây giật khung hình. Hãy cập nhật trên UI thread (`MainThread.BeginInvokeOnMainThread` / `Dispatcher.InvokeAsync`) và ưu tiên thay thế bằng một `ObservableCollection<T>` mới khi tải cả trang dữ liệu.
                """,
            ContentMarkdownEn: """
                # Change-Notifying Collections: `ObservableCollection<T>`

                If you bind a plain `List<T>` to a .NET MAUI `CollectionView` or a WPF `ListView`, calling `Add()` or `Remove()` never refreshes the screen because the control has no way to detect mutations. `ObservableCollection<T>` (in `System.Collections.ObjectModel`) solves this by implementing `INotifyCollectionChanged` and `INotifyPropertyChanged`.

                ## 1. Understanding `NotifyCollectionChangedAction`

                Whenever the collection changes, `CollectionChanged` fires with an `Action` describing the exact mutation:

                - **`Add` / `Remove`**: items inserted or deleted (`NewItems`, `OldItems`).
                - **`Replace`**: an item overwritten via the indexer (`items[0] = ...`).
                - **`Move`**: an item relocated without tearing down and recreating its UI container.
                - **`Reset`**: triggered by `Clear()`, prompting the view to rebuild its layout.

                ## 2. Collection Changes vs. Item Property Changes

                `ObservableCollection<T>` tracks changes to **the list structure only**. Mutating a property like `Name` on an element inside the collection does **not** raise `CollectionChanged`; the item class itself must implement `INotifyPropertyChanged` (commonly generated with `[ObservableProperty]` from CommunityToolkit.Mvvm).

                ```csharp
                using System.Collections.ObjectModel;
                using System.Collections.Specialized;

                var tasks = new ObservableCollection<string>();
                tasks.CollectionChanged += (_, e) =>
                {
                    var detail = e.Action switch
                    {
                        NotifyCollectionChangedAction.Add => $"Added '{e.NewItems?[0]}' at {e.NewStartingIndex}",
                        NotifyCollectionChangedAction.Remove => $"Removed '{e.OldItems?[0]}' from {e.OldStartingIndex}",
                        NotifyCollectionChangedAction.Replace => $"Replaced '{e.OldItems?[0]}' with '{e.NewItems?[0]}'",
                        NotifyCollectionChangedAction.Move => $"Moved from {e.OldStartingIndex} to {e.NewStartingIndex}",
                        _ => "Collection reset"
                    };
                    Console.WriteLine($"[{e.Action}] {detail}");
                };

                tasks.Add("Design schema");
                tasks.Add("Write tests");
                tasks.Move(1, 0);
                tasks[0] = "Write unit & integration tests";
                tasks.Remove("Design schema");
                tasks.Clear();
                ```

                > **Practical tip:** Adding hundreds of API results one by one fires hundreds of UI layout notifications. Mutate bound collections on the UI thread (`MainThread.BeginInvokeOnMainThread` in MAUI, `Dispatcher.InvokeAsync` in WPF), and consider replacing the property with a freshly populated collection when loading a full page.
                """),

        new(
            CategorySlug: "oop-csharp-nang-cao",
            Slug: "dong-goi-class-library-nuget",
            OrderIndex: 16,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 10,
            TitleVi: "Đóng gói Class Library & Xuất bản gói NuGet",
            TitleEn: "Building Class Libraries & Publishing NuGet Packages",
            SummaryVi: "Tạo .NET Class Library chuẩn mực, cấu hình metadata trong .csproj, đánh phiên bản theo SemVer, đóng gói dotnet pack và xuất bản an toàn lên NuGet.",
            SummaryEn: "Create a clean .NET class library, configure .csproj NuGet metadata, apply SemVer versioning, pack with dotnet pack, and publish safely to NuGet.",
            ContentMarkdownVi: """
                # Đóng gói Class Library & Xuất bản gói NuGet

                Khi nhiều service cùng dùng chung một bộ helper hoặc client SDK, copy-paste mã nguồn sẽ nhanh chóng gây lệch phiên bản. Trong hệ sinh thái .NET, **Class Library** kết hợp với **NuGet package** là chuẩn mực để phân phối thư viện nội bộ lẫn mã nguồn mở.

                ## 1. Cấu trúc metadata trong `.csproj`

                Khởi tạo bằng `dotnet new classlib -n Acme.TextUtils -f net10.0`. Sau đó khai báo rõ định danh, giấy phép, mô tả và README để trang gói trên NuGet.org hoặc feed nội bộ hiển thị đầy đủ thông tin:

                ```xml
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>net10.0</TargetFramework>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <Nullable>enable</Nullable>
                    <GenerateDocumentationFile>true</GenerateDocumentationFile>

                    <PackageId>Acme.TextUtils</PackageId>
                    <Version>1.2.0</Version>
                    <Authors>Acme Engineering</Authors>
                    <Description>Lightweight URL slug and text normalization helpers.</Description>
                    <PackageTags>slug;text;dotnet</PackageTags>
                    <PackageLicenseExpression>MIT</PackageLicenseExpression>
                    <PackageReadmeFile>README.md</PackageReadmeFile>
                    <RepositoryUrl>https://github.com/acme/text-utils</RepositoryUrl>
                  </PropertyGroup>

                  <ItemGroup>
                    <None Include="README.md" Pack="true" PackagePath="\" />
                  </ItemGroup>
                </Project>
                ```

                ## 2. Quy tắc Semantic Versioning (SemVer)

                Định dạng `MAJOR.MINOR.PATCH` giúp người dùng dự đoán rủi ro khi nâng cấp:

                - **MAJOR**: thay đổi phá vỡ tương thích ngược (*breaking change*), ví dụ đổi chữ ký hàm public.
                - **MINOR**: thêm tính năng mới nhưng vẫn tương thích ngược.
                - **PATCH**: sửa lỗi hoặc tối ưu nội bộ không đổi contract public.
                - **Pre-release**: gắn hậu tố như `2.0.0-preview.1` để thử nghiệm sớm.

                ## 3. Viết API gọn gàng, đóng gói và đẩy lên NuGet

                ```csharp
                namespace Acme.TextUtils;

                /// <summary>Helpers for generating URL-safe slugs.</summary>
                public static class Slugifier
                {
                    /// <summary>Converts raw text into a lowercase hyphenated slug.</summary>
                    public static string ToSlug(string input)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(input);
                        var parts = input
                            .Trim()
                            .ToLowerInvariant()
                            .Split([' ', '_', '-'], StringSplitOptions.RemoveEmptyEntries);
                        return string.Join('-', parts);
                    }
                }
                ```

                ```bash
                dotnet pack -c Release -o ./artifacts
                dotnet nuget push ./artifacts/Acme.TextUtils.1.2.0.nupkg \
                  --api-key "$NUGET_API_KEY" \
                  --source https://api.nuget.org/v3/index.json \
                  --skip-duplicate
                ```

                > **Mẹo thực tế:** Không bao giờ commit API key vào `.csproj` hoặc script git. Hãy lưu key trong CI secret (hoặc dùng Trusted Publishing trên NuGet.org) và bật thêm `<IncludeSymbols>true</IncludeSymbols>` với `<SymbolPackageFormat>snupkg</SymbolPackageFormat>` để dễ debug nguồn gốc lỗi.
                """,
            ContentMarkdownEn: """
                # Building Class Libraries & Publishing NuGet Packages

                When several services share helpers or SDK contracts, copy-pasting source files quickly causes version drift. In .NET, packaging a **Class Library** as a **NuGet package** is the standard way to distribute both internal libraries and open-source packages.

                ## 1. Configuring Metadata in `.csproj`

                Start with `dotnet new classlib -n Acme.TextUtils -f net10.0`. Declare clear identity, licensing, documentation, and README metadata so consumers on NuGet.org or private feeds see accurate details:

                ```xml
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>net10.0</TargetFramework>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <Nullable>enable</Nullable>
                    <GenerateDocumentationFile>true</GenerateDocumentationFile>

                    <PackageId>Acme.TextUtils</PackageId>
                    <Version>1.2.0</Version>
                    <Authors>Acme Engineering</Authors>
                    <Description>Lightweight URL slug and text normalization helpers.</Description>
                    <PackageTags>slug;text;dotnet</PackageTags>
                    <PackageLicenseExpression>MIT</PackageLicenseExpression>
                    <PackageReadmeFile>README.md</PackageReadmeFile>
                    <RepositoryUrl>https://github.com/acme/text-utils</RepositoryUrl>
                  </PropertyGroup>

                  <ItemGroup>
                    <None Include="README.md" Pack="true" PackagePath="\" />
                  </ItemGroup>
                </Project>
                ```

                ## 2. Applying Semantic Versioning (SemVer)

                `MAJOR.MINOR.PATCH` communicates upgrade impact clearly:

                - **MAJOR**: breaking public API or behavioral changes.
                - **MINOR**: backward-compatible new features.
                - **PATCH**: backward-compatible bug fixes or internal refinements.
                - **Pre-release**: suffixes like `2.0.0-preview.1` for early validation.

                ## 3. Clean Public API, Pack, and Publish

                ```csharp
                namespace Acme.TextUtils;

                /// <summary>Helpers for generating URL-safe slugs.</summary>
                public static class Slugifier
                {
                    /// <summary>Converts raw text into a lowercase hyphenated slug.</summary>
                    public static string ToSlug(string input)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(input);
                        var parts = input
                            .Trim()
                            .ToLowerInvariant()
                            .Split([' ', '_', '-'], StringSplitOptions.RemoveEmptyEntries);
                        return string.Join('-', parts);
                    }
                }
                ```

                ```bash
                dotnet pack -c Release -o ./artifacts
                dotnet nuget push ./artifacts/Acme.TextUtils.1.2.0.nupkg \
                  --api-key "$NUGET_API_KEY" \
                  --source https://api.nuget.org/v3/index.json \
                  --skip-duplicate
                ```

                > **Practical tip:** Never hardcode NuGet API keys in source control. Inject them via CI secrets (or NuGet Trusted Publishing) and consider `<IncludeSymbols>true</IncludeSymbols>` with `<SymbolPackageFormat>snupkg</SymbolPackageFormat>` so consumers can step through stack traces cleanly.
                """),

        new(
            CategorySlug: "microservices-distributed-systems",
            Slug: "networking-uri-dns-ping-ipaddress",
            OrderIndex: 7,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 9,
            TitleVi: "Networking cơ bản: Uri, UriBuilder, Dns, IPAddress và Ping",
            TitleEn: "Networking Basics: Uri, UriBuilder, Dns, IPAddress, and Ping",
            SummaryVi: "Phân tích và xây dựng URL an toàn với Uri/UriBuilder, phân giải DNS, kiểm tra IPAddress, đo độ trễ Ping và phòng tránh lỗ hổng SSRF.",
            SummaryEn: "Parse and build URLs safely with Uri/UriBuilder, resolve DNS entries, inspect IPAddress ranges, measure latency with Ping, and guard against SSRF.",
            ContentMarkdownVi: """
                # Networking cơ bản: `Uri`, `UriBuilder`, `Dns`, `IPAddress` và `Ping`

                Trước khi gọi HTTP hay mở TCP socket, mọi dịch vụ phân tán đều bắt đầu từ việc tách URL, phân giải tên miền thành IP và kiểm tra đích kết nối có hợp lệ hay không. Trong .NET, các lớp này nằm sẵn ở `System`, `System.Net` và `System.Net.NetworkInformation`.

                ## 1. Phân tích `Uri` và lắp ráp bằng `UriBuilder`

                Đừng nối chuỗi URL thủ công vì dễ sai dấu `/` hoặc quên encode query. Hãy kiểm chứng bằng `Uri.TryCreate(input, UriKind.Absolute, out var uri)` và dựng URL linh hoạt bằng `UriBuilder`.

                ## 2. Phân giải DNS và kiểm tra `IPAddress` chống SSRF

                `Dns.GetHostEntryAsync(host)` trả về `IPHostEntry` chứa danh sách địa chỉ IPv4/IPv6. Nếu ứng dụng của bạn cho phép người dùng nhập webhook URL, bạn **bắt buộc** phải kiểm tra rủi ro **SSRF** (*Server-Side Request Forgery*):

                - Chỉ cho phép scheme `http` hoặc `https`.
                - Sau khi resolve DNS, từ chối loopback (`127.0.0.0/8`, `::1`), dải private RFC1918 (`10/8`, `172.16/12`, `192.168/16`), link-local (`169.254/16`, `fe80::/10` — nơi chứa cloud metadata) và IPv4-mapped IPv6 (`::ffff:127.0.0.1`).

                ## 3. Kiểm tra độ trễ với `Ping`

                `Ping.SendPingAsync` gửi gói ICMP Echo để đo roundtrip time. Hãy luôn đặt timeout ngắn và bọc `PingException`.

                ```csharp
                using System.Net;
                using System.Net.NetworkInformation;

                var builder = new UriBuilder("https", "example.com", 443, "/api/health")
                {
                    Query = "verbose=true"
                };
                var uri = builder.Uri;

                if (uri.Scheme is not ("http" or "https"))
                {
                    throw new InvalidOperationException("Only HTTP/HTTPS schemes are allowed.");
                }

                var entry = await Dns.GetHostEntryAsync(uri.DnsSafeHost);
                foreach (var ip in entry.AddressList)
                {
                    Console.WriteLine($"{uri.DnsSafeHost} -> {ip} (blocked={IsPrivateOrReserved(ip)})");
                }

                if (entry.AddressList.FirstOrDefault(ip => !IsPrivateOrReserved(ip)) is { } targetIp)
                {
                    using var ping = new Ping();
                    var reply = await ping.SendPingAsync(targetIp, timeout: 2000);
                    Console.WriteLine($"ICMP {reply.Status} in {reply.RoundtripTime}ms");
                }

                static bool IsPrivateOrReserved(IPAddress ip)
                {
                    if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
                    if (IPAddress.IsLoopback(ip) || ip.Equals(IPAddress.Any) || ip.Equals(IPAddress.IPv6Any))
                        return true;

                    var b = ip.GetAddressBytes();
                    return ip.AddressFamily switch
                    {
                        System.Net.Sockets.AddressFamily.InterNetwork =>
                            b[0] is 0 or 10 or 127
                            || (b[0] == 169 && b[1] == 254)
                            || (b[0] == 172 && b[1] is >= 16 and <= 31)
                            || (b[0] == 192 && b[1] == 168)
                            || (b[0] == 100 && b[1] is >= 64 and <= 127),
                        System.Net.Sockets.AddressFamily.InterNetworkV6 =>
                            ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal || ip.IsIPv6Multicast || (b[0] & 0xFE) == 0xFC,
                        _ => true
                    };
                }
                ```

                > **Mẹo thực tế:** Nhiều container Linux hoặc firewall đám mây chặn ICMP nên `Ping` thất bại không đồng nghĩa API chết. Với health check dịch vụ, hãy ưu tiên HTTP `/healthz` thay vì chỉ dựa vào `Ping`; và khi chống SSRF thật sự, hãy kết nối trực tiếp tới IP đã kiểm tra (hoặc kiểm chứng trong `SocketsHttpHandler.ConnectCallback`) để tránh tấn công DNS rebinding.
                """,
            ContentMarkdownEn: """
                # Networking Basics: `Uri`, `UriBuilder`, `Dns`, `IPAddress`, and `Ping`

                Before making HTTP calls or opening TCP sockets, distributed services parse URLs, resolve hostnames into IP addresses, and verify that targets are reachable and safe. .NET ships these primitives in `System`, `System.Net`, and `System.Net.NetworkInformation`.

                ## 1. Parsing `Uri` and Constructing URLs with `UriBuilder`

                Avoid string concatenation for URLs—it invites missing slashes and encoding bugs. Validate untrusted input with `Uri.TryCreate(input, UriKind.Absolute, out var uri)` and compose components cleanly with `UriBuilder`.

                ## 2. DNS Resolution and SSRF Validation

                `Dns.GetHostEntryAsync(host)` returns an `IPHostEntry` listing IPv4 and IPv6 addresses. Whenever your backend fetches a user-supplied URL (such as webhooks), guard against **SSRF** (*Server-Side Request Forgery*):

                - Allow only `http` or `https` schemes.
                - Inspect every resolved `IPAddress` and reject loopback (`127.0.0.0/8`, `::1`), RFC1918 private ranges (`10/8`, `172.16/12`, `192.168/16`), link-local (`169.254/16`, `fe80::/10`—cloud metadata endpoints), and IPv4-mapped IPv6 addresses (`::ffff:127.0.0.1`).

                ## 3. Measuring Latency with `Ping`

                `Ping.SendPingAsync` sends an ICMP Echo request to measure round-trip time. Always set a short timeout and guard against `PingException`.

                ```csharp
                using System.Net;
                using System.Net.NetworkInformation;

                var builder = new UriBuilder("https", "example.com", 443, "/api/health")
                {
                    Query = "verbose=true"
                };
                var uri = builder.Uri;

                if (uri.Scheme is not ("http" or "https"))
                {
                    throw new InvalidOperationException("Only HTTP/HTTPS schemes are allowed.");
                }

                var entry = await Dns.GetHostEntryAsync(uri.DnsSafeHost);
                foreach (var ip in entry.AddressList)
                {
                    Console.WriteLine($"{uri.DnsSafeHost} -> {ip} (blocked={IsPrivateOrReserved(ip)})");
                }

                if (entry.AddressList.FirstOrDefault(ip => !IsPrivateOrReserved(ip)) is { } targetIp)
                {
                    using var ping = new Ping();
                    var reply = await ping.SendPingAsync(targetIp, timeout: 2000);
                    Console.WriteLine($"ICMP {reply.Status} in {reply.RoundtripTime}ms");
                }

                static bool IsPrivateOrReserved(IPAddress ip)
                {
                    if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
                    if (IPAddress.IsLoopback(ip) || ip.Equals(IPAddress.Any) || ip.Equals(IPAddress.IPv6Any))
                        return true;

                    var b = ip.GetAddressBytes();
                    return ip.AddressFamily switch
                    {
                        System.Net.Sockets.AddressFamily.InterNetwork =>
                            b[0] is 0 or 10 or 127
                            || (b[0] == 169 && b[1] == 254)
                            || (b[0] == 172 && b[1] is >= 16 and <= 31)
                            || (b[0] == 192 && b[1] == 168)
                            || (b[0] == 100 && b[1] is >= 64 and <= 127),
                        System.Net.Sockets.AddressFamily.InterNetworkV6 =>
                            ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal || ip.IsIPv6Multicast || (b[0] & 0xFE) == 0xFC,
                        _ => true
                    };
                }
                ```

                > **Practical tip:** Firewalls and unprivileged containers frequently block ICMP, so a failed `Ping` does not prove a web service is down—prefer HTTP `/healthz` checks. For production SSRF defense, also validate the resolved IP inside `SocketsHttpHandler.ConnectCallback` to prevent DNS rebinding between lookup and connect.
                """),

        new(
            CategorySlug: "microservices-distributed-systems",
            Slug: "networking-httpclient-rest-api",
            OrderIndex: 8,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 11,
            TitleVi: "Gọi REST API đúng cách với IHttpClientFactory và HttpClient",
            TitleEn: "Consuming REST APIs Safely with IHttpClientFactory and HttpClient",
            SummaryVi: "Tránh cạn kiệt socket TCP, giải quyết DNS staleness với IHttpClientFactory và gọi GET/POST JSON gọn nhẹ qua System.Text.Json.",
            SummaryEn: "Avoid TCP socket exhaustion and DNS staleness with IHttpClientFactory, and send typed GET/POST JSON requests via System.Text.Json.",
            ContentMarkdownVi: """
                # Gọi REST API đúng cách với `IHttpClientFactory` và `HttpClient`

                `HttpClient` là cửa ngõ tiêu chuẩn để giao tiếp HTTP trong .NET, nhưng khởi tạo sai cách là nguyên nhân hàng đầu gây lỗi `SocketException` dưới tải cao.

                ## 1. Vì sao không nên `using var client = new HttpClient()` liên tục?

                Mỗi `HttpClient` sở hữu một `HttpMessageHandler` và bể kết nối TCP riêng. Khi bạn dispose `HttpClient` sau mỗi request trong vòng lặp, socket phía hệ điều hành vẫn nằm ở trạng thái **`TIME_WAIT`** hàng chục giây. Dưới lưu lượng lớn, máy chủ nhanh chóng cạn kiệt cổng ephemeral (*socket exhaustion*).

                Ngược lại, giữ một `HttpClient` singleton suốt đời ứng dụng mà không cấu hình gì sẽ gặp **DNS staleness**: nếu dịch vụ đích đổi địa chỉ IP sau triển khai, kết nối cũ vẫn giữ mãi IP cũ.

                ## 2. Hai giải pháp chuẩn trong .NET 10

                - **Trong ASP.NET Core / Generic Host**: dùng `IHttpClientFactory` với **Typed Client**. Factory tự tái sử dụng và xoay vòng handler định kỳ (mặc định 2 phút) để vừa tránh rò rỉ socket vừa bắt kịp thay đổi DNS.
                - **Trong console app độc lập**: tạo một `HttpClient` dùng chung kết hợp `SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(2) }`.

                ## 3. GET/POST JSON gọn nhẹ với `System.Net.Http.Json`

                Các extension `GetFromJsonAsync` và `PostAsJsonAsync` tự stream JSON bằng `System.Text.Json` (mặc định `JsonSerializerDefaults.Web` hỗ trợ camelCase), tránh cấp phát chuỗi trung gian không cần thiết.

                ```csharp
                using System.Net.Http.Json;
                using Microsoft.Extensions.DependencyInjection;

                var services = new ServiceCollection();
                services.AddHttpClient<TodoApiClient>(client =>
                {
                    client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
                    client.Timeout = TimeSpan.FromSeconds(10);
                });

                await using var provider = services.BuildServiceProvider();
                var api = provider.GetRequiredService<TodoApiClient>();

                var todo = await api.GetByIdAsync(1);
                Console.WriteLine($"Fetched: {todo?.Title} (done={todo?.Completed})");

                var created = await api.CreateAsync(new TodoDto(0, "Learn IHttpClientFactory", false));
                Console.WriteLine($"Created ID: {created?.Id}");

                public sealed record TodoDto(int Id, string Title, bool Completed);

                public sealed class TodoApiClient(HttpClient http)
                {
                    public Task<TodoDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
                        http.GetFromJsonAsync<TodoDto>($"todos/{id}", ct);

                    public async Task<TodoDto?> CreateAsync(TodoDto payload, CancellationToken ct = default)
                    {
                        using var response = await http.PostAsJsonAsync("todos", payload, ct);
                        response.EnsureSuccessStatusCode();
                        return await response.Content.ReadFromJsonAsync<TodoDto>(cancellationToken: ct);
                    }
                }
                ```

                > **Mẹo thực tế:** Luôn truyền `CancellationToken` xuống tới `HttpClient` để hủy sớm request khi client gốc ngắt kết nối. Không bao giờ inject một Typed Client (`Transient`) vào service `Singleton`—nếu cần giữ client lâu dài, hãy dùng `SocketsHttpHandler.PooledConnectionLifetime` hoặc `IHttpClientFactory.CreateClient()`.
                """,
            ContentMarkdownEn: """
                # Consuming REST APIs Safely with `IHttpClientFactory` and `HttpClient`

                `HttpClient` is the standard HTTP gateway in .NET, yet mismanaging its lifetime is one of the most frequent causes of production `SocketException` failures under load.

                ## 1. Why `using var client = new HttpClient()` Fails Under Load

                Each `HttpClient` owns an `HttpMessageHandler` and underlying TCP connection pool. Disposing a new `HttpClient` per request leaves OS sockets stuck in **`TIME_WAIT`** for tens of seconds. High traffic quickly drains ephemeral ports, causing **socket exhaustion**.

                On the other hand, keeping a single default `static HttpClient` forever introduces **DNS staleness**: long-lived pooled connections never notice when a target service shifts to a new IP after a rollout.

                ## 2. Two Recommended .NET 10 Patterns

                - **In ASP.NET Core / Generic Host**: register **Typed Clients** via `IHttpClientFactory`. The factory pools underlying handlers and rotates them periodically (2 minutes by default), solving both socket exhaustion and DNS staleness.
                - **In standalone apps**: reuse a single `HttpClient` backed by `SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(2) }`.

                ## 3. Streaming JSON with `System.Net.Http.Json`

                `GetFromJsonAsync` and `PostAsJsonAsync` stream directly through `System.Text.Json` using `JsonSerializerDefaults.Web` (camelCase out of the box), avoiding unnecessary intermediate string allocations.

                ```csharp
                using System.Net.Http.Json;
                using Microsoft.Extensions.DependencyInjection;

                var services = new ServiceCollection();
                services.AddHttpClient<TodoApiClient>(client =>
                {
                    client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
                    client.Timeout = TimeSpan.FromSeconds(10);
                });

                await using var provider = services.BuildServiceProvider();
                var api = provider.GetRequiredService<TodoApiClient>();

                var todo = await api.GetByIdAsync(1);
                Console.WriteLine($"Fetched: {todo?.Title} (done={todo?.Completed})");

                var created = await api.CreateAsync(new TodoDto(0, "Learn IHttpClientFactory", false));
                Console.WriteLine($"Created ID: {created?.Id}");

                public sealed record TodoDto(int Id, string Title, bool Completed);

                public sealed class TodoApiClient(HttpClient http)
                {
                    public Task<TodoDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
                        http.GetFromJsonAsync<TodoDto>($"todos/{id}", ct);

                    public async Task<TodoDto?> CreateAsync(TodoDto payload, CancellationToken ct = default)
                    {
                        using var response = await http.PostAsJsonAsync("todos", payload, ct);
                        response.EnsureSuccessStatusCode();
                        return await response.Content.ReadFromJsonAsync<TodoDto>(cancellationToken: ct);
                    }
                }
                ```

                > **Practical tip:** Always forward `CancellationToken` into `HttpClient` calls so canceled upstream requests stop consuming downstream capacity immediately. Avoid capturing a transient Typed Client inside a `Singleton` service—use `SocketsHttpHandler.PooledConnectionLifetime` or inject `IHttpClientFactory` directly instead.
                """),

        new(
            CategorySlug: "microservices-distributed-systems",
            Slug: "networking-httpmessagehandler",
            OrderIndex: 9,
            Difficulty: DifficultyLevel.Advanced,
            EstimatedReadingMinutes: 10,
            TitleVi: "Tùy biến luồng HTTP: HttpMessageHandler và DelegatingHandler",
            TitleEn: "Customizing the HTTP Pipeline: HttpMessageHandler & DelegatingHandler",
            SummaryVi: "Xây dựng pipeline DelegatingHandler tái sử dụng để tự động gắn correlation ID, auth header và ghi log độ trễ mà không lặp code.",
            SummaryEn: "Build reusable DelegatingHandler pipelines to attach correlation IDs, auth headers, and latency logging without duplicating client logic.",
            ContentMarkdownVi: """
                # Tùy biến luồng HTTP: `HttpMessageHandler` và `DelegatingHandler`

                Thay vì chép lại đoạn code gắn header `Authorization`, `X-Correlation-Id` và đo thời gian ở mọi method gọi API, .NET cho phép bạn xây dựng **pipeline kiểu middleware ngay phía client** thông qua chuỗi `DelegatingHandler`.

                ## 1. Luồng đi qua pipeline handler

                Mỗi request đi theo thứ tự từ ngoài vào trong:

                `HttpClient` → `CorrelationIdHandler` → `AuthHeaderHandler` → `TimingLoggingHandler` → `SocketsHttpHandler` (tầng mạng thực).

                Thứ tự gọi `.AddHttpMessageHandler<T>()` trong DI chính là thứ tự chạy từ ngoài vào trong; phản hồi (`HttpResponseMessage`) đi ngược lại từ trong ra ngoài.

                ## 2. Lưu ý quan trọng về vòng đời và an toàn luồng

                `IHttpClientFactory` tái sử dụng cùng một instance handler cho nhiều request đồng thời, nên **tuyệt đối không lưu trạng thái theo từng request** trong field của `DelegatingHandler`. Khi đăng ký vào DI, luôn dùng `AddTransient<THandler>()` để factory tự quản lý pooling và xoay vòng.

                ```csharp
                using System.Diagnostics;
                using System.Net.Http.Headers;
                using Microsoft.Extensions.DependencyInjection;
                using Microsoft.Extensions.Logging;

                public interface ITokenProvider
                {
                    Task<string?> GetAccessTokenAsync(CancellationToken ct);
                }

                public sealed class CorrelationIdHandler : DelegatingHandler
                {
                    protected override Task<HttpResponseMessage> SendAsync(
                        HttpRequestMessage request, CancellationToken ct)
                    {
                        if (!request.Headers.Contains("X-Correlation-Id"))
                        {
                            var id = Activity.Current?.Id ?? Guid.NewGuid().ToString("N");
                            request.Headers.TryAddWithoutValidation("X-Correlation-Id", id);
                        }

                        return base.SendAsync(request, ct);
                    }
                }

                public sealed class AuthHeaderHandler(ITokenProvider tokens) : DelegatingHandler
                {
                    protected override async Task<HttpResponseMessage> SendAsync(
                        HttpRequestMessage request, CancellationToken ct)
                    {
                        var token = await tokens.GetAccessTokenAsync(ct);
                        if (!string.IsNullOrWhiteSpace(token))
                        {
                            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        }

                        return await base.SendAsync(request, ct);
                    }
                }

                public sealed class TimingLoggingHandler(ILogger<TimingLoggingHandler> logger) : DelegatingHandler
                {
                    protected override async Task<HttpResponseMessage> SendAsync(
                        HttpRequestMessage request, CancellationToken ct)
                    {
                        var start = Stopwatch.GetTimestamp();
                        var response = await base.SendAsync(request, ct);
                        var elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

                        logger.LogInformation(
                            "HTTP {Method} {Host}{Path} -> {StatusCode} in {ElapsedMs:F1}ms",
                            request.Method,
                            request.RequestUri?.Host,
                            request.RequestUri?.AbsolutePath,
                            (int)response.StatusCode,
                            elapsedMs);
                        return response;
                    }
                }

                // Registration order = outer-to-inner execution order:
                // services.AddTransient<CorrelationIdHandler>()
                //         .AddTransient<AuthHeaderHandler>()
                //         .AddTransient<TimingLoggingHandler>();
                // services.AddHttpClient("Orders", c => c.BaseAddress = new Uri("https://api.example.com/"))
                //         .AddHttpMessageHandler<CorrelationIdHandler>()
                //         .AddHttpMessageHandler<AuthHeaderHandler>()
                //         .AddHttpMessageHandler<TimingLoggingHandler>();
                ```

                > **Mẹo thực tế:** Không bao giờ ghi log header `Authorization`, query string chứa secret hay body nhạy cảm trong `TimingLoggingHandler`. Khi tích hợp retry/timeout (như `Microsoft.Extensions.Http.Resilience`), hãy đặt handler log ở bên trong hoặc ngoài tùy bạn muốn đo từng lần retry hay tổng thời gian toàn cuộc gọi.
                """,
            ContentMarkdownEn: """
                # Customizing the HTTP Pipeline: `HttpMessageHandler` & `DelegatingHandler`

                Rather than repeating `Authorization` headers, `X-Correlation-Id` propagation, and latency timing in every API method, .NET lets you compose **client-side middleware** by chaining `DelegatingHandler` instances inside `HttpClient`.

                ## 1. Request Flow Through the Pipeline

                Every outbound call traverses handlers from outer to inner:

                `HttpClient` → `CorrelationIdHandler` → `AuthHeaderHandler` → `TimingLoggingHandler` → `SocketsHttpHandler` (transport).

                The order of `.AddHttpMessageHandler<T>()` calls defines outer-to-inner execution; the `HttpResponseMessage` unwinds back in reverse order.

                ## 2. Pooling and Thread-Safety Rules

                Because `IHttpClientFactory` pools handlers and runs concurrent requests through the same instance, **never store per-request mutable state** on handler fields. Register handlers with `AddTransient<THandler>()` so the factory manages their pooling and rotation lifecycle safely.

                ```csharp
                using System.Diagnostics;
                using System.Net.Http.Headers;
                using Microsoft.Extensions.DependencyInjection;
                using Microsoft.Extensions.Logging;

                public interface ITokenProvider
                {
                    Task<string?> GetAccessTokenAsync(CancellationToken ct);
                }

                public sealed class CorrelationIdHandler : DelegatingHandler
                {
                    protected override Task<HttpResponseMessage> SendAsync(
                        HttpRequestMessage request, CancellationToken ct)
                    {
                        if (!request.Headers.Contains("X-Correlation-Id"))
                        {
                            var id = Activity.Current?.Id ?? Guid.NewGuid().ToString("N");
                            request.Headers.TryAddWithoutValidation("X-Correlation-Id", id);
                        }

                        return base.SendAsync(request, ct);
                    }
                }

                public sealed class AuthHeaderHandler(ITokenProvider tokens) : DelegatingHandler
                {
                    protected override async Task<HttpResponseMessage> SendAsync(
                        HttpRequestMessage request, CancellationToken ct)
                    {
                        var token = await tokens.GetAccessTokenAsync(ct);
                        if (!string.IsNullOrWhiteSpace(token))
                        {
                            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        }

                        return await base.SendAsync(request, ct);
                    }
                }

                public sealed class TimingLoggingHandler(ILogger<TimingLoggingHandler> logger) : DelegatingHandler
                {
                    protected override async Task<HttpResponseMessage> SendAsync(
                        HttpRequestMessage request, CancellationToken ct)
                    {
                        var start = Stopwatch.GetTimestamp();
                        var response = await base.SendAsync(request, ct);
                        var elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

                        logger.LogInformation(
                            "HTTP {Method} {Host}{Path} -> {StatusCode} in {ElapsedMs:F1}ms",
                            request.Method,
                            request.RequestUri?.Host,
                            request.RequestUri?.AbsolutePath,
                            (int)response.StatusCode,
                            elapsedMs);
                        return response;
                    }
                }

                // Registration order = outer-to-inner execution order:
                // services.AddTransient<CorrelationIdHandler>()
                //         .AddTransient<AuthHeaderHandler>()
                //         .AddTransient<TimingLoggingHandler>();
                // services.AddHttpClient("Orders", c => c.BaseAddress = new Uri("https://api.example.com/"))
                //         .AddHttpMessageHandler<CorrelationIdHandler>()
                //         .AddHttpMessageHandler<AuthHeaderHandler>()
                //         .AddHttpMessageHandler<TimingLoggingHandler>();
                ```

                > **Practical tip:** Never log `Authorization` headers, sensitive query strings, or raw request payloads. When pairing handlers with resilience pipelines (`Microsoft.Extensions.Http.Resilience`), place logging handlers deliberately—inside to measure individual retry attempts, or outside to capture end-to-end latency.
                """),

        new(
            CategorySlug: "microservices-distributed-systems",
            Slug: "networking-httplistener-mini-server",
            OrderIndex: 10,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 9,
            TitleVi: "Xây dựng máy chủ HTTP tối giản với HttpListener",
            TitleEn: "Building a Minimal HTTP Server with HttpListener",
            SummaryVi: "Hiểu cách hoạt động của HttpListener, so sánh với Kestrel/Minimal APIs và xử lý prefix, mã hóa đầu ra cùng tắt server an toàn.",
            SummaryEn: "Understand HttpListener basics, compare it against Kestrel/Minimal APIs, and handle prefixes, safe encoding, and graceful shutdown cleanly.",
            ContentMarkdownVi: """
                # Xây dựng máy chủ HTTP tối giản với `HttpListener`

                `HttpListener` (thuộc `System.Net`) là lớp giúp một ứng dụng console .NET lắng nghe HTTP request mà không cần cài thêm framework web nào. Trên Windows, nó bọc trực tiếp HTTP.sys của hệ điều hành; trên Linux và macOS, nó chạy trên triển khai socket managed của .NET.

                ## 1. Khi nào dùng `HttpListener`, khi nào chọn Kestrel?

                Đối với API sản xuất, **ASP.NET Core Kestrel / Minimal APIs** luôn vượt trội về hiệu năng, HTTP/2 & HTTP/3, TLS, middleware, DI và OpenAPI. `HttpListener` chỉ phù hợp cho:

                - Học cách máy chủ web nhận request và ghi header/body phản hồi.
                - Công cụ CLI nhỏ không kéo package ASP.NET Core, ví dụ lắng nghe callback OAuth trên `localhost`.

                ## 2. Quy tắc an toàn cho prefix và shutdown

                - Luôn kiểm tra `HttpListener.IsSupported` trước khi khởi chạy.
                - Chỉ bind `http://127.0.0.1:<port>/` thay vì wildcard (`+` hoặc `*`) để tránh mở cổng ra mạng ngoài và lỗi quyền `Access Denied` trên Windows.
                - Luôn đóng `context.Response` trong khối `finally` và escape dữ liệu người dùng bằng `WebUtility.HtmlEncode` (hoặc trả JSON) để tránh XSS.
                - Khi gọi `listener.Stop()` để thoát vòng lặp, `GetContextAsync()` sẽ ném `HttpListenerException` hoặc `ObjectDisposedException` — hãy bắt gọn khi token đã hủy.

                ```csharp
                using System.Net;
                using System.Text;

                if (!HttpListener.IsSupported)
                {
                    Console.WriteLine("HttpListener is not supported on this platform.");
                    return;
                }

                const string prefix = "http://127.0.0.1:5055/";
                using var listener = new HttpListener();
                listener.Prefixes.Add(prefix);
                listener.Start();
                Console.WriteLine($"Listening on {prefix} (Ctrl+C to stop)...");

                using var cts = new CancellationTokenSource();
                Console.CancelKeyPress += (_, e) =>
                {
                    e.Cancel = true;
                    cts.Cancel();
                };
                using var registration = cts.Token.Register(listener.Stop);

                while (!cts.IsCancellationRequested)
                {
                    HttpListenerContext context;
                    try
                    {
                        context = await listener.GetContextAsync();
                    }
                    catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException && cts.IsCancellationRequested)
                    {
                        break;
                    }

                    var response = context.Response;
                    try
                    {
                        var name = WebUtility.HtmlEncode(context.Request.QueryString["name"] ?? "World");
                        var html = $"<h1>Hello, {name}!</h1><p>Path: {WebUtility.HtmlEncode(context.Request.Url?.AbsolutePath)}</p>";
                        var bytes = Encoding.UTF8.GetBytes(html);

                        response.StatusCode = 200;
                        response.ContentType = "text/html; charset=utf-8";
                        response.ContentLength64 = bytes.Length;
                        await response.OutputStream.WriteAsync(bytes, cts.Token);
                    }
                    finally
                    {
                        response.Close();
                    }
                }
                ```

                > **Mẹo thực tế:** Vòng lặp trên xử lý tuần tự từng request cho dễ quan sát. Nếu cần phục vụ nhiều kết nối đồng thời, đặt `limit` rõ ràng và giao mỗi `context` cho một hàm async độc lập — hoặc chuyển thẳng sang ASP.NET Core Minimal APIs (`WebApplication.CreateSlimBuilder`) để tận dụng Kestrel cực nhẹ của .NET 10.
                """,
            ContentMarkdownEn: """
                # Building a Minimal HTTP Server with `HttpListener`

                `HttpListener` (in `System.Net`) lets a plain .NET console app accept HTTP requests with zero web framework dependencies. On Windows it wraps the kernel-mode HTTP.sys driver; on Linux and macOS it runs on .NET's managed socket implementation.

                ## 1. `HttpListener` vs. Kestrel / Minimal APIs

                For production services, **ASP.NET Core Kestrel and Minimal APIs** are the clear choice—offering HTTP/2, HTTP/3, TLS, middleware, DI, OpenAPI, and far stronger throughput. Reserve `HttpListener` for:

                - Learning how HTTP servers accept contexts, headers, and output streams.
                - Tiny zero-dependency CLI helpers, such as a temporary localhost OAuth redirect receiver.

                ## 2. Safe Prefix and Shutdown Practices

                - Check `HttpListener.IsSupported` before starting.
                - Bind exclusively to `http://127.0.0.1:<port>/` rather than wildcards (`+` or `*`), which expose the listener externally and require elevated URL ACLs on Windows.
                - Always close `context.Response` in a `finally` block and encode untrusted query parameters with `WebUtility.HtmlEncode` (or return JSON) to avoid XSS.
                - Stopping the listener unblocks `GetContextAsync()` by throwing `HttpListenerException` or `ObjectDisposedException`; handle both only when cancellation was requested.

                ```csharp
                using System.Net;
                using System.Text;

                if (!HttpListener.IsSupported)
                {
                    Console.WriteLine("HttpListener is not supported on this platform.");
                    return;
                }

                const string prefix = "http://127.0.0.1:5055/";
                using var listener = new HttpListener();
                listener.Prefixes.Add(prefix);
                listener.Start();
                Console.WriteLine($"Listening on {prefix} (Ctrl+C to stop)...");

                using var cts = new CancellationTokenSource();
                Console.CancelKeyPress += (_, e) =>
                {
                    e.Cancel = true;
                    cts.Cancel();
                };
                using var registration = cts.Token.Register(listener.Stop);

                while (!cts.IsCancellationRequested)
                {
                    HttpListenerContext context;
                    try
                    {
                        context = await listener.GetContextAsync();
                    }
                    catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException && cts.IsCancellationRequested)
                    {
                        break;
                    }

                    var response = context.Response;
                    try
                    {
                        var name = WebUtility.HtmlEncode(context.Request.QueryString["name"] ?? "World");
                        var html = $"<h1>Hello, {name}!</h1><p>Path: {WebUtility.HtmlEncode(context.Request.Url?.AbsolutePath)}</p>";
                        var bytes = Encoding.UTF8.GetBytes(html);

                        response.StatusCode = 200;
                        response.ContentType = "text/html; charset=utf-8";
                        response.ContentLength64 = bytes.Length;
                        await response.OutputStream.WriteAsync(bytes, cts.Token);
                    }
                    finally
                    {
                        response.Close();
                    }
                }
                ```

                > **Practical tip:** The loop above handles one request at a time for clarity. If you outgrow a tiny local utility, skip hand-rolling concurrency and use `WebApplication.CreateSlimBuilder` in .NET 10 for a lean, production-grade Kestrel server.
                """),

        new(
            CategorySlug: "microservices-distributed-systems",
            Slug: "networking-tcp-tcplistener-tcpclient",
            OrderIndex: 11,
            Difficulty: DifficultyLevel.Advanced,
            EstimatedReadingMinutes: 12,
            TitleVi: "Lập trình TCP với TcpListener, TcpClient và Message Framing",
            TitleEn: "TCP Networking with TcpListener, TcpClient, and Message Framing",
            SummaryVi: "Xây dựng server/client TCP tin cậy bằng NetworkStream, đóng khung thông điệp bằng tiền tố độ dài 4 byte và hủy tác vụ an toàn với CancellationToken.",
            SummaryEn: "Build reliable TCP server/client communication with NetworkStream, 4-byte length-prefix message framing, and clean CancellationToken handling.",
            ContentMarkdownVi: """
                # Lập trình TCP với `TcpListener`, `TcpClient` và Message Framing

                Ở tầng transport, **TCP** đảm bảo dữ liệu đến đúng thứ tự và không mất gói, nhưng có một bẫy kinh điển mà người mới rất hay gặp: TCP là **luồng byte** (*byte stream*), **không phải** giao thức theo thông điệp (*message-based*).

                ## 1. Vì sao bắt buộc phải đóng khung thông điệp (Message Framing)?

                Một lần `WriteAsync` gửi 200 byte có thể đến phía nhận thành 2 lần đọc (80 byte + 120 byte), hoặc gộp chung với gói tin kế tiếp. Để tái tạo đúng ranh giới từng bản tin, giao thức nhị phân thường dùng **tiền tố độ dài 4 byte** (*length-prefixed framing*):

                - 4 byte đầu (big-endian) ghi số byte `length` của payload.
                - Kiểm tra giới hạn tối đa (`MaxFrameSize`) trước khi cấp phát mảng nhằm chống tấn công cạn kiệt bộ nhớ (OOM DoS).
                - Dùng `ReadAtLeastAsync` để phân biệt rạch ròi giữa đóng kết nối sạch (`0` byte) và gói tin bị cắt cụt.

                ## 2. Xử lý kết nối bất đồng bộ và `CancellationToken`

                Luôn truyền `CancellationToken` vào `AcceptTcpClientAsync(ct)` và các thao tác đọc/ghi trên `NetworkStream`, đồng thời bọc `using var client` để socket được thu hồi ngay khi client rời đi.

                ```csharp
                using System.Buffers.Binary;
                using System.Net;
                using System.Net.Sockets;
                using System.Text;

                const int MaxFrameSize = 64 * 1024;
                using var cts = new CancellationTokenSource();
                var listener = new TcpListener(IPAddress.Loopback, 9009);
                listener.Start();

                try
                {
                    var serverTask = RunServerAsync(listener, cts.Token);

                    // Demo client sending one length-prefixed UTF-8 message.
                    using var client = new TcpClient();
                    await client.ConnectAsync(IPAddress.Loopback, 9009, cts.Token);
                    await using var stream = client.GetStream();

                    await WriteFrameAsync(stream, "Ping over TCP!", cts.Token);
                    Console.WriteLine($"Echo: {await ReadFrameAsync(stream, cts.Token)}");

                    cts.Cancel();
                    await serverTask;
                }
                finally
                {
                    listener.Stop();
                }

                static async Task RunServerAsync(TcpListener listener, CancellationToken ct)
                {
                    try
                    {
                        using var client = await listener.AcceptTcpClientAsync(ct);
                        await using var stream = client.GetStream();
                        while (await ReadFrameAsync(stream, ct) is { } message)
                        {
                            await WriteFrameAsync(stream, message.ToUpperInvariant(), ct);
                        }
                    }
                    catch (OperationCanceledException) { }
                }

                static async Task WriteFrameAsync(NetworkStream stream, string text, CancellationToken ct)
                {
                    var payload = Encoding.UTF8.GetBytes(text);
                    if (payload.Length > MaxFrameSize) throw new InvalidOperationException("Frame too large.");

                    var header = new byte[4];
                    BinaryPrimitives.WriteInt32BigEndian(header, payload.Length);
                    await stream.WriteAsync(header, ct);
                    await stream.WriteAsync(payload, ct);
                }

                static async Task<string?> ReadFrameAsync(NetworkStream stream, CancellationToken ct)
                {
                    var header = new byte[4];
                    var read = await stream.ReadAtLeastAsync(header, 4, throwOnEndOfStream: false, ct);
                    if (read == 0) return null; // Clean client disconnect.
                    if (read < 4) throw new EndOfStreamException("Truncated frame header.");

                    var length = BinaryPrimitives.ReadInt32BigEndian(header);
                    if (length is < 0 or > MaxFrameSize) throw new InvalidDataException($"Invalid frame length: {length}");

                    var payload = new byte[length];
                    await stream.ReadExactlyAsync(payload, ct);
                    return Encoding.UTF8.GetString(payload);
                }
                ```

                > **Mẹo thực tế:** Với ứng dụng TCP tải cao trong .NET, hãy kết hợp `System.IO.Pipelines` để giảm sao chép bộ đệm, đặt timeout bằng `CancellationTokenSource.CreateLinkedTokenSource` + `CancelAfter`, và dùng `SslStream` nếu dữ liệu đi qua mạng không tin cậy.
                """,
            ContentMarkdownEn: """
                # TCP Networking with `TcpListener`, `TcpClient`, and Message Framing

                At the transport layer, **TCP** guarantees reliable, ordered delivery—but it comes with a classic pitfall: TCP is a **byte stream**, **not** a message protocol.

                ## 1. Why Message Framing Is Mandatory

                A single 200-byte `WriteAsync` call may arrive on the receiving side as two reads (80 + 120 bytes) or merged with the following message. Binary protocols preserve message boundaries using a **4-byte length prefix**:

                - The first 4 bytes (big-endian) encode the payload `length`.
                - Validate `length` against a strict `MaxFrameSize` before allocating memory to prevent OOM denial-of-service attacks.
                - Use `ReadAtLeastAsync` to distinguish a clean EOF (`0` bytes) from a truncated header.

                ## 2. Async Acceptance and `CancellationToken`

                Pass `CancellationToken` into `AcceptTcpClientAsync(ct)` and all `NetworkStream` I/O so servers shut down cleanly. Always wrap `TcpClient` and `NetworkStream` in `using` / `await using` to release OS handles immediately.

                ```csharp
                using System.Buffers.Binary;
                using System.Net;
                using System.Net.Sockets;
                using System.Text;

                const int MaxFrameSize = 64 * 1024;
                using var cts = new CancellationTokenSource();
                var listener = new TcpListener(IPAddress.Loopback, 9009);
                listener.Start();

                try
                {
                    var serverTask = RunServerAsync(listener, cts.Token);

                    // Demo client sending one length-prefixed UTF-8 message.
                    using var client = new TcpClient();
                    await client.ConnectAsync(IPAddress.Loopback, 9009, cts.Token);
                    await using var stream = client.GetStream();

                    await WriteFrameAsync(stream, "Ping over TCP!", cts.Token);
                    Console.WriteLine($"Echo: {await ReadFrameAsync(stream, cts.Token)}");

                    cts.Cancel();
                    await serverTask;
                }
                finally
                {
                    listener.Stop();
                }

                static async Task RunServerAsync(TcpListener listener, CancellationToken ct)
                {
                    try
                    {
                        using var client = await listener.AcceptTcpClientAsync(ct);
                        await using var stream = client.GetStream();
                        while (await ReadFrameAsync(stream, ct) is { } message)
                        {
                            await WriteFrameAsync(stream, message.ToUpperInvariant(), ct);
                        }
                    }
                    catch (OperationCanceledException) { }
                }

                static async Task WriteFrameAsync(NetworkStream stream, string text, CancellationToken ct)
                {
                    var payload = Encoding.UTF8.GetBytes(text);
                    if (payload.Length > MaxFrameSize) throw new InvalidOperationException("Frame too large.");

                    var header = new byte[4];
                    BinaryPrimitives.WriteInt32BigEndian(header, payload.Length);
                    await stream.WriteAsync(header, ct);
                    await stream.WriteAsync(payload, ct);
                }

                static async Task<string?> ReadFrameAsync(NetworkStream stream, CancellationToken ct)
                {
                    var header = new byte[4];
                    var read = await stream.ReadAtLeastAsync(header, 4, throwOnEndOfStream: false, ct);
                    if (read == 0) return null; // Clean client disconnect.
                    if (read < 4) throw new EndOfStreamException("Truncated frame header.");

                    var length = BinaryPrimitives.ReadInt32BigEndian(header);
                    if (length is < 0 or > MaxFrameSize) throw new InvalidDataException($"Invalid frame length: {length}");

                    var payload = new byte[length];
                    await stream.ReadExactlyAsync(payload, ct);
                    return Encoding.UTF8.GetString(payload);
                }
                ```

                > **Practical tip:** For high-throughput TCP services, pair sockets with `System.IO.Pipelines` to minimize buffer copies, enforce per-read timeouts via a linked `CancellationTokenSource`, and layer `SslStream` whenever traffic crosses untrusted networks.
                """),

        new(
            CategorySlug: "entity-framework-core",
            Slug: "ado-net-sqlconnection-ket-noi-database",
            OrderIndex: 7,
            Difficulty: DifficultyLevel.Beginner,
            EstimatedReadingMinutes: 9,
            TitleVi: "ADO.NET: Tổng quan và Kết nối Database với SqlConnection / NpgsqlConnection",
            TitleEn: "ADO.NET: Overview & Database Connections with SqlConnection / NpgsqlConnection",
            SummaryVi: "Hiểu nền tảng ADO.NET bên dưới EF Core, cơ chế connection pooling, dùng await using an toàn với SqlConnection và NpgsqlConnection.",
            SummaryEn: "Learn the ADO.NET foundation behind EF Core, how connection pooling works, and safe await using patterns with SqlConnection and NpgsqlConnection.",
            ContentMarkdownVi: """
                # ADO.NET: Tổng quan và Kết nối Database với `SqlConnection` / `NpgsqlConnection`

                Dù dự án hiện đại dùng EF Core hay Dapper, cả hai đều chạy trực tiếp trên nền tảng **ADO.NET** (`System.Data.Common`). Hiểu đúng vòng đời `DbConnection` giúp bạn tránh rò rỉ kết nối và cạn kiệt connection pool khi lưu lượng tăng đột biến.

                ## 1. Hợp đồng chung giữa SQL Server và PostgreSQL

                Các provider chính thức như `Microsoft.Data.SqlClient` (`SqlConnection`) và `Npgsql` (`NpgsqlConnection`) đều kế thừa `DbConnection`. Nhờ đó, thao tác mở/đóng, trạng thái `ConnectionState` và transaction bất đồng bộ hoàn toàn đồng nhất.

                ## 2. Cơ chế Connection Pooling hoạt động ra sao?

                Mở một kết nối TCP + TLS + xác thực tới database rất tốn thời gian. Vì vậy ADO.NET mặc định bật **Connection Pooling**:

                - Khi gọi `OpenAsync()`, driver mượn một kết nối vật lý rảnh từ pool (nếu có).
                - Khi thoát khối `await using`, `DisposeAsync()` **trả kết nối về pool** chứ không đóng ngay TCP socket.
                - Không bao giờ giữ một `SqlConnection` ở biến `static` hoặc singleton giữa các request đồng thời — driver không thread-safe và sẽ khóa pool.

                ## 3. Quản lý chuỗi kết nối an toàn

                Không hardcode mật khẩu trong mã nguồn. Hãy đọc connection string từ biến môi trường, `User Secrets`, hoặc Azure Key Vault, và dùng `SqlConnectionStringBuilder` khi cần tùy chỉnh `MaxPoolSize` hay `ConnectTimeout`.

                ```csharp
                using Microsoft.Data.SqlClient;
                // NuGet: Microsoft.Data.SqlClient (SQL Server) or Npgsql (PostgreSQL)

                var baseConnStr = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                    ?? throw new InvalidOperationException("Missing DB_CONNECTION_STRING environment variable.");

                var builder = new SqlConnectionStringBuilder(baseConnStr)
                {
                    Pooling = true,
                    MinPoolSize = 2,
                    MaxPoolSize = 50,
                    ConnectTimeout = 10,
                    Encrypt = true
                };

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                await using var connection = new SqlConnection(builder.ConnectionString);
                await connection.OpenAsync(cts.Token);

                Console.WriteLine($"State: {connection.State}, ServerVersion: {connection.ServerVersion}");
                // PostgreSQL follows the exact same pattern with NpgsqlConnection:
                // await using var pgConn = new Npgsql.NpgsqlConnection(pgConnStr);
                // await pgConn.OpenAsync(cts.Token);
                ```

                > **Mẹo thực tế:** Mở kết nối muộn nhất có thể và đóng sớm nhất có thể trong mỗi unit of work. Nếu bạn thấy lỗi *"Timeout expired prior to obtaining a connection from the pool"*, thường là do quên `using`/`await using` hoặc giữ connection mở trong lúc chờ gọi HTTP API bên ngoài.
                """,
            ContentMarkdownEn: """
                # ADO.NET: Overview & Database Connections with `SqlConnection` / `NpgsqlConnection`

                Whether your app uses EF Core or Dapper, both sit directly on top of **ADO.NET** (`System.Data.Common`). Understanding `DbConnection` lifetime is essential to prevent connection leaks and pool exhaustion under peak traffic.

                ## 1. Shared Contract Across Providers

                Official providers such as `Microsoft.Data.SqlClient` (`SqlConnection`) and `Npgsql` (`NpgsqlConnection`) inherit from `DbConnection`. Opening, inspecting `ConnectionState`, and managing async transactions follow the exact same pattern across SQL Server and PostgreSQL.

                ## 2. How Connection Pooling Works

                Establishing TCP, TLS, and database authentication from scratch is expensive, so ADO.NET enables **connection pooling** by default:

                - `OpenAsync()` borrows an idle physical connection from the pool.
                - Leaving an `await using` block calls `DisposeAsync()`, which **returns the connection to the pool** rather than tearing down the TCP socket.
                - Never share a single `SqlConnection` instance as a `static` or singleton field across concurrent requests—connections are not thread-safe.

                ## 3. Safe Connection String Handling

                Never commit database credentials in source files. Load connection strings from environment variables, User Secrets, or a secret vault, and use `SqlConnectionStringBuilder` (or `NpgsqlConnectionStringBuilder`) to configure `MaxPoolSize`, `ConnectTimeout`, and encryption cleanly.

                ```csharp
                using Microsoft.Data.SqlClient;
                // NuGet: Microsoft.Data.SqlClient (SQL Server) or Npgsql (PostgreSQL)

                var baseConnStr = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                    ?? throw new InvalidOperationException("Missing DB_CONNECTION_STRING environment variable.");

                var builder = new SqlConnectionStringBuilder(baseConnStr)
                {
                    Pooling = true,
                    MinPoolSize = 2,
                    MaxPoolSize = 50,
                    ConnectTimeout = 10,
                    Encrypt = true
                };

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                await using var connection = new SqlConnection(builder.ConnectionString);
                await connection.OpenAsync(cts.Token);

                Console.WriteLine($"State: {connection.State}, ServerVersion: {connection.ServerVersion}");
                // PostgreSQL follows the exact same pattern with NpgsqlConnection:
                // await using var pgConn = new Npgsql.NpgsqlConnection(pgConnStr);
                // await pgConn.OpenAsync(cts.Token);
                ```

                > **Practical tip:** Open connections as late as possible and dispose them as early as possible. *"Timeout expired prior to obtaining a connection from the pool"* almost always points to a missing `await using` or holding a connection open while awaiting an external HTTP call.
                """),

        new(
            CategorySlug: "entity-framework-core",
            Slug: "ado-net-sqlcommand-sqldatareader",
            OrderIndex: 8,
            Difficulty: DifficultyLevel.Intermediate,
            EstimatedReadingMinutes: 11,
            TitleVi: "ADO.NET: Truy vấn tham số hóa với SqlCommand và SqlDataReader",
            TitleEn: "ADO.NET: Parameterized Queries with SqlCommand and SqlDataReader",
            SummaryVi: "Phòng chống SQL Injection bằng SqlCommand tham số hóa có kiểu rõ ràng và đọc luồng dữ liệu tốc độ cao với SqlDataReader.",
            SummaryEn: "Prevent SQL injection with strongly typed parameterized SqlCommand queries and stream rows efficiently with SqlDataReader.",
            ContentMarkdownVi: """
                # ADO.NET: Truy vấn tham số hóa với `SqlCommand` và `SqlDataReader`

                Khi cần tối ưu hóa truy vấn nóng hoặc thực thi báo cáo không qua lớp tracking của EF Core, bộ đôi `SqlCommand` và `SqlDataReader` mang lại tốc độ rất cao và mức tiêu thụ bộ nhớ tối thiểu.

                ## 1. Ba chế độ thực thi của `SqlCommand`

                - **`ExecuteNonQueryAsync`**: dùng cho `INSERT`, `UPDATE`, `DELETE`; trả về số dòng bị tác động.
                - **`ExecuteScalarAsync`**: trả về ô dữ liệu đầu tiên (hàng 1, cột 1), phù hợp cho `COUNT(*)`, `SUM(...)`.
                - **`ExecuteReaderAsync`**: mở luồng đọc **chỉ tiến tới** (*forward-only, read-only*), xử lý từng dòng một mà không nạp toàn bộ bảng vào RAM.

                ## 2. Chống SQL Injection và tránh phình Plan Cache

                **Tuyệt đối không nối chuỗi** hay dùng string interpolation cho giá trị người dùng trong `CommandText`. Hãy dùng tham số có khai báo kiểu rõ ràng (`SqlDbType` kèm độ dài/precision) thay vì lạm dụng `AddWithValue`:

                - Tham số hóa triệt tiêu SQL Injection vì SQL engine tách bạch mã lệnh và dữ liệu.
                - Khai báo đúng `Size` cho chuỗi (`NVarChar(100)`) giúp SQL Server tái sử dụng execution plan thay vì sinh kế hoạch mới cho mỗi độ dài khác nhau.

                ## 3. Đọc dữ liệu an toàn từ `SqlDataReader`

                Tra trước vị trí cột bằng `GetOrdinal`, luôn kiểm tra `IsDBNull` cho cột nullable và bọc `await using` vì reader giữ kết nối ở trạng thái bận cho tới khi đóng.

                ```csharp
                using System.Data;
                using Microsoft.Data.SqlClient;

                var connStr = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                    ?? throw new InvalidOperationException("Missing DB_CONNECTION_STRING environment variable.");

                await using var connection = new SqlConnection(connStr);
                await connection.OpenAsync();

                var rows = await FindProductsAsync(connection, category: "Books", minPrice: 10.00m, CancellationToken.None);
                foreach (var row in rows)
                {
                    Console.WriteLine($"#{row.Id} {row.Name} - {row.Price:C} ({row.Note ?? "N/A"})");
                }

                static async Task<List<ProductRow>> FindProductsAsync(
                    SqlConnection connection, string category, decimal minPrice, CancellationToken ct)
                {
                    await using var countCmd = connection.CreateCommand();
                    countCmd.CommandText = "SELECT COUNT(*) FROM Products WHERE Category = @category AND Price >= @minPrice;";
                    countCmd.Parameters.Add("@category", SqlDbType.NVarChar, 100).Value = category;
                    var priceParam = countCmd.Parameters.Add("@minPrice", SqlDbType.Decimal);
                    priceParam.Precision = 18;
                    priceParam.Scale = 2;
                    priceParam.Value = minPrice;

                    var total = Convert.ToInt32(await countCmd.ExecuteScalarAsync(ct));
                    var results = new List<ProductRow>(capacity: total);

                    await using var queryCmd = connection.CreateCommand();
                    queryCmd.CommandText =
                        "SELECT Id, Name, Price, Note FROM Products " +
                        "WHERE Category = @category AND Price >= @minPrice " +
                        "ORDER BY Price DESC;";
                    queryCmd.Parameters.Add("@category", SqlDbType.NVarChar, 100).Value = category;
                    var qPrice = queryCmd.Parameters.Add("@minPrice", SqlDbType.Decimal);
                    qPrice.Precision = 18;
                    qPrice.Scale = 2;
                    qPrice.Value = minPrice;

                    await using var reader = await queryCmd.ExecuteReaderAsync(ct);
                    var idOrd = reader.GetOrdinal("Id");
                    var nameOrd = reader.GetOrdinal("Name");
                    var priceOrd = reader.GetOrdinal("Price");
                    var noteOrd = reader.GetOrdinal("Note");

                    while (await reader.ReadAsync(ct))
                    {
                        var note = reader.IsDBNull(noteOrd) ? null : reader.GetString(noteOrd);
                        results.Add(new ProductRow(reader.GetInt32(idOrd), reader.GetString(nameOrd), reader.GetDecimal(priceOrd), note));
                    }

                    return results;
                }

                public sealed record ProductRow(int Id, string Name, decimal Price, string? Note);
                ```

                > **Mẹo thực tế:** Với các câu truy vấn `SELECT` trả về nhiều dữ liệu LOB (`NVARCHAR(MAX)`, `VARBINARY(MAX)`), hãy truyền `CommandBehavior.SequentialAccess` và đọc tuần tự theo đúng thứ tự cột. Nếu bạn vẫn cần viết SQL thuần nhưng muốn bớt code lặp `GetOrdinal`, hãy cân nhắc **Dapper** — nó sinh ánh xạ siêu nhanh ngay trên `SqlCommand`/`SqlDataReader`.
                """,
            ContentMarkdownEn: """
                # ADO.NET: Parameterized Queries with `SqlCommand` and `SqlDataReader`

                When optimizing hot paths or running read-heavy reports without EF Core's change tracker overhead, `SqlCommand` and `SqlDataReader` give you direct control, fast streaming, and minimal memory allocations.

                ## 1. The Three Execution Modes

                - **`ExecuteNonQueryAsync`**: executes `INSERT`, `UPDATE`, or `DELETE` and returns affected row count.
                - **`ExecuteScalarAsync`**: returns the first column of the first row—ideal for `COUNT(*)` or `SUM(...)`.
                - **`ExecuteReaderAsync`**: opens a **forward-only, read-only** stream so rows can be processed one at a time without loading an entire table into memory.

                ## 2. Preventing SQL Injection & Plan-Cache Bloat

                **Never concatenate or interpolate** user input into `CommandText`. Always attach explicit, strongly typed parameters (`SqlDbType`, `Size`, `Precision`, `Scale`) rather than relying on `AddWithValue`:

                - Parameterization eliminates SQL injection by separating executable SQL syntax from user values.
                - Explicit `Size` (e.g., `NVarChar(100)`) lets SQL Server reuse a single cached query plan instead of compiling separate plans for every string length.

                ## 3. Reading Safely from `SqlDataReader`

                Cache column ordinals with `GetOrdinal` before the loop, guard nullable columns with `IsDBNull`, and dispose the reader promptly with `await using` because it keeps the connection busy until closed.

                ```csharp
                using System.Data;
                using Microsoft.Data.SqlClient;

                var connStr = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                    ?? throw new InvalidOperationException("Missing DB_CONNECTION_STRING environment variable.");

                await using var connection = new SqlConnection(connStr);
                await connection.OpenAsync();

                var rows = await FindProductsAsync(connection, category: "Books", minPrice: 10.00m, CancellationToken.None);
                foreach (var row in rows)
                {
                    Console.WriteLine($"#{row.Id} {row.Name} - {row.Price:C} ({row.Note ?? "N/A"})");
                }

                static async Task<List<ProductRow>> FindProductsAsync(
                    SqlConnection connection, string category, decimal minPrice, CancellationToken ct)
                {
                    await using var countCmd = connection.CreateCommand();
                    countCmd.CommandText = "SELECT COUNT(*) FROM Products WHERE Category = @category AND Price >= @minPrice;";
                    countCmd.Parameters.Add("@category", SqlDbType.NVarChar, 100).Value = category;
                    var priceParam = countCmd.Parameters.Add("@minPrice", SqlDbType.Decimal);
                    priceParam.Precision = 18;
                    priceParam.Scale = 2;
                    priceParam.Value = minPrice;

                    var total = Convert.ToInt32(await countCmd.ExecuteScalarAsync(ct));
                    var results = new List<ProductRow>(capacity: total);

                    await using var queryCmd = connection.CreateCommand();
                    queryCmd.CommandText =
                        "SELECT Id, Name, Price, Note FROM Products " +
                        "WHERE Category = @category AND Price >= @minPrice " +
                        "ORDER BY Price DESC;";
                    queryCmd.Parameters.Add("@category", SqlDbType.NVarChar, 100).Value = category;
                    var qPrice = queryCmd.Parameters.Add("@minPrice", SqlDbType.Decimal);
                    qPrice.Precision = 18;
                    qPrice.Scale = 2;
                    qPrice.Value = minPrice;

                    await using var reader = await queryCmd.ExecuteReaderAsync(ct);
                    var idOrd = reader.GetOrdinal("Id");
                    var nameOrd = reader.GetOrdinal("Name");
                    var priceOrd = reader.GetOrdinal("Price");
                    var noteOrd = reader.GetOrdinal("Note");

                    while (await reader.ReadAsync(ct))
                    {
                        var note = reader.IsDBNull(noteOrd) ? null : reader.GetString(noteOrd);
                        results.Add(new ProductRow(reader.GetInt32(idOrd), reader.GetString(nameOrd), reader.GetDecimal(priceOrd), note));
                    }

                    return results;
                }

                public sealed record ProductRow(int Id, string Name, decimal Price, string? Note);
                ```

                > **Practical tip:** When streaming large `NVARCHAR(MAX)` or `VARBINARY(MAX)` columns, pass `CommandBehavior.SequentialAccess` and read fields in column order. If you want raw SQL speed without boilerplate `GetOrdinal` mapping, **Dapper** emits fast object materializers right on top of `SqlCommand` and `SqlDataReader`.
                """),
    ];
}
