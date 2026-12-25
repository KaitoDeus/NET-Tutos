using System.Text;
using FluentAssertions;
using NET_Tutos.BuildingBlocks.Common.Sandbox;
using Xunit;

namespace NET_Tutos.CodeRunner.Tests;

public class OutOfProcessSandboxRunnerTests
{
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
}
