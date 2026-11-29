using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp;

namespace Csharpling;

/// <summary>Where the tool finds its own compiler: the dotnet root, the ref pack, and the Roslyn it loaded.</summary>
internal sealed partial record SdkLayout(
    string DotnetRoot,
    string RefPackDirectory,
    Version RefPackVersion,
    string RoslynAssembly,
    Version RoslynVersion)
{
    public IReadOnlyList<string> RefPackReferences { get; } = Directory
        .EnumerateFiles(RefPackDirectory, "*.dll")
        .Order(StringComparer.Ordinal)
        .ToArray();

    public static SdkLayout Discover()
    {
        var root = FindDotnetRoot(RuntimeEnvironment.GetRuntimeDirectory());
        var refPack = SelectRefPack(root);
        var roslyn = typeof(CSharpCompilation).Assembly;
        return new SdkLayout(
            root,
            refPack.Directory,
            refPack.Version,
            roslyn.Location,
            ResolveVersion(roslyn));
    }

    private static string FindDotnetRoot(string runtimeDirectory)
    {
        var directory = new DirectoryInfo(runtimeDirectory);
        while (directory is not null)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, "packs"))
                && Directory.Exists(Path.Combine(directory.FullName, "sdk")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new SdkLayoutException(
            $"No dotnet root above {runtimeDirectory}: expected an ancestor holding both packs/ and sdk/.");
    }

    /// <summary>
    /// The highest ref pack not exceeding the runtime in use. A pack newer than the runtime would let an
    /// exercise compile against an API the worker cannot load.
    /// </summary>
    private static (string Directory, Version Version) SelectRefPack(string dotnetRoot)
    {
        var refRoot = Path.Combine(dotnetRoot, "packs", "Microsoft.NETCore.App.Ref");
        if (!Directory.Exists(refRoot))
        {
            throw new SdkLayoutException($"Missing ref pack root: {refRoot}");
        }

        var running = Environment.Version;
        var candidates = Directory
            .EnumerateDirectories(refRoot)
            .Select(path => (Path: path, Version: ParseVersion(Path.GetFileName(path))))
            .Where(candidate => candidate.Version is not null && candidate.Version <= running)
            .OrderByDescending(candidate => candidate.Version)
            .ToArray();

        if (candidates.Length == 0)
        {
            throw new SdkLayoutException(
                $"No Microsoft.NETCore.App.Ref under {refRoot} at or below runtime {running}.");
        }

        var chosen = candidates[0];
        var version = chosen.Version!;
        var refDirectory = Path.Combine(chosen.Path, "ref", $"net{version.Major}.0");
        if (!Directory.Exists(refDirectory))
        {
            throw new SdkLayoutException($"Ref pack {chosen.Path} has no {refDirectory}.");
        }

        return (refDirectory, version);
    }

    private static Version ResolveVersion(Assembly assembly) =>
        ParseVersion(assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "")
        ?? assembly.GetName().Version
        ?? new Version(0, 0);

    internal static Version? ParseVersion(string text)
    {
        var match = VersionPrefix().Match(text);
        return match.Success && Version.TryParse(match.Value.TrimEnd('.'), out var version) ? version : null;
    }

    [GeneratedRegex(@"^\d+(?:\.\d+)*")]
    private static partial Regex VersionPrefix();
}

internal sealed class SdkLayoutException(string message) : Exception(message);
