using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;

namespace Csharpling;

/// <summary>Warm in-process Roslyn over the ref pack the tool is running on.</summary>
internal sealed class Compiler
{
    private static readonly string[] ImplicitUsings =
    [
        "System",
        "System.Collections.Generic",
        "System.IO",
        "System.Linq",
        "System.Net.Http",
        "System.Threading",
        "System.Threading.Tasks",
    ];

    private readonly CSharpCompilationOptions _options = new CSharpCompilationOptions(
            OutputKind.ConsoleApplication,
            optimizationLevel: OptimizationLevel.Release,
            allowUnsafe: true)
        .WithGeneralDiagnosticOption(ReportDiagnostic.Error)
        .WithNullableContextOptions(NullableContextOptions.Enable)
        .WithConcurrentBuild(true);

    private readonly CSharpParseOptions _parseOptions = new(LanguageVersion.Latest);

    private readonly SyntaxTree _implicitUsings;

    private readonly ImmutableArray<MetadataReference> _references;

    public Compiler(SdkLayout layout, string harnessAssemblyPath)
    {
        _implicitUsings = CSharpSyntaxTree.ParseText(
            string.Join(Environment.NewLine, ImplicitUsings.Select(name => $"global using global::{name};"))
            + Environment.NewLine,
            _parseOptions);

        _references = layout.RefPackReferences
            .Select(static path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .Append(MetadataReference.CreateFromFile(harnessAssemblyPath))
            .ToImmutableArray();
    }

    public CompileOutcome Compile(ExerciseSource source)
    {
        var tree = CSharpSyntaxTree.ParseText(source.Text, _parseOptions, path: source.RelativePath);
        var compilation = CSharpCompilation.Create(
            assemblyName: "csharpling_exercise",
            syntaxTrees: [_implicitUsings, tree],
            references: _references,
            options: _options);

        using var image = new MemoryStream();
        var emitted = compilation.Emit(image);

        var diagnostics = emitted.Diagnostics
            .Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Select(ToDomain)
            .Distinct()
            .ToArray();

        if (!emitted.Success || diagnostics.Length > 0)
        {
            return new CompileOutcome.Failed(diagnostics);
        }

        return new CompileOutcome.Compiled(image.ToArray());
    }

    /// <summary>
    /// The parse path is already repo-relative, so the diagnostic's own path needs no rewriting.
    /// </summary>
    private static Diagnostic ToDomain(Microsoft.CodeAnalysis.Diagnostic diagnostic)
    {
        var span = diagnostic.Location.GetLineSpan();
        return new Diagnostic(
            diagnostic.Id,
            diagnostic.GetMessage(),
            span.Path,
            span.StartLinePosition.Line + 1,
            span.StartLinePosition.Character + 1);
    }
}

internal abstract record CompileOutcome
{
    public sealed record Failed(IReadOnlyList<Diagnostic> Diagnostics) : CompileOutcome;

    public sealed record Compiled(byte[] Image) : CompileOutcome;
}
