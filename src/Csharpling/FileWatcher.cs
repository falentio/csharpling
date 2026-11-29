namespace Csharpling;

/// <summary>
/// Polls one file's timestamp and length every ~150 ms. A timestamp alone misses a save that keeps the
/// size, and a hash on every tick costs more than the stat it replaces, so the check reads the bytes
/// only when the stat moves.
/// </summary>
internal sealed class FileWatcher(string path, TimeSpan? interval = null)
{
    private static readonly TimeSpan DefaultInterval = TimeSpan.FromMilliseconds(150);

    private readonly TimeSpan _interval = interval ?? DefaultInterval;

    private DateTime _lastWrite = DateTime.MinValue;

    private long _lastLength = -1;

    /// <summary>True when the file changed since the previous call. The first call reports the file as it is.</summary>
    public bool TryTakeChange()
    {
        FileInfo info;
        try
        {
            info = new FileInfo(path);
            if (!info.Exists)
            {
                return false;
            }

            info.Refresh();
        }
        catch (IOException)
        {
            return false;
        }

        if (info.LastWriteTimeUtc == _lastWrite && info.Length == _lastLength)
        {
            return false;
        }

        _lastWrite = info.LastWriteTimeUtc;
        _lastLength = info.Length;
        return true;
    }

    /// <summary>
    /// Waits up to <paramref name="budget"/> for a change, or for a key press when one is readable.
    /// </summary>
    public WaitOutcome Wait(TimeSpan budget, Func<bool> keyIsAvailable)
    {
        var deadline = DateTime.UtcNow + budget;
        while (DateTime.UtcNow < deadline)
        {
            if (TryTakeChange())
            {
                return WaitOutcome.FileChanged;
            }

            if (keyIsAvailable())
            {
                return WaitOutcome.KeyAvailable;
            }

            Thread.Sleep(_interval);
        }

        return WaitOutcome.TimedOut;
    }
}

internal enum WaitOutcome
{
    TimedOut,
    FileChanged,
    KeyAvailable,
}
