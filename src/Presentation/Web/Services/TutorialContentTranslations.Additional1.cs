namespace NET_Tutos.Services;

public static partial class TutorialContentTranslations
{
    private static readonly Dictionary<string, string> Additional1EnglishMarkdown = new(StringComparer.OrdinalIgnoreCase)
    {
        ["phuong-thuc-va-tham-so-trong-csharp-ref-out-in-params"] = """
# Methods & Parameter Passing Techniques in C#

A method is a block of code that performs a specific task, helping reuse code and break a program into clear, cohesive modules. In C#, parameter passing is very expressive with the `ref`, `out`, `in`, and `params` keywords.

---

## 1. Standard Method Declaration Structure

```csharp
[Access_Modifier] [Modifiers] Return_Type Method_Name(Parameter_List)
{
    // Method body
    return value; // if Return_Type is not void
}
```

Basic example:
```csharp
public class Calculator
{
    // Standard pass-by-value method
    public int Add(int a, int b)
    {
        return a + b;
    }

    // Expression-bodied method (concise modern C# syntax)
    public double Divide(double a, double b) => b != 0 ? a / b : throw new DivideByZeroException();
}
```

---

## 2. Pass by Value vs Pass by Reference

By default in C#, all arguments are passed **By Value**. A copy of the data is created and passed into the method. Any changes inside the method do not affect the original variable outside.

When you want a method to directly modify the value of the caller's original variable, you use **Pass by Reference**.

```
┌──────────────────────────────────────────────────────────────┐
│                    C# PARAMETER KEYWORDS                     │
├────────┬─────────────────────────────┬───────────────────────┤
│ Keyword│ Initialized before passing? │ Method requirement?   │
├────────┼─────────────────────────────┼───────────────────────┤
│ ref    │ MUST have a value first     │ Read and write freely │
│ out    │ NOT required to have a value│ MUST assign a value   │
│ in     │ MUST have a value first     │ READ-ONLY             │
│ params │ Flexible list or array      │ Unlimited arguments   │
└────────┴─────────────────────────────┴───────────────────────┘
```

---

## 3. The `ref` Keyword (Reference)

Used when the variable already has an initial value and you want the method to be able to both read and overwrite it with a new value:

```csharp
void Swap(ref int a, ref int b)
{
    int temp = a;
    a = b;
    b = temp;
}

int x = 10, y = 20;
Swap(ref x, ref y);
Console.WriteLine($"x = {x}, y = {y}"); // Output: x = 20, y = 10
```

---

## 4. The `out` Keyword (Output Parameter)

Commonly used when a method needs to return more than one value—a classic example is validation and conversion methods like `int.TryParse`:

```csharp
bool Calculate(int a, int b, out int sum, out int product)
{
    sum = a + b;     // Must be assigned before returning
    product = a * b; // Must be assigned before returning
    return true;
}

// C# allows declaring out variables inline at the call site:
if (Calculate(5, 3, out int sum, out int product))
{
    Console.WriteLine($"Sum: {sum}, Product: {product}"); // Output: Sum: 8, Product: 15
}
```

---

## 5. The `in` Keyword (Read-only Reference)

The `in` keyword passes by reference while **forbidding** the method from modifying the value. It is especially useful when passing large `struct` values to avoid copying memory on the Stack while guaranteeing immutability:

```csharp
public struct Point3D
{
    public double X, Y, Z;
}

// Passing with 'in' avoids the overhead of copying the struct
double CalculateDistance(in Point3D p1, in Point3D p2)
{
    // p1.X = 100; // COMPILE ERROR: An 'in' parameter is read-only!
    double dx = p1.X - p2.X;
    double dy = p1.Y - p2.Y;
    double dz = p1.Z - p2.Z;
    return Math.Sqrt(dx * dx + dy * dy + dz * dz);
}
```

---

## 6. The `params` Keyword (Variable Parameter Array)

Allows a method to accept any number of comma-separated arguments:

```csharp
int SumAll(params int[] numbers)
{
    int total = 0;
    foreach (var n in numbers) total += n;
    return total;
}

// Flexible call sites:
int r1 = SumAll(1, 2, 3);          // 6
int r2 = SumAll(10, 20, 30, 40);   // 100
int r3 = SumAll();                 // 0
```

---

## 7. Local Functions (Functions Inside Methods)

Since C# 7.0, you can declare a function directly inside another method. This technique is commonly used to validate parameters eagerly before executing a heavy or deferred operation:

```csharp
public IEnumerable<int> GetEvenNumbers(int start, int end)
{
    if (start > end)
        throw new ArgumentException("Start value must be less than or equal to end value!");

    return ExecuteIterator();

    // Local function isolates the yield return logic
    IEnumerable<int> ExecuteIterator()
    {
        for (int i = start; i <= end; i++)
        {
            if (i % 2 == 0) yield return i;
        }
    }
}
```
""",
        ["xu-ly-ngoai-le-chuyen-sau-try-catch-exception-filters"] = """
# In-Depth Exception Handling in C#

Exceptions are abnormal events that occur while a program is running, disrupting the normal execution flow. Writing safe code isn't about hoping errors never happen—it's about anticipating and handling them gracefully (**Graceful Degradation**).

---

## 1. The Exception Hierarchy in .NET

Every exception in .NET inherits from the base class `System.Exception`:

```
                    ┌─────────────────────────┐
                    │    System.Exception     │
                    └────────────┬────────────┘
                                 │
          ┌──────────────────────┴──────────────────────┐
          │                                             │
┌─────────────────────────┐                 ┌─────────────────────────┐
│     SystemException     │                 │   (Domain Exceptions)   │
└────────────┬────────────┘                 └─────────────────────────┘
             │
   ┌─────────┴─────────┬───────────────────┬────────────────────┐
   │                   │                   │                    │
┌──────────────┐ ┌──────────────┐ ┌──────────────────┐ ┌────────────────┐
│ NullReference│ │ ArgumentNull │ │ InvalidOperation │ │ FormatException│
└──────────────┘ └──────────────┘ └──────────────────┘ └────────────────┘
```

---

## 2. `try - catch - finally` Syntax

- **`try`**: Contains code that might throw an error.
- **`catch`**: Catches and handles a specific exception type.
- **`finally`**: Always executes whether an error occurred or not (critical for closing files and releasing network connections).

```csharp
FileStream? fs = null;
try
{
    fs = File.Open("data.txt", FileMode.Open);
    // Read data...
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"File not found: {ex.FileName}");
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Access denied to file: {ex.Message}");
}
finally
{
    // Always release resources
    fs?.Dispose();
    Console.WriteLine("File resources have been cleaned up.");
}
```

---

## 3. Exception Filters with the `when` Keyword

C# lets you add a filter condition to a `catch` block using the `when` keyword. The `catch` block executes only when the condition evaluates to `true`, which also helps preserve the original stack trace:

```csharp
try
{
    CallPaymentApi(amount: -500);
}
catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
{
    Console.WriteLine("Payment endpoint does not exist (404).");
}
catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
{
    Console.WriteLine("Not authenticated or token expired (401).");
}
catch (ArgumentOutOfRangeException ex) when (DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
{
    Console.WriteLine("System is under maintenance on Sundays!");
}
```

---

## 4. `throw;` vs `throw ex;` (CRITICAL)

One of the most common mistakes developers make is writing `throw ex;` when rethrowing an exception:

```csharp
try
{
    ProcessTransaction();
}
catch (Exception ex)
{
    LogError(ex);

    // DANGEROUS MISTAKE:
    // throw ex; // Resets the stack trace—the original failure location is lost!

    // CORRECT APPROACH:
    throw; // Preserves the full call stack from the original source of the error
}
```

---

## 5. Creating Custom Exceptions in Enterprise Applications

When building Clean Architecture systems, we commonly define Domain Exceptions that capture business meaning:

```csharp
public class InsufficientBalanceException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal WithdrawalAmount { get; }

    public InsufficientBalanceException(decimal balance, decimal withdrawalAmount)
        : base($"Balance {balance:C} is insufficient to withdraw {withdrawalAmount:C}!")
    {
        CurrentBalance = balance;
        WithdrawalAmount = withdrawalAmount;
    }
}

// Usage in business logic:
public void Withdraw(decimal amount)
{
    if (amount > this.Balance)
    {
        throw new InsufficientBalanceException(this.Balance, amount);
    }
    this.Balance -= amount;
}
```
""",
        ["value-types-reference-types-struct-enum-nullable"] = """
# Value Types, Reference Types, Struct, Enum & Nullable

Understanding how .NET organizes data in memory (Stack vs Heap) is fundamental to writing high-performance code and avoiding memory leaks and `NullReferenceException`.

---

## 1. Stack vs Heap in .NET

- **Stack**: A linear, ultra-fast memory region automatically reclaimed when exiting a method scope. Stores **Value Types** and reference pointers for Reference Types.
- **Heap**: A dynamic, flexible memory region managed by the **Garbage Collector (GC)**. Stores instances of **Reference Types**.

```
    STACK MEMORY                     HEAP MEMORY
┌──────────────────┐             ┌─────────────────────────┐
│ int age = 25     │             │                         │
├──────────────────┤             │                         │
│ Point p = (1, 2) │             │  (Student Object)       │
├──────────────────┤  points to  │  {                      │
│ Student s ───────┼────────────►│     Name: "Alex",       │
└──────────────────┘             │     Score: 9.5          │
                                 │  }                      │
                                 └─────────────────────────┘
```

---

## 2. Comparing Struct (Value Type) vs Class (Reference Type)

| Criteria | Struct (Value Type) | Class (Reference Type) |
| :--- | :--- | :--- |
| **Storage location** | Typically on the Stack (or inline inside a containing class) | Always on the Managed Heap |
| **Assignment (`=`)** | Copies the entire value | Copies the reference address |
| **Inheritance** | Cannot inherit from another struct (can implement interfaces only) | Supports multi-level single inheritance |
| **When to use?** | Small (< 16 bytes), short-lived, immutable data | Complex business entity models |

```csharp
// High-performance immutable struct in modern C#
public readonly struct Vector2D
{
    public double X { get; }
    public double Y { get; }

    public Vector2D(double x, double y) => (X, Y) = (x, y);

    public double Length => Math.Sqrt(X * X + Y * Y);
}
```

---

## 3. Enums and `[Flags]` Bitmasks

An `enum` defines a clear set of named constants. Applying the `[Flags]` attribute lets you combine multiple permissions using the bitwise OR operator (`|`):

```csharp
[Flags]
public enum UserPermissions
{
    None   = 0,
    View   = 1 << 0, // 1
    Create = 1 << 1, // 2
    Edit   = 1 << 2, // 4
    Delete = 1 << 3, // 8
    Admin  = View | Create | Edit | Delete // 15
}

var userRole = UserPermissions.View | UserPermissions.Create;

// Check permissions using HasFlag:
bool canDelete = userRole.HasFlag(UserPermissions.Delete); // false
bool canView = userRole.HasFlag(UserPermissions.View);     // true
```

---

## 4. Nullable Reference Types & Safe Operators

Starting with C# 8.0, the compiler supports **Nullable Reference Types** to catch null bugs at compile time:

```csharp
string nonNullText = "Hello"; // Cannot be assigned null
string? nullableText = null;  // Explicitly allows null

// Null-Conditional operator (?.)
int? length = nullableText?.Length;

// Null-Coalescing operator (??) - Provides a fallback value
string displayName = nullableText ?? "Anonymous Guest";

// Null-Coalescing Assignment operator (??=) - Assigns only if currently null
nullableText ??= "Default";

// Null-Forgiving operator (!) - Tells the compiler you are certain the variable is not null
string guaranteedResult = nullableText!;
```
""",
        ["delegate-event-action-func-trong-csharp"] = """
# Delegates, Events & Action / Func in Modern C#

In both object-oriented and functional programming, the ability to pass a method as a parameter into another method is essential. C# provides this in a completely type-safe way through **Delegates**.

---

## 1. What Is a Delegate?

A **Delegate** is a type that represents methods sharing the same signature (return type and parameter list). It is the equivalent of a function pointer in C/C++, except it is fully type-safe.

```csharp
// 1. Declare a delegate
public delegate void NotificationDelegate(string message);

public class Program
{
    public static void SendEmail(string msg) => Console.WriteLine($"[Email] {msg}");
    public static void SendSms(string msg) => Console.WriteLine($"[SMS] {msg}");

    public static void Main()
    {
        // 2. Assign a method to the delegate
        NotificationDelegate notify = SendEmail;
        notify("Registration successful!");

        // 3. Multicast Delegate (multiple listeners)
        notify += SendSms;
        notify("Your account has been credited 500k."); // Both SendEmail and SendSms run!
    }
}
```

---

## 2. Built-in Generic Delegates: `Action<T>` and `Func<T, TResult>`

Instead of manually defining delegate types with the `delegate` keyword, .NET provides built-in generic delegates that cover 99% of use cases:

```
┌─────────────────────────────────────────────────────────────┐
│                 BUILT-IN GENERIC DELEGATES                  │
├───────────────────┬─────────────────────────────────────────┤
│ Action<T1, T2...> │ Represents a method returning void      │
│ Func<T1, TResult> │ Represents a method returning a value   │
│ Predicate<T>      │ Equivalent to Func<T, bool> (for checks)│
└───────────────────┴─────────────────────────────────────────┘
```

```csharp
// Action: Does not return a value (void)
Action<string, int> printInfo = (name, age) => Console.WriteLine($"{name} - {age} years old");
printInfo("Kaito", 25);

// Func: The last type parameter is always the return type
Func<int, int, int> multiply = (a, b) => a * b;
int product = multiply(6, 7); // 42

// Predicate: Checks a logical condition (returns bool)
Predicate<int> isPositive = x => x > 0;
bool check = isPositive(10); // true
```

---

## 3. Events and the Publisher–Subscriber Pattern

An **Event** wraps a delegate to enforce encapsulation. When a class exposes an event, external classes can only subscribe (`+=`) or unsubscribe (`-=`); they **cannot** invoke it directly or overwrite it (`= null`) and wipe out other listeners.

### Standard Microsoft Event Design Pattern:

```csharp
// Class holding event data
public class OrderEventArgs : EventArgs
{
    public string OrderId { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}

// Publisher (raises the event)
public class SalesSystem
{
    // Standard event declaration using EventHandler<T>
    public event EventHandler<OrderEventArgs>? OnOrderCreated;

    public void CreateOrder(string orderId, decimal amount)
    {
        Console.WriteLine($"Order {orderId} created");

        // Raise the event safely (thread-safe invocation)
        OnOrderCreated?.Invoke(this, new OrderEventArgs
        {
            OrderId = orderId,
            TotalAmount = amount
        });
    }
}

// Subscriber (listens for the event)
public class Warehouse
{
    public void HandleOrderCreated(object? sender, OrderEventArgs e)
    {
        Console.WriteLine($"[Warehouse] Reserving stock for order: {e.OrderId}");
    }
}
```
""",
        ["modern-csharp-records-pattern-matching-switch-expressions"] = """
# Modern C# - Records, Pattern Matching & Switch Expressions

Modern C# versions (from C# 9 through C# 14) introduced a range of features inspired by functional programming, cutting boilerplate by up to 50% and making code safer against unintended state mutation.

---

## 1. C# Records & Immutability

A `record` is a reference type (or `record struct`) designed specifically for storing data (Data Transfer Objects - DTOs, Value Objects).

### Key Advantages of Records:
1. **Value Equality**: Two record instances at different memory addresses still return `true` from `Equals` if all property values match!
2. **Concise Syntax**: A single-line declaration generates the constructor, properties, `Deconstruct`, and a clean `ToString`.
3. **Non-destructive Mutation with `with`**: Creates a modified copy without mutating the original instance.

```csharp
// Declare a Positional Record in a single line:
public record Employee(string Id, string FullName, decimal Salary, string Department);

var emp1 = new Employee("EMP01", "Nguyen Van An", 20_000_000, "IT");
var emp2 = new Employee("EMP01", "Nguyen Van An", 20_000_000, "IT");

Console.WriteLine(emp1 == emp2); // Output: True (compares values, not memory addresses!)

// 'with' expression: Creates a new employee keeping existing fields, updating only Department and Salary
var emp3 = emp1 with { Department = "R&D", Salary = 25_000_000 };
Console.WriteLine(emp3); // Output: Employee { Id = EMP01, FullName = Nguyen Van An, Salary = 25000000, Department = R&D }
```

---

## 2. Pattern Matching & Switch Expressions

Instead of verbose `if-else` chains or traditional `switch-case` blocks full of `break` statements, C# offers ultra-concise **Switch Expressions**:

```csharp
// Shipping model
public abstract record ShippingMethod;
public record StandardShipping(int DistanceKm) : ShippingMethod;
public record ExpressShipping(int DistanceKm, bool OvernightDelivery) : ShippingMethod;
public record StorePickup : ShippingMethod;

decimal CalculateShippingFee(ShippingMethod method) => method switch
{
    StorePickup => 0m,

    // Property pattern combined with relational pattern
    StandardShipping { DistanceKm: <= 5 } => 15_000m,
    StandardShipping { DistanceKm: > 5 and <= 20 } => 30_000m,
    StandardShipping { DistanceKm: > 20 } s => 30_000m + (s.DistanceKm - 20) * 2_000m,

    // Matching multiple properties at once
    ExpressShipping { OvernightDelivery: true } e => 50_000m + e.DistanceKm * 5_000m,
    ExpressShipping { OvernightDelivery: false } e => 35_000m + e.DistanceKm * 3_000m,

    // Default (discard pattern _)
    _ => throw new NotSupportedException("Unsupported shipping method")
};
```

---

## 3. List Patterns in Modern C#

C# supports matching the structure of arrays and lists using List Patterns:

```csharp
string ParseCommand(string[] tokens) => tokens switch
{
    ["GET", var url] => $"Sending GET request to {url}",
    ["POST", var url, var body] => $"Sending POST request to {url} with payload {body}",
    ["AUTH", .., "ADMIN"] => "Security command requiring trailing Admin permission",
    [] => "No command provided",
    _ => "Invalid command"
};
```
""",
        ["quan-ly-bo-nho-gc-idisposable-span-memory"] = """
# Memory Management & Performance Optimization in .NET

High performance is one of the biggest reasons finance, e-commerce, and cloud companies choose .NET. To get the most out of .NET, you need to understand the Garbage Collector (GC) and zero-allocation programming techniques.

---

## 1. How the .NET Garbage Collector (GC) Works

The .NET GC divides objects on the Managed Heap into **3 Generations** plus the **LOH (Large Object Heap)**:

```
┌─────────────────────────────────────────────────────────────┐
│                        MANAGED HEAP                         │
├───────────────┬─────────────────┬────────────────┬──────────┤
│ Gen 0         │ Gen 1           │ Gen 2          │ LOH      │
│ (New objects) │ (Survival area) │ (Long-lived)   │ (>= 85KB)│
│ Ultra-fast    │ Moderate        │ Expensive      │ Rarely   │
│ sweep (~1ms)  │ collection      │ (Full GC pause)│ compacted│
└───────────────┴─────────────────┴────────────────┴──────────┘
```

- **Gen 0**: Holds short-lived, newly allocated (`new`) objects. Collected most frequently and extremely fast.
- **Gen 1**: A buffer holding objects that survived a Gen 0 collection.
- **Gen 2**: Holds long-lived objects (static objects, singleton services, caches). A Gen 2 collection (Full GC) can cause stop-the-world pauses.
- **LOH (Large Object Heap)**: Holds arrays or strings of **85,000 bytes** or larger. Collecting the LOH is expensive because it is not compacted by default.

---

## 2. Releasing Unmanaged Resources with `IDisposable`

Unmanaged resources (database connections, network sockets, OS file handles) are not automatically reclaimed by the GC. Developers must implement `IDisposable` and use the `using` syntax:

```csharp
// Modern C# using declaration syntax
public void ProcessFile(string filePath)
{
    using var stream = File.OpenRead(filePath);
    using var reader = new StreamReader(stream);

    string content = reader.ReadToEnd();
    Console.WriteLine(content);
    // stream and reader are automatically disposed when exiting the method!
}
```

---

## 3. Zero-Allocation Programming with `Span<T>` and `ReadOnlySpan<T>`

Previously, slicing a string (`string.Substring`) forced .NET to allocate a brand-new string on the Heap. When processing millions of strings per second, that puts heavy pressure on the GC.

`Span<T>` is a `ref struct` that lives on the Stack and points directly to a contiguous region of memory (an array, string, or unmanaged buffer) with **zero Heap allocation**:

```csharp
string data = "Order:109458,Amount:4500000,Status:Success";

// Old approach creates garbage strings on the Heap:
// string amountStr = data.Substring(20, 7); // Allocates on Heap!

// Modern approach using ReadOnlySpan allocates 0 bytes on the Heap:
ReadOnlySpan<char> span = data.AsSpan();

int idxAmount = span.IndexOf("Amount:") + 7;
int idxComma = span.Slice(idxAmount).IndexOf(',');
ReadOnlySpan<char> amountSpan = span.Slice(idxAmount, idxComma);

if (long.TryParse(amountSpan, out long amount))
{
    Console.WriteLine($"Extracted amount with zero GC pressure: {amount:N0}");
}
```
""",
        ["reflection-attributes-source-generators-csharp"] = """
# Reflection, Custom Attributes & Source Generators

**Reflection** provides objects that describe assemblies, modules, and types. It allows an application to inspect metadata, examine properties, and invoke methods dynamically at runtime.

---

## 1. Basic Reflection Usage

```csharp
using System.Reflection;

public class Product
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }

    public void ApplyDiscount(decimal percentage) => Price -= Price * (percentage / 100);
}

// Inspect metadata at runtime:
Type t = typeof(Product);
Console.WriteLine($"Type name: {t.FullName}");

// List all properties
foreach (PropertyInfo prop in t.GetProperties())
{
    Console.WriteLine($"Property: {prop.Name} (Type: {prop.PropertyType.Name})");
}

// Instantiate an object dynamically and invoke a method:
object instance = Activator.CreateInstance(t)!;
MethodInfo method = t.GetMethod("ApplyDiscount")!;
method.Invoke(instance, new object[] { 10m });
```

---

## 2. Creating Custom Attributes in Enterprise Apps

Attributes attach metadata tags to classes, properties, or methods:

```csharp
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class RequiredFieldAttribute : Attribute
{
    public string ErrorMessage { get; }
    public RequiredFieldAttribute(string message) => ErrorMessage = message;
}

public class UserDto
{
    [RequiredField("Username cannot be empty!")]
    public string Username { get; set; } = "";
}

// Validator that reads the attribute using Reflection:
public static class Validator
{
    public static List<string> Validate(object obj)
    {
        var errors = new List<string>();
        var props = obj.GetType().GetProperties();

        foreach (var p in props)
        {
            var attr = p.GetCustomAttribute<RequiredFieldAttribute>();
            if (attr != null)
            {
                var val = p.GetValue(obj) as string;
                if (string.IsNullOrWhiteSpace(val))
                {
                    errors.Add(attr.ErrorMessage);
                }
            }
        }
        return errors;
    }
}
```

---

## 3. Modern Trend: Roslyn Source Generators

The biggest drawbacks of Reflection are that it is **slow** and **not fully compatible with Native AOT** (Ahead-of-Time compilation).

Microsoft introduced **Source Generators**: the C# compiler analyzes your code and generates real C# source code at build time. You get hand-written-level performance with zero milliseconds of Reflection overhead at runtime!
""",
    };
}
