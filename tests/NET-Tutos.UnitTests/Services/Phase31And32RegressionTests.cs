using FluentAssertions;
using NET_Tutos.BuildingBlocks.Common.Sandbox;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;
using Xunit;

namespace NET_Tutos.UnitTests.Services;

public class Phase31And32RegressionTests
{
    [Theory]
    [InlineData("System.Reflection.Assembly.GetExecutingAssembly()")]
    [InlineData("Type.GetType(\"System.IO.File\")")]
    [InlineData("Task.Run(() => 1)")]
    [InlineData("Thread.Sleep(5000)")]
    [InlineData("Environment.MachineName")]
    public void SandboxGuardrails_BlocksExpandedDangerousApis(string snippet)
    {
        var error = SandboxGuardrails.ValidateSecurityAndLimits(snippet);
        error.Should().Contain("bị cấm vì lý do an toàn bảo mật");
    }

    [Theory]
    [InlineData("5; Environment.Exit(1)")]
    [InlineData("5 // escape")]
    [InlineData("5 /* block */")]
    [InlineData("new int[] { 1 }")]
    public void SandboxGuardrails_RejectsInjectedHarnessArguments(string args)
    {
        SandboxGuardrails.TryValidateHarnessArguments(args, out var error).Should().BeFalse();
        error.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void SandboxGuardrails_DetectsHarnessTampering()
    {
        SandboxGuardrails.ContainsHarnessTampering("__result = 42;").Should().BeTrue();
        SandboxGuardrails.ContainsHarnessTampering("return a + b;").Should().BeFalse();
    }

    [Fact]
    public async Task AsyncLocalConsoleRedirector_IsolatesConcurrentWritersAndStopCapturingPreventsLateWrites()
    {
        var writerA = new BoundedStringWriter(1024);
        var writerB = new BoundedStringWriter(1024);

        var t1 = Task.Run(async () =>
        {
            using var scope = AsyncLocalConsoleRedirector.Redirect(writerA);
            await Task.Delay(15);
            Console.Write("ALPHA");
        });

        var t2 = Task.Run(async () =>
        {
            using var scope = AsyncLocalConsoleRedirector.Redirect(writerB);
            await Task.Delay(5);
            Console.Write("BETA");
        });

        await Task.WhenAll(t1, t2);
        writerA.ToString().Should().Be("ALPHA");
        writerB.ToString().Should().Be("BETA");

        writerA.StopCapturing();
        using (AsyncLocalConsoleRedirector.Redirect(writerA))
        {
            Console.Write("LATE");
        }
        writerA.ToString().Should().Be("ALPHA");
    }

    [Fact]
    public void LocalizationHelper_FormatInlineCode_EscapesHtmlAndRendersBackticks()
    {
        var output = LocalizationHelper.FormatInlineCode("Use `List<int>` not <script>alert(1)</script>");
        output.Should().Contain("<code class=\"bg-body-secondary px-1 rounded text-primary\">List&lt;int&gt;</code>");
        output.Should().NotContain("<script>");
        output.Should().Contain("&lt;script&gt;");
    }

    [Fact]
    public void LocalizationHelper_All50SeededTutorialSlugsHaveDistinctEnglishTitles()
    {
        string[] slugs =
        [
            "tong-quan-he-sinh-thai-dotnet-cai-dat-moi-truong",
            "cu-phap-csharp-nen-tang-bien-kieu-du-lieu-luong-dieu-khien",
            "cau-truc-du-lieu-xu-ly-chuoi-list-dictionary-stringbuilder",
            "4-tru-cot-lap-trinh-huong-doi-tuong-oop-trong-csharp",
            "interface-va-generics-trong-csharp-hien-dai",
            "linq-language-integrated-query-va-lambda-expressions",
            "lap-trinh-bat-dong-bo-async-await-trong-dotnet",
            "entity-framework-core-code-first-dbcontext-migrations",
            "kien-truc-aspnet-core-mvc-programcs-middleware-controller",
            "xay-dung-restful-web-api-chuan-voi-aspnet-core",
            "dependency-injection-va-nguyen-ly-solid-trong-aspnet-core",
            "phuong-thuc-va-tham-so-trong-csharp-ref-out-in-params",
            "xu-ly-ngoai-le-chuyen-sau-try-catch-exception-filters",
            "value-types-reference-types-struct-enum-nullable",
            "delegate-event-action-func-trong-csharp",
            "modern-csharp-records-pattern-matching-switch-expressions",
            "quan-ly-bo-nho-gc-idisposable-span-memory",
            "reflection-attributes-source-generators-csharp",
            "da-luong-song-song-task-parallel-library-channels-cancellation",
            "thiet-ke-quan-he-du-lieu-ef-core-fluent-api",
            "toi-uu-truy-van-hieu-nang-ef-core-asnotracking-loading",
            "transactions-concurrency-control-repository-pattern-ef-core",
            "minimal-apis-aspnet-core-high-performance-endpoints",
            "xac-thuc-phan-quyen-aspnet-core-jwt-bearer-identity-rbac",
            "logging-caching-toi-uu-hieu-nang-web-api-serilog-redis",
            "dsa-big-o-complexity-va-net-collections-internals",
            "dsa-two-pointers-sliding-window-prefix-sum-csharp",
            "dsa-monotonic-stack-queue-priorityqueue-csharp",
            "dsa-linkedlist-binary-tree-bfs-dfs-csharp",
            "dsa-dynamic-programming-memoization-tabulation-csharp",
            "dsa-graph-algorithms-dijkstra-topological-sort-dsu-csharp",
            "design-patterns-creational-singleton-factory-builder-dotnet",
            "design-patterns-structural-adapter-decorator-facade-proxy",
            "design-patterns-behavioral-strategy-observer-command",
            "enterprise-patterns-repository-unit-of-work-specification",
            "cqrs-mediator-pattern-mediatr-pipeline-behaviors",
            "clean-architecture-domain-driven-design-ddd-dotnet",
            "ket-hop-efcore-va-dapper-micro-orm-high-throughput",
            "efcore-interceptors-soft-delete-audit-logging-multitenancy",
            "kien-truc-microservices-bounded-contexts-yarp-gateway",
            "event-driven-architecture-rabbitmq-kafka-trieu-request",
            "masstransit-microservices-pub-sub-dlq-outbox-pattern",
            "inter-service-grpc-protobuf-streaming-dotnet10",
            "distributed-resilience-polly-circuit-breaker-backoff",
            "distributed-observability-opentelemetry-prometheus-grafana",
            "quan-ly-bo-nho-gc-clr-internals-gen0-gen1-gen2-loh",
            "high-performance-csharp-span-memory-ref-struct-arraypool",
            "micro-benchmarking-voi-benchmarkdotnet-toi-uu-thuat-toan",
            "chan-doan-production-dotnet-dump-trace-memory-leak-investigation",
            "container-hoa-docker-trien-khai-kubernetes-helm-chart"
        ];

        var titles = slugs
            .Select(slug => new Tutorial { Slug = slug, Title = slug }.GetTitle(isEn: true))
            .ToList();

        titles.Should().HaveCount(50);
        titles.Distinct(StringComparer.Ordinal).Should().HaveCount(50);
        titles.Should().NotContain(t => slugs.Contains(t));
    }

    [Fact]
    public void TutorialContentTranslations_All50SeededTutorialSlugsHaveEnglishMarkdownBodies()
    {
        string[] slugs =
        [
            "tong-quan-he-sinh-thai-dotnet-cai-dat-moi-truong",
            "cu-phap-csharp-nen-tang-bien-kieu-du-lieu-luong-dieu-khien",
            "cau-truc-du-lieu-xu-ly-chuoi-list-dictionary-stringbuilder",
            "4-tru-cot-lap-trinh-huong-doi-tuong-oop-trong-csharp",
            "interface-va-generics-trong-csharp-hien-dai",
            "linq-language-integrated-query-va-lambda-expressions",
            "lap-trinh-bat-dong-bo-async-await-trong-dotnet",
            "entity-framework-core-code-first-dbcontext-migrations",
            "kien-truc-aspnet-core-mvc-programcs-middleware-controller",
            "xay-dung-restful-web-api-chuan-voi-aspnet-core",
            "dependency-injection-va-nguyen-ly-solid-trong-aspnet-core",
            "phuong-thuc-va-tham-so-trong-csharp-ref-out-in-params",
            "xu-ly-ngoai-le-chuyen-sau-try-catch-exception-filters",
            "value-types-reference-types-struct-enum-nullable",
            "delegate-event-action-func-trong-csharp",
            "modern-csharp-records-pattern-matching-switch-expressions",
            "quan-ly-bo-nho-gc-idisposable-span-memory",
            "reflection-attributes-source-generators-csharp",
            "da-luong-song-song-task-parallel-library-channels-cancellation",
            "thiet-ke-quan-he-du-lieu-ef-core-fluent-api",
            "toi-uu-truy-van-hieu-nang-ef-core-asnotracking-loading",
            "transactions-concurrency-control-repository-pattern-ef-core",
            "minimal-apis-aspnet-core-high-performance-endpoints",
            "xac-thuc-phan-quyen-aspnet-core-jwt-bearer-identity-rbac",
            "logging-caching-toi-uu-hieu-nang-web-api-serilog-redis",
            "dsa-big-o-complexity-va-net-collections-internals",
            "dsa-two-pointers-sliding-window-prefix-sum-csharp",
            "dsa-monotonic-stack-queue-priorityqueue-csharp",
            "dsa-linkedlist-binary-tree-bfs-dfs-csharp",
            "dsa-dynamic-programming-memoization-tabulation-csharp",
            "dsa-graph-algorithms-dijkstra-topological-sort-dsu-csharp",
            "design-patterns-creational-singleton-factory-builder-dotnet",
            "design-patterns-structural-adapter-decorator-facade-proxy",
            "design-patterns-behavioral-strategy-observer-command",
            "enterprise-patterns-repository-unit-of-work-specification",
            "cqrs-mediator-pattern-mediatr-pipeline-behaviors",
            "clean-architecture-domain-driven-design-ddd-dotnet",
            "ket-hop-efcore-va-dapper-micro-orm-high-throughput",
            "efcore-interceptors-soft-delete-audit-logging-multitenancy",
            "kien-truc-microservices-bounded-contexts-yarp-gateway",
            "event-driven-architecture-rabbitmq-kafka-trieu-request",
            "masstransit-microservices-pub-sub-dlq-outbox-pattern",
            "inter-service-grpc-protobuf-streaming-dotnet10",
            "distributed-resilience-polly-circuit-breaker-backoff",
            "distributed-observability-opentelemetry-prometheus-grafana",
            "quan-ly-bo-nho-gc-clr-internals-gen0-gen1-gen2-loh",
            "high-performance-csharp-span-memory-ref-struct-arraypool",
            "micro-benchmarking-voi-benchmarkdotnet-toi-uu-thuat-toan",
            "chan-doan-production-dotnet-dump-trace-memory-leak-investigation",
            "container-hoa-docker-trien-khai-kubernetes-helm-chart"
        ];

        foreach (var slug in slugs)
        {
            var enMarkdown = TutorialContentTranslations.GetContentMarkdownEn(slug);
            enMarkdown.Should().NotBeNullOrWhiteSpace($"tutorial '{slug}' must have an English Markdown body");
            enMarkdown!.Length.Should().BeGreaterThan(200, $"tutorial '{slug}' English translation must be complete, not a stub");
        }
    }
}
