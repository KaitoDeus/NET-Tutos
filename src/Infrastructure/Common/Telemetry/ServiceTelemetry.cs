using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace NET_Tutos.BuildingBlocks.Common.Telemetry;

public sealed record ServiceOperationMetricDto(
    string Operation,
    long TotalCalls,
    long FailedCalls,
    double AverageLatencyMs);

public sealed record ServiceTelemetrySnapshotDto(
    string ServiceName,
    string ActivitySourceName,
    string MeterName,
    long UptimeSeconds,
    long TotalRequests,
    long FailedRequests,
    double SuccessRatePercent,
    double AverageLatencyMs,
    IReadOnlyList<ServiceOperationMetricDto> Operations);

/// <summary>
/// Shared W3C OpenTelemetry ActivitySource and Meter instrumentation for NET-Tutos microservices and API Gateway.
/// </summary>
public sealed class ServiceTelemetry
{
    private const int MaxTrackedOperations = 64;
    private readonly string _serviceName;
    private readonly DateTime _startedAtUtc = DateTime.UtcNow;
    private readonly Counter<long> _requestCounter;
    private readonly Histogram<double> _latencyHistogram;
    private readonly LatencyHistogram _promLatencyHistogram = new();
    private readonly ConcurrentDictionary<string, OperationTracker> _operations = new(StringComparer.OrdinalIgnoreCase);

    private long _totalRequests;
    private long _failedRequests;
    private long _status2xx;
    private long _status3xx;
    private long _status4xx;
    private long _status5xx;
    private long _totalLatencyMicros;

    public ActivitySource ActivitySource { get; }
    public Meter Meter { get; }

    public ServiceTelemetry(string serviceName)
    {
        _serviceName = string.IsNullOrWhiteSpace(serviceName) ? "NET-Tutos.Service" : serviceName.Trim();
        ActivitySource = new ActivitySource($"{_serviceName}.Tracing", "1.0.0");
        Meter = new Meter($"{_serviceName}.Metrics", "1.0.0");

        _requestCounter = Meter.CreateCounter<long>("nettutos.requests.total", description: "Total HTTP/RPC requests processed");
        _latencyHistogram = Meter.CreateHistogram<double>("nettutos.requests.duration.ms", unit: "ms", description: "Request execution duration in milliseconds");
    }

    public Activity? StartActivity(string operationName, ActivityKind kind = ActivityKind.Internal)
    {
        return ActivitySource.StartActivity(operationName, kind);
    }

    public void RecordOperation(string operation, double durationMs, bool isSuccess)
        => RecordOperation(operation, durationMs, isSuccess ? 200 : 500);

    public void RecordOperation(string operation, double durationMs, int statusCode)
    {
        bool isSuccess = statusCode < 500;
        Interlocked.Increment(ref _totalRequests);
        if (!isSuccess)
        {
            Interlocked.Increment(ref _failedRequests);
        }

        switch (statusCode)
        {
            case >= 500: Interlocked.Increment(ref _status5xx); break;
            case >= 400: Interlocked.Increment(ref _status4xx); break;
            case >= 300: Interlocked.Increment(ref _status3xx); break;
            default: Interlocked.Increment(ref _status2xx); break;
        }

        long micros = (long)Math.Max(0, durationMs * 1000.0);
        Interlocked.Add(ref _totalLatencyMicros, micros);

        string safeOp = string.IsNullOrWhiteSpace(operation) ? "unknown" : operation.Trim();
        if (!_operations.ContainsKey(safeOp) && _operations.Count >= MaxTrackedOperations)
        {
            safeOp = "other";
        }

        _requestCounter.Add(1,
            new KeyValuePair<string, object?>("operation", safeOp),
            new KeyValuePair<string, object?>("status_class", PrometheusMetricsBuilder.FormatStatusClass(statusCode)));
        _latencyHistogram.Record(durationMs, new KeyValuePair<string, object?>("operation", safeOp));
        _promLatencyHistogram.Observe(durationMs);

        var tracker = _operations.GetOrAdd(safeOp, _ => new OperationTracker());
        tracker.Record(micros, isSuccess);
    }

