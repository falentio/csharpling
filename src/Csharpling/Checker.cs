namespace Csharpling;

/// <summary>Compiles an exercise, and runs the image when it compiles.</summary>
internal sealed class Checker(Repo repo, Compiler compiler, Executor executor)
{
    public static Checker Create(Repo repo)
    {
        var layout = SdkLayout.Discover();
        var harness = Path.Combine(AppContext.BaseDirectory, "Csharpling.Harness.dll");
        if (!File.Exists(harness))
        {
            throw new SdkLayoutException($"The harness assembly is not beside the tool: {harness}");
        }

        var self = SelfCommand.Resolve();
        return new Checker(repo, new Compiler(layout, harness), new Executor(self.FileName, self.PrefixArguments));
    }

    public CheckResult Check(string absolutePath)
    {
        if (!File.Exists(absolutePath))
        {
            throw new CheckerException($"No such exercise file: {repo.ToRelative(absolutePath)}");
        }

        var source = ExerciseSource.Load(repo, absolutePath);
        return compiler.Compile(source) switch
        {
            CompileOutcome.Failed failed => new CheckResult.CompileError(failed.Diagnostics),
            CompileOutcome.Compiled compiled => executor.Execute(compiled.Image),
            _ => throw new CheckerException("unreachable compiler outcome"),
        };
    }

    public CheckResult Check(Exercise exercise) => Check(repo.ExerciseFile(exercise));
}

internal sealed class CheckerException(string message) : Exception(message);
