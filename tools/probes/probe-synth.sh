#!/bin/bash
# The synthesis I intend to ship, measured end to end, on a quiet machine.
# Warm Roslyn + ONE Harness.csproj as a metadata reference + one worker for execution.
echo "load: $(cat /proc/loadavg)"
cd /tmp/projref/roslyn
cat > Program.cs <<'CS'
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Diagnostics;

var refPack = Directory.GetDirectories("/usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref")
    .OrderByDescending(d => d).First() + "/ref/net10.0";
var refs = Directory.GetFiles(refPack, "*.dll").Select(f => MetadataReference.CreateFromFile(f)).ToList();
refs.Add(MetadataReference.CreateFromFile("/tmp/projref/harness/bin/Debug/net10.0/Harness.dll"));

const string usings = """
global using global::System;
global using global::System.Collections.Generic;
global using global::System.IO;
global using global::System.Linq;
global using global::System.Net.Http;
global using global::System.Threading;
global using global::System.Threading.Tasks;
""";

var usingsTree = CSharpSyntaxTree.ParseText(usings, path: "obj/GlobalUsings.g.cs");
var options = new CSharpCompilationOptions(OutputKind.ConsoleApplication)
    .WithGeneralDiagnosticOption(ReportDiagnostic.Error)
    .WithNullableContextOptions(NullableContextOptions.Enable);

// the two shapes a check has to produce, through the same path
string[] cases = {
    "using Csharpling;\nint x = 5;\nCheck.That(x == 5, \"x is five\");",
    "using Csharpling;\nint x = 5\nCheck.That(x == 5, \"x is five\");",
    "using Csharpling;\nint unusedLocal = 5;\nCheck.That(true, \"never\");",
};

var times = new List<long>();
var errors = 0;
for (var round = 0; round < 20; round++) {
    foreach (var source in cases) {
        var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest), path: "exercises/01_variables/variables1.cs");
        var sw = Stopwatch.StartNew();
        var c = CSharpCompilation.Create("ex", new[] { usingsTree, tree }, refs, options);
        using var ms = new MemoryStream();
        var emit = c.Emit(ms);
        sw.Stop();
        times.Add(sw.ElapsedMicroseconds() / 1000);
        if (!emit.Success) {
            errors++;
            var first = emit.Diagnostics.First(d => d.Severity == DiagnosticSeverity.Error);
            var span = first.Location.GetLineSpan();
            if (round == 0) Console.WriteLine($"  {span.Path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}): {first.Id} {first.GetMessage()}");
        }
    }
}
times.Sort();
Console.WriteLine();
Console.WriteLine($"per-check compile: p50 {times[times.Count/2]:0.0}ms  p90 {times[(int)(times.Count*0.9)]:0.0}ms  over {times.Count} checks, {errors} rejected");

static class Ext { public static double ElapsedMicroseconds(this Stopwatch s) => s.Elapsed.TotalMicroseconds; }
CS
sed -i 's|<PropertyGroup>|<PropertyGroup><AssemblyName>r</AssemblyName>|' r.csproj
dotnet build -v q --nologo 2>&1 | tail -2
dotnet bin/Debug/net10.0/r.dll 2>&1 | head -8
