using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace NET_Tutos.BuildingBlocks.Common.Sandbox;

public sealed record SandboxWorkerRequest(string Code, int TimeoutMs);

public sealed record SandboxWorkerResult(
    bool IsSuccess,
    string Output,
    string? Error,
    long ExecutionTimeMs,
    bool IsTimeout);

/// <summary>
/// Executes untrusted C# snippets inside an ephemeral, single-use child OS process
/// with stripped environment variables, isolated working directory, bounded stdio reads,
/// and hard process-tree termination on timeout.
/// </summary>
public static class OutOfProcessSandboxRunner
{
    public const string WorkerAssemblyFileName = "NET-Tutos.CodeRunner.Worker.dll";
    private const int StartupGraceMs = 4_000;
    private const int MaxStderrChars = 4_096;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static string? ResolveWorkerDllPath(string? configuredPath = null)
    {
        if (!string.IsNullOrWhiteSpace(configuredPath) && File.Exists(configuredPath))
        {
            return Path.GetFullPath(configuredPath);
        }

        string baseDir = AppContext.BaseDirectory;
        string[] candidates =
        [
            Path.Combine(baseDir, WorkerAssemblyFileName),
            Path.Combine(baseDir, "worker", WorkerAssemblyFileName)
        ];

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return Path.GetFullPath(candidate);
            }
        }

        return null;
    }

    public static async Task<SandboxWorkerResult> ExecuteAsync(
        string workerDllPath,
        string code,
        int timeoutMs,
        CancellationToken cancellationToken = default)
    {
        int safeTimeoutMs = SandboxGuardrails.ClampTimeoutMs(timeoutMs);
        var stopwatch = Stopwatch.StartNew();

        string tempWorkDir = Path.Combine(Path.GetTempPath(), "nettutos-sandbox-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempWorkDir);

        try
        {
            var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
            var psi = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = tempWorkDir,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardInputEncoding = utf8NoBom,
                StandardOutputEncoding = utf8NoBom,
                StandardErrorEncoding = utf8NoBom
            };
            psi.ArgumentList.Add(workerDllPath);

            // Strip inherited host secrets (API keys, DB passwords, OAuth secrets, signing keys).
            var preservedKeys = new[] { "PATH", "DOTNET_ROOT", "SystemRoot", "WINDIR", "TMP", "TEMP", "HOME" };
            var preserved = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var key in preservedKeys)
            {
                var value = Environment.GetEnvironmentVariable(key);
                if (!string.IsNullOrEmpty(value))
                {
                    preserved[key] = value;
                }
            }

            psi.Environment.Clear();
            foreach (var (key, value) in preserved)
            {
                psi.Environment[key] = value;
            }
            psi.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
            psi.Environment["DOTNET_NOLOGO"] = "1";
            psi.Environment["DOTNET_EnableDiagnostics"] = "0";
            psi.Environment["TMP"] = tempWorkDir;
            psi.Environment["TEMP"] = tempWorkDir;

            using var process = Process.Start(psi)
                ?? throw new InvalidOperationException("Failed to start isolated Roslyn sandbox worker process.");

            string requestJson = JsonSerializer.Serialize(new SandboxWorkerRequest(code, safeTimeoutMs), JsonOptions);
            try
            {
                await process.StandardInput.WriteAsync(requestJson.AsMemory(), cancellationToken);
                await process.StandardInput.FlushAsync(cancellationToken);
                process.StandardInput.Close();
            }
            catch (OperationCanceledException)
            {
                TryKillProcessTree(process);
                stopwatch.Stop();
                return new SandboxWorkerResult(
                    IsSuccess: false,
                    Output: string.Empty,
                    Error: $"Thời gian chạy vượt quá giới hạn an toàn ({safeTimeoutMs / 1000.0:F1}s). Tiến trình cô lập đã bị dừng.",
                    ExecutionTimeMs: stopwatch.ElapsedMilliseconds,
                    IsTimeout: true);
            }

            var stdoutTask = ReadBoundedAsync(process.StandardOutput, SandboxGuardrails.MaxOutputCharacters * 4);
            var stderrTask = ReadBoundedAsync(process.StandardError, MaxStderrChars);

            using var hardTimeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            hardTimeoutCts.CancelAfter(safeTimeoutMs + StartupGraceMs);

            try
            {
                await process.WaitForExitAsync(hardTimeoutCts.Token);
            }
            catch (OperationCanceledException)
            {
                TryKillProcessTree(process);
                stopwatch.Stop();
                return new SandboxWorkerResult(
                    IsSuccess: false,
                    Output: string.Empty,
                    Error: $"Thời gian chạy vượt quá giới hạn an toàn ({safeTimeoutMs / 1000.0:F1}s). Tiến trình cô lập đã bị dừng.",
                    ExecutionTimeMs: stopwatch.ElapsedMilliseconds,
                    IsTimeout: true);
            }

            string stdout = await stdoutTask;
            string stderr = await stderrTask;
            stopwatch.Stop();

            if (!string.IsNullOrWhiteSpace(stdout))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<SandboxWorkerResult>(stdout, JsonOptions);
                    if (parsed != null)
                    {
                        return parsed;
                    }
                }
                catch (JsonException)
                {
                    // Fall through to structured error below.
                }
            }

            return new SandboxWorkerResult(
                IsSuccess: false,
                Output: string.Empty,
                Error: string.IsNullOrWhiteSpace(stderr)
                    ? $"Worker exited unexpectedly with code {process.ExitCode}."
                    : $"Isolated worker error: {stderr.Trim()}",
                ExecutionTimeMs: stopwatch.ElapsedMilliseconds,
                IsTimeout: false);
        }
        finally
        {
            try
            {
                if (Directory.Exists(tempWorkDir))
                {
                    Directory.Delete(tempWorkDir, recursive: true);
                }
            }
            catch
            {
                // Best-effort temp cleanup.
            }
        }
    }

    private static async Task<string> ReadBoundedAsync(StreamReader reader, int maxChars)
    {
        var sb = new StringBuilder();
        var buffer = new char[1024];
        int remaining = maxChars;
        while (remaining > 0)
        {
            int read = await reader.ReadAsync(buffer.AsMemory(0, Math.Min(buffer.Length, remaining)));
            if (read == 0) break;
            sb.Append(buffer, 0, read);
            remaining -= read;
        }
        return sb.ToString();
    }

    private static void TryKillProcessTree(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit(1000);
            }
        }
        catch
        {
            // Ignore race if process exited concurrently.
        }
    }
}
