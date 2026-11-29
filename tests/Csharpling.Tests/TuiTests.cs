using System.Diagnostics;

namespace Csharpling.Tests;

/// <summary>
/// The two invariants the learner loop rests on: a repaint that changes nothing costs nothing, and a
/// redirected run emits no escape bytes at all. Both are asserted over the built binary, so a test here
/// is a claim about the surface the learner meets.
/// </summary>
internal static class TuiTests
{
    public static void Run(string repoRoot, string toolPath, Action<string, bool, string> check)
    {
        RepeatedRepaintWritesNothing(repoRoot, toolPath, check);
        PipedRunHasNoEscapes(repoRoot, toolPath, check);
        KeysStillDriveTheLoop(repoRoot, toolPath, check);
    }

    /// <summary>
    /// The renderer keeps the last frame and rewrites only changed rows, so drawing the same block
    /// twice must write zero bytes. If that regresses, every idle tick costs the whole frame.
    /// </summary>
    private static void RepeatedRepaintWritesNothing(string repoRoot, string toolPath, Action<string, bool, string> check)
    {
        var (exitCode, output) = Run(repoRoot, toolPath, "__tui-frames", "100");
        var frames = output.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Where(line => line.StartsWith("frame ", StringComparison.Ordinal))
            .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .ToArray();

        check("the replay reports every frame", exitCode == 0 && frames.Length == 6, $"{frames.Length} frames, exit {exitCode}");
        if (frames.Length < 3)
        {
            return;
        }

        check("a first paint writes the block", Bytes(frames[0]) > 0, $"{Bytes(frames[0])} bytes");
        check("a repeated repaint writes zero bytes", Bytes(frames[1]) == 0, $"{Bytes(frames[1])} bytes");
        check("a repeated repaint changes zero rows", Changed(frames[1]) == 0, $"{Changed(frames[1])} rows");
        check("a one-row change writes only that row",
            Bytes(frames[2]) is > 0 and < 100, $"{Bytes(frames[2])} bytes, {Changed(frames[2])} rows");
        check("every frame row is plain text", frames.All(frame => Value(frame, "escapes") == "0"), "zero escapes per row");
    }

    /// <summary>
    /// The test suite and every shell script around the tool drive it through a pipe, so a redirected
    /// run must be pure text: no cursor moves, no colour, no alternate screen.
    /// </summary>
    private static void PipedRunHasNoEscapes(string repoRoot, string toolPath, Action<string, bool, string> check)
    {
        var (exitCode, output) = Drive(repoRoot, toolPath, "n\nq\n", []);
        check("a piped run exits 0", exitCode == 0, $"exit {exitCode}");
        check("a piped run emits no escape byte", !output.Contains('\u001b'), $"{output.Length} characters, none of them ESC");
        check("a piped run still reports the exercise",
            output.Contains("exercises/00_intro/intro1.cs", StringComparison.Ordinal), FirstLine(output));

        var (_, dumbOutput) = Drive(repoRoot, toolPath, "q\n", [new KeyValuePair<string, string?>("NO_COLOR", "1")]);
        check("NO_COLOR stays byte-clean", !dumbOutput.Contains('\u001b'), $"{dumbOutput.Length} characters");

        var (_, pipedList) = Drive(repoRoot, toolPath, "l\nq\n", []);
        check("the piped path still lists the curriculum",
            pipedList.Contains("quizzes/quiz3.cs", StringComparison.Ordinal), FirstLine(pipedList));
    }

    /// <summary>Every shipped key still does what it did: n refuses a red exercise, : jumps, q quits.</summary>
    private static void KeysStillDriveTheLoop(string repoRoot, string toolPath, Action<string, bool, string> check)
    {
        var (_, refused) = Drive(repoRoot, toolPath, "n\nq\n", []);
        check("n refuses an exercise that is not passing",
            refused.Contains("not passing yet", StringComparison.Ordinal), FirstLine(refused));

        var (_, hinted) = Drive(repoRoot, toolPath, "h\nq\n", []);
        check("h shows the hint and q still quits", hinted.Contains("stopped at", StringComparison.Ordinal), FirstLine(hinted));

        var (_, solved) = Drive(repoRoot, toolPath, "s\nq\n", []);
        check("s shows the solution", solved.Contains("Console.WriteLine", StringComparison.Ordinal), "solution body present");

        var (_, jumped) = Drive(repoRoot, toolPath, ":\nvariables1\nq\n", []);
        check("a colon jump reaches the named exercise",
            jumped.Contains("01_variables/variables1.cs", StringComparison.Ordinal), FirstLine(jumped));

        var (quitExit, _) = Drive(repoRoot, toolPath, "q\n", []);
        check("q exits 0", quitExit == 0, $"exit {quitExit}");
    }

    private static long Bytes(string[] frame) => long.Parse(Value(frame, "bytes"));

    private static int Changed(string[] frame) => int.Parse(Value(frame, "changed"));

    private static string Value(string[] frame, string key)
    {
        foreach (var field in frame)
        {
            var parts = field.Split('=', 2);
            if (parts.Length == 2 && parts[0] == key)
            {
                return parts[1];
            }
        }

        return "?";
    }

    private static string FirstLine(string text)
    {
        var line = text.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(content => content.Trim().Length > 0);
        return line is null ? "(no output)" : line.Trim();
    }

    private static (int ExitCode, string Output) Run(string repoRoot, string toolPath, params string[] arguments)
    {
        var startInfo = new ProcessStartInfo(toolPath)
        {
            WorkingDirectory = repoRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        return Finish(startInfo, null);
    }

    private static (int ExitCode, string Output) Drive(
        string repoRoot, string toolPath, string stdin, IReadOnlyList<KeyValuePair<string, string?>> environment)
    {
        var startInfo = new ProcessStartInfo(toolPath)
        {
            WorkingDirectory = repoRoot,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var entry in environment)
        {
            startInfo.Environment[entry.Key] = entry.Value;
        }

        return Finish(startInfo, stdin);
    }

    private static (int ExitCode, string Output) Finish(ProcessStartInfo startInfo, string? stdin)
    {
        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"could not start {startInfo.FileName}");
        if (stdin is not null)
        {
            process.StandardInput.Write(stdin);
            process.StandardInput.Close();
        }

        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, stdout + stderr);
    }
}
