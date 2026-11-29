using System.Text.Json;

namespace Csharpling;

/// <summary>The parsed manifest. Nothing past <see cref="Catalog.Load"/> sees a JsonElement.</summary>
internal sealed record Catalog(
    int Version,
    string Welcome,
    string Final,
    IReadOnlyList<Exercise> Exercises)
{
    private const int SupportedVersion = 1;

    public static Catalog Load(Repo repo)
    {
        if (!File.Exists(repo.CatalogPath))
        {
            throw new CatalogException($"No catalog at {repo.ToRelative(repo.CatalogPath)}");
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(repo.CatalogPath));
            return Parse(document.RootElement);
        }
        catch (JsonException exception)
        {
            throw new CatalogException($"catalog.json is not valid JSON: {exception.Message}");
        }
    }

    internal static Catalog Parse(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new CatalogException("catalog.json must hold an object at the top level");
        }

        var version = Required(root, "version").GetInt32();
        if (version != SupportedVersion)
        {
            throw new CatalogException($"catalog version {version} is not supported; this tool reads {SupportedVersion}");
        }

        var welcome = Required(root, "welcome").GetString() ?? "";
        var final = Required(root, "final").GetString() ?? "";
        if (Required(root, "exercises") is not { ValueKind: JsonValueKind.Array } entries)
        {
            throw new CatalogException("catalog.exercises must be an array");
        }

        var exercises = entries.EnumerateArray().Select(ParseExercise).ToArray();
        var duplicate = exercises
            .GroupBy(exercise => exercise.Name, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            throw new CatalogException($"catalog lists {duplicate.Key} {duplicate.Count()} times");
        }

        return new Catalog(version, welcome, final, exercises);
    }

    private static Exercise ParseExercise(JsonElement entry)
    {
        if (entry.ValueKind != JsonValueKind.Object)
        {
            throw new CatalogException("every catalog exercise must be an object");
        }

        var name = Required(entry, "name").GetString();
        var directory = Required(entry, "dir").GetString();
        var hint = Required(entry, "hint").GetString() ?? "";
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(directory))
        {
            throw new CatalogException("every catalog exercise needs a name and a dir");
        }

        if (name.Contains('/') || name.Contains('\\') || directory.Contains('/') || directory.Contains('\\'))
        {
            throw new CatalogException($"catalog entry {name} must be a bare file name inside a bare directory");
        }

        return new Exercise(name, directory, hint);
    }

    private static JsonElement Required(JsonElement owner, string property)
    {
        if (!owner.TryGetProperty(property, out var value))
        {
            throw new CatalogException($"catalog entry is missing \"{property}\"");
        }

        return value;
    }
}

internal sealed class CatalogException(string message) : Exception(message);
