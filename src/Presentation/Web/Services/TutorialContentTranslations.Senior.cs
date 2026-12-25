namespace NET_Tutos.Services;

public static partial class TutorialContentTranslations
{
    private static readonly Dictionary<string, string> SeniorEnglishMarkdown = new(StringComparer.OrdinalIgnoreCase)
    {
        ["dsa-big-o-complexity-va-net-collections-internals"] = """
# Algorithmic Complexity Analysis (Big-O) & .NET Collections Internals

In senior software engineering, choosing a data structure goes beyond convenience—it is a trade-off between **Time Complexity**, **Space Complexity**, and **Garbage Collector (GC) Pressure**.

---

## 1. Core .NET Collection Complexity Reference Table

| Data Structure | Random Access | Search | Insert | Delete | Underlying Growth Mechanism |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`Array T[]`** | `O(1)` | `O(N)` | N/A (Fixed) | N/A | Cannot grow |
| **`List<T>`** | `O(1)` | `O(N)` | `O(1)` Amortized | `O(N)` | Automatically doubles capacity (x2) |
| **`Dictionary<TKey, TValue>`** | N/A | `O(1)` Average | `O(1)` Average | `O(1)` Average | Expands hash table to the next prime number |
| **`HashSet<T>`** | N/A | `O(1)` Average | `O(1)` Average | `O(1)` Average | Hash table without stored values |
| **`LinkedList<T>`** | `O(N)` | `O(N)` | `O(1)` with Node | `O(1)` with Node | Individual node objects on the Managed Heap |
| **`Queue<T>` / `Stack<T>`** | N/A | `O(N)` | `O(1)` Push/Enqueue | `O(1)` Pop/Dequeue | Circular buffer (x2) |

---

## 2. Anatomy of `List<T>` in CoreCLR

`List<T>` is essentially a wrapper around a fixed-size backing array `_items`.
When you call `list.Add(item)` and `_size == _items.Length`:

1. The CLR allocates a new array on the Managed Heap with double the capacity:
   `NewCapacity = (Capacity == 0) ? 4 : Capacity * 2;`
2. It calls the internal `Array.Copy` routine to move all elements into the new array.
3. The old array becomes garbage, awaiting collection by the GC.

```csharp
// SUBOPTIMAL: Triggers ~10 array reallocations and creates garbage for GC when adding 100,000 items
var badList = new List<int>();
for (int i = 0; i < 100_000; i++)
{
    badList.Add(i);
}

// SENIOR STANDARD: Allocates exactly once, zero reallocations!
var goodList = new List<int>(capacity: 100_000);
for (int i = 0; i < 100_000; i++)
{
    goodList.Add(i);
}
```

---

## 3. Internal Architecture of `Dictionary<TKey, TValue>`

`Dictionary` in .NET uses **Chaining with an Array** (avoiding LinkedList pointers in favor of array indices to optimize CPU cache locality). It relies on two primary arrays:
* `int[] _buckets`: Stores the index of the first entry in each hash chain.
* `Entry[] _entries`: Stores the actual data:
  ```csharp
  private struct Entry
  {
      public uint hashCode;
      public int next; // Points to the next element on a hash collision
      public TKey key;
      public TValue value;
  }
  ```

> [!IMPORTANT]
> **Golden Rule:** Always supply a custom `IEqualityComparer<TKey>` or implement `IEquatable<T>` for custom key types to avoid boxing/unboxing and hash performance degrading to $O(N)$.
""",

        ["dsa-two-pointers-sliding-window-prefix-sum-csharp"] = """
# Two Pointers, Sliding Window & Prefix Sum Techniques in C#

Array and string problems account for more than 40% of algorithmic interview questions at major tech companies. Using two nested loops at $O(N^2)$ typically leads to **Time Limit Exceeded (TLE)** errors.

---

## 1. Two Pointers Technique

### Case 1: Opposite-Direction Pointers (Left & Right)
Used when the array is sorted. We place `left = 0` and `right = arr.Length - 1`.

**Sample Problem (LeetCode 167 - Two Sum II):**
Find two numbers that add up to `target` in a sorted array.

```csharp
public static int[] TwoSumSorted(int[] numbers, int target)
{
    int left = 0;
    int right = numbers.Length - 1;

    while (left < right)
    {
        int sum = numbers[left] + numbers[right];
        if (sum == target)
        {
            return [left + 1, right + 1]; // Return 1-based indices
        }
        else if (sum < target)
        {
            left++; // Need a larger sum -> move left pointer right
        }
        else
        {
            right--; // Need a smaller sum -> move right pointer left
        }
    }

    return [];
}
```
* **Time Complexity:** `O(N)`
* **Space Complexity:** `O(1)`

---

## 2. Sliding Window Technique

Used for problems that ask for a contiguous subarray or substring satisfying a condition such as maximum length, minimum length, or no duplicate characters.

**Sample Problem (LeetCode 3 - Longest Substring Without Repeating Characters):**
Find the length of the longest substring without repeating characters.

```csharp
public static int LengthOfLongestSubstring(string s)
{
    if (string.IsNullOrEmpty(s)) return 0;

    var lastIndexMap = new Dictionary<char, int>();
    int maxLength = 0;
    int windowStart = 0;

    for (int windowEnd = 0; windowEnd < s.Length; windowEnd++)
    {
        char currentChar = s[windowEnd];

        // If the character already appeared inside the current window, shrink the window
        if (lastIndexMap.TryGetValue(currentChar, out int prevIndex) && prevIndex >= windowStart)
        {
            windowStart = prevIndex + 1;
        }

        lastIndexMap[currentChar] = windowEnd;
        maxLength = Math.Max(maxLength, windowEnd - windowStart + 1);
    }

    return maxLength;
}
```

---

## 3. Prefix Sum Technique

Prefix Sum lets you query the sum of elements in the range $[L, R]$ in `O(1)` time after `O(N)` preprocessing.

`Prefix[i] = arr[0] + arr[1] + ... + arr[i-1]`
`Sum(L, R) = Prefix[R + 1] - Prefix[L]`
""",

        ["dsa-monotonic-stack-queue-priorityqueue-csharp"] = """
# Monotonic Stack & PriorityQueue in Modern .NET

---

## 1. Monotonic Stack

A Monotonic Stack is a stack whose elements always remain sorted in ascending or descending order. It is the key to solving **Next Greater/Smaller Element** problems in linear time $O(N)$ instead of $O(N^2)$.

```csharp
public static int[] NextGreaterElements(int[] nums)
{
    int n = nums.Length;
    int[] result = new int[n];
    Array.Fill(result, -1);
    var stack = new Stack<int>(); // Stores indices

    for (int i = 0; i < n; i++)
    {
        while (stack.Count > 0 && nums[stack.Peek()] < nums[i])
        {
            int topIndex = stack.Pop();
            result[topIndex] = nums[i];
        }
        stack.Push(i);
    }

    return result;
}
```

---

## 2. `PriorityQueue<TElement, TPriority>` in C# 10 - 14

Before .NET 6, C# had no built-in standard Min-Heap/Max-Heap. Engineers had to fall back on `SortedSet<T>` (backed by a Red-Black Tree with significant overhead). Starting with .NET 6+, CoreCLR ships `PriorityQueue<TElement, TPriority>` implemented on a 4-ary Min-Heap with superior performance.

```csharp
// Find the K most frequent elements (Top K Frequent Elements)
public static IList<int> TopKFrequent(int[] nums, int k)
{
    var frequencies = new Dictionary<int, int>();
    foreach (var num in nums)
    {
        frequencies[num] = frequencies.GetValueOrDefault(num, 0) + 1;
    }

    // Min-Heap storing elements prioritized by their frequency
    var minHeap = new PriorityQueue<int, int>();

    foreach (var (val, count) in frequencies)
    {
        minHeap.Enqueue(val, count);
        if (minHeap.Count > k)
        {
            minHeap.Dequeue(); // Evict the element with the lowest frequency
        }
    }

    var result = new List<int>(k);
    while (minHeap.Count > 0)
    {
        result.Add(minHeap.Dequeue());
    }
    return result;
}
```
""",

        ["dsa-linkedlist-binary-tree-bfs-dfs-csharp"] = """
# Binary Tree Structure & BFS/DFS Traversal in C#

---

## 1. Modern Binary Tree Node Definition in C#

```csharp
public sealed class TreeNode<T>
{
    public T Value { get; set; }
    public TreeNode<T>? Left { get; set; }
    public TreeNode<T>? Right { get; set; }

    public TreeNode(T value, TreeNode<T>? left = null, TreeNode<T>? right = null)
    {
        Value = value;
        Left = left;
        Right = right;
    }
}
```

---

## 2. Breadth-First Search (BFS) Tree Traversal

BFS traverses a tree level by level (level-order). The essential data structure is **`Queue<T>`**.

```csharp
public static List<List<T>> LevelOrderTraversal<T>(TreeNode<T>? root)
{
    var result = new List<List<T>>();
    if (root == null) return result;

    var queue = new Queue<TreeNode<T>>();
    queue.Enqueue(root);

    while (queue.Count > 0)
    {
        int levelSize = queue.Count;
        var currentLevel = new List<T>(levelSize);

        for (int i = 0; i < levelSize; i++)
        {
            var node = queue.Dequeue();
            currentLevel.Add(node.Value);

            if (node.Left != null) queue.Enqueue(node.Left);
            if (node.Right != null) queue.Enqueue(node.Right);
        }

        result.Add(currentLevel);
    }

    return result;
}
```

---

## 3. Depth-First Search (DFS) Tree Traversal

DFS explores down to leaf nodes before backtracking. There are three primary traversal orders:
* **Pre-order:** Root → Left → Right
* **In-order (crucial for Binary Search Trees):** Left → Root → Right (produces elements in ascending order!)
* **Post-order:** Left → Right → Root
""",

        ["dsa-dynamic-programming-memoization-tabulation-csharp"] = """
# The Art of Dynamic Programming (DP) in C#

Dynamic Programming (DP) optimizes problems by breaking a large problem into overlapping subproblems that exhibit optimal substructure.

---

## 1. Two Core Approaches

```
┌────────────────────────────────────────────────────────┐
│               DYNAMIC PROGRAMMING (DP)                 │
├──────────────────────────┬─────────────────────────────┤
│ 1. Top-Down (Memoization)│ Recursion with memoization  │
│ 2. Bottom-Up (Tabulation)│ Loop filling a DP table     │
└──────────────────────────┴─────────────────────────────┘
```

---

## 2. Coin Change Problem (LeetCode 322)

Given coins of different denominations and a total `amount`, find the fewest number of coins needed to make up that amount.

```csharp
public static int CoinChange(int[] coins, int amount)
{
    // dp[i] stores the minimum number of coins required to make amount i
    int[] dp = new int[amount + 1];
    Array.Fill(dp, amount + 1); // Initialize with an effectively infinite value
    dp[0] = 0; // Making amount 0 requires 0 coins

    for (int i = 1; i <= amount; i++)
    {
        foreach (int coin in coins)
        {
            if (i - coin >= 0)
            {
                dp[i] = Math.Min(dp[i], dp[i - coin] + 1);
            }
        }
    }

    return dp[amount] > amount ? -1 : dp[amount];
}
```
* **Time Complexity:** `O(N * amount)` where N is the number of coins.
* **Space Complexity:** `O(amount)`.
""",

        ["dsa-graph-algorithms-dijkstra-topological-sort-dsu-csharp"] = """
# Practical Graph Algorithms in .NET 10

---

## 1. Graph Representation in C#

In enterprise C#, the most common way to represent a graph is an **Adjacency List** using `Dictionary<TNode, List<(TNode Neighbor, int Weight)>>`.

---

## 2. Dijkstra's Shortest Path Algorithm

Using .NET 10's `PriorityQueue<int, int>` reduces time complexity to `O((E + V) * log V)`.

```csharp
public static int[] Dijkstra(int totalNodes, List<(int U, int V, int Weight)> edges, int startNode)
{
    var graph = new Dictionary<int, List<(int To, int Weight)>>();
    for (int i = 0; i < totalNodes; i++) graph[i] = [];

    foreach (var (u, v, w) in edges)
    {
        graph[u].Add((v, w));
        graph[v].Add((u, w)); // Undirected graph
    }

    int[] distances = new int[totalNodes];
    Array.Fill(distances, int.MaxValue);
    distances[startNode] = 0;

    var pq = new PriorityQueue<int, int>();
    pq.Enqueue(startNode, 0);

    while (pq.Count > 0)
    {
        pq.TryDequeue(out int u, out int currentDist);
        if (currentDist > distances[u]) continue;

        foreach (var (v, weight) in graph[u])
        {
            if (distances[u] + weight < distances[v])
            {
                distances[v] = distances[u] + weight;
                pq.Enqueue(v, distances[v]);
            }
        }
    }

    return distances;
}
```
""",

        ["design-patterns-creational-singleton-factory-builder-dotnet"] = """
# Creational Design Patterns in .NET

---

## 1. Thread-safe Singleton with `Lazy<T>`

In .NET, the cleanest and safest way to implement a thread-safe Singleton without bulky `lock` boilerplate is `System.Lazy<T>`.

```csharp
public sealed class CacheManager
{
    private static readonly Lazy<CacheManager> _instance = 
        new(() => new CacheManager(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static CacheManager Instance => _instance.Value;

    private CacheManager()
    {
        // Initialize heavy cache resources
    }

    public void Set(string key, object value) { /* ... */ }
}
```

---

## 2. Fluent Builder Pattern

The Builder pattern separates constructing a complex object from its representation, making call sites far more readable than passing 10 parameters into a constructor.

```csharp
public sealed class HttpClientRequest
{
    public string Url { get; init; } = string.Empty;
    public HttpMethod Method { get; init; } = HttpMethod.Get;
    public Dictionary<string, string> Headers { get; init; } = [];
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
}

public sealed class RequestBuilder
{
    private readonly HttpClientRequest _req = new();

    public RequestBuilder To(string url)
    {
        return this;
    }

    public RequestBuilder WithHeader(string key, string value)
    {
        _req.Headers[key] = value;
        return this;
    }

    public RequestBuilder WithTimeout(TimeSpan timeout)
    {
        return this;
    }

    public HttpClientRequest Build() => _req;
}
```
""",

        ["design-patterns-structural-adapter-decorator-facade-proxy"] = """
# Structural Design Patterns in .NET

---

## 1. Decorator Pattern with Dependency Injection

The Decorator pattern lets you attach new behavior to an object without modifying its original source code (following the Open/Closed Principle).

Example: Wrapping an `IWeatherService` with a caching layer:

```csharp
public interface IWeatherService
{
    Task<string> GetForecastAsync(string city);
}

public class WeatherService : IWeatherService
{
    public async Task<string> GetForecastAsync(string city)
    {
        // Call the actual weather API
        return await Task.FromResult($"Sunny in {city}");
    }
}

// CACHING DECORATOR:
public class CachedWeatherService : IWeatherService
{
    private readonly IWeatherService _inner;
    private readonly IMemoryCache _cache;

    public CachedWeatherService(IWeatherService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<string> GetForecastAsync(string city)
    {
        return await _cache.GetOrCreateAsync($"weather:{city}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return await _inner.GetForecastAsync(city);
        }) ?? string.Empty;
    }
}
```
""",

        ["design-patterns-behavioral-strategy-observer-command"] = """
# Behavioral Design Patterns

---

## 1. Strategy Pattern with Keyed Services in .NET 8/9/10

Instead of writing a sprawling `switch` statement to handle payment methods, apply the Strategy Pattern:

```csharp
public interface IPaymentStrategy
{
    Task<bool> ProcessPaymentAsync(decimal amount);
}

public class MoMoPaymentStrategy : IPaymentStrategy { /* ... */ }
public class VnpayPaymentStrategy : IPaymentStrategy { /* ... */ }
public class StripePaymentStrategy : IPaymentStrategy { /* ... */ }

// Register Keyed DI in Program.cs:
builder.Services.AddKeyedScoped<IPaymentStrategy, MoMoPaymentStrategy>("momo");
builder.Services.AddKeyedScoped<IPaymentStrategy, VnpayPaymentStrategy>("vnpay");
builder.Services.AddKeyedScoped<IPaymentStrategy, StripePaymentStrategy>("stripe");

// Inject the Strategy directly into the endpoint:
app.MapPost("/pay", async ([FromKeyedServices("momo")] IPaymentStrategy payment, decimal amount) =>
{
    return await payment.ProcessPaymentAsync(amount);
});
```
""",

        ["enterprise-patterns-repository-unit-of-work-specification"] = """
# Repository, Unit of Work & Specification Pattern

---

## 1. EF Core's `DbContext` Is Already a Unit of Work!

`DbContext` in EF Core already combines both patterns out of the box:
* **Repository:** `DbSet<T>` acts as an abstracted data repository.
* **Unit of Work:** `DbContext.SaveChangesAsync()` batches all changes into a single database transaction.

When should you add an extra Repository wrapper? When you need to completely hide EF Core from the Domain Layer or write unit tests against purely in-memory mocked data.
""",

        ["cqrs-mediator-pattern-mediatr-pipeline-behaviors"] = """
# CQRS & Mediator Pattern Architecture with MediatR

---

## 1. What is CQRS?

**Command Query Responsibility Segregation (CQRS)** clearly separates two execution paths:
* **Commands:** Operations that mutate system state (Create, Update, Delete)—they should not return complex payloads.
* **Queries:** Pure read-only operations—they never mutate system state.

```
                  ┌──────────────┐
                  │ HTTP Request │
                  └──────┬───────┘
                         │
          ┌──────────────┴──────────────┐
          ▼                             ▼
   ┌──────────────┐              ┌──────────────┐
   │   COMMAND    │              │    QUERY     │
   │(Write/Delete)│              │ (Read data)  │
   └──────┬───────┘              └──────┬───────┘
          │                             │
          ▼                             ▼
   ┌──────────────┐              ┌──────────────┐
   │   MediatR    │              │ AsNoTracking │
   │   Handler    │              │  or Dapper   │
   └──────────────┘              └──────────────┘
```
""",

        ["clean-architecture-domain-driven-design-ddd-dotnet"] = """
# Clean Architecture & Domain-Driven Design (DDD)

---

## 1. Layers in Clean Architecture

All dependencies always point inward toward the core layer:

```
[ Presentation (Web / API) ] ────────┐
                                     ▼
[ Infrastructure (EF Core, Redis) ] ───► [ Application (UseCases, CQRS) ]
                                                      │
                                                      ▼
                                           [ Domain (Entities, Value Objects) ]
```

* **Domain Core:** Contains pure C# Entities, Value Objects, Domain Events, and Enums. References no external libraries or databases.
* **Application Layer:** Contains concrete business workflows (Use Cases, CQRS Handlers, DTOs, Interfaces).
* **Infrastructure Layer:** Implements interfaces declared in Application (EF Core `DbContext`, Redis Cache, RabbitMQ Bus, Email Sender).
* **Presentation Layer:** Request entry points (Minimal APIs, Controllers, SignalR Hubs).
""",

        ["ket-hop-efcore-va-dapper-micro-orm-high-throughput"] = """
# Hybrid Architecture: EF Core (Write Path) & Dapper (High-Throughput Read Path)

---

## 1. Why Combine EF Core & Dapper?

EF Core excels at managing migrations, change tracking, and executing write logic with strong data integrity. However, for complex reporting queries, joins across dozens of tables, or streaming hundreds of thousands of rows to clients, Dapper delivers performance close to raw ADO.NET.

```csharp
public sealed class OrderReportingRepository
{
    private readonly AppDbContext _context;

    public OrderReportingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrderReportDto>> GetTopOrdersAsync(int limit)
    {
        // Reuse the existing DbConnection from EF Core
        var connection = _context.Database.GetDbConnection();

        const string sql = @"
            SELECT o.Id, o.TotalAmount, c.FullName, o.CreatedAt
            FROM Orders o
            INNER JOIN Customers c ON o.CustomerId = c.Id
            ORDER BY o.TotalAmount DESC
            LIMIT @Limit";

        return await connection.QueryAsync<OrderReportDto>(sql, new { Limit = limit });
    }
}
```
""",

        ["efcore-interceptors-soft-delete-audit-logging-multitenancy"] = """
# Advanced EF Core: Interceptors, Audit Logging & Multi-Tenancy

---

## 1. `SaveChangesInterceptor` to Populate Audit Fields Automatically

```csharp
public sealed class AuditInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null) return base.SavingChangesAsync(eventData, result, cancellationToken);

        var entries = context.ChangeTracker.Entries<IAuditableEntity>();
        var now = DateTime.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
```
""",

        ["kien-truc-microservices-bounded-contexts-yarp-gateway"] = """
# Microservices Architecture & YARP API Gateway in .NET 10

---

## 1. Why Move from Monolith to Microservices?

Microservices enable engineering teams to ship with independent deployment, fault isolation, and flexible scaling per service.

---

## 2. Configuring YARP (Yet Another Reverse Proxy) in .NET 10

YARP is a high-performance reverse proxy library built by Microsoft directly on top of Kestrel.

```json
{
  "ReverseProxy": {
    "Routes": {
      "catalog-route": {
        "ClusterId": "catalog-cluster",
        "Match": {
          "Path": "/api/v1/catalog/{**catch-all}"
        }
      }
    },
    "Clusters": {
      "catalog-cluster": {
        "Destinations": {
          "catalog-srv-1": {
            "Address": "http://catalog-service:8080"
          }
        }
      }
    }
  }
}
```
""",

        ["event-driven-architecture-rabbitmq-kafka-trieu-request"] = """
# Event-Driven Architecture: RabbitMQ vs Apache Kafka

When a system scales to millions of users and millions of requests per minute, choosing the right message broker determines the survival of the entire infrastructure.

---

## 1. In-Depth Technical Comparison

| Criterion | RabbitMQ (Message Broker) | Apache Kafka (Event Streaming Platform) |
| :--- | :--- | :--- |
| **Core Architecture** | Manages queues in RAM; tracks state per message | Append-only commit log written sequentially to disk |
| **Throughput** | 20,000 - 50,000 msg/sec | 500,000 - 2,000,000+ msg/sec |
| **Latency** | Ultra-low (microseconds / sub-millisecond) | Low (around 2 - 10 milliseconds due to batching) |
| **Message Consumption** | Removes message from queue immediately after consumer ACK | Persists per retention policy; freely replayable |
| **Routing Flexibility** | Very flexible (Direct, Fanout, Topic, Headers exchanges) | Simple routing via partition key |
| **Best Use Cases** | Business workflows, submissions, scoring, certificate issuance | Telemetry, clickstreams, logs, keystrokes, IoT streams |

---

## 2. Enterprise Hybrid Architecture Pattern

* **Kafka:** Acts as the ingestion gateway—absorbing the full stream of raw data (logs, metrics, telemetry).
* **RabbitMQ:** Orchestrates precise business workflows with Dead-Letter Queues (DLQ) and per-transaction retries.
""",

        ["masstransit-microservices-pub-sub-dlq-outbox-pattern"] = """
# MassTransit & Transactional Outbox Pattern

---

## 1. The Dual-Write Problem in Distributed Systems

When saving data to a database and publishing an event to a message broker:
* If the DB commit succeeds but the broker crashes → the event is lost!
* If publishing the event succeeds but the DB commit fails → data becomes inconsistent!

## 2. Solution: Transactional Outbox Pattern

The Outbox Pattern writes the message into an `OutboxMessages` table inside the exact same transaction as the business data. A background worker polls the outbox table and publishes messages to the broker with **At-Least-Once Delivery**.
""",

        ["inter-service-grpc-protobuf-streaming-dotnet10"] = """
# High-Performance Communication with gRPC in .NET 10

---

## 1. Why Is gRPC 5 to 10 Times Faster Than REST JSON?

* **Protobuf Binary Protocol:** Data is serialized into compact byte payloads that are much smaller than JSON text.
* **HTTP/2 Multiplexing:** Thousands of requests can run concurrently over a single TCP connection without Head-of-Line blocking.
""",

        ["distributed-resilience-polly-circuit-breaker-backoff"] = """
# Building Resilience with Polly v8

---

## 1. The Three States of a Circuit Breaker

```
   [ CLOSED ] ──(Failures exceed threshold)──► [ OPEN ] (Circuit open, fail fast immediately)
       ▲                                           │
       │                                           ▼ (Cooldown period expires)
   (Success) ◄── [ HALF-OPEN ] ◄───────────────────┘
```
""",

        ["distributed-observability-opentelemetry-prometheus-grafana"] = """
# Distributed Observability with OpenTelemetry

---

## 1. Standard Distributed Monitoring Framework

* **Tracing:** Follow the lifecycle of a request across YARP Gateway → Microservices → Database → Message Broker using a single `TraceId`.
* **Metrics:** Track quantitative indicators: Requests Per Second, Error Rate, GC Pauses, and Queue Depth.
* **Logging:** Structured logging with Serilog enriched with the `TraceId`.
""",

        ["quan-ly-bo-nho-gc-clr-internals-gen0-gen1-gen2-loh"] = """
# CLR Memory Internals & Garbage Collection

---

## 1. Generational GC Architecture

* **Generation 0 (Gen 0):** Holds newly allocated short-lived objects (local variables, temporary strings). Collections are ultra-fast (< 1ms).
* **Generation 1 (Gen 1):** A buffer holding objects that survived a Gen 0 collection.
* **Generation 2 (Gen 2):** Holds long-lived objects (singletons, app caches, `DbContext` pools). Collections are the most expensive (Full GC).
* **Large Object Heap (LOH):** Holds arrays/objects ≥ 85,000 bytes. Not compacted by default to avoid high CPU overhead.
""",

        ["high-performance-csharp-span-memory-ref-struct-arraypool"] = """
# Zero-Allocation Programming in C#

---

## 1. Comparing `string.Substring()` vs `ReadOnlySpan<char>`

```csharp
string text = "2026-11-04T22:30:00";

// Old approach: Causes 3 new string allocations on the Managed Heap
string yearStr = text.Substring(0, 4);

// Senior approach: Zero allocation, slices directly into the original memory!
ReadOnlySpan<char> span = text.AsSpan();
ReadOnlySpan<char> yearSpan = span.Slice(0, 4);
int year = int.Parse(yearSpan);
```
""",

        ["micro-benchmarking-voi-benchmarkdotnet-toi-uu-thuat-toan"] = """
# Performance Micro-Benchmarking with BenchmarkDotNet

When optimizing core algorithms or libraries, never rely on `Stopwatch` because results are skewed by JIT warmup and OS background threads.

```csharp
[MemoryDiagnoser]
public class StringConcatBenchmark
{
    [Benchmark(Baseline = true)]
    public string UsePlusOperator()
    {
        string s = "";
        for (int i = 0; i < 100; i++) s += i.ToString();
        return s;
    }

    [Benchmark]
    public string UseStringBuilder()
    {
        var sb = new StringBuilder(500);
        for (int i = 0; i < 100; i++) sb.Append(i);
        return sb.ToString();
    }
}
```
""",

        ["chan-doan-production-dotnet-dump-trace-memory-leak-investigation"] = """
# Production Incident Diagnostics with .NET CLI Tools

---

## 1. Standard Diagnostic Toolset

* **`dotnet-counters`:** Real-time monitoring of CPU %, GC heap size, and ThreadPool count.
* **`dotnet-dump`:** Captures a full process memory snapshot without stopping the application.
* **`dotnet-trace`:** Records CPU call-tree traces to investigate performance bottlenecks.

## 2. Common SOS Commands When Inspecting a Dump

```bash
# Analyze which object types consume the most memory on the heap:
!dumpheap -stat

# Trace reference chains preventing an object from being collected (leak root cause):
!gcroot <memory_address>
```
""",

        ["container-hoa-docker-trien-khai-kubernetes-helm-chart"] = """
# Containerization & Kubernetes Helm Deployment in .NET 10

---

## 1. Optimized Multi-Stage Dockerfile for .NET 10

```dockerfile
# Build stage with the full SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Ultra-light runtime stage with Chiseled Ubuntu (no shell, hardened security)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "web.dll"]
```
"""
    };
}
