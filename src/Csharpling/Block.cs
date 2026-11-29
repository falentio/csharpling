namespace Csharpling;

/// <summary>
/// Everything one paint needs: the snapshot, which overlay covers it, and the text those overlays show.
/// Kept apart from <see cref="Snapshot"/> so the snapshot stays a description of the learner's place
/// and does not carry a solution file around for the frames that never open one.
/// </summary>
internal sealed record Frame(
    Snapshot Snapshot,
    Overlay Overlay,
    IReadOnlyList<string> Source,
    IReadOnlyList<string> Solution,
    IReadOnlyList<string> Welcome,
    IReadOnlyList<string> Final)
{
    /// <summary>The curriculum around the current row, for the rail a full screen has room to show.</summary>
    public IReadOnlyList<MapRow> Rail { get; init; } = [];

    /// <summary>Which rail row is the current exercise. Separate from the map's cursor: they scroll apart.</summary>
    public int RailCursor { get; init; }
}

/// <summary>
/// The learner's block as data. <see cref="Compose"/> is pure: the same frame and width give the same
/// rows, so the layout is testable without a terminal and a repaint cannot disagree with its state.
/// </summary>
internal static class Block
{
    /// <summary>Rows a block needs to say everything: header, four of detail, action, note, keys.</summary>
    public const int Wanted = 8;

    private const int Chrome = 4;

    public static IReadOnlyList<Line> Compose(Frame frame, int width, int rows = int.MaxValue)
    {
        var body = Body(frame, width);
        var budget = Math.Max(0, rows - Chrome);
        var shown = Math.Min(body.Count, budget);
        var truncated = shown < body.Count;
        if (truncated)
        {
            shown = Math.Max(0, shown - 1);
        }

        var lines = new List<Line>(Chrome + shown + 2) { Header(frame.Snapshot, width) };
        for (var index = 0; index < shown; index++)
        {
            lines.Add(body[index]);
        }

        if (truncated)
        {
            lines.Add(Line.Of($" \u2026 and {body.Count - shown} more", Tone.Dim));
        }

        lines.Add(Line.Blank);
        lines.Add(Action(frame.Snapshot, frame.Overlay));
        lines.Add(frame.Snapshot.Note.Length == 0 ? Line.Blank : Line.Of($" {frame.Snapshot.Note}", Tone.Warn));
        lines.Add(Keybar());
        return [.. lines.Select(line => line.Fit(width <= 0 ? 0 : width - 1))];
    }

    /// <summary>The map: every exercise, done or not, with the current one marked. Not part of the block.</summary>
    public static IReadOnlyList<Line> MapRows(IReadOnlyList<MapRow> rows, int cursor, int width, int height)
    {
        var window = height <= 0 ? rows.Count : height;
        var top = Math.Clamp(cursor - (window / 2), 0, Math.Max(0, rows.Count - window));
        var lines = new List<Line>(Math.Min(rows.Count, window));
        for (var index = top; index < Math.Min(rows.Count, top + window); index++)
        {
            var row = rows[index];
            var marker = index == cursor ? ">" : " ";
            var done = row.Done ? "[x]" : "[ ]";
            var tone = index == cursor ? Tone.Accent : row.Done ? Tone.Good : Tone.Text;
            var note = row.Current ? "  (here)" : string.Empty;
            lines.Add(Line.Of($"{marker} {done} {row.Path}{note}", tone).Fit(width));
        }

        return lines;
    }

    public static Line Header(Snapshot snapshot, int width)
    {
        var bar = ProgressBar(snapshot);
        var chip = Chip(snapshot.Verdict);
        var line = Line.Join(new Span($"csharpling {bar}  ", Tone.Accent), new Span(snapshot.Path, Tone.Text));

        if (width <= 1 || line.Width + chip.Width >= width)
        {
            return line;
        }

        return new Line([.. line.Spans, new Span(new string(' ', width - 1 - line.Width - chip.Width), Tone.Text), .. chip.Spans]);
    }

    private static string ProgressBar(Snapshot snapshot)
    {
        const int BarWidth = 16;
        var filled = snapshot.Total <= 0 ? 0 : (int)Math.Round((double)BarWidth * snapshot.Done / snapshot.Total);
        return $"[{new string('#', filled)}{new string('-', BarWidth - filled)}]";
    }

