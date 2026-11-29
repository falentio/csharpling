namespace Csharpling;

/// <summary>
/// Chooses how a frame reaches the learner: a full screen on a real terminal, or plain lines when the
/// output is redirected. One place decides, so the loop never asks what kind of terminal it is talking
/// to.
///
/// A full screen for the whole session, not only for the map. The learner's scrollback is the trade,
/// and the answer is the keybar's <c>l</c>: the map, the hint, the solution and the verdict all live in
/// one screen, so nothing has to be scrolled back to. What the shell had is handed back on quit.
///
/// A resize is a repaint from scratch. Every row is addressed absolutely, so a shorter terminal only
/// writes fewer rows; a relative walk would leave the old frame's tail below the new viewport.
/// </summary>
internal sealed class Surface
{
    private readonly Terminal _terminal;
    private readonly ScreenWriter? _screenWriter;
    private readonly PlainSurface? _plain;
    private (int Rows, int Columns) _size;

    /// <summary>
    /// A piped run has no viewport to protect, and the shipped loop appended whole hints and solution
    /// files, so the ceiling is high enough that what a script reads is what the file says.
    /// </summary>
    private const int PlainRows = 400;

    private const int PlainColumns = 100;

    public Surface(Terminal terminal)
    {
        _terminal = terminal;
        if (terminal.Rich)
        {
            _screenWriter = new ScreenWriter(terminal, terminal.Color ? Palette.Ansi : Palette.None);
            _terminal.EnterAlternate();
            _size = terminal.Size;
        }
        else
        {
            _plain = new PlainSurface(Console.Out, Palette.None);
        }
    }

    /// <summary>Erases whatever this surface has drawn, for a restore that must not leave a frame behind.</summary>
    public void Wipe() => _screenWriter?.Clear();

    /// <summary>True when the viewport changed since the last draw, so the caller repaints.</summary>
    public bool Resized()
    {
        if (_screenWriter is null)
        {
            return false;
        }

        var size = _terminal.Size;
        if (size == _size)
        {
            return false;
        }

        _size = size;
        return true;
    }

    public void Draw(Frame frame, IReadOnlyList<MapRow> map)
    {
        if (_plain is not null)
        {
            // The map is a list, so a piped run still gets the whole curriculum: the shipped loop's
            // l printed every row, and losing that would quietly remove a command.
            _plain.Draw(frame.Overlay is Overlay.Map mapOverlay
                ? Block.MapRows(map, mapOverlay.Cursor.RowFor(frame.Snapshot.Index, map.Count), 0, 0)
                : Block.Compose(frame, PlainColumns, PlainRows));
            return;
        }

        var (rows, columns) = _size;
        var screen = frame.Overlay is Overlay.Map map_overlay
            ? frame with { Overlay = map_overlay with { Rows = map } }
            : frame;
        _screenWriter?.Draw(Layout.Fit(screen, columns, rows));
    }

    /// <summary>Leaves the screen the way the learner found it: block erased, cursor on a fresh line.</summary>
    public void Close(Session session)
    {
        if (_screenWriter is null)
        {
            Console.Out.WriteLine(
                $"stopped at {session.PathOf(session.Current)}. {session.DoneCount}/{session.Exercises.Count} done.");
            Console.Out.Flush();
            return;
        }

        _terminal.Restore();
        Console.Out.WriteLine(
            $"stopped at {session.PathOf(session.Current)}. {session.DoneCount}/{session.Exercises.Count} done.");
        Console.Out.Flush();
    }
}
