using System.Text.Json;

namespace Csharpling;

/// <summary>
/// The exercise file as it shipped, before the learner touched it. <c>reset</c> restores from here.
/// The solution is not this: it is what <c>solution</c> prints, and copying it over an exercise would
/// hand the learner the answer and mark it done.
/// </summary>
internal sealed class Pristine
{
    private const int SupportedVersion = 1;

    private readonly Dictionary<string, string> _sources;

    private Pristine(Dictionary<string, string> sources) => _sources = sources;

    public bool TryGet(Exercise exercise, out string source) =>
        _sources.TryGetValue(Key(exercise), out source!);

    public static Pristine Load(Repo repo)
    {
        if (!File.Exists(repo.PristinePath))
        {
            throw new PristineException(
                $"No pristine copies at {repo.ToRelative(repo.PristinePath)}. Run tools/gen_curriculum.py to rebuild them.");
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(repo.PristinePath));
            return Parse(document.RootElement);
        }
        catch (JsonException exception)
        {
            throw new PristineException($"pristine.json is not valid JSON: {exception.Message}");
        }
    }

    internal static Pristine Parse(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new PristineException("pristine.json must hold an object at the top level");
        }

        var version = root.TryGetProperty("version", out var declared) ? declared.GetInt32() : 0;
        if (version != SupportedVersion)
        {
            throw new PristineException($"pristine.json version {version} is not supported; this tool reads {SupportedVersion}");
        }

        if (!root.TryGetProperty("exercises", out var entries) || entries.ValueKind != JsonValueKind.Array)
        {
            throw new PristineException("pristine.json needs an exercises array");
        }

        var sources = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var entry in entries.EnumerateArray())
        {
            var name = entry.GetProperty("name").GetString()
                ?? throw new PristineException("a pristine entry has no name");
            var directory = entry.GetProperty("dir").GetString()
                ?? throw new PristineException($"pristine entry {name} has no dir");
            var source = entry.GetProperty("source").GetString()
                ?? throw new PristineException($"pristine entry {name} has no source");
            if (!sources.TryAdd($"{directory}/{name}", source))
            {
                throw new PristineException($"pristine.json lists {directory}/{name} twice");
            }
        }

        return new Pristine(sources);
    }

    private static string Key(Exercise exercise) => $"{exercise.Directory}/{exercise.Name}";
}

internal sealed class PristineException(string message) : Exception(message);
