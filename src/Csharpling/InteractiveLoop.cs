using System.Diagnostics;

namespace Csharpling;

/// <summary>
/// The learner's home screen. It shows the current exercise, checks it once, then sits in a polling
/// wait: a save re-checks, a key moves. A redirected stdin becomes a line reader so a piped run works.
/// </summary>
internal sealed class InteractiveLoop(Repo repo)
{
    private static readonly TimeSpan IdlePoll = TimeSpan.FromMilliseconds(500);

    public int Run()
    {
        var catalog = Catalog.Load(repo);
        var progress = Progress.Load(repo);
        var session = new Session(repo, catalog, progress, Checker.Create(repo));
        var keys = new Keys();

        Say(catalog.Welcome.Trim());
        Say("");

        CheckAndReport(session);

        while (true)
        {
            var watcher = new FileWatcher(repo.ExerciseFile(session.Current));
            watcher.TryTakeChange();

            var outcome = watcher.Wait(IdlePoll, keys.Available);
            if (outcome == WaitOutcome.FileChanged)
            {
                CheckAndReport(session);
                continue;
            }

            if (outcome != WaitOutcome.KeyAvailable)
            {
                continue;
            }

            var key = keys.Read();
            if (key is null || key == 'q')
            {
                Say("");
                Say($"stopped at {session.PathOf(session.Current)}. {session.DoneCount}/{session.Exercises.Count} done.");
                return 0;
            }

            switch (key)
            {
                case 'n':
                    // Leaving requires the exercise to be passing; otherwise n is how a learner skips
                    // past the work the curriculum is asking for.
                    if (session.IsDone(session.Current))
                    {
                        session.Next();
                        ShowCurrent(session, keys);
                    }
                    else
                    {
                        Say("this one is not passing yet — press l to see the list, or s for the solution path");
                    }

                    break;

                case 'p':
                    session.Previous();
                    ShowCurrent(session, keys);
                    break;

                case 'h':
                    Say("");
                    Say(session.Hint());
                    Say("");
                    break;

                case 's':
                    Say("");
                    Say(session.SolutionText().TrimEnd());
                    Say("");
                    break;

                case 'l':
                    ListExercises(session);
                    break;

                case 'r':
                    Say(session.ResetCurrent()
                        ? $"reset {session.PathOf(session.Current)} back to its broken form"
                        : "no pristine copy of this exercise to restore from");
                    CheckAndReport(session);
                    break;

                case ':':
                    var target = keys.IsRedirected ? Console.ReadLine() : ReadLineWithEcho(keys);
                    if (target is not null && session.JumpTo(target.Trim()))
                    {
                        ShowCurrent(session, keys);
                    }
                    else
                    {
                        Say($"no exercise named '{target}'");
                    }

                    break;

                default:
                    Say("[n]ext  [p]rev  [l]ist  [h]int  [s]olution  [r]eset  [q]uit");
                    break;
            }
        }
    }

    private static void ShowCurrent(Session session, Keys keys)
    {
        Say("");
        Say($"── {session.PathOf(session.Current)}  ({session.Index + 1}/{session.Exercises.Count})");
        Say(session.Hint());
        Say("");
        CheckAndReport(session);
    }

    private static void CheckAndReport(Session session)
    {
        var result = session.CheckCurrent();
        var elapsed = session.LastCheck?.Milliseconds ?? 0;
        switch (result)
        {
            case CheckResult.Pass:
                Say($"pass  {session.PathOf(session.Current)}  ({elapsed:F0} ms)  press n for the next one");
                var nextIndex = session.Index + 1;
                if (nextIndex < session.Exercises.Count)
                {
                    Say($"next: {session.PathOf(session.Exercises[nextIndex])}");
                }
                else
                {
                    Say("that was the last exercise");
                }

                break;

            case CheckResult.CompileError error:
                Say($"fail  {session.PathOf(session.Current)}  (compile error, {elapsed:F0} ms)");
                foreach (var diagnostic in error.Diagnostics.Take(6))
                {
                    Say($"  {diagnostic.Path}({diagnostic.Line},{diagnostic.Column}): {diagnostic.Id} {diagnostic.Message}");
                }

                if (error.Diagnostics.Count > 6)
                {
                    Say($"  … and {error.Diagnostics.Count - 6} more");
                }

                break;

            case CheckResult.RuntimeFailure failure:
                Say($"fail  {session.PathOf(session.Current)}  ({failure.Kind.ToString().ToLowerInvariant()}, {elapsed:F0} ms)");
                foreach (var line in failure.Detail.TrimEnd().Split('\n', 8))
                {
                    Say($"  {line}");
                }

                break;
        }
    }

    private static void ListExercises(Session session)
    {
        Say("");
        for (var index = 0; index < session.Exercises.Count; index++)
        {
            var exercise = session.Exercises[index];
            var marker = index == session.Index ? ">" : " ";
            var done = session.IsDone(exercise) ? "done" : "    ";
            Say($"{marker} {done}  {session.PathOf(exercise)}");
        }

        Say("");
    }

    /// <summary>
    /// A typed target after <c>:</c> from a real terminal. Only the small subset the jump prompt needs,
    /// so the loop does not depend on the terminal being in line mode.
    /// </summary>
    private static string ReadLineWithEcho(Keys keys)
    {
        var buffer = new System.Text.StringBuilder();
        while (true)
        {
            var character = keys.Read();
            if (character is null or '\n')
            {
                return buffer.ToString();
            }

            if (character == '\u007f' || character == '\b')
            {
                if (buffer.Length > 0)
                {
                    buffer.Length--;
                }

                continue;
            }

            buffer.Append(character);
        }
    }

    private static void Say(string text) => Console.WriteLine(text);
}
