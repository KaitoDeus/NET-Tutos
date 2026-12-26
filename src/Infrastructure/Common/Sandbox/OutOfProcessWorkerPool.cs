using System.Collections.Concurrent;
using System.Diagnostics;

namespace NET_Tutos.BuildingBlocks.Common.Sandbox;

public sealed record PooledWorkerResult(
    SandboxWorkerResult Result,
    int WorkerPid,
    bool UsedStandby);

/// <summary>
/// Maintains a pre-warmed pool of disposable single-use worker OS processes parked on stdin.
/// Every execution consumes exactly one process, unconditionally terminates it, and deletes its
/// isolated temp directory — zero OS-process reuse across jobs.
/// </summary>
public sealed class OutOfProcessWorkerPool : IDisposable
{
    public const int DefaultPoolSize = 2;
    public const int MaxPoolSize = 8;

    private static readonly object SharedPoolsLock = new();
    private static readonly Dictionary<SharedPoolKey, OutOfProcessWorkerPool> SharedPools = new();
    private static bool _sharedProcessExitHooked;

    private readonly string _workerDllPath;
    private readonly int _poolSize;
    private readonly ConcurrentQueue<StandbyWorker> _standby = new();
    private readonly object _stateLock = new();
    private readonly HashSet<Task> _warmupTasks = [];
    private readonly EventHandler? _processExitHandler;

    private bool _disposed;
    private int _reservedSlots;
    private int _lastWorkerPid;

    public OutOfProcessWorkerPool(
        string workerDllPath,
        int poolSize = DefaultPoolSize,
        bool disposeOnProcessExit = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workerDllPath);

        _workerDllPath = Path.GetFullPath(workerDllPath);
        _poolSize = Math.Clamp(poolSize, 0, MaxPoolSize);

        if (disposeOnProcessExit && _poolSize > 0)
        {
            _processExitHandler = (_, _) => Dispose();
            AppDomain.CurrentDomain.ProcessExit += _processExitHandler;
        }

