using System.Diagnostics;
using System.Text;

namespace Csharpling;

/// <summary>
/// The one thing a renderer does to the world. A terminal, a sink that counts bytes, and a capturing
/// double all satisfy it, which is what lets the diff be measured and asserted without a pty.
/// </summary>
internal interface ITerminalOutput
{
    void Write(string text);
}

/// <summary>What one paint cost. The bytes are the honest measure: nothing written, nothing paid.</summary>
internal readonly record struct Redraw(int Rows, int ChangedRows, int Bytes, long Ticks)
{
    public double Microseconds => Ticks * 1_000_000.0 / Stopwatch.Frequency;
}

/// <summary>
/// Writes a block in place. The invariant that removes every cursor query and every flicker: after a
/// paint the cursor sits on the block's first row and the block is exactly as tall as the rows drawn,
/// so each repaint is a row diff at a constant anchor.
///
/// Rows are addressed with absolute cursor moves and never with a bare <c>\n</c>. A pty with ONLCR
/// rewrites LF to CRLF, which double-spaces a frame, and autowrap turns a full-width last column into a
/// scroll that moves the anchor. Both are measured, not theoretical.
/// </summary>
internal sealed class Renderer(ITerminalOutput output, Palette palette)
{
    private static readonly string EraseLine = "\u001b[2K";
    private static readonly string ColumnZero = "\r";

    private string[] _drawn = [];

    /// <summary>The rows of the last frame, for a caller that measures the diff itself.</summary>
    public int Rows => _drawn.Length;

    public Redraw Last { get; private set; }

    public int Frames { get; private set; }

    public int Height => _drawn.Length;

    /// <summary>Forgets the last frame, for the jump between the block and the map.</summary>
    public void Reset() => _drawn = [];

    /// <summary>Draws styled rows anchored at the cursor. A frame identical to the last writes nothing at all.</summary>
    public Redraw Draw(IReadOnlyList<Line> rows) => Draw([.. rows.Select(row => row.Styled(palette))]);

    /// <summary>
    /// The caller fits the rows to the viewport. A block taller than the screen cannot be redrawn in
    /// place at all, so the shrink happens where the row budget is known, not here.
    /// </summary>
    public Redraw Draw(IReadOnlyList<string> styled) => DrawRows([.. styled]);

    private Redraw DrawRows(string[] next)
    {
        var started = Stopwatch.GetTimestamp();
        var buffer = new StringBuilder(next.Length * 32);
        var changed = 0;

        // The cursor is at the anchor when this starts, and returns there when it ends, so a row is
        // always one relative move from the anchor and the anchor can never drift.
        var cursor = 0;
        for (var index = 0; index < next.Length; index++)
        {
            if (index < _drawn.Length && _drawn[index] == next[index])
            {
                continue;
            }

            Seek(buffer, cursor, index);
            buffer.Append(EraseLine).Append(next[index]);
            cursor = index;
            changed++;
        }

        for (var index = next.Length; index < _drawn.Length; index++)
        {
            Seek(buffer, cursor, index);
            buffer.Append(EraseLine);
            cursor = index;
            changed++;
        }

        if (changed > 0)
        {
            Seek(buffer, cursor, 0);
            output.Write(buffer.ToString());
            Frames++;
        }

        _drawn = next;
        Last = new Redraw(next.Length, changed, buffer.Length, Stopwatch.GetTimestamp() - started);
        return Last;
    }

    private static void Seek(StringBuilder buffer, int from, int to)
    {
        buffer.Append(ColumnZero);
        if (to > from)
        {
            buffer.Append($"\u001b[{to - from}B");
        }
        else if (to < from)
        {
            buffer.Append($"\u001b[{from - to}A");
        }
    }

    /// <summary>Leaves the block erased with the cursor back at the anchor, so the shell prints there.</summary>
    public void Clear()
    {
        if (_drawn.Length == 0)
        {
            return;
        }

        var buffer = new StringBuilder();
        var cursor = 0;
        for (var index = 0; index < _drawn.Length; index++)
        {
            Seek(buffer, cursor, index);
            buffer.Append(EraseLine);
            cursor = index;
        }

        Seek(buffer, cursor, 0);
        output.Write(buffer.ToString());
        _drawn = [];
    }
}

/// <summary>
/// The plain surface: one text frame per event, no cursor addressing, no escapes. This is the path a
/// piped run and a dumb terminal take, and it has to stay byte-clean or every script around the tool
/// breaks. Rows go out exactly once, with no clearing and no retraction, because there is nothing to
/// retract to.
/// </summary>
internal sealed class PlainSurface(TextWriter output, Palette palette)
{
    public void Draw(IReadOnlyList<Line> rows)
    {
        foreach (var row in rows)
        {
            output.WriteLine(row.Styled(palette).TrimEnd());
        }

        output.Flush();
    }
}
