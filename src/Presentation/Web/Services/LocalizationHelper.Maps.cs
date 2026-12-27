using NET_Tutos.Models.Entities;
using NET_Tutos.Models.ViewModels;

namespace NET_Tutos.Services;

public static partial class LocalizationHelper
{
    public static readonly Dictionary<string, string> ViToEnTutorialSlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["tong-quan-he-sinh-thai-dotnet-cai-dat-moi-truong"] = "dotnet-ecosystem-overview-and-environment-setup",
        ["cu-phap-csharp-nen-tang-bien-kieu-du-lieu-luong-dieu-khien"] = "csharp-core-syntax-variables-data-types-control-flow",
        ["cau-truc-du-lieu-xu-ly-chuoi-list-dictionary-stringbuilder"] = "data-structures-and-strings-list-dictionary-stringbuilder",
        ["4-tru-cot-lap-trinh-huong-doi-tuong-oop-trong-csharp"] = "4-pillars-of-object-oriented-programming-in-csharp",
        ["interface-va-generics-trong-csharp-hien-dai"] = "interfaces-and-generics-in-modern-csharp",
        ["linq-language-integrated-query-va-lambda-expressions"] = "linq-and-lambda-expressions-in-csharp",
        ["lap-trinh-bat-dong-bo-async-await-trong-dotnet"] = "asynchronous-programming-async-await-in-dotnet",
        ["entity-framework-core-code-first-dbcontext-migrations"] = "ef-core-code-first-dbcontext-and-migrations",
        ["kien-truc-aspnet-core-mvc-programcs-middleware-controller"] = "aspnet-core-mvc-architecture-pipeline-controllers",
        ["xay-dung-restful-web-api-chuan-voi-aspnet-core"] = "building-restful-web-apis-with-aspnet-core",
        ["dependency-injection-va-nguyen-ly-solid-trong-aspnet-core"] = "dependency-injection-and-solid-in-aspnet-core",
        ["phuong-thuc-va-tham-so-trong-csharp-ref-out-in-params"] = "csharp-methods-and-parameter-modifiers-ref-out-in-params",
        ["xu-ly-ngoai-le-chuyen-sau-try-catch-exception-filters"] = "advanced-exception-handling-try-catch-exception-filters",
        ["value-types-reference-types-struct-enum-nullable"] = "value-types-reference-types-struct-enum-nullable",
        ["delegate-event-action-func-trong-csharp"] = "delegates-events-action-func-in-csharp",
        ["modern-csharp-records-pattern-matching-switch-expressions"] = "modern-csharp-records-pattern-matching-switch-expressions",
        ["quan-ly-bo-nho-gc-idisposable-span-memory"] = "memory-management-gc-idisposable-span-memory",
        ["reflection-attributes-source-generators-csharp"] = "reflection-attributes-source-generators-in-csharp",
        ["da-luong-song-song-task-parallel-library-channels-cancellation"] = "parallel-programming-tpl-channels-cancellation",
        ["thiet-ke-quan-he-du-lieu-ef-core-fluent-api"] = "entity-relationships-ef-core-fluent-api",
        ["toi-uu-truy-van-hieu-nang-ef-core-asnotracking-loading"] = "optimizing-ef-core-queries-asnotracking-split-queries",
        ["transactions-concurrency-control-repository-pattern-ef-core"] = "transactions-concurrency-control-repository-pattern-ef-core",
        ["minimal-apis-aspnet-core-high-performance-endpoints"] = "minimal-apis-in-aspnet-core-high-performance-endpoints",
        ["xac-thuc-phan-quyen-aspnet-core-jwt-bearer-identity-rbac"] = "authentication-and-authorization-jwt-bearer-identity-rbac",
        ["logging-caching-toi-uu-hieu-nang-web-api-serilog-redis"] = "logging-caching-performance-optimization-web-api-serilog-redis",
        ["dsa-big-o-complexity-va-net-collections-internals"] = "dsa-big-o-complexity-and-net-collections-internals",
        ["dsa-two-pointers-sliding-window-prefix-sum-csharp"] = "dsa-two-pointers-sliding-window-prefix-sum-csharp",
        ["dsa-monotonic-stack-queue-priorityqueue-csharp"] = "dsa-monotonic-stack-queue-priorityqueue-csharp",
        ["dsa-linkedlist-binary-tree-bfs-dfs-csharp"] = "dsa-linkedlist-binary-tree-bfs-dfs-csharp",
        ["dsa-dynamic-programming-memoization-tabulation-csharp"] = "dsa-dynamic-programming-memoization-tabulation-csharp",
        ["dsa-graph-algorithms-dijkstra-topological-sort-dsu-csharp"] = "dsa-graph-algorithms-dijkstra-topological-sort-dsu-csharp",
        ["design-patterns-creational-singleton-factory-builder-dotnet"] = "design-patterns-creational-singleton-factory-builder-dotnet",
        ["design-patterns-structural-adapter-decorator-facade-proxy"] = "design-patterns-structural-adapter-decorator-facade-proxy",
        ["design-patterns-behavioral-strategy-observer-command"] = "design-patterns-behavioral-strategy-observer-command",
        ["enterprise-patterns-repository-unit-of-work-specification"] = "enterprise-patterns-repository-unit-of-work-specification",
        ["cqrs-mediator-pattern-mediatr-pipeline-behaviors"] = "cqrs-mediator-pattern-mediatr-pipeline-behaviors",
        ["clean-architecture-domain-driven-design-ddd-dotnet"] = "clean-architecture-domain-driven-design-ddd-dotnet",
        ["ket-hop-efcore-va-dapper-micro-orm-high-throughput"] = "hybrid-ef-core-and-dapper-micro-orm-high-throughput",
        ["efcore-interceptors-soft-delete-audit-logging-multitenancy"] = "ef-core-interceptors-soft-delete-audit-logging-multitenancy",
        ["kien-truc-microservices-bounded-contexts-yarp-gateway"] = "microservices-architecture-bounded-contexts-yarp-gateway",
        ["event-driven-architecture-rabbitmq-kafka-trieu-request"] = "event-driven-architecture-rabbitmq-vs-apache-kafka",
        ["masstransit-microservices-pub-sub-dlq-outbox-pattern"] = "masstransit-microservices-pub-sub-dlq-outbox-pattern",
        ["inter-service-grpc-protobuf-streaming-dotnet10"] = "inter-service-grpc-protobuf-streaming-dotnet10",
        ["distributed-resilience-polly-circuit-breaker-backoff"] = "distributed-resilience-polly-circuit-breaker-backoff",
        ["distributed-observability-opentelemetry-prometheus-grafana"] = "distributed-observability-opentelemetry-prometheus-grafana",
        ["quan-ly-bo-nho-gc-clr-internals-gen0-gen1-gen2-loh"] = "clr-garbage-collection-internals-gen0-gen1-gen2-loh",
        ["high-performance-csharp-span-memory-ref-struct-arraypool"] = "high-performance-csharp-span-memory-ref-struct-arraypool",
        ["micro-benchmarking-voi-benchmarkdotnet-toi-uu-thuat-toan"] = "micro-benchmarking-with-benchmarkdotnet",
        ["chan-doan-production-dotnet-dump-trace-memory-leak-investigation"] = "production-diagnostics-dotnet-dump-trace-memory-leaks",
        ["container-hoa-docker-trien-khai-kubernetes-helm-chart"] = "multi-stage-docker-and-kubernetes-helm-deployment"
    };

    public static readonly Dictionary<string, string> ViToEnProjectSlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["xay-dung-restful-web-api-quan-ly-thu-vien-sach"] = "restful-web-api-book-library-management",
        ["he-thong-dat-hang-mini-clean-architecture-cqrs"] = "mini-ordering-clean-architecture-cqrs",
        ["nen-tang-dau-gia-truc-tuyen-realtime-signalr"] = "realtime-online-auction-signalr"
    };

    public static readonly Dictionary<string, string> ViToEnCategorySlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["csharp-co-ban"] = "csharp-fundamentals",
        ["oop-csharp-nang-cao"] = "oop-advanced-csharp",
        ["csharp-dsa-leetcode"] = "csharp-dsa-leetcode",
        ["design-patterns-architecture"] = "design-patterns-architecture",
        ["entity-framework-core"] = "entity-framework-core",
        ["aspnet-core-mvc-api"] = "aspnet-core-mvc-api",
        ["microservices-distributed-systems"] = "microservices-distributed-systems",
        ["performance-diagnostics-devops"] = "performance-diagnostics-devops"
    };

    private static readonly Dictionary<string, (string NameEn, string DescEn)> CategoryTranslations = new(StringComparer.OrdinalIgnoreCase)
    {
        ["csharp-co-ban"] = (
            "1. C# & .NET Core In-Depth Fundamentals",
            "Master the .NET Runtime (CLR, JIT, IL), primitive types, Stack vs Heap memory, Nullable Reference Types, control flows, and resilient exception handling."
        ),
        ["oop-csharp-nang-cao"] = (
            "2. OOP & Advanced C# Techniques",
            "Master practical OOP pillars, Generic Constraints, Delegates, Events, LINQ internals, non-blocking Async/Await concurrency, and Modern C# (10-14)."
        ),
        ["csharp-dsa-leetcode"] = (
            "3. Data Structures, Algorithms & LeetCode in C#",
            "Dedicated track for algorithmic thinking, Big-O complexity, Two Pointers, Sliding Window, Monotonic Stack, PriorityQueue, Trees, and Dynamic Programming."
        ),
        ["design-patterns-architecture"] = (
            "4. Design Patterns & .NET Software Architecture",
            "Master Gang of Four (GoF) patterns, Enterprise Data Patterns, Repository, Unit of Work, CQRS with MediatR Pipeline, and Clean Architecture (DDD)."
        ),
        ["entity-framework-core"] = (
            "5. Entity Framework Core, Dapper & High-Performance DB",
            "Enterprise Code-First ORM, Fluent API relationships, eliminating N+1 queries, AsNoTracking, ACID transactions, and hybrid Dapper micro-ORM."
        ),
        ["aspnet-core-mvc-api"] = (
            "6. ASP.NET Core Web API, Minimal APIs & Enterprise Backend",
            "Design international RESTful APIs, high-performance Minimal APIs, deep Dependency Injection, JWT Bearer RBAC security, and Redis Distributed Caching."
        ),
        ["microservices-distributed-systems"] = (
            "7. Microservices, Distributed Systems & Event-Driven (.NET 10)",
            "Cloud-native microservices ecosystem, YARP API Gateway, Event-Driven with RabbitMQ and Apache Kafka, MassTransit Outbox Pattern, gRPC, and OpenTelemetry."
        ),
        ["performance-diagnostics-devops"] = (
            "8. CLR Performance Optimization, Diagnostics & DevOps",
            "Low-level internals: CLR Garbage Collection Gen 0/1/2/LOH, Zero-Allocation with Span/Memory/ArrayPool, BenchmarkDotNet, dotnet-dump, and Kubernetes Helm."
        )
    };

    private static readonly Dictionary<string, (string TitleEn, string SummaryEn)> TutorialTranslations = new(StringComparer.OrdinalIgnoreCase)
    {
        // Actual Seeded Tutorials in Database
        ["tong-quan-he-sinh-thai-dotnet-cai-dat-moi-truong"] = (
            "Lesson 1: .NET Ecosystem Overview & Environment Setup",
            "Explore the history of .NET Framework vs .NET Core vs modern .NET (.NET 8/9/10), CLR architecture, BCL, and setting up the C# dev environment."
        ),
        ["cu-phap-csharp-nen-tang-bien-kieu-du-lieu-luong-dieu-khien"] = (
            "Lesson 2: Core C# Syntax – Variables, Data Types & Control Flow",
            "Master primitive data types, var keyword, nullable types, if-else statements, switch expressions, and loops in modern C#."
        ),
        ["cau-truc-du-lieu-xu-ly-chuoi-list-dictionary-stringbuilder"] = (
            "Lesson 3: Data Structures & Strings – List, Dictionary, Array & StringBuilder",
            "Learn fixed-size arrays, dynamic generic List<T>, Dictionary<TKey, TValue>, and high-performance string concatenation using StringBuilder."
        ),
        ["4-tru-cot-lap-trinh-huong-doi-tuong-oop-trong-csharp"] = (
            "Lesson 4: The 4 Pillars of Object-Oriented Programming (OOP) in C#",
            "Deep dive into Encapsulation, Inheritance, Polymorphism, and Abstraction through real-world enterprise code examples."
        ),
        ["interface-va-generics-trong-csharp-hien-dai"] = (
            "Lesson 5: Interfaces & Generics in Modern C#",
            "Understand Interface contracts, solve multiple behavior inheritance, and leverage Generics (T) to build flexible, type-safe, and high-performance components."
        ),
        ["linq-language-integrated-query-va-lambda-expressions"] = (
            "Lesson 6: LINQ (Language Integrated Query) & Lambda Expressions",
            "Master essential LINQ operators: Where, Select, OrderBy, GroupBy, Any, All, FirstOrDefault, Sum, Count, and understand Deferred Execution."
        ),
        ["lap-trinh-bat-dong-bo-async-await-trong-dotnet"] = (
            "Lesson 7: Asynchronous Programming (Async / Await) in .NET",
            "Understand Non-blocking I/O mechanisms, how Tasks work, async State Machine internals, and golden rules to avoid deadlocks."
        ),
        ["entity-framework-core-code-first-dbcontext-migrations"] = (
            "Lesson 8: Entity Framework Core – Code-First, DbContext & Migrations",
            "Step-by-step guide to building ORM with EF Core: Designing entities, configuring DbContext, creating, and applying migrations to database."
        ),
        ["kien-truc-aspnet-core-mvc-programcs-middleware-controller"] = (
            "Lesson 9: ASP.NET Core MVC Architecture – Program.cs, Middleware & Controller",
            "Explore HTTP request lifecycle in ASP.NET Core: From Kestrel Web Server through Middleware Pipeline to MVC Routing and Razor Views."
        ),
        ["xay-dung-restful-web-api-chuan-voi-aspnet-core"] = (
            "Lesson 10: Building Standard RESTful Web APIs with ASP.NET Core",
            "Design enterprise APIs adhering to REST standards: HTTP Methods (GET, POST, PUT, DELETE), Status Codes, Model Validation, and Swagger/OpenAPI."
        ),
        ["dependency-injection-va-nguyen-ly-solid-trong-aspnet-core"] = (
            "Lesson 11: Dependency Injection (DI) & SOLID Principles in ASP.NET Core",
            "Differentiate 3 Service Lifetimes (Transient, Scoped, Singleton) in .NET IoC container and apply the 5 SOLID principles to real-world code."
        ),

        // Legacy / Additional Slugs Support
        ["bien-kieu-du-lieu-va-toan-tu-csharp"] = (
            "Variables, Data Types, and Operators in C#",
            "Deep dive into value types, reference types, nullable types, and core operators in C# 13 / .NET 10."
        ),
        ["cau-truc-dieu-khien-if-else-switch-case"] = (
            "Control Flow: if-else and Pattern Matching switch",
            "Master branching logic with if-else and advanced modern C# switch expression pattern matching."
        ),
        ["vong-lap-for-while-do-while-foreach"] = (
            "Loops in C#: for, while, do-while, and foreach",
            "Iterate collections efficiently and learn loop control statements: break, continue, and span-based loops."
        ),
        ["mang-array-va-list-trong-csharp"] = (
            "Arrays and List<T> Collections in C#",
            "Working with fixed-size Arrays and dynamic generic List<T> collections with high performance."
        ),
        ["phuong-thuc-methods-va-nap-chong-overloading"] = (
            "Methods and Method Overloading in C#",
            "Clean method design: parameters, return types, optional/named parameters, and method overloading."
        ),
        ["lap-trinh-huong-doi-tuong-oop-class-object"] = (
            "Object-Oriented Programming (OOP): Class & Object",
            "Fundamental OOP principles: Class, Object, Constructors, and Access Modifiers."
        ),
        ["4-tinh-chat-oop-dong-goi-ke-thua-da-hinh-tru-tuong"] = (
            "The 4 Pillars of OOP: Encapsulation, Inheritance, Polymorphism, Abstraction",
            "In-depth breakdown of the four OOP core principles with real-world enterprise C# examples."
        ),
        ["interface-va-abstract-class-trong-csharp"] = (
            "Interface and Abstract Class: Choosing the Right Abstraction",
            "Compare Interfaces vs Abstract Classes and apply Dependency Inversion with loose coupling."
        ),
        ["generics-trong-csharp-toi-uu-tai-su-dung-code"] = (
            "Generics in C#: Writing Type-Safe Reusable Code",
            "Build type-safe generic classes and methods with generic constraints."
        ),
        ["delegate-event-va-lambda-expressions"] = (
            "Delegates, Events, and Lambda Expressions",
            "Master functional concepts in C#: Func, Action, Events, and concise Lambda expressions."
        ),
        ["linq-to-objects-truy-van-du-lieu-manh-me"] = (
            "LINQ to Objects: Modern In-Memory Data Querying",
            "Query and filter collections declaratively with Where, Select, GroupBy, and Joins."
        ),
        ["lap-trinh-bat-dong-bo-async-await-task"] = (
            "Asynchronous Programming: async, await, and Task",
            "Write non-blocking high-throughput code with async/await, Task, and CancellationToken."
        ),
        ["xu-ly-ngoai-le-exception-handling-csharp"] = (
            "Professional Exception Handling in C#",
            "Build robust applications with try-catch-finally, custom Exceptions, and defensive programming."
        ),
        ["tong-quan-entity-framework-core-code-first"] = (
            "Entity Framework Core Overview & Code-First Approach",
            "Introduction to modern ORM: architecture, database providers, and the Code-First paradigm."
        ),
        ["dbcontext-va-dbset-trai-tim-cua-ef-core"] = (
            "DbContext and DbSet: The Core Engine of EF Core",
            "Configure DbContext lifecycle, connection strings, and register entities with DbSet."
        ),
        ["ef-core-migrations-quan-ly-phien-ban-co-so-du-lieu"] = (
            "EF Core Migrations: Database Version Control",
            "Create, apply, and rollback database schema migrations in development and production."
        ),
        ["crud-operations-voi-ef-core"] = (
            "CRUD Operations with EF Core",
            "Execute Create, Read, Update, and Delete operations cleanly with change tracking."
        ),
        ["quan-he-giua-cac-thuc-the-relationships-ef-core"] = (
            "Entity Relationships in EF Core: 1-1, 1-N, N-N",
            "Model database foreign keys and navigation properties with Fluent API."
        ),
        ["linq-trong-ef-core-iqueryable-vs-ienumerable-asnotracking"] = (
            "LINQ in EF Core: IQueryable, AsNoTracking, and SQL Translation",
            "Optimize database queries: avoid N+1 problems, use AsNoTracking and projection."
        ),
        ["hieu-nang-ef-core-raw-sql-eager-loading-vs-lazy-loading"] = (
            "EF Core Performance: Raw SQL, Eager vs Split Queries",
            "Boost query speed: Include vs ThenInclude, AsSplitQuery, and FromSqlRaw."
        ),
        ["kien-truc-aspnet-core-program-middleware-pipeline"] = (
            "ASP.NET Core Architecture: Program.cs & Middleware Pipeline",
            "Understand how HTTP requests travel through ASP.NET Core middleware pipeline."
        ),
        ["dependency-injection-di-trong-aspnet-core"] = (
            "Dependency Injection (DI) in ASP.NET Core",
            "Master Transient, Scoped, and Singleton service lifetimes with IoC container."
        ),
        ["xay-dung-restful-web-api-voi-aspnet-core"] = (
            "Building RESTful Web APIs with ASP.NET Core",
            "Design clean RESTful APIs: HTTP methods, status codes, DTOs, and OpenAPI/Swagger documentation."
        ),
        ["aspnet-core-mvc-routing-controller-va-view"] = (
            "ASP.NET Core MVC: Routing, Controllers, and Views",
            "Understand MVC architectural pattern, Razor view rendering, and attribute routing."
        ),
        ["model-binding-validation-data-annotations"] = (
            "Model Binding, Validation, and Data Annotations",
            "Validate incoming HTTP requests with Data Annotations and ModelState handling."
        ),
        ["quan-ly-cau-hinh-appsettings-options-pattern"] = (
            "Configuration Management: appsettings.json & Options Pattern",
            "Load and bind strongly-typed application settings using IOptions<T>."
        ),
        ["xac-thuc-phan-quyen-identity-jwt"] = (
            "Authentication and Authorization with Identity & JWT",
            "Secure applications with ASP.NET Core Identity, cookie auth, JWT Bearer tokens, and Roles."
        ),
        ["clean-architecture-to-chuc-du-an-doanh-nghiep"] = (
            "Clean Architecture: Enterprise .NET Project Structure",
            "Organize scalable enterprise solutions: Domain, Application, Infrastructure, and Presentation layers."
        ),

        // AdditionalTutorialSeeder (14 active lessons)
        ["phuong-thuc-va-tham-so-trong-csharp-ref-out-in-params"] = (
            "Methods & Parameter Modifiers in C# (ref, out, in, params)",
            "Master method declarations, value vs reference passing, read-only optimization with in, multiple outputs with out, and flexible params arrays."
        ),
        ["xu-ly-ngoai-le-chuyen-sau-try-catch-exception-filters"] = (
            "In-Depth Exception Handling – try-catch-finally, Filters & Custom Exceptions",
            "Build resilient .NET applications using the exception hierarchy, try-catch-finally blocks, when exception filters, and custom domain exceptions."
        ),
        ["value-types-reference-types-struct-enum-nullable"] = (
            "Value Types, Reference Types, Stack vs Heap & Nullable in C#",
            "Understand Stack vs Heap allocation, when to prefer struct over class, bitwise flag enums, and Nullable Reference Types to prevent NullReferenceException."
        ),
        ["delegate-event-action-func-trong-csharp"] = (
            "Delegates, Events & Built-in Action / Func in Modern C#",
            "Explore type-safe function pointers, multicast delegates, the Publisher-Subscriber pattern with events, and standard Action/Func delegates."
        ),
        ["modern-csharp-records-pattern-matching-switch-expressions"] = (
            "Modern C# – Records, Pattern Matching & Switch Expressions (C# 10–14)",
            "Use modern C# language features: immutable records, with expressions, type/property/relational patterns, and list patterns."
        ),
        ["quan-ly-bo-nho-gc-idisposable-span-memory"] = (
            "Memory Management & Performance – GC, IDisposable, Span<T> & Memory<T>",
            "Deep dive into .NET Garbage Collection (Gen 0/1/2/LOH), the Dispose pattern for unmanaged resources, and zero-allocation slicing with Span<T>."
        ),
        ["reflection-attributes-source-generators-csharp"] = (
            "Reflection, Custom Attributes & C# Roslyn Source Generators",
            "Read and inspect runtime metadata via Reflection, author custom attributes, and shift work to compile-time Roslyn Source Generators."
        ),
        ["da-luong-song-song-task-parallel-library-channels-cancellation"] = (
            "Parallel & Concurrent Programming – TPL, Channels & CancellationToken",
            "Leverage multi-core CPUs with the Task Parallel Library, safe cooperative cancellation via CancellationToken, and high-throughput producer-consumer Channels."
        ),
        ["thiet-ke-quan-he-du-lieu-ef-core-fluent-api"] = (
            "Entity Relationships with EF Core Fluent API (1-1, 1-N, N-N)",
            "Model relational schemas accurately with Fluent API: HasOne/WithMany, HasMany/WithMany, foreign keys, join tables, and cascade delete behavior."
        ),
        ["toi-uu-truy-van-hieu-nang-ef-core-asnotracking-loading"] = (
            "Optimizing EF Core Queries – AsNoTracking & Split Queries",
            "Eliminate N+1 queries, speed up reads with AsNoTracking, compare eager vs lazy loading, and use split queries to prevent Cartesian explosion."
        ),
        ["transactions-concurrency-control-repository-pattern-ef-core"] = (
            "Transactions, Concurrency Control & Optimistic Locking in EF Core",
            "Guarantee ACID integrity with database transactions, handle concurrent write conflicts using optimistic concurrency, and evaluate Repository Pattern trade-offs."
        ),
        ["minimal-apis-aspnet-core-high-performance-endpoints"] = (
            "Minimal APIs in ASP.NET Core – High-Performance Endpoints & TypedResults",
            "Build fast REST endpoints with Minimal APIs: route grouping, TypedResults, endpoint filters, and clean OpenAPI metadata."
        ),
        ["xac-thuc-phan-quyen-aspnet-core-jwt-bearer-identity-rbac"] = (
            "Web API Auth & Authorization – JWT Bearer, Identity & RBAC",
            "Secure enterprise APIs with JSON Web Tokens, authentication/authorization middleware, claim-based policies, and role-based access control."
        ),
        ["logging-caching-toi-uu-hieu-nang-web-api-serilog-redis"] = (
            "Web API Logging, Caching & Performance – Serilog, Redis & Output Caching",
            "Instrument and accelerate production APIs using structured Serilog logging, in-memory cache, Redis distributed caching, and ASP.NET Core Output Caching."
        ),

        // SeniorCurriculumSeeder (25 active lessons)
        ["dsa-big-o-complexity-va-net-collections-internals"] = (
            "DSA 1: Big-O Complexity & .NET Collections Internals",
            "Analyze time and space complexity in .NET alongside the internal allocation behavior of List<T>, Dictionary<TKey, TValue>, and HashSet<T>."
        ),
        ["dsa-two-pointers-sliding-window-prefix-sum-csharp"] = (
            "DSA 2: Arrays & Strings – Two Pointers, Sliding Window & Prefix Sum in C#",
            "Master three core techniques that cut array and string problems from O(N^2) down to O(N) in C# technical interviews."
        ),
        ["dsa-monotonic-stack-queue-priorityqueue-csharp"] = (
            "DSA 3: Monotonic Stack, Queue & PriorityQueue in C# 10+",
            "Use Monotonic Stacks for O(N) next-greater-element queries and .NET PriorityQueue<TElement, TPriority> for Top-K problems."
        ),
        ["dsa-linkedlist-binary-tree-bfs-dfs-csharp"] = (
            "DSA 4: Linked Lists, Binary Trees & BFS/DFS Traversal in C#",
            "Reverse linked lists, detect cycles with Floyd's algorithm, validate BSTs, and implement BFS and DFS traversals."
        ),
        ["dsa-dynamic-programming-memoization-tabulation-csharp"] = (
            "DSA 5: Dynamic Programming – From Memoization to Tabulation",
            "Recognize overlapping subproblems and solve DP challenges in C# using top-down memoization and space-optimized bottom-up tabulation."
        ),
        ["dsa-graph-algorithms-dijkstra-topological-sort-dsu-csharp"] = (
            "DSA 6: Graph Algorithms – Dijkstra, Topological Sort & Disjoint Set Union",
            "Implement shortest-path Dijkstra with PriorityQueue, dependency ordering via topological sort, and union-find connectivity structures."
        ),
        ["design-patterns-creational-singleton-factory-builder-dotnet"] = (
            "Patterns 1: GoF Creational – Thread-Safe Singleton, Factory Method & Fluent Builder",
            "Design thread-safe Singletons with Lazy<T>, flexible Factory Methods, and readable Fluent Builders in C#."
        ),
        ["design-patterns-structural-adapter-decorator-facade-proxy"] = (
            "Patterns 2: GoF Structural – Adapter, Decorator, Facade & Proxy",
            "Layer caching and logging with Decorator, wrap legacy integrations via Adapter, and simplify complex subsystems with Facade."
        ),
        ["design-patterns-behavioral-strategy-observer-command"] = (
            "Patterns 3: GoF Behavioral – Strategy, Observer, Command & Chain of Responsibility",
            "Replace nested conditionals using Strategy with .NET Keyed DI, Observer notifications, and Chain of Responsibility pipelines."
        ),
        ["enterprise-patterns-repository-unit-of-work-specification"] = (
            "Patterns 4: Enterprise Data – Repository, Unit of Work & Specification",
            "Evaluate when Repository helps or hinders EF Core codebases and reuse LINQ predicates cleanly with the Specification pattern."
        ),
        ["cqrs-mediator-pattern-mediatr-pipeline-behaviors"] = (
            "Patterns 5: CQRS & Mediator – Separating Commands/Queries with MediatR Pipelines",
            "Implement CQRS using MediatR and cross-cutting pipeline behaviors for validation, logging, and transactions."
        ),
        ["clean-architecture-domain-driven-design-ddd-dotnet"] = (
            "Patterns 6: Clean Architecture & Domain-Driven Design (DDD) in Enterprise .NET",
            "Structure maintainable enterprise systems with clear Domain, Application, Infrastructure, and Presentation boundaries."
        ),
        ["ket-hop-efcore-va-dapper-micro-orm-high-throughput"] = (
            "Data 5: Hybrid EF Core & Dapper – High-Throughput Reads and Writes",
            "Combine EF Core for migrations and transactional writes with Dapper for fast streaming queries over large datasets."
        ),
        ["efcore-interceptors-soft-delete-audit-logging-multitenancy"] = (
            "Data 6: EF Core Interceptors, Soft Delete, Audit Logging & Multi-Tenancy",
            "Automate CreatedAt/CreatedBy auditing with SaveChangesInterceptor, apply global query filters for soft deletes, and isolate tenants safely."
        ),
        ["kien-truc-microservices-bounded-contexts-yarp-gateway"] = (
            "Microservices 1: Bounded Contexts & YARP API Gateway",
            "Decompose domains into bounded contexts and configure Microsoft YARP as a unified reverse proxy gateway."
        ),
        ["event-driven-architecture-rabbitmq-kafka-trieu-request"] = (
            "Microservices 2: Event-Driven Architecture – RabbitMQ vs Apache Kafka",
            "Compare RabbitMQ AMQP brokering against Apache Kafka append-only commit logs and combine them for high-volume event workloads."
        ),
        ["masstransit-microservices-pub-sub-dlq-outbox-pattern"] = (
            "Microservices 3: MassTransit – Pub/Sub, Dead-Letter Queues & Outbox Pattern",
            "Configure retries, dead-letter handling, and the Transactional Outbox pattern to prevent lost messages during failures."
        ),
        ["inter-service-grpc-protobuf-streaming-dotnet10"] = (
            "Microservices 4: High-Speed gRPC & Protobuf Streaming in .NET 10",
            "Define Protocol Buffer contracts, build gRPC servers and clients, and leverage HTTP/2 multiplexing with server/client streaming."
        ),
        ["distributed-resilience-polly-circuit-breaker-backoff"] = (
            "Microservices 5: Distributed Resilience – Polly v8 Circuit Breaker & Exponential Backoff",
            "Prevent cascading failures using Polly v8 jittered retries, circuit breakers, and strict request timeouts."
        ),
        ["distributed-observability-opentelemetry-prometheus-grafana"] = (
            "Microservices 6: Distributed Observability – OpenTelemetry, Prometheus & Grafana",
            "Instrument metrics, traces, and logs using W3C TraceContext ActivitySource exports, Prometheus scraping, and Grafana dashboards."
        ),
        ["quan-ly-bo-nho-gc-clr-internals-gen0-gen1-gen2-loh"] = (
            "Performance 1: CLR Garbage Collection Internals – Gen 0/1/2, LOH & POH",
            "Understand generational GC regions, Large and Pinned Object Heaps (>=85KB), and non-blocking background collection."
        ),
        ["high-performance-csharp-span-memory-ref-struct-arraypool"] = (
            "Performance 2: Zero-Allocation C# – Span<T>, Memory<T>, ref struct & ArrayPool<T>",
            "Slice strings and buffers without heap copies using Span<T>/ReadOnlySpan<T> and rent reusable arrays from ArrayPool<T>."
        ),
        ["micro-benchmarking-voi-benchmarkdotnet-toi-uu-thuat-toan"] = (
            "Performance 3: Micro-Benchmarking with BenchmarkDotNet",
            "Measure nanosecond execution timing, heap allocations, and Gen 0/1/2 GC collections scientifically with BenchmarkDotNet."
        ),
        ["chan-doan-production-dotnet-dump-trace-memory-leak-investigation"] = (
            "Performance 4: Production Diagnostics – Investigating Memory Leaks with dotnet-dump & trace",
            "Capture and inspect memory dumps (.dmp), trace GC roots behind leaks, and diagnose deadlocks in live services."
        ),
        ["container-hoa-docker-trien-khai-kubernetes-helm-chart"] = (
            "DevOps 6: Multi-Stage Docker Containers & Kubernetes Helm Deployment",
            "Package lean, hardened .NET 10 containers with Alpine/Chiseled images, health probes, and repeatable Helm charts."
        )
    };

    private static readonly Dictionary<string, (string TitleEn, string SummaryEn)> TutorialByTitleTranslations = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Bài 1: Tổng quan hệ sinh thái .NET & Cài đặt môi trường"] = (
            "Lesson 1: .NET Ecosystem Overview & Environment Setup",
            "Explore the history of .NET Framework vs .NET Core vs modern .NET (.NET 8/9/10), CLR architecture, BCL, and setting up the C# dev environment."
        ),
        ["Bài 2: Cú pháp C# nền tảng - Biến, Kiểu dữ liệu & Luồng điều khiển"] = (
            "Lesson 2: Core C# Syntax – Variables, Data Types & Control Flow",
            "Master primitive data types, var keyword, nullable types, if-else statements, switch expressions, and loops in modern C#."
        ),
        ["Bài 3: Cấu trúc dữ liệu & Xử lý Chuỗi - List, Dictionary, Array & StringBuilder"] = (
            "Lesson 3: Data Structures & Strings – List, Dictionary, Array & StringBuilder",
            "Learn fixed-size arrays, dynamic generic List<T>, Dictionary<TKey, TValue>, and high-performance string concatenation using StringBuilder."
        ),
        ["Bài 4: 4 Trụ cột Lập trình Hướng đối tượng (OOP) trong C#"] = (
            "Lesson 4: The 4 Pillars of Object-Oriented Programming (OOP) in C#",
            "Deep dive into Encapsulation, Inheritance, Polymorphism, and Abstraction through real-world enterprise code examples."
        ),
        ["Bài 5: Interface & Generics trong C# Hiện đại"] = (
            "Lesson 5: Interfaces & Generics in Modern C#",
            "Understand Interface contracts, solve multiple behavior inheritance, and leverage Generics (T) to build flexible, type-safe, and high-performance components."
        ),
        ["Bài 6: LINQ (Language Integrated Query) & Lambda Expressions"] = (
            "Lesson 6: LINQ (Language Integrated Query) & Lambda Expressions",
            "Master essential LINQ operators: Where, Select, OrderBy, GroupBy, Any, All, FirstOrDefault, Sum, Count, and understand Deferred Execution."
        ),
        ["Bài 7: Lập trình Bất đồng bộ (Async / Await) trong .NET"] = (
            "Lesson 7: Asynchronous Programming (Async / Await) in .NET",
            "Understand Non-blocking I/O mechanisms, how Tasks work, async State Machine internals, and golden rules to avoid deadlocks."
        ),
        ["Bài 8: Entity Framework Core - Code-First, DbContext & Migrations"] = (
            "Lesson 8: Entity Framework Core – Code-First, DbContext & Migrations",
            "Step-by-step guide to building ORM with EF Core: Designing entities, configuring DbContext, creating, and applying migrations to database."
        ),
        ["Bài 9: Kiến trúc ASP.NET Core MVC - Program.cs, Middleware & Controller"] = (
            "Lesson 9: ASP.NET Core MVC Architecture – Program.cs, Middleware & Controller",
            "Explore HTTP request lifecycle in ASP.NET Core: From Kestrel Web Server through Middleware Pipeline to MVC Routing and Razor Views."
        ),
        ["Bài 10: Xây dựng RESTful Web API chuẩn quốc tế với ASP.NET Core"] = (
            "Lesson 10: Building Standard RESTful Web APIs with ASP.NET Core",
            "Design enterprise APIs adhering to REST standards: HTTP Methods (GET, POST, PUT, DELETE), Status Codes, Model Validation, and Swagger/OpenAPI."
        ),
        ["Bài 11: Dependency Injection (DI) & Nguyên lý SOLID trong ASP.NET Core"] = (
            "Lesson 11: Dependency Injection (DI) & SOLID Principles in ASP.NET Core",
            "Differentiate 3 Service Lifetimes (Transient, Scoped, Singleton) in .NET IoC container and apply the 5 SOLID principles to real-world code."
        )
    };

}
