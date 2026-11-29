namespace Csharpling;

/// <summary>
/// Chooses how a frame reaches the learner: redrawn in place on a real terminal, or appended as plain
/// lines when the output is redirected. One place decides, so the loop never asks what kind of terminal
/// it is talking to.
///
/// The map is the one thing that takes the alternate screen. It is 86 rows, it is not the home screen,
/// and the learner asked for it, so borrowing the screen for it and giving it back is the trade that
/// keeps their scrollback.
/// </summary>
internal sealed class Surface
{
    private readonly Terminal _terminal;
    private readonly Renderer? _renderer;
    private readonly PlainSurface? _plain;
    private Screen _screen = Screen.Block;

    /// <summary>
    /// A piped run has no viewport to protect, and the shipped loop appended whole hints and solution
    /// files, so the ceiling is high enough that what a script reads is what the file says.
    /// </summary>
    private const int PlainRows = 400;

    public Surface(Terminal terminal)
    {
        _terminal = terminal;
        if (terminal.Rich)
        {
            _renderer = new Renderer(terminal, terminal.Color ? Palette.Ansi : Palette.None);
        }
        else
        {
            _plain = new PlainSurface(Console.Out, Palette.None);
        }
    }

    public Redraw? Last => _renderer?.Last;

    /// <summary>Erases whatever this surface has drawn, for a restore that must not leave a frame behind.</summary>
    public void Wipe() => _renderer?.Clear();

    public void Draw(Frame frame, IReadOnlyList<MapRow> map)
    {
        var next = frame.Overlay is Overlay.Map ? Screen.Map : Screen.Block;
        if (next != _screen)
        {
            if (next == Screen.Map)
            {
                _terminal.EnterAlternate();
            }
            else
            {
                _terminal.LeaveAlternate();
            }

            // The two screens hold different rows, so the diff has nothing to compare against. Both
            // alternate-screen buffers start at home, which is where row zero has to land.
            _renderer?.Reset();
            if (next == Screen.Map)
            {
                _terminal.Write("[H");
            }

            _screen = next;
        }

        if (_plain is not null)
        {
            // The map is a list, so a piped run still gets the whole curriculum: the shipped loop's
            // l printed every row, and losing that would quietly remove a command.
            _plain.Draw(frame.Overlay is Overlay.Map mapOverlay
                ? Block.MapRows(map, mapOverlay.Cursor.RowFor(frame.Snapshot.Index, map.Count), 0, 0)
                : Block.Compose(frame, 0, PlainRows));
            return;
        }

        var (rows, columns) = _terminal.Size;
        if (frame.Overlay is Overlay.Map overlay)
        {
            var header = new Line[]
            {
                Line.Join(
                    new Span("csharpling map  ", Tone.Accent),
                    new Span($"{frame.Snapshot.Done}/{frame.Snapshot.Total} done", Tone.Dim)),
                Line.Join(new Span("j/k move  enter open  esc back", Tone.Dim)),
                Line.Blank,
            };

            var cursor = overlay.Cursor.RowFor(frame.Snapshot.Index, map.Count);
            var body = Block.MapRows(map, cursor, columns, Math.Max(1, rows - header.Length - 1));
            var lines = new List<Line>(header.Length + body.Count);
            lines.AddRange(header);
            lines.AddRange(body);
            _renderer?.Draw(lines);
            return;
        }

        _renderer?.Draw(Block.Compose(frame, columns, rows - 1));
    }

    /// <summary>Leaves the screen the way the learner found it: block erased, cursor on a fresh line.</summary>
    public void Close(Session session)
    {
        if (_renderer is null)
        {
            Console.Out.WriteLine(
                $"stopped at {session.PathOf(session.Current)}. {session.DoneCount}/{session.Exercises.Count} done.");
            Console.Out.Flush();
            return;
        }

        // Quitting with the map open must hand the main screen back before it is erased, or the old
        // block contents come back with the alternate buffer.
        if (_screen == Screen.Map)
        {
            _terminal.LeaveAlternate();
            _renderer.Reset();
            _screen = Screen.Block;
        }

        _terminal.Restore();
        Console.Out.WriteLine(
            $"stopped at {session.PathOf(session.Current)}. {session.DoneCount}/{session.Exercises.Count} done.");
        Console.Out.Flush();
    }

    private enum Screen
    {
        Block,
        Map,
    }
}