        EnsureCapacityRefilled();
    }

    public string WorkerDllPath => _workerDllPath;
    public int PoolSize => _poolSize;
    public int StandbyCount => _standby.Count;
    public int LastWorkerPid => Volatile.Read(ref _lastWorkerPid);

    public static int ParsePoolSize(string? rawValue, int defaultSize = DefaultPoolSize)
    {
        if (int.TryParse(rawValue, out int parsed))
        {
            return Math.Clamp(parsed, 0, MaxPoolSize);
        }

        return Math.Clamp(defaultSize, 0, MaxPoolSize);
    }

    /// <summary>
    /// Returns a process-wide singleton pool keyed by worker binary path and pool size,
    /// automatically disposed on <see cref="AppDomain.ProcessExit"/>.
    /// </summary>
    public static OutOfProcessWorkerPool GetShared(string workerDllPath, int poolSize = DefaultPoolSize)
    {
        string normalizedPath = Path.GetFullPath(workerDllPath);
        int clampedSize = Math.Clamp(poolSize, 0, MaxPoolSize);
        var key = new SharedPoolKey(normalizedPath, clampedSize);

        lock (SharedPoolsLock)
        {
            if (!_sharedProcessExitHooked)
            {
                AppDomain.CurrentDomain.ProcessExit += (_, _) => DisposeAllShared();
                _sharedProcessExitHooked = true;
            }

            if (SharedPools.TryGetValue(key, out var existing) && !existing.IsDisposed)
            {
                return existing;
            }

            var created = new OutOfProcessWorkerPool(normalizedPath, clampedSize);
            SharedPools[key] = created;
            return created;
        }
    }

    public async Task<SandboxWorkerResult> ExecuteAsync(
        string code,
        int timeoutMs,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (_poolSize == 0)
        {
            return await OutOfProcessSandboxRunner.ExecuteAsync(_workerDllPath, code, timeoutMs, cancellationToken);
        }

        var pooled = await ExecuteWithMetaAsync(code, timeoutMs, cancellationToken);
        return pooled.Result;
    }

    public async Task<PooledWorkerResult> ExecuteWithMetaAsync(
        string code,
        int timeoutMs,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        StandbyWorker? standby = _poolSize > 0 ? TryDequeueLiveWorker() : null;
        if (_poolSize > 0)
        {
            EnsureCapacityRefilled();
        }

        bool usedStandby = standby != null;
        string tempWorkDir;
        Process process;

        if (standby != null)
        {
            process = standby.Process;
            tempWorkDir = standby.TempWorkDir;
        }
        else
        {
            tempWorkDir = OutOfProcessSandboxRunner.CreateTempWorkDir();
            try
            {
                process = OutOfProcessSandboxRunner.StartWorkerProcess(_workerDllPath, tempWorkDir);
            }
            catch
            {
                OutOfProcessSandboxRunner.TryDeleteTempWorkDir(tempWorkDir);
                throw;
            }
        }

        int workerPid = SafeGetProcessId(process);
        Volatile.Write(ref _lastWorkerPid, workerPid);

        using (process)
        {
            var result = await OutOfProcessSandboxRunner.ExecuteOnProcessAsync(
                process,
                tempWorkDir,
                code,
                timeoutMs,
                cancellationToken);
            return new PooledWorkerResult(result, workerPid, usedStandby);
        }
    }

    public void Dispose()
    {
        List<StandbyWorker> toTerminate = [];
        Task[] pendingWarmups;

        lock (_stateLock)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            while (_standby.TryDequeue(out var worker))
            {
                _reservedSlots--;
                toTerminate.Add(worker);
            }

            pendingWarmups = [.. _warmupTasks];
            _warmupTasks.Clear();
        }

        if (_processExitHandler != null)
        {
            AppDomain.CurrentDomain.ProcessExit -= _processExitHandler;
        }

        foreach (var worker in toTerminate)
        {
            OutOfProcessSandboxRunner.TerminateProcessAndCleanup(worker.Process, worker.TempWorkDir);
        }

        if (pendingWarmups.Length > 0)
        {
            // Wait for any in-flight warmup spawns to observe _disposed and clean themselves up.
            Task.WaitAll(pendingWarmups, TimeSpan.FromSeconds(5));
        }
    }

    private bool IsDisposed
    {
        get
        {
            lock (_stateLock)
            {
                return _disposed;
            }
        }
    }

    private void ThrowIfDisposed()
    {
        if (IsDisposed)
        {
            throw new ObjectDisposedException(nameof(OutOfProcessWorkerPool));
        }
    }

    private StandbyWorker? TryDequeueLiveWorker()
    {
        while (true)
        {
            StandbyWorker? candidate;
            lock (_stateLock)
            {
                if (_disposed || !_standby.TryDequeue(out candidate))
                {
                    return null;
                }

                _reservedSlots--;
            }

            if (IsProcessAlive(candidate.Process))
            {
                return candidate;
            }

            // Discard prematurely exited standby worker and try the next one.
            OutOfProcessSandboxRunner.TerminateProcessAndCleanup(candidate.Process, candidate.TempWorkDir);
        }
    }

    private void EnsureCapacityRefilled()
    {
        if (_poolSize == 0)
        {
            return;
        }

        lock (_stateLock)
        {
            if (_disposed)
            {
                return;
            }

            _warmupTasks.RemoveWhere(static t => t.IsCompleted);
            int toSpawn = _poolSize - _reservedSlots;
            if (toSpawn <= 0)
            {
                return;
            }

            _reservedSlots += toSpawn;
            for (int i = 0; i < toSpawn; i++)
            {
                _warmupTasks.Add(Task.Run(WarmSingleWorker));
            }
        }
    }

    private void WarmSingleWorker()
    {
        string? tempWorkDir = null;
        Process? process = null;

        try
        {
            tempWorkDir = OutOfProcessSandboxRunner.CreateTempWorkDir();
            process = OutOfProcessSandboxRunner.StartWorkerProcess(_workerDllPath, tempWorkDir);
            var worker = new StandbyWorker(process, tempWorkDir);

            bool enqueued = false;
            lock (_stateLock)
            {
                if (!_disposed)
                {
                    _standby.Enqueue(worker);
                    enqueued = true;
                }
                else
                {
                    _reservedSlots--;
                }
            }

            process = null;
            tempWorkDir = null;

            if (!enqueued)
            {
                OutOfProcessSandboxRunner.TerminateProcessAndCleanup(worker.Process, worker.TempWorkDir);
            }
        }
        catch
        {
            lock (_stateLock)
            {
                _reservedSlots--;
            }

            if (process != null)
            {
                OutOfProcessSandboxRunner.TerminateProcessAndCleanup(process, tempWorkDir ?? string.Empty);
            }
            else if (!string.IsNullOrEmpty(tempWorkDir))
            {
                OutOfProcessSandboxRunner.TryDeleteTempWorkDir(tempWorkDir);
            }
        }
    }

    private static void DisposeAllShared()
    {
        List<OutOfProcessWorkerPool> pools;
        lock (SharedPoolsLock)
        {
            pools = [.. SharedPools.Values];
            SharedPools.Clear();
        }

        foreach (var pool in pools)
        {
            pool.Dispose();
        }
    }

    private static bool IsProcessAlive(Process process)
    {
        try
        {
            return !process.HasExited;
        }
        catch
        {
            return false;
        }
    }

    private static int SafeGetProcessId(Process process)
    {
        try
        {
            return process.Id;
        }
        catch
        {
            return 0;
        }
    }

    private sealed record StandbyWorker(Process Process, string TempWorkDir);

    private readonly struct SharedPoolKey : IEquatable<SharedPoolKey>
    {
        private static readonly StringComparer PathComparer =
            OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

        public string WorkerDllPath { get; }
        public int PoolSize { get; }

        public SharedPoolKey(string workerDllPath, int poolSize)
        {
            WorkerDllPath = workerDllPath;
            PoolSize = poolSize;
        }

        public bool Equals(SharedPoolKey other) =>
            PoolSize == other.PoolSize && PathComparer.Equals(WorkerDllPath, other.WorkerDllPath);

        public override bool Equals(object? obj) => obj is SharedPoolKey other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(PathComparer.GetHashCode(WorkerDllPath), PoolSize);
    }
}
