namespace Csharpling;

/// <summary>
/// Everything the block says about the learner's place, with no way to reach back into the session:
/// a renderer that can only see this cannot start a check or move the curriculum.
/// </summary>
internal sealed record Snapshot(
    string Path,
    int Index,
    int Total,
    int Done,
    Verdict Verdict,
    string Hint,
    string? NextPath,
    string Note);

/// <summary>What one check can mean. A closed set, so every paint path is exhaustive.</summary>
internal abstract record Verdict
{
    public sealed record NotRun : Verdict;

    public sealed record Checking : Verdict;

    public sealed record Passed(double Milliseconds) : Verdict;

    public sealed record CompileFailed(IReadOnlyList<Diagnostic> Diagnostics, double Milliseconds) : Verdict;

    public sealed record RuntimeFailed(RuntimeFailureKind Kind, IReadOnlyList<string> Detail, double Milliseconds) : Verdict;

    public bool Passing => this is Passed;
}

/// <summary>
/// What is covering the block right now. A closed set rather than four flags that have to agree:
/// exactly one overlay is open, or none is, and the map carries its own cursor.
/// </summary>
internal abstract record Overlay
{
    public static readonly Overlay None = new Empty();

    public static readonly Overlay HintOpen = new Hint();

    public static readonly Overlay SolutionOpen = new Solution();

    public sealed record Empty : Overlay;

    public sealed record Hint : Overlay;

    public sealed record Solution : Overlay;

    /// <summary>The catalog's welcome text, shown until the learner presses a key.</summary>
    public static readonly Overlay WelcomeOpen = new Welcome();

    public sealed record Welcome : Overlay;

    /// <summary>The catalog's closing text, shown when the last exercise passes.</summary>
    public static readonly Overlay FinalOpen = new Final();

    public sealed record Final : Overlay;

    public sealed record Map(Cursor Cursor, IReadOnlyList<MapRow>? Rows = null) : Overlay;

    public sealed record Jump(string Buffer) : Overlay;

    /// <summary>Text keys need the cursor as a typewriter; a closed overlay means the map's j/k are inert.</summary>
    public bool IsTextEntry => this is Jump;
}

/// <summary>
/// The map's selection. An index into a list that grows is stale the moment it is written, so a pinned
/// cursor is a case, not <c>-1</c>.
/// </summary>
internal abstract record Cursor
{
    public static readonly Cursor Follow = new Following();

    public sealed record Following : Cursor;

    public sealed record Pinned(int Index) : Cursor;

    /// <summary>The row the map marks, clamped to the catalog so a pin cannot point past the end.</summary>
    public int RowFor(int current, int total) => this switch
    {
        Pinned pinned when total > 0 => Math.Clamp(pinned.Index, 0, total - 1),
        _ => Math.Clamp(current, 0, Math.Max(0, total - 1)),
    };
}
