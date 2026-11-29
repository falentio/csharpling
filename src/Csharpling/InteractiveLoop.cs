namespace Csharpling;

/// <summary>The learner's home screen. Filled in by the loop step.</summary>
internal sealed class InteractiveLoop(Repo repo)
{
    public int Run()
    {
        var catalog = Catalog.Load(repo);
        Console.WriteLine(catalog.Welcome.Trim());
        Console.WriteLine();
        Console.WriteLine($"{catalog.Exercises.Count} exercises in {repo.ToRelative(repo.Exercises)}");
        return 0;
    }
}
