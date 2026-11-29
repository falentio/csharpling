using System.Diagnostics;

namespace Csharpling;

/// <summary>Every non-interactive command, each a thin shell over the pieces above.</summary>
internal static class Tool
{
    public static int Help()
    {
        Console.WriteLine(
            """
            csharpling               interactive loop over the remaining exercises
            csharpling run [name]    check one exercise once; nonzero exit on failure
            csharpling list          every exercise with its done state
            csharpling hint [name]   print the hint from the catalog
            csharpling solution [n]  print the solution file's path and body
            csharpling reset [name]  restore the exercise from solutions and mark it pending
            csharpling check-all     the gate
            csharpling doctor        the resolved layout
            """);
        return 0;
    }

    public static int Unknown(string command)
    {
        Console.Error.WriteLine($"csharpling: unknown command '{command}'. Try 'csharpling --help'.");
        return 2;
    }

    /// <summary>
    /// A name from the catalog, a catalog file's repo-relative path, or any file path. The last form is
    /// what drives the pathological fixtures, which stay out of the catalog on purpose.
    /// </summary>
    public static int Run(Repo repo, IReadOnlyList<string> arguments)
    {
        if (arguments.Count == 1 && TryResolvePath(repo, arguments[0]) is { } path)
        {
            var fileOnly = Checker.Create(repo).Check(path);
            RenderPath(repo, path, fileOnly);
            return fileOnly.Passed ? 0 : 1;
        }

        var catalog = Catalog.Load(repo);
        var progress = Progress.Load(repo);
        var exercise = Resolve(catalog, progress, arguments);
        var result = Checker.Create(repo).Check(exercise);

        Render(exercise, result);

        if (result is CheckResult.Pass && progress.MarkDone(exercise))
        {
            progress.Save();
        }

        return result.Passed ? 0 : 1;
    }

    public static int List(Repo repo)
    {
        var catalog = Catalog.Load(repo);
        var progress = Progress.Load(repo);
        foreach (var exercise in catalog.Exercises)
        {
            var done = progress.IsDone(exercise) ? "done" : "    ";
            Console.WriteLine($"{done}  {exercise.Directory}/{exercise.Name}");
        }

        var finished = catalog.Exercises.Count(progress.IsDone);
        Console.WriteLine($"\n{finished}/{catalog.Exercises.Count} exercises done");
        return 0;
    }

    public static int Hint(Repo repo, IReadOnlyList<string> arguments)
    {
        var catalog = Catalog.Load(repo);
        var progress = Progress.Load(repo);
        var exercise = Resolve(catalog, progress, arguments);
        Console.WriteLine(exercise.Hint.Trim());
        return 0;
    }

    public static int Solution(Repo repo, IReadOnlyList<string> arguments)
    {
        var catalog = Catalog.Load(repo);
        var progress = Progress.Load(repo);
        var exercise = Resolve(catalog, progress, arguments);
        var path = repo.SolutionFile(exercise);
        if (!File.Exists(path))
        {
            throw new CheckerException($"No solution for {exercise.Name} at {repo.ToRelative(path)}");
        }

        Console.WriteLine(repo.ToRelative(path));
        Console.WriteLine();
        Console.WriteLine(File.ReadAllText(path));
        return 0;
    }

    public static int Reset(Repo repo, IReadOnlyList<string> arguments)
    {
        var catalog = Catalog.Load(repo);
        var progress = Progress.Load(repo);
        var restorer = new ExerciseRestorer(repo, Pristine.Load(repo), progress);

        if (arguments.Count == 0)
        {
            if (restorer.RestoreAll(catalog.Exercises) == RestoreOutcome.MissingPristine)
            {
                throw new CheckerException("no pristine copies to restore from");
            }

            Console.WriteLine($"reset {catalog.Exercises.Count} exercise file(s); progress cleared");
            return 0;
        }

        var target = Resolve(catalog, progress, arguments);
        if (restorer.Restore(target) == RestoreOutcome.MissingPristine)
        {
            throw new CheckerException($"no pristine copy of {target.Name} in exercises/pristine.json");
        }

        Console.WriteLine($"reset {target.Directory}/{target.Name} back to its broken form");
        return 0;
    }

