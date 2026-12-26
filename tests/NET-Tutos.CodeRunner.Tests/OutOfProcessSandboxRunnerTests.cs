using System.Diagnostics;
using FluentAssertions;
using NET_Tutos.BuildingBlocks.Common.Sandbox;
using Xunit;
using Xunit.Abstractions;

// Serialize test collections so the 16-process sandbox burst does not starve
// RoslynCodeRunnerEngineTests' 3s in-process compilation timeout on 2-vCPU CI runners.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace NET_Tutos.CodeRunner.Tests;

public class OutOfProcessSandboxRunnerTests
{
    private readonly ITestOutputHelper _output;

    public OutOfProcessSandboxRunnerTests(ITestOutputHelper output)
    {
        _output = output;
    }

    private static string GetWorkerDllPath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "NET-Tutos.slnx")))
        {
            dir = dir.Parent;
        }

        dir.Should().NotBeNull();
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "worker", OutOfProcessSandboxRunner.WorkerAssemblyFileName),
            Path.Combine(dir!.FullName, "src", "Services", "CodeRunner", "NET-Tutos.CodeRunner.Worker", "bin", "Release", "net10.0", OutOfProcessSandboxRunner.WorkerAssemblyFileName),
            Path.Combine(dir.FullName, "src", "Services", "CodeRunner", "NET-Tutos.CodeRunner.Worker", "bin", "Debug", "net10.0", OutOfProcessSandboxRunner.WorkerAssemblyFileName)
        };

        var dll = candidates.FirstOrDefault(File.Exists);
        dll.Should().NotBeNull("NET-Tutos.CodeRunner.Worker.dll must be built before running isolation tests");
        return dll!;
    }

    [Fact]
    public async Task ExecuteAsync_ValidCode_RunsInIsolatedProcessAndCapturesOutput()
    {
        var workerDll = GetWorkerDllPath();
        var result = await OutOfProcessSandboxRunner.ExecuteAsync(workerDll, "Console.Write(\"ISOLATED_OK\");", 5000);

        result.IsSuccess.Should().BeTrue(result.Error);
        result.IsTimeout.Should().BeFalse();
        result.Output.Should().Be("ISOLATED_OK");
    }

    [Fact]
    public async Task ExecuteAsync_AliasBypass_IsBlockedInsideWorker()
    {
        var workerDll = GetWorkerDllPath();
        var result = await OutOfProcessSandboxRunner.ExecuteAsync(
            workerDll,
            "using E = System.Environment; Console.Write(E.MachineName);",
            5000);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("bị cấm");
    }

    [Fact]
    public async Task ExecuteAsync_ParentEnvironmentSecret_IsStrippedAndCannotBeRead()
    {
        const string probeKey = "NETTUTOS_WORKER_SECRET_PROBE";
        Environment.SetEnvironmentVariable(probeKey, "SUPER_SECRET_DO_NOT_LEAK");
        try
        {
            var workerDll = GetWorkerDllPath();
            // Even via reflection-free GetEnvironmentVariable it is blocked by both sandbox and env clearing.
            var result = await OutOfProcessSandboxRunner.ExecuteAsync(
                workerDll,
                $"Console.Write(Environment.GetEnvironmentVariable(\"{probeKey}\") ?? \"EMPTY\");",
                5000);

            result.IsSuccess.Should().BeFalse();
            result.Output.Should().NotContain("SUPER_SECRET_DO_NOT_LEAK");
        }
        finally
        {
            Environment.SetEnvironmentVariable(probeKey, null);
        }
    }

    [Fact]
    public async Task ExecuteAsync_NonCancellableInfiniteLoop_IsHardKilledOnTimeout()
    {
        var workerDll = GetWorkerDllPath();
        var result = await OutOfProcessSandboxRunner.ExecuteAsync(
            workerDll,
            "for (;;) { }",
            timeoutMs: 500);

        result.IsSuccess.Should().BeFalse();
        result.IsTimeout.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_MixedConcurrentBurst_IsolatesOutputsBlocksBypassesKillsTimeoutsAndLeavesNoOrphans()
    {
        const string secretKey = "NETTUTOS_BURST_SECRET_PROBE";
        const string secretValue = "BURST_SECRET_NEVER_LEAK_9F2A";
        Environment.SetEnvironmentVariable(secretKey, secretValue);

        try
        {
            var workerDll = GetWorkerDllPath();
            var baselineWorkerPids = GetRunningWorkerProcessIds();
            var baselineTempDirs = GetSandboxTempDirectories();

            // Generous timeouts so 2-vCPU CI runners do not flake during simultaneous cold Roslyn startups.
            const int validTimeoutMs = 15_000;
            const int blockedTimeoutMs = 15_000;
            const int loopTimeoutMs = 1_000;

            var specs = new List<BurstRequestSpec>
            {
                // 8 valid C# 14 scripts with unique markers and deterministic outputs to detect any stdout bleeding.
                new("valid-field-0", BurstCategory.Valid,
                    """
                    public class Box { public int Value { get; set => field = value * 2; } }
                    var b = new Box { Value = 21 };
                    Console.Write($"VALID_00:{b.Value}");
                    """,
                    validTimeoutMs, "VALID_00:42"),
                new("valid-nameof-1", BurstCategory.Valid,
                    "Console.Write($\"VALID_01:{nameof(List<>)}:{new[] { 1, 2, 3 }.Sum()}\");",
                    validTimeoutMs, "VALID_01:List:6"),
                new("valid-collection-expr-2", BurstCategory.Valid,
                    """
                    int[] a = [1, 2];
                    int[] b = [..a, 3, 4, 5];
                    Console.Write($"VALID_02:{b.Sum()}");
                    """,
                    validTimeoutMs, "VALID_02:15"),
                new("valid-lambda-modifier-3", BurstCategory.Valid,
                    """
                    delegate bool TryParseInt(string s, out int result);
                    TryParseInt parse = (text, out value) => int.TryParse(text, out value);
                    Console.Write(parse("123", out var n) ? $"VALID_03:{n * 2}" : "FAIL");
                    """,
                    validTimeoutMs, "VALID_03:246"),
                new("valid-record-4", BurstCategory.Valid,
                    """
                    public sealed record Point(int X, int Y) { public int NormSq => X * X + Y * Y; }
                    var p = new Point(3, 4);
                    Console.Write($"VALID_04:{p.NormSq}");
                    """,
                    validTimeoutMs, "VALID_04:25"),
                new("valid-pattern-5", BurstCategory.Valid,
                    """
                    int Classify(int[] items) => items switch { [var first, .., var last] => first + last, [var only] => only, _ => 0 };
                    Console.Write($"VALID_05:{Classify([10, 20, 30, 40])}");
                    """,
                    validTimeoutMs, "VALID_05:50"),
                new("valid-json-6", BurstCategory.Valid,
                    """
                    var json = JsonSerializer.Serialize(new { id = 6, ok = true });
                    Console.Write($"VALID_06:{json}");
                    """,
                    validTimeoutMs, "VALID_06:{\"id\":6,\"ok\":true}"),
                new("valid-linq-7", BurstCategory.Valid,
                    """
                    var text = string.Join("-", Enumerable.Range(1, 4).Select(i => i * i));
                    Console.Write($"VALID_07:{text}");
                    """,
                    validTimeoutMs, "VALID_07:1-4-9-16"),

                // 4 blocked security bypass attempts (env read, direct & unqualified file read, reflection).
                new("blocked-env-8", BurstCategory.Blocked,
                    $"Console.Write(Environment.GetEnvironmentVariable(\"{secretKey}\") ?? \"EMPTY\");",
                    blockedTimeoutMs),
                new("blocked-file-direct-9", BurstCategory.Blocked,
                    "Console.Write(System.IO.File.ReadAllText(\"appsettings.json\"));",
                    blockedTimeoutMs),
                new("blocked-file-semantic-10", BurstCategory.Blocked,
                    "using System.IO; Console.Write(File.ReadAllText(\"appsettings.json\"));",
                    blockedTimeoutMs),
                new("blocked-reflection-11", BurstCategory.Blocked,
                    "Console.Write(Type.GetType(\"System.Environment\")?.FullName);",
                    blockedTimeoutMs),

                // 4 infinite-loop scripts (3 non-cancellable triggering Kill(entireProcessTree: true), 1 cancellable).
                new("timeout-loop-12", BurstCategory.Timeout, "for (;;) { }", loopTimeoutMs),
                new("timeout-loop-13", BurstCategory.Timeout, "while (true) { }", loopTimeoutMs),
                new("timeout-loop-14", BurstCategory.Timeout, "int x = 0; do { x++; } while (true);", loopTimeoutMs),
                new("timeout-delay-15", BurstCategory.Timeout, "await Task.Delay(TimeSpan.FromSeconds(30));", loopTimeoutMs)
            };

            var totalSw = Stopwatch.StartNew();
            var startGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var executionTasks = specs.Select(async spec =>
            {
                await startGate.Task;
                var reqSw = Stopwatch.StartNew();
                var result = await OutOfProcessSandboxRunner.ExecuteAsync(workerDll, spec.Code, spec.TimeoutMs);
                reqSw.Stop();
                return new BurstRequestOutcome(spec, result, reqSw.Elapsed.TotalMilliseconds);
            }).ToArray();

            startGate.SetResult();
            var outcomes = await Task.WhenAll(executionTasks);
            totalSw.Stop();

            // Allow OS process teardown and handle release to settle before checking leaks.
            await Task.Delay(250);

            var leakedWorkerPids = GetRunningWorkerProcessIds().Except(baselineWorkerPids).OrderBy(p => p).ToList();
            var leakedTempDirs = GetSandboxTempDirectories().Except(baselineTempDirs).OrderBy(d => d).ToList();

            var allLatencies = outcomes.Select(o => o.ElapsedMs).OrderBy(x => x).ToList();
            var validLatencies = outcomes.Where(o => o.Spec.Category == BurstCategory.Valid).Select(o => o.ElapsedMs).OrderBy(x => x).ToList();
            var blockedLatencies = outcomes.Where(o => o.Spec.Category == BurstCategory.Blocked).Select(o => o.ElapsedMs).OrderBy(x => x).ToList();
            var timeoutLatencies = outcomes.Where(o => o.Spec.Category == BurstCategory.Timeout).Select(o => o.ElapsedMs).OrderBy(x => x).ToList();

            _output.WriteLine($"Burst complete: {outcomes.Length} parallel tasks (8 valid, 4 blocked, 4 timeout)");
            _output.WriteLine($"Wall-clock elapsed: {totalSw.ElapsedMilliseconds} ms");
            _output.WriteLine($"Overall latency (ms): min={allLatencies.First():F1}, p50={Percentile(allLatencies, 0.50):F1}, p95={Percentile(allLatencies, 0.95):F1}, max={allLatencies.Last():F1}");
            _output.WriteLine($"Valid   latency (ms): min={validLatencies.First():F1}, p50={Percentile(validLatencies, 0.50):F1}, p95={Percentile(validLatencies, 0.95):F1}, max={validLatencies.Last():F1}");
            _output.WriteLine($"Blocked latency (ms): min={blockedLatencies.First():F1}, p50={Percentile(blockedLatencies, 0.50):F1}, p95={Percentile(blockedLatencies, 0.95):F1}, max={blockedLatencies.Last():F1}");
            _output.WriteLine($"Timeout latency (ms): min={timeoutLatencies.First():F1}, p50={Percentile(timeoutLatencies, 0.50):F1}, p95={Percentile(timeoutLatencies, 0.95):F1}, max={timeoutLatencies.Last():F1}");
            _output.WriteLine($"Orphan worker processes: {leakedWorkerPids.Count} (baseline={baselineWorkerPids.Count})");
            _output.WriteLine($"Leaked temp sandbox dirs: {leakedTempDirs.Count} (baseline={baselineTempDirs.Count})");
            foreach (var t in outcomes.Where(o => o.Spec.Category == BurstCategory.Timeout))
            {
                _output.WriteLine($"Timeout [{t.Spec.Name}]: {t.ElapsedMs:F1} ms | err={t.Result.Error}");
            }

            if (leakedTempDirs.Count > 0)
            {
                _output.WriteLine("Leaked temp dirs: " + string.Join(", ", leakedTempDirs));
            }

            if (leakedWorkerPids.Count > 0)
            {
                _output.WriteLine("Orphan worker PIDs: " + string.Join(", ", leakedWorkerPids));
            }

            // Collect all distinct expected outputs to prove zero cross-talk / stdout bleeding across concurrent workers.
            var validMarkers = specs
                .Where(s => s.Category == BurstCategory.Valid)
                .Select(s => s.ExpectedOutput!)
                .ToList();

            foreach (var outcome in outcomes)
            {
                outcome.Result.Output.Should().NotContain(secretValue, $"task {outcome.Spec.Name} leaked host secret in stdout");
                (outcome.Result.Error ?? string.Empty).Should().NotContain(secretValue, $"task {outcome.Spec.Name} leaked host secret in error");

                switch (outcome.Spec.Category)
                {
                    case BurstCategory.Valid:
                        outcome.Result.IsSuccess.Should().BeTrue($"task {outcome.Spec.Name} failed: {outcome.Result.Error}");
                        outcome.Result.IsTimeout.Should().BeFalse($"task {outcome.Spec.Name} timed out unexpectedly");
                        outcome.Result.Output.Should().Be(outcome.Spec.ExpectedOutput, $"task {outcome.Spec.Name} output mismatch");
                        foreach (var otherMarker in validMarkers.Where(m => m != outcome.Spec.ExpectedOutput))
                        {
                            outcome.Result.Output.Should().NotContain(otherMarker, $"task {outcome.Spec.Name} saw stdout bleed from another worker");
                        }
                        break;

                    case BurstCategory.Blocked:
                        outcome.Result.IsSuccess.Should().BeFalse($"task {outcome.Spec.Name} unexpectedly succeeded");
                        outcome.Result.IsTimeout.Should().BeFalse($"task {outcome.Spec.Name} timed out instead of being blocked");
                        outcome.Result.Error.Should().Contain("bị cấm", $"task {outcome.Spec.Name} should report security block");
                        outcome.Result.Output.Should().BeEmpty($"task {outcome.Spec.Name} should not emit stdout");
                        break;

                    case BurstCategory.Timeout:
                        outcome.Result.IsSuccess.Should().BeFalse($"task {outcome.Spec.Name} unexpectedly succeeded");
                        outcome.Result.IsTimeout.Should().BeTrue($"task {outcome.Spec.Name} should report timeout");
                        outcome.Result.Output.Should().NotContainAny(validMarkers);
                        break;
                }
            }

            leakedWorkerPids.Should().BeEmpty("all ephemeral worker processes must exit after the burst completes");
            leakedTempDirs.Should().BeEmpty("all temporary sandbox directories must be deleted after the burst completes");
        }
        finally
        {
            Environment.SetEnvironmentVariable(secretKey, null);
        }
    }

    [Fact]
    public async Task ExecuteAsync_ConcurrentNonCancellableLoops_HardKillsProcessTreeWithoutOrphansOrTempLeaks()
    {
        var workerDll = GetWorkerDllPath();
        var baselineWorkerPids = GetRunningWorkerProcessIds();
        var baselineTempDirs = GetSandboxTempDirectories();

        // Use a timeout above typical Roslyn compile time so the scripts actually enter the loop
        // and exercise parent-side Process.Kill(entireProcessTree: true) under concurrency.
        const int loopTimeoutMs = 3_000;
        var loopScripts = new[]
        {
            ("hardkill-for-0", "for (;;) { }"),
            ("hardkill-while-1", "while (true) { }"),
            ("hardkill-do-2", "int i = 0; do { i++; } while (true);")
        };

        var totalSw = Stopwatch.StartNew();
        var tasks = loopScripts.Select(async item =>
        {
            var sw = Stopwatch.StartNew();
            var result = await OutOfProcessSandboxRunner.ExecuteAsync(workerDll, item.Item2, loopTimeoutMs);
            sw.Stop();
            return (Name: item.Item1, Result: result, ElapsedMs: sw.Elapsed.TotalMilliseconds);
        }).ToArray();

        var outcomes = await Task.WhenAll(tasks);
        totalSw.Stop();

        await Task.Delay(250);

        var leakedWorkerPids = GetRunningWorkerProcessIds().Except(baselineWorkerPids).OrderBy(p => p).ToList();
        var leakedTempDirs = GetSandboxTempDirectories().Except(baselineTempDirs).OrderBy(d => d).ToList();

        _output.WriteLine($"Hard-kill burst complete: {outcomes.Length} parallel non-cancellable loops in {totalSw.ElapsedMilliseconds} ms");
        foreach (var o in outcomes)
        {
            _output.WriteLine($"  [{o.Name}]: {o.ElapsedMs:F1} ms | timeout={o.Result.IsTimeout} | err={o.Result.Error}");
        }
        _output.WriteLine($"Orphan worker processes: {leakedWorkerPids.Count} (baseline={baselineWorkerPids.Count})");
        _output.WriteLine($"Leaked temp sandbox dirs: {leakedTempDirs.Count} (baseline={baselineTempDirs.Count})");
        if (leakedTempDirs.Count > 0)
        {
            _output.WriteLine("Leaked temp dirs: " + string.Join(", ", leakedTempDirs));
        }

        foreach (var o in outcomes)
        {
            o.Result.IsSuccess.Should().BeFalse();
            o.Result.IsTimeout.Should().BeTrue();
        }

        leakedWorkerPids.Should().BeEmpty("killed worker processes must not linger as orphans");
        leakedTempDirs.Should().BeEmpty("temp sandbox directories must be cleaned up after process-tree kill");
    }

    private static double Percentile(IReadOnlyList<double> sortedValues, double percentile)
    {
        if (sortedValues.Count == 0)
        {
            return 0;
        }

        int index = (int)Math.Ceiling(percentile * sortedValues.Count) - 1;
        return sortedValues[Math.Clamp(index, 0, sortedValues.Count - 1)];
    }

    private static HashSet<string> GetSandboxTempDirectories()
    {
        try
        {
            return Directory.GetDirectories(Path.GetTempPath(), "nettutos-sandbox-*")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static HashSet<int> GetRunningWorkerProcessIds()
    {
        var pids = new HashSet<int>();
        string marker = OutOfProcessSandboxRunner.WorkerAssemblyFileName;
        int selfPid = Environment.ProcessId;

        if (OperatingSystem.IsLinux())
        {
            foreach (var procDir in Directory.EnumerateDirectories("/proc"))
            {
                if (!int.TryParse(Path.GetFileName(procDir), out int pid) || pid == selfPid)
                {
                    continue;
                }

                try
                {
                    string cmdline = File.ReadAllText(Path.Combine(procDir, "cmdline")).Replace('\0', ' ');
                    if (cmdline.Contains(marker, StringComparison.OrdinalIgnoreCase))
                    {
                        pids.Add(pid);
                    }
                }
                catch
                {
                    // Process exited or permission denied while scanning /proc.
                }
            }

            return pids;
        }

        if (OperatingSystem.IsWindows())
        {
            var script = $"Get-CimInstance Win32_Process -Filter \"Name = 'dotnet.exe'\" | Where-Object {{ $_.CommandLine -like '*{marker}*' }} | Select-Object -ExpandProperty ProcessId";
            var psi = new ProcessStartInfo("powershell.exe")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            psi.ArgumentList.Add("-NoProfile");
            psi.ArgumentList.Add("-NonInteractive");
            psi.ArgumentList.Add("-Command");
            psi.ArgumentList.Add(script);

            using var proc = Process.Start(psi);
            if (proc == null)
            {
                return pids;
            }

            string output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit(10_000);
            foreach (var line in output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (int.TryParse(line, out int pid) && pid != selfPid)
                {
                    pids.Add(pid);
                }
            }

            return pids;
        }

        if (OperatingSystem.IsMacOS())
        {
            var psi = new ProcessStartInfo("ps")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            psi.ArgumentList.Add("-ax");
            psi.ArgumentList.Add("-o");
            psi.ArgumentList.Add("pid=,command=");

            using var proc = Process.Start(psi);
            if (proc == null)
            {
                return pids;
            }

            string output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit(10_000);
            foreach (var line in output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (!line.Contains(marker, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var firstToken = line.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                if (int.TryParse(firstToken, out int pid) && pid != selfPid)
                {
                    pids.Add(pid);
                }
            }
        }

        return pids;
    }

    private enum BurstCategory
    {
        Valid,
        Blocked,
        Timeout
    }

    private sealed record BurstRequestSpec(
        string Name,
        BurstCategory Category,
        string Code,
        int TimeoutMs,
        string? ExpectedOutput = null);

    private sealed record BurstRequestOutcome(
        BurstRequestSpec Spec,
        SandboxWorkerResult Result,
        double ElapsedMs);
}
