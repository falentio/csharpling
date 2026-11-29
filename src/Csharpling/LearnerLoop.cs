namespace Csharpling;

/// <summary>
/// Where the learner's fingers go. One record per event, so the loop body is a dispatch and not a
/// switch buried inside terminal handling.
/// </summary>
internal abstract record Intent
{
    public sealed record Pressed(Press Press) : Intent;

    public sealed record Saved : Intent
    {
        public static readonly Saved Instance = new();
    }

    public sealed record Ticked : Intent
    {
        public static readonly Ticked Instance = new();
    }

    public sealed record End : Intent
    {
        public static readonly End Instance = new();
    }
}

/// <summary>
/// The learner's home screen: the exercise, its verdict, and what to do next, redrawn in place.
///
/// A save is a first-class event equal to a keypress. That is the whole product: the learner edits in
/// another window, saves, and the block below re-checks without them touching the terminal. A dashboard
/// over a loop that does not watch the file would be the wrong thing to build first.
/// </summary>
internal sealed class LearnerLoop : IDisposable
{
    private static readonly TimeSpan IdlePoll = TimeSpan.FromMilliseconds(150);

    private readonly Repo _repo;
    private readonly Session _session;
    private readonly Terminal _terminal;
    private readonly Keys _keys;
    private readonly Surface _surface;

    private FileWatcher? _watcher;
    private Overlay _overlay = new Overlay.Welcome();
    private string _note = string.Empty;
    private Verdict _verdict = new Verdict.NotRun();
    private IReadOnlyList<string> _source = [];
    private IReadOnlyList<string> _solution = [];
    private bool _quit;

    public LearnerLoop(Repo repo)
    {
        _repo = repo;
        _session = new Session(repo, Catalog.Load(repo), Progress.Load(repo), Checker.Create(repo));
        _terminal = Terminal.Open();
        _keys = new Keys();
        _surface = new Surface(_terminal);
        _terminal.BeforeRestore = _surface.Wipe;
    }

    public int Run()
    {
        _terminal.ReceiveInterrupts();
        Watch();
        Check();
        Paint();

        while (!_quit)
        {
            var intent = Next();
            if (intent is Intent.Ticked)
            {
                // A resized terminal holds a frame laid out for the old viewport, and no signal tells us:
                // the ioctl is the only source. Repainting from scratch is cheap and idempotent.
                if (_surface.Resized())
                {
                    Paint();
                }

                continue;
            }

            switch (intent)
            {
                case Intent.End:
                    _quit = true;
                    break;
                case Intent.Saved:
                    _overlay = Overlay.None;
                    Check();
                    Paint();
                    break;
                case Intent.Pressed pressed:
                    Handle(pressed.Press);
                    if (!_quit)
                    {
                        Paint();
                    }

                    break;
                default:
                    break;
            }
        }

        _surface.Close(_session);
        return 0;
    }

    /// <summary>
    /// Watches the file on disk and the keyboard in one wait, so a save and a keypress cannot starve
    /// each other. Re-created on every move, because the path changes with the exercise.
    /// </summary>
    private void Watch()
    {
        _watcher = new FileWatcher(_repo.ExerciseFile(_session.Current));
        _watcher.TryTakeChange();
    }

    private Intent Next()
    {
        if (_watcher is null)
        {
            return Intent.Ticked.Instance;
        }

        _terminal.ReceiveInterrupts();

        return _watcher.Wait(IdlePoll, _keys.Available) switch
        {
            WaitOutcome.FileChanged => Intent.Saved.Instance,
            WaitOutcome.KeyAvailable => _keys.Read() is { } press
                ? new Intent.Pressed(press)
                : Intent.End.Instance,
            _ => Intent.Ticked.Instance,
        };
    }

