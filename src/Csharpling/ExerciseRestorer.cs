namespace Csharpling;

/// <summary>
/// Puts an exercise back to the form it shipped in and clears its done flag. One implementation so the
/// loop's <c>r</c> and the <c>reset</c> command cannot drift apart again.
/// </summary>
internal sealed class ExerciseRestorer(Repo repo, Pristine pristine, Progress progress)
{
    public RestoreOutcome Restore(Exercise exercise)
    {
        if (!pristine.TryGet(exercise, out var source))
        {
            return RestoreOutcome.MissingPristine;
        }

        var path = repo.ExerciseFile(exercise);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, source);
        progress.Reset(exercise);
        progress.Save();
        return RestoreOutcome.Restored;
    }

    public RestoreOutcome RestoreAll(IReadOnlyList<Exercise> exercises)
    {
        var restored = 0;
        foreach (var exercise in exercises)
        {
            if (Restore(exercise) == RestoreOutcome.Restored)
            {
                restored++;
            }
        }

        return restored == 0 ? RestoreOutcome.MissingPristine : RestoreOutcome.Restored;
    }
}

internal enum RestoreOutcome
{
    Restored,
    MissingPristine,
}