    /// <summary>The gate: the broken form must not pass, and the solution must pass.</summary>
    public static int CheckAll(Repo repo, IReadOnlyList<string> arguments)
    {
        var catalog = Catalog.Load(repo);
        var progress = Progress.Load(repo);
        var includePathological = arguments.Contains("--with-pathological", StringComparer.Ordinal);
        var checker = Checker.Create(repo);

        var failures = new List<string>();
        var shapes = new ShapeTally();
        var exercises = catalog.Exercises
            .Concat(includePathological ? PathologicalExercises(repo) : [])
            .ToArray();

        foreach (var exercise in exercises)
        {
            var exercisePath = repo.ExerciseFile(exercise);
            if (!File.Exists(exercisePath))
            {
                failures.Add($"{exercise}: missing exercise file {repo.ToRelative(exercisePath)}");
                Console.WriteLine($"MISSING {exercise}");
                continue;
            }

            var solutionPath = repo.SolutionFile(exercise);
            if (!File.Exists(solutionPath))
            {
                failures.Add($"{exercise}: missing solution file {repo.ToRelative(solutionPath)}");
                Console.WriteLine($"MISSING {exercise} (solution)");
                continue;
            }

            if (FilesIdentical(exercisePath, solutionPath))
            {
                failures.Add($"{exercise}: {repo.ToRelative(exercisePath)} and {repo.ToRelative(solutionPath)} are identical, so there is nothing to fix");
                Console.WriteLine($"IDENTICAL {exercise}");
                continue;
            }

            var broken = checker.Check(exercisePath);
            var solution = checker.Check(solutionPath);
            var brokenOk = broken is not CheckResult.Pass;
            var solutionOk = solution is CheckResult.Pass;

            if (brokenOk && solutionOk)
            {
                progress.MarkDone(exercise);
                shapes.Add(DescribeShape(broken));
                Console.WriteLine($"  ok    {exercise,-34} {DescribeShape(broken)}");
                continue;
            }

            failures.Add(!brokenOk
                ? $"{exercise}: the broken form passes, so it teaches nothing"
                : $"{exercise}: the solution does not pass ({Describe(solution)})");
            Console.WriteLine($"  FAIL  {exercise}");
            Console.WriteLine($"          broken:   {Describe(broken)}");
            Console.WriteLine($"          solution: {Describe(solution)}");
        }

        foreach (var orphan in OrphanSolutions(repo, catalog))
        {
            failures.Add($"{orphan}: a solution no catalog row owns");
            Console.WriteLine($"  FAIL  orphan solution {orphan}");
        }

        progress.Save();
        Console.WriteLine();
        var breakdown = shapes.ToString();
        if (failures.Count == 0)
        {
            Console.WriteLine($"check-all ok: {exercises.Length} exercises, {exercises.Length} solutions verified ({breakdown})");
            Console.WriteLine("every broken form fails and every solution passes");
            return 0;
        }

        Console.WriteLine($"check-all failed: {failures.Count} of {exercises.Length} exercises");
        foreach (var failure in failures)
        {
            Console.WriteLine($"  {failure}");
        }

        return 1;
    }

    public static int Doctor(Repo repo)
    {
        var layout = SdkLayout.Discover();
        var harness = Path.Combine(AppContext.BaseDirectory, "Csharpling.Harness.dll");
        var self = SelfCommand.Resolve();
        var progress = Progress.Load(repo);
        var catalog = File.Exists(repo.CatalogPath) ? Catalog.Load(repo) : null;

        Console.WriteLine($"repo          {repo.Root}");
        Console.WriteLine($"dotnet root   {layout.DotnetRoot}");
        Console.WriteLine($"runtime       {Environment.Version}");
        Console.WriteLine($"ref pack      {layout.RefPackDirectory}");
        Console.WriteLine($"ref dlls      {layout.RefPackReferences.Count}");
        Console.WriteLine($"roslyn        {layout.RoslynAssembly}");
        Console.WriteLine($"roslyn ver    {layout.RoslynVersion}");
        Console.WriteLine($"harness       {harness} ({(File.Exists(harness) ? "present" : "MISSING")})");
        Console.WriteLine($"worker        {self.FileName} {string.Join(' ', self.PrefixArguments.Append(WorkerProtocol.Verb))}");
        Console.WriteLine($"catalog       {(catalog is null ? "none" : $"{catalog.Exercises.Count} exercises")}");
        Console.WriteLine($"progress      {progress.Done.Count} done");
        return 0;
    }

