namespace Csharpling;

/// <summary>
/// A frame laid out against a viewport: content at the top, the action line, note and keybar pinned to
/// the bottom. Splitting the two is what makes a full screen readable at any height: the pins never
/// move, so the eye learns where they are once, and only the middle changes.
/// </summary>
internal readonly record struct Layout(
    IReadOnlyList<Line> Rows,
    int FirstPin,
    IReadOnlyList<Line> Pins,
    int Columns,
    int Height)
{
    /// <summary>
    /// Lays a frame out in a viewport of <paramref name="columns"/> by <paramref name="rows"/>, with every
    /// pin one row long so the bottom block cannot grow past what the screen has.
    /// </summary>
    public static Layout Fit(Frame frame, int columns, int rows)
    {
        var width = Math.Max(1, columns);
        var height = Math.Max(1, rows);
        var pins = new Line[]
        {
            Block.Action(frame.Snapshot, frame.Overlay).Fit(width),
            frame.Snapshot.Note.Length == 0 ? Line.Blank : Line.Of($" {frame.Snapshot.Note}", Tone.Warn).Fit(width),
            Block.Keybar().Fit(width),
        };

        // A blank between the content and the pins, then the pins, then the last row left alone so a
        // full-width line in the final row never scrolls the screen.
        var available = Math.Max(0, height - pins.Length - 2);
        var content = new List<Line>(available + 1) { Block.Header(frame.Snapshot, width).Fit(width) };

        // The map owns the whole middle: it is what the learner asked to see, and a list of 86 cut to
        // 19 with "and 68 more" is the inline block's problem all over again.
        var onMap = frame.Overlay is Overlay.Map;
        var detail = frame.Overlay is Overlay.Map map && map.Rows is { } mapRows
            ? Block.MapRows(mapRows, map.Cursor.RowFor(frame.Snapshot.Index, mapRows.Count), width, available)
            : Block.Body(frame, width);

        // A hint or a solution is the reading surface; the rail would compete with it for the middle.
        var reading = frame.Overlay is Overlay.Hint or Overlay.Solution or Overlay.Jump;
        var body = new List<Line>(detail);
        var railRoom = available - detail.Count - 2;
        if (!onMap && !reading && railRoom >= 6)
        {
            body.Add(Line.Blank);
            body.AddRange(Rail(frame, width, railRoom - 1));
        }

        if (body.Count <= available)
        {
            content.AddRange(body);
        }
        else
        {
            var shown = Math.Max(0, available - 1);
            content.AddRange(body.Take(shown));
            content.Add(Line.Of($" \u2026 and {body.Count - shown} more", Tone.Dim));
        }

        return new Layout(content, content.Count, pins, width, height);
    }

    /// <summary>
    /// The curriculum as a rail of nearby exercises, so a full screen answers "how much of this topic is
    /// left" without opening the map. Centred on the current row, windows to the room the middle has.
    /// </summary>
    private static List<Line> Rail(Frame frame, int width, int room)
    {
        var lines = new List<Line>();
        if (frame.Overlay is Overlay.Map || frame.Rail.Count == 0)
        {
            return lines;
        }

        var count = Math.Min(room, frame.Rail.Count);
        var start = Math.Clamp(
            frame.RailCursor - (count / 2),
            0,
            Math.Max(0, frame.Rail.Count - count));

        lines.Add(Line.Of(" nearby", Tone.Dim));
        for (var index = start; index < Math.Min(start + count, frame.Rail.Count); index++)
        {
            var row = frame.Rail[index];
            var here = index == frame.RailCursor;
            var marker = here ? ">" : " ";
            var box = row.Done ? "x" : " ";
            var tone = here ? Tone.Accent : row.Done ? Tone.Good : Tone.Dim;
            lines.Add(Line.Of($"{marker} [{box}] {row.Path}", tone));
        }

        return lines;
    }

    /// <summary>The whole screen as styled rows, blank-filled to the viewport, so the diff sees a stable shape.</summary>
    public IReadOnlyList<string> Styled(Palette palette)
    {
        var styled = new List<string>(Height);
        foreach (var row in Rows)
        {
            styled.Add(row.Fit(Columns).Styled(palette));
        }

        // The pins sit on the last rows of the viewport, not after the content. That is the whole point
        // of a full screen: the keybar is at the same height on every exercise, so it is read once.
        var pinTop = Height - Pins.Count - 1;
        while (styled.Count < pinTop)
        {
            styled.Add(string.Empty);
        }

        foreach (var pin in Pins)
        {
            styled.Add(pin.Styled(palette));
        }

        while (styled.Count < Height - 1)
        {
            styled.Add(string.Empty);
        }

        return styled;
    }
}