    public string ToPrometheusMetrics(Action<PrometheusMetricsBuilder>? enrich = null)
    {
        var snapshot = GetSnapshot();
        var builder = new PrometheusMetricsBuilder()
            .AppendStandardRuntimeMetrics(snapshot.ServiceName, snapshot.UptimeSeconds)
            .AddCounter("nettutos_service_requests_total", "Total HTTP/RPC requests handled by the service by status class.", Interlocked.Read(ref _status2xx), ("service", snapshot.ServiceName), ("status", "2xx"))
            .AddCounter("nettutos_service_requests_total", "Total HTTP/RPC requests handled by the service by status class.", Interlocked.Read(ref _status3xx), ("service", snapshot.ServiceName), ("status", "3xx"))
            .AddCounter("nettutos_service_requests_total", "Total HTTP/RPC requests handled by the service by status class.", Interlocked.Read(ref _status4xx), ("service", snapshot.ServiceName), ("status", "4xx"))
            .AddCounter("nettutos_service_requests_total", "Total HTTP/RPC requests handled by the service by status class.", Interlocked.Read(ref _status5xx), ("service", snapshot.ServiceName), ("status", "5xx"))
            .AddGauge("nettutos_service_success_rate_percent", "Percentage of non-5xx requests.", snapshot.SuccessRatePercent, ("service", snapshot.ServiceName))
            .AddGauge("nettutos_service_avg_latency_ms", "Average request processing latency in milliseconds.", snapshot.AverageLatencyMs, ("service", snapshot.ServiceName))
            .AddHistogram("nettutos_service_duration_ms", "HTTP/RPC request duration histogram in milliseconds.", _promLatencyHistogram.GetSnapshot(), ("service", snapshot.ServiceName));

        foreach (var op in snapshot.Operations)
        {
            long succeeded = Math.Max(0, op.TotalCalls - op.FailedCalls);
            builder.AddCounter("nettutos_service_operation_calls_total", "Total calls per normalized service operation.", succeeded, ("service", snapshot.ServiceName), ("operation", op.Operation), ("outcome", "success"));
            builder.AddCounter("nettutos_service_operation_calls_total", "Total calls per normalized service operation.", op.FailedCalls, ("service", snapshot.ServiceName), ("operation", op.Operation), ("outcome", "failed"));
            builder.AddGauge("nettutos_service_operation_avg_latency_ms", "Average operation latency in milliseconds.", op.AverageLatencyMs, ("service", snapshot.ServiceName), ("operation", op.Operation));
        }

        enrich?.Invoke(builder);
        return builder.Build();
    }

    public ServiceTelemetrySnapshotDto GetSnapshot()
    {
        long total = Interlocked.Read(ref _totalRequests);
        long failed = Interlocked.Read(ref _failedRequests);
        long totalMicros = Interlocked.Read(ref _totalLatencyMicros);

        double successRate = total > 0 ? Math.Round((double)(total - failed) / total * 100.0, 2) : 100.0;
        double avgLatencyMs = total > 0 ? Math.Round(totalMicros / 1000.0 / total, 2) : 0.0;

        var ops = _operations
            .Select(kvp => kvp.Value.ToDto(kvp.Key))
            .OrderByDescending(o => o.TotalCalls)
            .ToList();

        return new ServiceTelemetrySnapshotDto(
            ServiceName: _serviceName,
            ActivitySourceName: ActivitySource.Name,
            MeterName: Meter.Name,
            UptimeSeconds: (long)Math.Max(0, (DateTime.UtcNow - _startedAtUtc).TotalSeconds),
            TotalRequests: total,
            FailedRequests: failed,
            SuccessRatePercent: successRate,
            AverageLatencyMs: avgLatencyMs,
            Operations: ops);
    }

    private sealed class OperationTracker
    {
        private long _calls;
        private long _failures;
        private long _latencyMicros;

        public void Record(long micros, bool isSuccess)
        {
            Interlocked.Increment(ref _calls);
            if (!isSuccess)
            {
                Interlocked.Increment(ref _failures);
            }
            Interlocked.Add(ref _latencyMicros, micros);
        }

        public ServiceOperationMetricDto ToDto(string operation)
        {
            long calls = Interlocked.Read(ref _calls);
            long failures = Interlocked.Read(ref _failures);
            long micros = Interlocked.Read(ref _latencyMicros);
            double avgMs = calls > 0 ? Math.Round(micros / 1000.0 / calls, 2) : 0.0;
            return new ServiceOperationMetricDto(operation, calls, failures, avgMs);
        }
    }
}
