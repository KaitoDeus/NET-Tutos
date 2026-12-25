namespace NET_Tutos.BuildingBlocks.Common.Sandbox;

/// <summary>
/// Process-wide Console.Out / Console.Error dispatcher backed by <see cref="AsyncLocal{T}"/>
/// so timed-out background sandbox tasks cannot corrupt stdout/stderr of subsequent requests.
/// </summary>
public static class AsyncLocalConsoleRedirector
{
    private static readonly object InitLock = new();
    private static bool _installed;
    private static readonly AsyncLocal<TextWriter?> CurrentOut = new();
    private static readonly AsyncLocal<TextWriter?> CurrentError = new();

    public static IDisposable Redirect(TextWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        EnsureInstalled();

        var previousOut = CurrentOut.Value;
        var previousError = CurrentError.Value;
        CurrentOut.Value = writer;
        CurrentError.Value = writer;
        return new Scope(previousOut, previousError);
    }

    private static void EnsureInstalled()
    {
        if (_installed)
        {
            return;
        }

        lock (InitLock)
        {
            if (_installed)
            {
                return;
            }

            var originalOut = Console.Out;
            var originalError = Console.Error;
            Console.SetOut(new DispatchingTextWriter(CurrentOut, originalOut));
            Console.SetError(new DispatchingTextWriter(CurrentError, originalError));
            _installed = true;
        }
    }

    private sealed class Scope(TextWriter? previousOut, TextWriter? previousError) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            CurrentOut.Value = previousOut;
            CurrentError.Value = previousError;
        }
    }

    private sealed class DispatchingTextWriter(AsyncLocal<TextWriter?> localWriter, TextWriter fallback) : TextWriter
    {
        private TextWriter Active => localWriter.Value ?? fallback;

        public override System.Text.Encoding Encoding => Active.Encoding;

        public override void Write(char value) => Active.Write(value);
        public override void Write(string? value) => Active.Write(value);
        public override void Write(char[] buffer, int index, int count) => Active.Write(buffer, index, count);
        public override void WriteLine() => Active.WriteLine();
        public override void WriteLine(string? value) => Active.WriteLine(value);
        public override void Flush() => Active.Flush();
    }
}