    private void Handle(Press press)
    {
        // The welcome is a greeting, not a gate: a key that means something still means it, so a
        // script's first "q" quits instead of being spent dismissing a notice it never read.
        if (_overlay is Overlay.Welcome)
        {
            _overlay = Overlay.None;
            if (press.Character is not ('n' or 'p' or 'l' or 'h' or 's' or 'r' or ':' or 'q'))
            {
                return;
            }
        }

        switch (_overlay)
        {
            case Overlay.Jump jump:
                Jump(press, jump);
                return;
            case Overlay.Map map:
                MapKey(press, map);
                return;
        }

        if (press.Is(SpecialKey.Escape))
        {
            _overlay = Overlay.None;
            return;
        }

        if (!press.Is(SpecialKey.None))
        {
            return;
        }

        switch (press.Character)
        {
            case 'q' or '\u0003':
                _quit = true;
                break;

            case 'n':
                // Leaving requires a pass. Otherwise n is how a learner skips past the work the
                // curriculum asks for, and the map would show progress they did not earn.
                if (_verdict.Passing)
                {
                    Move(_session.Next());
                    if (_session.DoneCount == _session.Exercises.Count)
                    {
                        _overlay = new Overlay.Final();
                    }
                }
                else
                {
                    _note = "this one is not passing yet, so n stays here. h shows the hint, s the solution.";
                }

                break;

            case 'p':
                Move(_session.Previous());
                break;

            case 'h':
                _overlay = _overlay is Overlay.Hint ? Overlay.None : Overlay.HintOpen;
                _note = string.Empty;
                break;

            case 's':
                _overlay = _overlay is Overlay.Solution ? Overlay.None : Overlay.SolutionOpen;
                _note = string.Empty;
                if (_overlay is Overlay.Solution)
                {
                    _solution = Split(File.Exists(_repo.SolutionFile(_session.Current))
                        ? File.ReadAllText(_repo.SolutionFile(_session.Current))
                        : "no solution file for this exercise");
                }

                break;

            case 'r':
                _note = _session.ResetCurrent()
                    ? $"reset {_session.PathOf(_session.Current)} to its broken form"
                    : "no pristine copy of this exercise to restore from";
                _overlay = Overlay.None;
                Check();
                break;

            case 'l':
                _overlay = new Overlay.Map(Cursor.Follow);
                break;

            case ':':
                // A pipe answers the prompt with a line. A terminal types into the overlay one key at
                // a time, because the loop is redrawn in place and there is no line editor to borrow.
                _overlay = new Overlay.Jump(string.Empty);
                _note = string.Empty;
                if (_keys.ReadLine() is { } target)
                {
                    Select(target);
                }

                break;

            default:
                break;
        }
    }

    /// <summary>
    /// The map owns the keyboard while it is open: j/k and the arrows move the pin, enter switches the
    /// exercise, esc returns to the block. Anything else is ignored, because the map is not a second home.
    /// </summary>
    private void MapKey(Press press, Overlay.Map map)
    {
        var last = Math.Max(0, _session.Exercises.Count - 1);
        var row = map.Cursor.RowFor(_session.Index, _session.Exercises.Count);
        var target = press.Special switch
        {
            SpecialKey.Down => (int?)Math.Min(row + 1, last),
            SpecialKey.Up => Math.Max(row - 1, 0),
            SpecialKey.PageDown => Math.Min(row + 10, last),
            SpecialKey.PageUp => Math.Max(row - 10, 0),
            _ => null,
        };

        if (press.Is(SpecialKey.Escape))
        {
            _overlay = Overlay.None;
            return;
        }

        if (press.Is(SpecialKey.Enter))
        {
            Move(_session.GoTo(row));
            return;
        }

        if (target is { } pinned)
        {
            _overlay = new Overlay.Map(new Cursor.Pinned(pinned));
            return;
        }

        if (press.Is('j'))
        {
            _overlay = new Overlay.Map(new Cursor.Pinned(Math.Min(row + 1, last)));
        }
        else if (press.Is('k'))
        {
            _overlay = new Overlay.Map(new Cursor.Pinned(Math.Max(row - 1, 0)));
        }
        else if (press.Is('q'))
        {
            _quit = true;
        }
    }

