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
        PathologicalContainment("exit_call.cs", "Environment.Exit");
        PathologicalContainment("stack_overflow.cs", "stack");
        PathologicalContainment("infinite_loop.cs", "did not finish");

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
