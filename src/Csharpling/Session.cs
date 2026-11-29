namespace Csharpling;

/// <summary>
/// The learner's place in the curriculum: which exercise is current, which are done, and the one check
/// runner. Progress is written after every state change so a closed terminal loses nothing.
/// </summary>
internal sealed class Session
{
    private readonly Repo _repo;
    private readonly Catalog _catalog;
    private readonly Progress _progress;
    private readonly Checker _checker;

    public Session(Repo repo, Catalog catalog, Progress progress, Checker checker)
    {
        _repo = repo;
        _catalog = catalog;
        _progress = progress;
        _checker = checker;
        Index = FirstPending();
    }

    public int Index { get; private set; }

    public Exercise Current => _catalog.Exercises[Index];

    public IReadOnlyList<Exercise> Exercises => _catalog.Exercises;

    public int DoneCount => _catalog.Exercises.Count(_progress.IsDone);

    public string Welcome => _catalog.Welcome;

    public string Final => _catalog.Final;

    public bool IsDone(Exercise exercise) => _progress.IsDone(exercise);

    public string PathOf(Exercise exercise) => _repo.ToRelative(_repo.ExerciseFile(exercise));

    /// <summary>How long the most recent check took, in milliseconds, and its verdict.</summary>
    public (double Milliseconds, CheckResult Result)? LastCheck { get; private set; }

    public CheckResult CheckCurrent() => Check(Current);

    public CheckResult Check(Exercise exercise)
    {
        var started = System.Diagnostics.Stopwatch.GetTimestamp();
        var result = _checker.Check(exercise);
        LastCheck = (System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds, result);

        if (result.Passed && _progress.MarkDone(exercise))
        {
            _progress.Save();
        }

        return result;
    }

    public bool Next()
    {
        if (_catalog.Exercises.Count == 0)
        {
            return false;
        }

        Index = (Index + 1) % _catalog.Exercises.Count;
        return true;
    }

    public bool Previous()
    {
        Index = (Index - 1 + _catalog.Exercises.Count) % _catalog.Exercises.Count;
        return true;
    }

    /// <summary>An absolute move, for the map's enter key. Clamped rather than thrown: a cursor can outlive a catalog.</summary>
    public bool GoTo(int index)
    {
        if (_catalog.Exercises.Count == 0)
        {
            return false;
        }

        Index = Math.Clamp(index, 0, _catalog.Exercises.Count - 1);
        return true;
    }

    public bool JumpTo(string query)
    {
        var index = _catalog.Exercises
            .Select((exercise, position) => (exercise, position))
            .Where(entry => entry.exercise.Name.Equals(query, StringComparison.OrdinalIgnoreCase))
            .Select(entry => entry.position)
            .DefaultIfEmpty(-1)
            .First();
        if (index < 0)
        {
            return false;
        }

        Index = index;
        return true;
    }

    public bool ResetCurrent() =>
        new ExerciseRestorer(_repo, Pristine.Load(_repo), _progress).Restore(Current) == RestoreOutcome.Restored;

    public string Hint() => Current.Hint.Trim();

    /// <summary>The exercise as the compiler sees it, so a diagnostic can quote the line it points at.</summary>
    public ExerciseSource Source() => ExerciseSource.Load(_repo, _repo.ExerciseFile(Current));

    public string SolutionText() => File.ReadAllText(_repo.SolutionFile(Current));

    private int FirstPending()
    {
        for (var index = 0; index < _catalog.Exercises.Count; index++)
        {
            if (!_progress.IsDone(_catalog.Exercises[index]))
            {
                return index;
            }
        }

        return 0;
    }
}