    private void Jump(Press press, Overlay.Jump jump)
    {
        switch (press.Special)
        {
            case SpecialKey.Escape:
                _overlay = Overlay.None;
                return;
            case SpecialKey.Enter:
                Select(jump.Buffer);
                return;
            case SpecialKey.Backspace:
                _overlay = new Overlay.Jump(jump.Buffer.Length == 0 ? string.Empty : jump.Buffer[..^1]);
                return;
            case SpecialKey.None:
                _overlay = new Overlay.Jump(jump.Buffer + press.Character);
                return;
            default:
                return;
        }
    }

    /// <summary>Accepts what a learner would type: a bare name, <c>dir/name</c>, or either with <c>.cs</c>.</summary>
    private void Select(string query)
    {
        var trimmed = query.Trim();
        if (_session.JumpTo(trimmed) || _session.JumpTo(trimmed.Replace(".cs", string.Empty, StringComparison.Ordinal)))
        {
            Move(true);
            return;
        }

        var partial = _session.Exercises
            .Select((exercise, index) => (exercise, index))
            .FirstOrDefault(entry => $"{entry.exercise.Directory}/{entry.exercise.Name}"
                .Contains(trimmed, StringComparison.OrdinalIgnoreCase));
        if (trimmed.Length >= 2 && partial.exercise is not null)
        {
            Move(_session.GoTo(partial.index));
            return;
        }

        _note = $"no exercise named '{trimmed}'. esc cancels.";
    }

    private void Move(bool moved)
    {
        _overlay = Overlay.None;
        _note = string.Empty;
        if (moved)
        {
            Watch();
            Check();
        }
    }

    /// <summary>
    /// Runs one check and keeps what the next paint needs. The source is re-read here rather than per
    /// paint so a diagnostic's caret points at the file the compiler actually saw.
    /// </summary>
    private void Check()
    {
        var result = _session.CheckCurrent();
        var milliseconds = _session.LastCheck?.Milliseconds ?? 0;
        _verdict = result switch
        {
            CheckResult.Pass => new Verdict.Passed(milliseconds),
            CheckResult.CompileError error => new Verdict.CompileFailed(error.Diagnostics, milliseconds),
            CheckResult.RuntimeFailure failure => new Verdict.RuntimeFailed(
                failure.Kind, Split(failure.Detail), milliseconds),
            _ => new Verdict.NotRun(),
        };

        _source = _verdict is Verdict.CompileFailed && _session.LastCheck is { } &&
            File.Exists(_repo.ExerciseFile(_session.Current))
                ? Split(File.ReadAllText(_repo.ExerciseFile(_session.Current)))
                : [];
        _solution = [];
    }

    private void Paint()
    {
        var next = _session.Index + 1 < _session.Exercises.Count
            ? _session.PathOf(_session.Exercises[_session.Index + 1])
            : null;

        var snapshot = new Snapshot(
            _session.PathOf(_session.Current),
            _session.Index,
            _session.Exercises.Count,
            _session.DoneCount,
            _verdict,
            _session.Hint(),
            next,
            _note);

        var map = Map();
        var frame = new Frame(
            snapshot,
            _overlay,
            _source,
            _solution,
            [.. _session.Welcome.Split('\n')],
            [.. _session.Final.Split('\n')])
        {
            Rail = map,
            RailCursor = _session.Index,
        };
        _surface.Draw(frame, map);
    }

    private IReadOnlyList<MapRow> Map() =>
        [.. _session.Exercises.Select((exercise, index) => new MapRow(
            _session.PathOf(exercise),
            _session.IsDone(exercise),
            index == _session.Index))];

    private static IReadOnlyList<string> Split(string text) =>
        [.. text.Replace("\r\n", "\n").Split('\n').Select(line => line.TrimEnd())];

    public void Dispose() => _terminal.Dispose();
}
