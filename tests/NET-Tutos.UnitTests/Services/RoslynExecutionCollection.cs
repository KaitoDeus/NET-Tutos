using Xunit;

namespace NET_Tutos.UnitTests.Services;

/// <summary>
/// Serializes tests that execute C# scripts via CodeExecutionService so parallel
/// cold-start Roslyn compilations do not contend on its single-slot SemaphoreSlim.
/// </summary>
[CollectionDefinition("RoslynExecution", DisableParallelization = true)]
public sealed class RoslynExecutionCollection
{
}
