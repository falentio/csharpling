using System.Runtime.InteropServices;
using System.Text;

namespace Csharpling;

/// <summary>
/// Owns the process's terminal: the alternate screen, sizing, colour, and the restore that puts every
/// one of those back. Two measured facts shape it.
///
/// First, <c>Console.ReadKey</c> leaves the tty at <c>-icanon -echo</c> and only repairs it on the path
/// where the runtime unwinds normally. A SIGTERM or a SIGHUP kills the process while it is blocked in
/// that call, and the pty stays uncooked, so the learner's next shell command runs blind. Only a
/// termios snapshot taken before any key read can put it back, which is what <see cref="Restore"/> does.
/// SIGINT was the exception until <see cref="ReceiveInterrupts"/> existed, and for a different reason:
/// see its own remark.
///
/// Second, a signal handler that lets the default action proceed is torn down before its writes reach
/// the driver. Cancelling the signal, restoring from managed code, then exiting is the sequence that
/// actually lands.
/// </summary>
internal sealed class Terminal : IDisposable, ITerminalOutput
{
    private const string EnterAlt = "\u001b[?1049h\u001b[?25l\u001b[?7l\u001b[0m";
    private const string LeaveAlt = "\u001b[0m\u001b[?7h\u001b[?25h\u001b[?1049l";

    private readonly Stream _output = Console.OpenStandardOutput();
    private readonly nint _live;
    private readonly nint _termios;
    private readonly bool _haveTermios;
    private readonly List<PosixSignalRegistration> _signals = [];
    private bool _restored;
    private bool _alternate;

    /// <summary>
    /// Runs before the escape sequences on every restore path. The block lives on the screen the shell
    /// is about to get back, so it is erased here rather than in the caller's happy-path shutdown, which
    /// a signal never reaches.
    /// </summary>
    public Action? BeforeRestore { get; set; }

    private Terminal(bool rich, bool color, bool unicode)
    {
        Rich = rich;
        Color = color && rich;
        Unicode = unicode && rich;
        _termios = Marshal.AllocHGlobal(256);
        _live = Marshal.AllocHGlobal(256);
        _haveTermios = !OperatingSystem.IsWindows() && Native.TcGetAttr(0, _termios) == 0;
        if (rich)
        {
            Install();
        }
    }

    /// <summary>True when the surface can be addressed, coloured, and restored. False means plain lines.</summary>
    public bool Rich { get; }

    public bool Color { get; }

    public bool Unicode { get; }

    /// <summary>
    /// Picks the richest surface the environment can take without asking. A redirected stdout, a dumb
    /// or missing TERM, or <c>NO_COLOR</c> in the environment means the plain path, which is what keeps
    /// a piped run byte-clean and the test suite's output readable.
    /// </summary>
    public static Terminal Open()
    {
        var term = Environment.GetEnvironmentVariable("TERM") ?? string.Empty;
        var dumb = Console.IsOutputRedirected
            || Console.IsInputRedirected
            || term is "" or "dumb" or "unknown";
        var noColor = Environment.GetEnvironmentVariable("NO_COLOR") is { Length: > 0 };
        var ascii = Environment.GetEnvironmentVariable("CSHARPLING_ASCII") is { Length: > 0 } || dumb;

        return new Terminal(rich: !dumb, color: !noColor && !dumb, unicode: !ascii);
    }

    /// <summary>Rows and columns of the viewport, clamped so a nonsense ioctl cannot break the layout.</summary>
    public (int Rows, int Columns) Size
    {
        get
        {
            if (Rich && !OperatingSystem.IsWindows() && Native.Ioctl(1, Native.TIOCGWINSZ, out var window) == 0
                && window.Columns > 0 && window.Rows > 0)
            {
                return (Math.Clamp((int)window.Rows, 6, 200), Math.Clamp((int)window.Columns, 20, 400));
            }

            return Rich ? (24, 80) : (0, 0);
        }
    }

    public void EnterAlternate()
    {
        if (!Rich || _alternate)
        {
            return;
        }

        _alternate = true;
        Write(EnterAlt);
    }

