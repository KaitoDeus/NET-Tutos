namespace NET_Tutos.Services;

public static partial class TutorialContentTranslations
{
    private static readonly Dictionary<string, string> Additional2EnglishMarkdown = new(StringComparer.OrdinalIgnoreCase)
    {
        ["da-luong-song-song-task-parallel-library-channels-cancellation"] = """
# Parallel & Concurrent Programming in .NET

Leveraging multi-core CPU architectures is the key to building high-throughput backends capable of processing millions of records or large datasets.

---

## 1. Concurrency vs Parallelism

- **Concurrency**: Multiple tasks make progress interleaved over time (for example, `async/await` waiting on network I/O or a database).
- **Parallelism**: Multiple tasks genuinely execute at the same time on different physical CPU cores (CPU-bound tasks).

---

## 2. Task Parallel Library (TPL) & `Parallel.ForEachAsync`

When you need to process thousands of heavy tasks at once while capping the number of concurrent operations:

```csharp
var urlList = new List<string> { "url1", "url2", "url3", /* ... 1000 urls */ };

// Limit to at most 4 parallel tasks at a time (avoids saturating the network):
var parallelOptions = new ParallelOptions
{
    MaxDegreeOfParallelism = 4
};

await Parallel.ForEachAsync(urlList, parallelOptions, async (url, token) =>
{
    using var client = new HttpClient();
    var response = await client.GetStringAsync(url, token);
    Console.WriteLine($"Finished downloading {url} ({response.Length} characters)");
});
```

---

## 3. Safe Task Cancellation with `CancellationToken`

In web applications, when a user cancels a request or closes the browser, background work on the server should stop immediately to free CPU and memory resources:

```csharp
public async Task ProcessHeavyDataAsync(CancellationToken cancellationToken)
{
    for (int i = 0; i < 100; i++)
    {
        // Check whether cancellation has been requested:
        cancellationToken.ThrowIfCancellationRequested();

        await Task.Delay(500, cancellationToken);
        Console.WriteLine($"Processed step {i + 1}/100");
    }
}

// The caller can cancel after 2 seconds:
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
try
{
    await ProcessHeavyDataAsync(cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Task was safely canceled!");
}
```

---

## 4. High-Speed Producer-Consumer Pattern with `System.Threading.Channels`

`Channel<T>` is the premier queue primitive in .NET for safely passing data between threads:

```csharp
using System.Threading.Channels;

// Create a Channel bounded to a capacity of 100 items (Backpressure)
var channel = Channel.CreateBounded<int>(100);

// Producer (pushes data in)
var producerTask = Task.Run(async () =>
{
    for (int i = 1; i <= 10; i++)
    {
        await channel.Writer.WriteAsync(i);
        Console.WriteLine($"[Producer] Enqueued item {i}");
    }
    channel.Writer.Complete(); // Signal that production is finished
});

// Consumer (processes data)
var consumerTask = Task.Run(async () =>
{
    await foreach (var item in channel.Reader.ReadAllAsync())
    {
        Console.WriteLine($"[Consumer] Processed item {item}");
        await Task.Delay(100);
    }
});

await Task.WhenAll(producerTask, consumerTask);
```
""",
        ["thiet-ke-quan-he-du-lieu-ef-core-fluent-api"] = """
# Designing Data Relationships with EF Core Fluent API

In enterprise software projects, relationships between database tables can be complex. Although Data Annotations (`[ForeignKey]`) are convenient, the **Fluent API** inside `OnModelCreating` is the gold standard for configuring relationships decoupled from your Domain Model.

---

## 1. One-to-Many Relationship (1-N)

This is the most common relationship (for example, one Category has many Tutorials):

```csharp
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public ICollection<Tutorial> Tutorials { get; set; } = new List<Tutorial>();
}

public class Tutorial
{
    public int Id { get; set; }
    public string Title { get; set; } = "";

    public int CategoryId { get; set; } // Foreign key
    public Category Category { get; set; } = null!;
}

// Configure in DbContext:
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Tutorial>()
        .HasOne(t => t.Category)
        .WithMany(c => c.Tutorials)
        .HasForeignKey(t => t.CategoryId)
        .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a category if it still has tutorials
}
```

---

## 2. Many-to-Many Relationship (N-N)

Starting in EF Core 5.0+, a Many-to-Many relationship does not require manually defining a join entity when no extra fields are needed:

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public ICollection<Student> Students { get; set; } = new List<Student>();
}

// EF Core automatically generates the CourseStudent join table:
modelBuilder.Entity<Student>()
    .HasMany(s => s.Courses)
    .WithMany(c => c.Students);
```

When the join table needs additional columns (for example, `EnrolledAt`, `Score`), create an explicit join entity:

```csharp
public class Enrollment
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
}

// Configure the composite primary key:
modelBuilder.Entity<Enrollment>()
    .HasKey(e => new { e.StudentId, e.CourseId });
```

---

## 3. Cascade Delete Behaviors (`DeleteBehavior`)

| DeleteBehavior | Behavior when the parent record is deleted |
| :--- | :--- |
| **`Cascade`** | Automatically deletes all related child records. |
| **`Restrict`** | Blocks deleting the parent record if related child records still exist. |
| **`SetNull`** | Sets the foreign key value of related child records to `null`. |
| **`NoAction`** | Takes no action and lets the database decide whether to throw an exception. |
""",
        ["toi-uu-truy-van-hieu-nang-ef-core-asnotracking-loading"] = """
# Optimizing EF Core Query Performance

An ORM provides huge convenience, but without understanding how EF Core translates LINQ into SQL, your application can become sluggish, consume excessive RAM, and overload the database.

---

## 1. Optimizing Read-Only Queries with `.AsNoTracking()`

By default, EF Core tracks the state (Change Tracking) of every loaded entity in preparation for `SaveChanges()`. This costs CPU and RAM to store snapshots.

For APIs or web pages that only display data:

```csharp
// Speeds up queries by 2x to 4x and cuts RAM usage by 50%:
var tutorials = await context.Tutorials
    .AsNoTracking()
    .Where(t => t.IsFeatured)
    .ToListAsync();
```

---

## 2. The N+1 Query Problem and Eager Loading

The N+1 bug happens when you load categories in 1 query, then loop through each item and trigger an extra query for related details (N additional queries):

```csharp
// DANGEROUS N+1 QUERY MISTAKE:
var categories = await context.Categories.ToListAsync(); // 1 query
foreach (var c in categories)
{
    // EVERY ITERATION SENDS 1 QUERY TO THE DATABASE! (N queries)
    Console.WriteLine(c.Tutorials.Count);
}

// SOLUTION: EAGER LOADING WITH .Include()
// Sends just a single SQL JOIN query:
var optimizedCategories = await context.Categories
    .Include(c => c.Tutorials)
        .ThenInclude(t => t.QuizQuestions)
    .AsNoTracking()
    .ToListAsync();
```

---

## 3. Preventing Data Explosion with Split Queries (`.AsSplitQuery()`)

When you `Include` multiple collection navigations, a single `SQL JOIN` multiplies rows via a Cartesian Product, which can inflate the data transferred over the network by 100x.

```csharp
// EF Core splits this into clean, smaller SELECT statements:
var orders = await context.Orders
    .Include(o => o.OrderItems)
    .Include(o => o.ShippingAddresses)
    .AsSplitQuery() // Splits into 3 fast, compact queries!
    .ToListAsync();
```

---

## 4. DTO Projection with `.Select()`

The most effective optimization is not loading the entire entity and hiding extra fields later, but selecting only the exact columns the UI needs:

```csharp
// Generates only: SELECT Id, Title FROM Tutorials
var dtoResult = await context.Tutorials
    .Where(t => t.CategoryId == 1)
    .Select(t => new TutorialSummaryDto
    {
        Id = t.Id,
        Title = t.Title
    })
    .ToListAsync();
```
""",
        ["transactions-concurrency-control-repository-pattern-ef-core"] = """
# Transactions, Concurrency Control & Repository Pattern in EF Core

In financial, banking, and ticketing systems, two users updating the same record at the exact same moment is an everyday occurrence.

---

## 1. Manual Database Transactions with EF Core

By default, EF Core's `SaveChangesAsync()` automatically wraps its operations in an atomic transaction. However, when you need to coordinate multiple `SaveChangesAsync()` calls or multiple data sources:

```csharp
using var transaction = await context.Database.BeginTransactionAsync();
try
{
    // 1. Debit the sender's account
    accountA.Balance -= 500_000;
    await context.SaveChangesAsync();

    // 2. Credit the recipient's account
    accountB.Balance += 500_000;
    await context.SaveChangesAsync();

    // 3. Commit the transaction
    await transaction.CommitAsync();
}
catch (Exception)
{
    // Automatically roll back if any error occurs
    await transaction.RollbackAsync();
    throw;
}
```

---

## 2. Handling Concurrent Conflicts (Optimistic Concurrency Control)

Prevent blind overwrites (Lost Updates) by using a `RowVersion` version token:

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int StockQuantity { get; set; }

    // Auto-incrementing SQL version control token:
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
}

// When updating:
try
{
    product.StockQuantity -= 1;
    await context.SaveChangesAsync();
}
catch (DbUpdateConcurrencyException ex)
{
    Console.WriteLine("Another user just purchased this product first! Please refresh the page.");
}
```

---

## 3. Should You Use Repository & Unit of Work Patterns with EF Core?

`DbContext` and `DbSet` in EF Core **ALREADY ARE** a complete Unit of Work and Repository implementation. Writing an extra Repository wrapper on top often leads to over-abstraction and hides the powerful capabilities of LINQ (`IQueryable`). The modern recommendation is to use `DbContext` directly or write focused Extension Methods.
""",
        ["minimal-apis-aspnet-core-high-performance-endpoints"] = """
# Minimal APIs in ASP.NET Core

From .NET 6 through .NET 10, **Minimal APIs** have become the top choice for Microservices and Cloud-native APIs thanks to their concise structure, fast startup, and superior request-handling performance compared to traditional Controllers.

---

## 1. Comparing Minimal APIs vs Controllers

- **Controllers**: The traditional model built on inheriting from `ControllerBase`, heavier to initialize and requiring more boilerplate files.
- **Minimal APIs**: Declare endpoints directly on `WebApplication` using lambda expressions, delivering ~20-30% higher throughput and fitting Microservices exceptionally well.

---

## 2. CRUD Syntax with Minimal APIs

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// GET list
app.MapGet("/api/todos", async (AppDbContext db) =>
    await db.Todos.ToListAsync());

// GET by ID
app.MapGet("/api/todos/{id:int}", async (int id, AppDbContext db) =>
    await db.Todos.FindAsync(id) is Todo item
        ? Results.Ok(item)
        : Results.NotFound());

// POST create new item
app.MapPost("/api/todos", async (Todo todo, AppDbContext db) =>
{
    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/api/todos/{todo.Id}", todo);
});

app.Run();
```

---

## 3. Returning Strongly Typed Responses with `TypedResults`

In .NET 8/9/10, prefer `TypedResults` over `Results` to support direct unit testing and automatically generate accurate OpenAPI/Swagger schemas:

```csharp
app.MapGet("/users/{id}", async Task<Results<Ok<UserDto>, NotFound>> (int id, IUserService service) =>
{
    var user = await service.GetByIdAsync(id);
    return user != null ? TypedResults.Ok(user) : TypedResults.NotFound();
});
```

---

## 4. Organizing Routes with `MapGroup()`

To keep `Program.cs` from ballooning to thousands of lines, use Route Groups to organize endpoints sharing a common prefix:

```csharp
var productGroup = app.MapGroup("/api/products")
    .RequireAuthorization() // Protect the entire group with Auth
    .WithTags("Products"); // Group under Products in Swagger

productGroup.MapGet("", GetAllProducts);
productGroup.MapPost("", CreateProduct);
```
""",
        ["xac-thuc-phan-quyen-aspnet-core-jwt-bearer-identity-rbac"] = """
# Authentication & Authorization in ASP.NET Core

Security is a critical requirement for any software system. In ASP.NET Core, these two concepts are clearly separated:
- **Authentication**: Identifies who the user is (Who are you?).
- **Authorization**: Determines what access permissions the user has (What are you allowed to do?).

---

## 1. JSON Web Token (JWT) Structure

JWT is an open standard (RFC 7519) defining a compact, secure JSON format consisting of 3 dot-separated (`.`) parts:

```
┌─────────────────────────────────────────────────────────────┐
│                  JSON WEB TOKEN STRUCTURE                   │
├─────────────────┬───────────────────┬───────────────────────┤
│ Header          │ Payload           │ Signature             │
├─────────────────┼───────────────────┼───────────────────────┤
│ Signing         │ Claims data       │ Secret signature      │
│ algorithm       │ (UserId, Email,   │ (HMACSHA256 with the  │
│ (HS256)         │ Roles, Expire)    │ server's Secret Key)  │
└─────────────────┴───────────────────┴───────────────────────┘
```

---

## 2. Configuring JWT Bearer in `Program.cs`

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication(); // MUST COME BEFORE UseAuthorization
app.UseAuthorization();
```

---

## 3. Role-Based Access Control (RBAC)

Apply the `[Authorize]` attribute on Controllers or Minimal APIs:

```csharp
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    // Any authenticated user can access this endpoint
    [Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile() => Ok(User.Identity?.Name);

    // ONLY THE ADMIN ROLE IS ALLOWED TO ACCESS THIS ENDPOINT
    [Authorize(Roles = "Admin")]
    [HttpDelete("delete-user/{id}")]
    public IActionResult DeleteUser(int id) => Ok($"Deleted user {id}");
}
```
""",
        ["logging-caching-toi-uu-hieu-nang-web-api-serilog-redis"] = """
# Logging, Caching & Web API Performance Optimization

When deploying an application to Production handling millions of users, two factors decide whether your system survives: **Observability (through Logging)** and **Response Speed (through Caching)**.

---

## 1. Structured Logging with Serilog

Traditional `Console.WriteLine` emits unstructured text that cannot easily be searched or aggregated in centralized tools like Seq, Elasticsearch, or Grafana. **Structured Logging** stores logs as structured JSON properties:

```csharp
// PROPER STRUCTURED LOGGING:
logger.LogInformation("User {UserId} placed order {OrderId} for {TotalAmount:C}",
    user.Id, order.Id, order.TotalAmount);
```

---

## 2. Caching: In-Memory vs Distributed Cache (Redis)

```
┌─────────────────────────────────────────────────────────────┐
│                   .NET CACHING STRATEGIES                   │
├───────────────────┬─────────────────────────────────────────┤
│ IMemoryCache      │ Stored in the current Web Server's RAM. │
│                   │ Ultra-fast (< 1ms), lost on restart.    │
│                   │ Not synced across multiple servers.     │
├───────────────────┼─────────────────────────────────────────┤
│ IDistributedCache │ Stored in a standalone Redis cluster.   │
│ (Redis)           │ Data persists beyond the Web Server.    │
│                   │ Standard for Microservices & K8s.       │
└───────────────────┴─────────────────────────────────────────┘
```

Using `IMemoryCache`:
```csharp
public async Task<List<Product>> GetProductsAsync(IMemoryCache cache, AppDbContext db)
{
    return await cache.GetOrCreateAsync("product_list", async entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
        entry.SlidingExpiration = TimeSpan.FromMinutes(2);
        return await db.Products.AsNoTracking().ToListAsync();
    }) ?? new();
}
```

---

## 3. Output Caching in .NET 8/9/10

**Output Caching** lets you cache an entire HTTP response without executing the endpoint or controller logic:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOutputCache(options =>
{
    options.AddBasePolicy(p => p.Expire(TimeSpan.FromMinutes(5)));
});

var app = builder.Build();
app.UseOutputCache();

// This endpoint caches its entire response for 60 seconds:
app.MapGet("/api/news", () => GetLatestNews())
   .CacheOutput(p => p.Expire(TimeSpan.FromSeconds(60)));
```
"""
    };
}
