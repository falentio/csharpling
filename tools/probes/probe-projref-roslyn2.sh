#!/bin/bash
cd /tmp/projref/roslyn
cat > Program.cs <<'CS'
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;

var refPack = Directory.GetDirectories("/usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref")
    .OrderByDescending(d => d).First() + "/ref/net10.0";
var refs = Directory.GetFiles(refPack, "*.dll").Select(f => MetadataReference.CreateFromFile(f)).ToList();
refs.Add(MetadataReference.CreateFromFile("/tmp/projref/harness/bin/Debug/net10.0/Harness.dll"));

// exactly what <ImplicitUsings>enable</ImplicitUsings> injects
const string usings = """
global using global::System;
global using global::System.Collections.Generic;
global using global::System.IO;
global using global::System.Linq;
global using global::System.Net.Http;
global using global::System.Threading;
global using global::System.Threading.Tasks;
""";

const string learner = """
using Csharpling;
int x = 5;
Check.That(x == 5, "x is five");
Console.WriteLine("in-process with a project-referenced harness");
""";

var trees = new[] {
    CSharpSyntaxTree.ParseText(usings, path: "obj/GlobalUsings.g.cs"),
    CSharpSyntaxTree.ParseText(learner, new CSharpParseOptions(LanguageVersion.Latest), path: "exercises/01_intro/variables1.cs"),
};

var options = new CSharpCompilationOptions(OutputKind.ConsoleApplication)
    .WithGeneralDiagnosticOption(ReportDiagnostic.Error)
    .WithNullableContextOptions(NullableContextOptions.Enable);

for (var i = 0; i < 4; i++) {
    var sw = System.Diagnostics.Stopwatch.StartNew();
    var c = CSharpCompilation.Create("ex", trees, refs, options);
    using var ms = new MemoryStream();
    var emit = c.Emit(ms);
    sw.Stop();
    Console.WriteLine($"emit ok={emit.Success} in {sw.ElapsedMilliseconds}ms");
    if (!emit.Success) {
        foreach (var d in emit.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Take(3))
            Console.WriteLine($"  {d.Location.GetLineSpan().Path}: {d.Id} {d.GetMessage()}");
        return;
    }
    File.WriteAllBytes("/tmp/projref/roslyn/out.dll", ms.ToArray());
}
File.WriteAllText("/tmp/projref/roslyn/out.runtimeconfig.json",
    """{"runtimeOptions":{"tfm":"net10.0","framework":{"name":"Microsoft.NETCore.App","version":"10.0.0"}}}""");
CS
dotnet build -v q --nologo 2>&1 | tail -2
dotnet bin/Debug/net10.0/r.dll 2>&1 | head -6
echo "== execute the emitted dll:"
cp /tmp/projref/harness/bin/Debug/net10.0/Harness.dll /tmp/projref/roslyn/
dotnet /tmp/projref/roslyn/out.dll 2>&1 | head -3