    /// <summary>
    /// One word for the state and the number that matters beside it: what the check cost. A check that
    /// creeps from 180 ms to four seconds is something the learner feels before I hear about it.
    /// </summary>
    private static Line Chip(Verdict verdict) => verdict switch
    {
        Verdict.Passed passed => Line.Of($"pass {passed.Milliseconds:F0} ms", Tone.Good),
        Verdict.CompileFailed failed => Line.Of($"fail compile {failed.Milliseconds:F0} ms", Tone.Bad),
        Verdict.RuntimeFailed failed =>
            Line.Of($"fail {failed.Kind.ToString().ToLowerInvariant()} {failed.Milliseconds:F0} ms", Tone.Bad),
        Verdict.Checking => Line.Of("checking", Tone.Warn),
        _ => Line.Of("not checked", Tone.Dim),
    };

    public static List<Line> Body(Frame frame, int width) => frame.Overlay switch
    {
        Overlay.Hint => Pane("hint", Fold(frame.Snapshot.Hint, Math.Max(8, width - 2)), Tone.Dim, width),
        Overlay.Solution => Pane("solution", frame.Solution, Tone.Dim, width),
        Overlay.Jump jump => [Line.Of($" jump to: {jump.Buffer}" + ClosingBar, Tone.Accent)],
        Overlay.Welcome => Paragraph(frame.Welcome),
        Overlay.Final => Paragraph(frame.Final),
        _ => DetailRows(frame, width),
    };

    /// <summary>
    /// Folds a paragraph on spaces, so a hint reads as words and not as a 90-column slice of one. A word
    /// longer than the pane is cut, because a row wider than the terminal wraps and breaks the anchor.
    /// </summary>
    private static List<string> Fold(string text, int width)
    {
        if (width <= 0)
        {
            return [text];
        }

        var lines = new List<string>();
        var current = new System.Text.StringBuilder();
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var piece = word;
            while (piece.Length > width)
            {
                if (current.Length > 0)
                {
                    lines.Add(current.ToString());
                    current.Clear();
                }

                lines.Add(piece[..width]);
                piece = piece[width..];
            }

            if (current.Length == 0)
            {
                current.Append(piece);
            }
            else if (current.Length + 1 + piece.Length <= width)
            {
                current.Append(' ').Append(piece);
            }
            else
            {
                lines.Add(current.ToString());
                current.Clear();
                current.Append(piece);
            }
        }

        if (current.Length > 0)
        {
            lines.Add(current.ToString());
        }

