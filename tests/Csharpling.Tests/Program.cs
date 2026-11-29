using System.Diagnostics;

namespace Csharpling.Tests;

/// <summary>
/// Drives the built tool over its real command line. A test here is a claim about the surface the
/// learner meets, not about a library internal.
/// </summary>
internal static class Program
{
    private static readonly string ToolPath =
        Path.Combine(AppContext.BaseDirectory, "tool", OperatingSystem.IsWindows() ? "csharpling.exe" : "csharpling");

    private static readonly string RepoRoot = FindRepoRoot();

    private static int _failures;

    private static int Main()
    {
        ResetRestoresTheBrokenForm("01_variables/variables1");
        ResetAllRestoresEveryExercise();
        GateRefusesAnOrphanSolution();

        PathologicalContainment("exit_call.cs", "Environment.Exit");
        PathologicalContainment("stack_overflow.cs", "stack");
        PathologicalContainment("infinite_loop.cs", "did not finish");

        TuiTests.Run(RepoRoot, ToolPath, Check);

        Console.WriteLine();
        if (_failures == 0)
        {
            Console.WriteLine("all tests passed");
            return 0;
        }

        Console.WriteLine($"{_failures} test(s) failed");
        return 1;
    }

    /// <summary>
    /// Reset puts the exercise back to the form it shipped in. Copying the solution over it instead
    /// would hand the learner the answer and mark it done, which is the first thing a visitor meets.
    /// </summary>
    private static void ResetRestoresTheBrokenForm(string catalogName)
    {
        var before = _failures;
        var exercise = Path.Combine(RepoRoot, "exercises", catalogName + ".cs");
        var solution = Path.Combine(RepoRoot, "solutions", catalogName + ".cs");
        var original = File.ReadAllText(exercise);
        try
        {
            File.WriteAllText(exercise, File.ReadAllText(solution));
            Assert(File.ReadAllText(exercise) != original, $"{catalogName}: the solution differs from the exercise");

            var solved = Run("run", catalogName);
            Assert(solved.ExitCode == 0, $"{catalogName}: the copied solution should pass before the reset");

            var reset = Run("reset", catalogName);
            Assert(reset.ExitCode == 0, $"{catalogName}: reset exited {reset.ExitCode}: {reset.Output.Trim()}");

            var restored = File.ReadAllText(exercise);
            Assert(restored == original, $"{catalogName}: reset did not restore the shipped form");
            Assert(restored != File.ReadAllText(solution), $"{catalogName}: reset copied the solution over the exercise");

            var afterReset = Run("run", catalogName);
            Assert(afterReset.ExitCode == 1, $"{catalogName}: the restored exercise should fail its check again");
            Passed($"reset restores the broken form ({catalogName})", before);
        }
        finally
        {
            File.WriteAllText(exercise, original);
        }
    }

    private static void ResetAllRestoresEveryExercise()
    {
        var before = _failures;
        var (exitCode, output) = Run("reset");
        Assert(exitCode == 0, $"reset with no argument exited {exitCode}: {output.Trim()}");

        var gate = Run("check-all");
        Assert(gate.ExitCode == 0, $"check-all after resetting everything exited {gate.ExitCode}: {Tail(gate.Output)}");
        Passed("reset all, then check-all, stays green", before);
    }

    /// <summary>
    /// A solution file the catalog does not name is a row that was renamed without its fix: nothing
    /// checks it and nothing can reach it. The gate has to say so, or it silently accumulates.
    /// </summary>
    private static void GateRefusesAnOrphanSolution()
    {
        var before = _failures;
        var orphan = Path.Combine(RepoRoot, "solutions", "99_orphan", "ghost.cs");
        var existing = Path.Combine(RepoRoot, "solutions", "00_intro", "intro1.cs");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(orphan)!);
            File.Copy(existing, orphan, overwrite: true);

            var (exitCode, output) = Run("check-all");
            Assert(exitCode != 0, "check-all should fail while an orphan solution exists");
            Assert(output.Contains("orphan", StringComparison.OrdinalIgnoreCase),
                $"check-all should name the orphan, got: {Tail(output)}");
        }
        finally
        {
            var directory = Path.GetDirectoryName(orphan)!;
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        var (green, greenOutput) = Run("check-all");
        Assert(green == 0, $"check-all should be green once the orphan is gone, got: {Tail(greenOutput)}");
        Passed("check-all refuses an orphan solution, and is green without it", before);
    }

    private static string Tail(string text, int lines = 4) =>
        string.Join(" | ", text.Split('\n', StringSplitOptions.RemoveEmptyEntries)[^lines..]);

    /// <summary>
    /// Containment: a pathological program becomes a RuntimeFailure and the tool itself exits normally
    /// with the failure exit code.
    /// </summary>
    private static void PathologicalContainment(string fileName, string expectedFragment)
    {
        var relative = $"exercises/90_pathological/{fileName}";
        var started = Stopwatch.StartNew();
        var (exitCode, output) = Run("run", relative);
        started.Stop();

        Assert(exitCode == 1, $"{fileName}: expected exit 1, got {exitCode}");
        Assert(output.Contains("runtime failure", StringComparison.OrdinalIgnoreCase),
            $"{fileName}: expected a runtime failure verdict, got: {output.Trim()}");
        Assert(output.Contains(expectedFragment, StringComparison.OrdinalIgnoreCase),
            $"{fileName}: expected '{expectedFragment}' in the report, got: {output.Trim()}");
        Assert(started.Elapsed < TimeSpan.FromSeconds(30),
            $"{fileName}: the tool took {started.Elapsed.TotalSeconds:F1}s, so the child was not contained");
        Console.WriteLine($"pass  containment {fileName} ({started.Elapsed.TotalSeconds:F1}s)");
    }

    private static (int ExitCode, string Output) Run(params string[] arguments)
    {
        var startInfo = new ProcessStartInfo(ToolPath)
        {
            WorkingDirectory = RepoRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"could not start {ToolPath}");
        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, stdout + stderr);
    }

    /// <summary>A pass line only when this test added no failure, so a report never reads green after red.</summary>
    private static void Passed(string message, int failuresBefore)
    {
        if (_failures == failuresBefore)
        {
            Console.WriteLine($"pass  {message}");
        }
    }

    private static void Check(string name, bool condition, string evidence)
    {
        if (condition)
        {
            Console.WriteLine($"pass  {name} [{evidence}]");
            return;
        }

        _failures++;
        Console.WriteLine($"FAIL  {name} [{evidence}]");
    }

    private static void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        _failures++;
        Console.WriteLine($"FAIL  {message}");
    }

    private static string FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "csharpling.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException($"no csharpling.slnx above {AppContext.BaseDirectory}");
    }
}
