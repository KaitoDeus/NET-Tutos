using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using NET_Tutos.BuildingBlocks.Common.Sandbox;

var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
Console.InputEncoding = utf8NoBom;
Console.OutputEncoding = utf8NoBom;
var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

// Pre-build immutable ScriptOptions metadata while parked on stdin (no untrusted code execution).
var options = ScriptOptions.Default
    .AddImports(
        "System",
        "System.Collections.Generic",
        "System.Linq",
        "System.Text",
        "System.Threading.Channels",
        "System.Threading.Tasks",
        "System.Text.Json")
    .AddReferences(
        typeof(object).Assembly,
        typeof(Console).Assembly,
        typeof(Enumerable).Assembly,
        typeof(List<>).Assembly,
        typeof(System.Threading.Channels.Channel).Assembly,
        typeof(JsonSerializer).Assembly);

var input = (await Console.In.ReadToEndAsync()).TrimStart('\uFEFF');
var request = string.IsNullOrWhiteSpace(input)
    ? null
    : JsonSerializer.Deserialize<WorkerRequest>(input, jsonOptions);

if (request == null || string.IsNullOrWhiteSpace(request.Code))
{
    WriteResult(new WorkerResult(false, string.Empty, "Mã nguồn không được để trống.", 0, false), jsonOptions);
    return 0;
}

var securityError = SandboxGuardrails.ValidateSecurityAndLimits(request.Code);
if (!string.IsNullOrEmpty(securityError))
{
    WriteResult(new WorkerResult(false, string.Empty, securityError, 0, false), jsonOptions);
    return 0;
}

var syntaxError = RoslynSemanticSandbox.ValidateSyntax(request.Code);
if (!string.IsNullOrEmpty(syntaxError))
{
    WriteResult(new WorkerResult(false, string.Empty, syntaxError, 0, false), jsonOptions);
    return 0;
}

int safeTimeoutMs = SandboxGuardrails.ClampTimeoutMs(request.TimeoutMs);

var stopwatch = Stopwatch.StartNew();
var writer = new BoundedStringWriter(SandboxGuardrails.MaxOutputCharacters);
IDisposable? redirectScope = null;
var originalOut = Console.Out;

try
{
    using var cts = new CancellationTokenSource(safeTimeoutMs);
    redirectScope = AsyncLocalConsoleRedirector.Redirect(writer);

    var script = CSharpScript.Create(request.Code, options);
    var diagnostics = script.Compile(cts.Token);
    var errors = diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToList();

    if (errors.Count > 0)
    {
        var msg = string.Join("\n", errors.Select(e =>
        {
            var span = e.Location.GetLineSpan();
            return $"[Dòng {span.StartLinePosition.Line + 1}, Cột {span.StartLinePosition.Character + 1}] {e.GetMessage()}";
        }));
        stopwatch.Stop();
        writer.StopCapturing();
        redirectScope.Dispose();
        WriteResult(new WorkerResult(false, writer.ToString(), $"Lỗi biên dịch (Compilation Error):\n{msg}", stopwatch.ElapsedMilliseconds, false), jsonOptions, originalOut);
        return 0;
    }

    var semanticError = RoslynSemanticSandbox.ValidateCompilation(script.GetCompilation());
    if (!string.IsNullOrEmpty(semanticError))
    {
        stopwatch.Stop();
        writer.StopCapturing();
        redirectScope.Dispose();
        WriteResult(new WorkerResult(false, string.Empty, semanticError, stopwatch.ElapsedMilliseconds, false), jsonOptions, originalOut);
        return 0;
    }

    var state = await script.RunAsync(cancellationToken: cts.Token);
    stopwatch.Stop();
    writer.StopCapturing();
    redirectScope.Dispose();

    var output = writer.ToString();
    if (string.IsNullOrWhiteSpace(output) && state.ReturnValue != null)
    {
        output = state.ReturnValue.ToString() ?? string.Empty;
    }

    WriteResult(
        new WorkerResult(
            true,
            string.IsNullOrWhiteSpace(output) ? "[Chương trình kết thúc thành công - Không có dữ liệu in ra màn hình]" : output,
            null,
            stopwatch.ElapsedMilliseconds,
            false),
        jsonOptions,
        originalOut);
    return 0;
}
catch (OperationCanceledException)
{
    stopwatch.Stop();
    writer.StopCapturing();
    redirectScope?.Dispose();
    WriteResult(
        new WorkerResult(
            false,
            writer.ToString(),
            $"Thời gian chạy vượt quá giới hạn an toàn ({safeTimeoutMs / 1000.0:F1}s). Vui lòng kiểm tra lại vòng lặp hoặc thuật toán.",
            stopwatch.ElapsedMilliseconds,
            true),
        jsonOptions,
        originalOut);
    return 0;
}
catch (CompilationErrorException ex)
{
    stopwatch.Stop();
    writer.StopCapturing();
    redirectScope?.Dispose();
    WriteResult(
        new WorkerResult(false, writer.ToString(), $"Lỗi biên dịch:\n{string.Join("\n", ex.Diagnostics.Select(d => d.GetMessage()))}", stopwatch.ElapsedMilliseconds, false),
        jsonOptions,
        originalOut);
    return 0;
}
catch (Exception ex)
{
    stopwatch.Stop();
    writer.StopCapturing();
    redirectScope?.Dispose();
    WriteResult(
        new WorkerResult(false, writer.ToString(), $"Lỗi thời gian chạy (Runtime Error): {ex.GetType().Name}\n{ex.Message}", stopwatch.ElapsedMilliseconds, false),
        jsonOptions,
        originalOut);
    return 0;
}

static void WriteResult(WorkerResult result, JsonSerializerOptions options, TextWriter? target = null)
{
    var writer = target ?? Console.Out;
    writer.Write(JsonSerializer.Serialize(result, options));
    writer.Flush();
}

internal sealed record WorkerRequest(string Code, int TimeoutMs);
internal sealed record WorkerResult(bool IsSuccess, string Output, string? Error, long ExecutionTimeMs, bool IsTimeout);
