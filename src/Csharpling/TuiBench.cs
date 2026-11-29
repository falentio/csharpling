using System.Diagnostics;

namespace Csharpling;

/// <summary>
/// Measures what a repaint costs, so the claim in the README is a command and not a memory. Every
/// sample goes through the real <see cref="Renderer"/> and <see cref="Block.Compose"/>, with a sink
/// that counts bytes instead of a terminal.
/// </summary>
internal static class TuiBench
{
    public static int Run(IReadOnlyList<string> arguments)
    {
        var rounds = arguments.Count > 0 && int.TryParse(arguments[0], out var parsed) ? parsed : 20000;
        var snapshot = Build();
        var frame = new Frame(snapshot, Overlay.None, Source(), [], [], []);
        var sink = new CountingTerminal();
        var renderer = new Renderer(sink, Palette.Ansi);

        Draw(renderer, frame, 100);

        var idle = Time(rounds, () => Draw(renderer, frame, 100), sink);
        var flip = false;
        var key = Time(rounds, () =>
        {
            flip = !flip;
            Draw(renderer, frame with { Snapshot = snapshot with { Note = flip ? " not passing yet" : string.Empty } }, 100);
        }, sink);

        var compile = Time(rounds, () =>
            Draw(renderer, frame with { Snapshot = snapshot with { Verdict = CompileVerdict() } }, 100), sink);

        var full = Time(Math.Max(1, rounds / 10), () =>
        {
            renderer.Reset();
            Draw(renderer, frame, 100);
        }, sink);

        var compose = Time(rounds, () => _ = Block.Compose(frame, 100, 40), sink);

        Console.WriteLine($"bench tui, {rounds} frames, 100 columns, {Block.Compose(frame, 100, 40).Count}-row block");
        Report("compose only      ", compose);
        Report("idle repaint      ", idle);
        Report("one note changes  ", key);
        Report("new verdict       ", compile);
        Report("full redraw       ", full);
        Console.WriteLine();
        Console.WriteLine($" a check costs about 178 ms in the loop; the worst frame here is {full.P50 / 178000.0:P3} of it.");
        Console.WriteLine($" one command: csharpling __bench-tui {rounds}");
        return 0;

        static void Draw(Renderer renderer, Frame frame, int width) =>
            renderer.Draw(Block.Compose(frame, width, 40));
    }

    private static void Report(string label, Timing sample) =>
        Console.WriteLine($"  {label} p50 {sample.P50,8:F2} us   p90 {sample.P90,8:F2} us   {sample.Bytes,6:F0} bytes/frame");

    private static Timing Time(int rounds, Action body, CountingTerminal sink)
    {
        for (var index = 0; index < 200; index++)
        {
            body();
        }

        var bytesBefore = sink.Bytes;
        var framesBefore = sink.Frames;
        var samples = new List<double>(rounds);
        for (var index = 0; index < rounds; index++)
        {
            var started = Stopwatch.GetTimestamp();
            body();
            samples.Add((Stopwatch.GetTimestamp() - started) * 1_000_000.0 / Stopwatch.Frequency);
        }

        samples.Sort();
        var frames = sink.Frames - framesBefore;
        var bytes = sink.Bytes - bytesBefore;
        return new Timing(samples[samples.Count / 2], samples[(int)(samples.Count * 0.9)], frames == 0 ? 0 : (double)bytes / frames);
    }

    private static Snapshot Build() => new(
        "exercises/03_if/if3.cs",
        13,
        86,
        20,
        new Verdict.Passed(178),
        "Order decides which branch a score hits.",
        "exercises/03_if/if3.cs",
        string.Empty);

    private static Verdict.CompileFailed CompileVerdict() => new Verdict.CompileFailed(
        [new Diagnostic("CS0103", "The name 'sumn' does not exist in the current context", "exercises/03_if/if3.cs", 7, 22)],
        180);

    private static IReadOnlyList<string> Source() =>
    [
        "#:project ../../harness/Csharpling.Harness.csproj",
        "using Csharpling;",
        string.Empty,
        "// TODO: this compiles and fails. Order decides which branch a score hits.",
        "int score = 95;",
        "string grade = \"\";",
        "var total = sumn(score);",
    ];

    private readonly record struct Timing(double P50, double P90, double Bytes);
}

internal sealed class CountingTerminal : ITerminalOutput
{
    public long Bytes { get; private set; }

    public int Frames { get; private set; }

    public void Write(string text)
    {
        if (text.Length == 0)
        {
            return;
        }

        Bytes += text.Length;
        Frames++;
    }
}
