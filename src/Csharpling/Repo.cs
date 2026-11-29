namespace Csharpling;

/// <summary>The checkout the tool was pointed at. Every path the learner sees is relative to it.</summary>
internal sealed class Repo(string root)
{
    public string Root { get; } = Path.GetFullPath(root);

    public string Exercises { get; } = Path.Combine(Path.GetFullPath(root), "exercises");

    public string Solutions { get; } = Path.Combine(Path.GetFullPath(root), "solutions");

    public string CatalogPath { get; } = Path.Combine(Path.GetFullPath(root), "exercises", "catalog.json");

    public string ProgressPath { get; } = Path.Combine(Path.GetFullPath(root), ".csharpling", "progress.json");

    public string PristinePath { get; } = Path.Combine(Path.GetFullPath(root), "exercises", "pristine.json");

    public string ToRelative(string absolutePath) =>
        Path.GetRelativePath(Root, Path.GetFullPath(absolutePath)).Replace('\\', '/');

    public string ExerciseFile(Exercise exercise) =>
        Path.Combine(Exercises, exercise.Directory, exercise.Name + ".cs");

    public string SolutionFile(Exercise exercise) =>
        Path.Combine(Solutions, exercise.Directory, exercise.Name + ".cs");

    /// <summary>
    /// Walks up from the working directory looking for <c>exercises/catalog.json</c>, so the tool works
    /// from a nested directory the way a learner's open editor does.
    /// </summary>
    public static Repo Locate(string startDirectory, string? explicitRoot = null)
    {
        if (explicitRoot is not null)
        {
            return new Repo(explicitRoot);
        }

        var directory = new DirectoryInfo(startDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "exercises", "catalog.json")))
            {
                return new Repo(directory.FullName);
            }

            directory = directory.Parent;
        }

        return new Repo(startDirectory);
    }
}
