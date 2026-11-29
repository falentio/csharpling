namespace Csharpling;

/// <summary>
/// Drives the real composer and the real renderer through a fixed script of frames and reports what each
/// one wrote. A hidden verb so the zero-bytes-on-repeat claim is a command a reviewer reruns rather
/// than a number in a commit message, and so the test suite can assert it over the real binary like
/// every other test here.
/// </summary>
internal static class TuiReplay
{
    public static int Run(IReadOnlyList<string> arguments)
    {
        var width = arguments.Count > 0 && int.TryParse(arguments[0], out var parsed) ? parsed : 100;
        var sink = new CountingTerminal();
        var renderer = new Renderer(sink, Palette.Ansi);
        var baseSnapshot = Snapshot();

        Frame[] script =
        [
            new(baseSnapshot, Overlay.None, Source(), [], [], []),
            new(baseSnapshot, Overlay.None, Source(), [], [], []),
            new(baseSnapshot with { Note = "one changed row" }, Overlay.None, Source(), [], [], []),
            new(baseSnapshot, Overlay.HintOpen, Source(), [], [], []),
            new(baseSnapshot, new Overlay.Jump("vari"), Source(), [], [], []),
            new(baseSnapshot, Overlay.None, Source(), [], [], []),
        ];

        for (var index = 0; index < script.Length; index++)
        {
            var before = sink.Bytes;
            var rows = Block.Compose(script[index], width, 40);
            var redraw = renderer.Draw(rows);
            Console.WriteLine(
                $"frame {index} rows={rows.Count} changed={redraw.ChangedRows} bytes={sink.Bytes - before} " +
                $"written={redraw.Bytes} escapes={rows.Count(line => line.PlainText.Contains('\u001b'))}");
        }

        return 0;
    }

    private static Snapshot Snapshot() => new(
        "exercises/03_if/if3.cs",
        13,
        86,
        20,
        new Verdict.CompileFailed(
            [new Diagnostic("CS0103", "The name 'sumn' does not exist in the current context", "exercises/03_if/if3.cs", 7, 22)],
            180),
        "Order decides which branch a score hits.",
        "exercises/03_if/if3.cs",
        string.Empty);

    private static IReadOnlyList<string> Source() =>
    [
        "#:project ../../harness/Csharpling.Harness.csproj",
        "using Csharpling;",
        string.Empty,
        "// TODO: fix the name",
        "int score = 95;",
        "string grade = \"\";",
        "var total = sumn(score);",
    ];
}