    private static string? TryResolvePath(Repo repo, string argument)
    {
        var relative = Path.Combine(repo.Root, argument);
        var absolute = Path.GetFullPath(argument);

        foreach (var candidate in new[] { relative, relative + ".cs", absolute, absolute + ".cs" })
        {
            if (candidate.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) && File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private static void RenderPath(Repo repo, string path, CheckResult result)
    {
        var relative = repo.ToRelative(path);
        switch (result)
        {
            case CheckResult.Pass:
                Console.WriteLine($"pass  {relative}");
                break;
            case CheckResult.CompileError error:
                Console.WriteLine($"fail  {relative}  (compile error)");
                foreach (var diagnostic in error.Diagnostics)
                {
                    Console.WriteLine($"{diagnostic.Path}({diagnostic.Line},{diagnostic.Column}): error {diagnostic.Id}: {diagnostic.Message}");
                }

                break;
            case CheckResult.RuntimeFailure failure:
                Console.WriteLine($"fail  {relative}  (runtime failure: {failure.Kind})");
                Console.WriteLine(failure.Detail.TrimEnd());
                break;
        }
    }

    internal static void Render(Exercise exercise, CheckResult result)
    {
        switch (result)
        {
            case CheckResult.Pass:
                Console.WriteLine($"pass  {exercise}");
                break;

            case CheckResult.CompileError error:
                Console.WriteLine($"fail  {exercise}  (compile error)");
                foreach (var diagnostic in error.Diagnostics)
                {
                    Console.WriteLine($"{diagnostic.Path}({diagnostic.Line},{diagnostic.Column}): error {diagnostic.Id}: {diagnostic.Message}");
                }

                break;

            case CheckResult.RuntimeFailure failure:
                Console.WriteLine($"fail  {exercise}  (runtime failure: {failure.Kind})");
                Console.WriteLine(failure.Detail.TrimEnd());
                break;
        }
    }

    /// <summary>The shape a learner meets: a file that will not compile, or one that compiles and fails.</summary>
    private static string DescribeShape(CheckResult broken) => broken switch
    {
        CheckResult.CompileError => "compile-error",
        CheckResult.RuntimeFailure => "logic-error",
        _ => "not-broken",
    };

    internal static string Describe(CheckResult result) => result switch
    {
        CheckResult.Pass => "pass",
        CheckResult.CompileError error => error.Diagnostics.Count == 0
            ? "compile error with no diagnostic"
            : $"{error.Diagnostics[0].Id} at {error.Diagnostics[0].Path}:{error.Diagnostics[0].Line}: {error.Diagnostics[0].Message}",
        CheckResult.RuntimeFailure failure => $"{failure.Kind}: {FirstLine(failure.Detail)}",
        _ => "unknown",
    };

    private static string FirstLine(string text)
    {
        var trimmed = text.Trim();
        var newline = trimmed.IndexOfAny(['\r', '\n']);
        return newline < 0 ? trimmed : trimmed[..newline];
    }

    /// <summary>Accepts <c>name</c>, <c>dir/name</c>, or <c>dir/name.cs</c>; empty means the first pending one.</summary>
    private static Exercise Resolve(Catalog catalog, Progress progress, IReadOnlyList<string> arguments)
    {
        if (arguments.Count == 0)
        {
            foreach (var exercise in catalog.Exercises)
            {
                if (!progress.IsDone(exercise))
                {
                    return exercise;
                }
            }

            return catalog.Exercises.Count > 0
                ? catalog.Exercises[^1]
                : throw new CatalogException("the catalog is empty");
        }

        var query = arguments[0].Trim();
        var normalized = query.EndsWith(".cs", StringComparison.Ordinal) ? query[..^3] : query;
        normalized = normalized.Replace('\\', '/');

        var match = catalog.Exercises.FirstOrDefault(exercise =>
                exercise.Name.Equals(normalized, StringComparison.OrdinalIgnoreCase)
                || $"{exercise.Directory}/{exercise.Name}".Equals(normalized, StringComparison.OrdinalIgnoreCase));
        return match ?? throw new CatalogException($"No exercise named '{query}'. Run 'csharpling list' to see them.");
    }

    /// <summary>
    /// A reset copies the solution over the exercise, so an identical pair means the exercise was never
    /// broken — and that a reset already ran. Comparing bytes catches both before either reaches a learner.
    /// </summary>
    private static bool FilesIdentical(string left, string right)
    {
        var leftBytes = File.ReadAllBytes(left);
        var rightBytes = File.ReadAllBytes(right);
        return leftBytes.AsSpan().SequenceEqual(rightBytes);
    }

    /// <summary>
    /// A solution the catalog does not name belongs to an exercise that was renamed or dropped, so
    /// nothing checks it and nothing can reach it. The generator never prunes, so the gate must.
    /// </summary>
    private static IEnumerable<string> OrphanSolutions(Repo repo, Catalog catalog)
    {
        if (!Directory.Exists(repo.Solutions))
        {
            yield break;
        }

        var owned = catalog.Exercises
            .Select(exercise => repo.ToRelative(repo.SolutionFile(exercise)))
            .ToHashSet(StringComparer.Ordinal);

        var present = Directory.EnumerateFiles(repo.Solutions, "*.cs", SearchOption.AllDirectories)
            .Select(repo.ToRelative);

        foreach (var solution in present.Where(path => !owned.Contains(path)).OrderBy(path => path, StringComparer.Ordinal))
        {
            yield return solution;
        }
    }

    /// <summary>
    /// Measures the check the tool ships: the compiler and executor, warm, on one exercise. A hidden
    /// verb so the number in the README is a command anyone can rerun rather than a claim from a log.
    /// </summary>
    public static int Bench(Repo repo, IReadOnlyList<string> arguments)
    {
        var catalog = Catalog.Load(repo);
        var checker = Checker.Create(repo);
        var exercise = arguments.Count > 0 ? Resolve(catalog, Progress.Load(repo), arguments) : catalog.Exercises[0];
        var path = repo.ExerciseFile(exercise);
        var rounds = arguments.Count > 1 && int.TryParse(arguments[1], out var parsed) ? parsed : 60;

        _ = checker.Check(path);
        var times = new List<double>();
        for (var round = 0; round < rounds; round++)
        {
            var started = System.Diagnostics.Stopwatch.StartNew();
            _ = checker.Check(path);
            times.Add(started.Elapsed.TotalMilliseconds);
        }

        times.Sort();
        Console.WriteLine($"bench {exercise.Directory}/{exercise.Name}, {rounds} checks, warm process");
        Console.WriteLine($"  p50 {times[times.Count / 2]:0.0} ms   p90 {times[(int)(times.Count * 0.9)]:0.0} ms   min {times[0]:0.0} ms   max {times[^1]:0.0} ms");
        return 0;
    }

    private static IEnumerable<Exercise> PathologicalExercises(Repo repo)
    {
        var directory = Path.Combine(repo.Exercises, Pathological.DirectoryName);
        if (!Directory.Exists(directory))
        {
            yield break;
        }

        foreach (var path in Directory.EnumerateFiles(directory, "*.cs").Order(StringComparer.Ordinal))
        {
            yield return new Exercise(Path.GetFileNameWithoutExtension(path), Pathological.DirectoryName, "");
        }
    }
}