        return lines.Count == 0 ? [string.Empty] : lines;
    }

    private const string ClosingBar = "\u258f";

    private static List<Line> Paragraph(IReadOnlyList<string> text) =>
        [.. text.Select(line => Line.Of(line.Length == 0 ? string.Empty : $" {line}", Tone.Text))];

    /// <summary>
    /// The verdict's explanation. A compile error spends its rows on the first diagnostic's source line
    /// and a caret under the column, because the column is the part a learner cannot guess.
    /// </summary>
    public static List<Line> DetailRows(Frame frame, int width)
    {
        var lines = new List<Line>();
        switch (frame.Snapshot.Verdict)
        {
            case Verdict.CompileFailed failed:
                Compile(lines, failed, frame.Source);
                break;

            case Verdict.RuntimeFailed failed:
                Runtime(lines, failed);
                break;

            case Verdict.Passed:
                lines.Add(Line.Of(" nothing to fix here.", Tone.Dim));
                break;

            case Verdict.Checking:
                lines.Add(Line.Of(" running the check.", Tone.Dim));
                break;

            default:
                lines.AddRange(Line.Wrap($" {frame.Snapshot.Hint}", width <= 0 ? 0 : Math.Max(8, width), Tone.Dim));
                break;
        }

        return lines;
    }

    private static void Compile(List<Line> lines, Verdict.CompileFailed failed, IReadOnlyList<string> source)
    {
        if (failed.Diagnostics.Count == 0)
        {
            lines.Add(Line.Of(" the compiler reported no diagnostic.", Tone.Dim));
            return;
        }

        var first = failed.Diagnostics[0];
        lines.Add(Line.Join(
            new Span($" {first.Id}", Tone.Bad),
            new Span($"  {first.Line}:{first.Column}", Tone.Dim),
            new Span($"  {first.Message}", Tone.Text)));

        if (first.Line >= 1 && first.Line <= source.Count)
        {
            var text = source[first.Line - 1].TrimEnd();
            lines.Add(Line.Join(new Span($" {first.Line,3} | ", Tone.Dim), new Span(text, Tone.Text)));
            var caret = Math.Clamp(first.Column - 1, 0, text.Length);
            lines.Add(Line.Join(new Span("     | ", Tone.Dim), new Span(new string(' ', caret) + "^", Tone.Bad)));
        }

        foreach (var diagnostic in failed.Diagnostics.Skip(1).Take(2))
        {
            lines.Add(Line.Of($" {diagnostic.Id} {diagnostic.Line}:{diagnostic.Column} {diagnostic.Message}", Tone.Bad));
        }

        var rest = failed.Diagnostics.Count - 3;
        if (rest > 0)
        {
            lines.Add(Line.Of($" \u2026 and {rest} more", Tone.Dim));
        }
    }

    private static void Runtime(List<Line> lines, Verdict.RuntimeFailed failed)
    {
        var detail = failed.Detail.Count == 0 ? ["the check reported nothing"] : failed.Detail;
        foreach (var raw in detail.Take(4))
        {
            var text = raw.TrimEnd();
            var trimmed = text.TrimStart();
            var tone = trimmed.StartsWith("expected", StringComparison.OrdinalIgnoreCase) ? Tone.Good
                : trimmed.StartsWith("actual", StringComparison.OrdinalIgnoreCase) ? Tone.Bad
                : Tone.Text;
            lines.Add(Line.Of($" {text}", tone));
        }

        if (detail.Count > 4)
        {
            lines.Add(Line.Of($" \u2026 and {detail.Count - 4} more lines", Tone.Dim));
        }
    }

    private static List<Line> Pane(string title, IReadOnlyList<string> paragraphs, Tone tone, int width)
    {
        var lines = new List<Line> { Line.Of($" {title}", Tone.Dim) };
        foreach (var paragraph in paragraphs)
        {
            foreach (var line in Line.Wrap(paragraph, width <= 0 ? 0 : Math.Max(8, width - 2), tone))
            {
                lines.Add(new Line([new Span(" ", Tone.Text), .. line.Spans]));
            }
        }

        return lines;
    }

    /// <summary>The one instruction that matches the verdict. This is the learner's "what next".</summary>
    public static Line Action(Snapshot snapshot, Overlay overlay) => overlay switch
    {
        Overlay.Hint => Line.Of(" press h to close the hint", Tone.Dim),
        Overlay.Solution => Line.Of(" press s to close the solution", Tone.Dim),
        Overlay.Jump => Line.Of(" type a name, enter to jump, esc to cancel", Tone.Dim),
        Overlay.Welcome => Line.Of(" press any key to start", Tone.Accent),
        Overlay.Final => Line.Of(" q to finish, or l for the map", Tone.Accent),
        _ => snapshot.Verdict switch
        {
            Verdict.Passed when snapshot.NextPath is null => Line.Of(" that was the last exercise. q to finish.", Tone.Accent),
            Verdict.Passed => Line.Of($" press n for {snapshot.NextPath}", Tone.Accent),
            _ => Line.Of(" fix the line, save, and this block re-checks.", Tone.Accent),
        },
    };

    public static Line Keybar() => Line.Join(
        new Span(" n", Tone.Strong), new Span(" next  ", Tone.Dim),
        new Span("p", Tone.Strong), new Span(" prev  ", Tone.Dim),
        new Span("l", Tone.Strong), new Span(" map  ", Tone.Dim),
        new Span("h", Tone.Strong), new Span(" hint  ", Tone.Dim),
        new Span("s", Tone.Strong), new Span(" solution  ", Tone.Dim),
        new Span("r", Tone.Strong), new Span(" reset  ", Tone.Dim),
        new Span(":", Tone.Strong), new Span(" jump  ", Tone.Dim),
        new Span("q", Tone.Strong), new Span(" quit", Tone.Dim));
}
