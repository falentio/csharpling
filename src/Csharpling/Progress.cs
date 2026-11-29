using System.Text.Json;

namespace Csharpling;

/// <summary>
/// Which exercises are done, at <c>.csharpling/progress.json</c>. Writes go to a temp file and move
/// over the target, so a crash mid-write leaves the previous state intact.
/// </summary>
internal sealed class Progress
{
    private readonly string _path;
    private readonly SortedSet<string> _done;

    private Progress(string path, SortedSet<string> done)
    {
        _path = path;
        _done = done;
    }

    public IReadOnlyCollection<string> Done => _done;

    public bool IsDone(Exercise exercise) => _done.Contains(exercise.Name);

    public bool MarkDone(Exercise exercise) => _done.Add(exercise.Name);

    public bool Reset(Exercise exercise) => _done.Remove(exercise.Name);

    public bool ResetAll()
    {
        var any = _done.Count > 0;
        _done.Clear();
        return any;
    }

    public static Progress Load(Repo repo)
    {
        if (!File.Exists(repo.ProgressPath))
        {
            return new Progress(repo.ProgressPath, new SortedSet<string>(StringComparer.Ordinal));
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(repo.ProgressPath));
            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                throw new ProgressException("progress.json must hold an array of exercise names");
            }

            var names = document.RootElement
                .EnumerateArray()
                .Select(element => element.GetString())
                .Where(static name => !string.IsNullOrWhiteSpace(name))
                .Select(static name => name!)
                .ToArray();
            return new Progress(repo.ProgressPath, new SortedSet<string>(names, StringComparer.Ordinal));
        }
        catch (JsonException exception)
        {
            throw new ProgressException($"progress.json is not valid JSON: {exception.Message}");
        }
    }

    public void Save()
    {
        var directory = Path.GetDirectoryName(_path)
            ?? throw new ProgressException($"progress path has no directory: {_path}");
        Directory.CreateDirectory(directory);

        var temporary = _path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(_done.ToArray(), JsonSerializerOptions.Web));
        File.Move(temporary, _path, overwrite: true);
    }
}

internal sealed class ProgressException(string message) : Exception(message);