    /// <summary>
    /// Hands the learner's own screen back, contents and all, which is the reason the map borrows the
    /// alternate screen instead of clearing the main one.
    /// </summary>
    public void LeaveAlternate()
    {
        if (!Rich || !_alternate)
        {
            return;
        }

        _alternate = false;
        Write("[?1049l[?25l[?7l[0m");
    }

    /// <summary>Idempotent, and safe from a signal handler: Dispose, the signal path, and ProcessExit all call it.</summary>
    public void Restore()
    {
        if (_restored)
        {
            return;
        }

        _restored = true;
        if (!Rich)
        {
            return;
        }

        try
        {
            BeforeRestore?.Invoke();
        }
        catch (IOException)
        {
        }

        if (_haveTermios)
        {
            _ = Native.TcSetAttr(0, 0, _termios);
        }

        try
        {
            Write(LeaveAlt);
            _output.Flush();
        }
        catch (IOException)
        {
        }

        foreach (var signal in _signals)
        {
            signal.Dispose();
        }

        _signals.Clear();
    }

    /// <summary>One syscall per frame, whatever the row count. A frame that changed nothing never gets here.</summary>
    void ITerminalOutput.Write(string text) => Write(text);

    /// <summary>
    /// Makes Ctrl-C reach the loop. The runtime leaves <c>ISIG</c> set, so the driver raises SIGINT and
    /// strips the byte instead of delivering it, while our handler cancels SIGINT to do its own cleanup.
    /// The two together swallow the keypress and the loop keeps running. Clearing <c>ISIG</c> for the
    /// duration of the key read makes the byte arrive as 0x03, which <see cref="Keys"/> reads as a quit.
    /// </summary>
    public void ReceiveInterrupts()
    {
        if (!_haveTermios || Native.TcGetAttr(0, _live) != 0)
        {
            return;
        }

        var lflag = Marshal.ReadInt32(_live, LFlagOffset) & ~ISig;
        Marshal.WriteInt32(_live, LFlagOffset, lflag);
        _ = Native.TcSetAttr(0, 0, _live);
    }

    public void Write(string text)
    {
        if (text.Length == 0)
        {
            return;
        }

        try
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            _output.Write(bytes, 0, bytes.Length);
            _output.Flush();
        }
        catch (IOException)
        {
        }
    }

    public void Dispose()
    {
        Restore();
        if (_haveTermios)
        {
            Marshal.FreeHGlobal(_termios);
            Marshal.FreeHGlobal(_live);
        }
    }

    private void Install()
    {
        if (!OperatingSystem.IsWindows())
        {
            foreach (var signal in new[] { PosixSignal.SIGTERM, PosixSignal.SIGINT, PosixSignal.SIGHUP })
            {
                _signals.Add(PosixSignalRegistration.Create(signal, OnSignal));
            }
        }

        AppDomain.CurrentDomain.ProcessExit += (_, _) => Restore();
        AppDomain.CurrentDomain.UnhandledException += (_, _) => Restore();
    }

    /// <summary>
    /// Cancels the signal, restores, then exits from managed code. Letting the default action continue
    /// tears the process down before the restore reaches the driver, which the pty probe measured.
    /// </summary>
    private void OnSignal(PosixSignalContext context)
    {
        context.Cancel = true;
        Restore();
        Environment.Exit(130);
    }

    private const int LFlagOffset = 12;

    private const int ISig = 0x1;

    private static class Native
    {
        public const nuint TIOCGWINSZ = 0x5413;

        [StructLayout(LayoutKind.Sequential)]
        public struct WinSize
        {
            public ushort Rows;
            public ushort Columns;
            public ushort PixelsX;
            public ushort PixelsY;
        }

        [DllImport("libc", EntryPoint = "ioctl", SetLastError = true)]
        public static extern int Ioctl(int fd, nuint request, out WinSize size);

        [DllImport("libc", EntryPoint = "tcgetattr", SetLastError = true)]
        public static extern int TcGetAttr(int fd, nint termios);

        [DllImport("libc", EntryPoint = "tcsetattr", SetLastError = true)]
        public static extern int TcSetAttr(int fd, int actions, nint termios);
    }
}
