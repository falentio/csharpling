#!/bin/bash
# THE synthesis claim: harness as ProjectReference means ONE CheckFailedException type,
# so the worker catches it by type. No full-name matching, no duplicate types.
cd /tmp && rm -rf typecatch && mkdir -p typecatch/harness typecatch/tool && cd typecatch
cat > harness/Harness.csproj <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable><ImplicitUsings>enable</ImplicitUsings><AssemblyName>Csharpling.Harness</AssemblyName></PropertyGroup>
</Project>
EOF
cat > harness/Check.cs <<'EOF'
namespace Csharpling;
public static class Check {
    public static void That(bool ok, string what) {
        if (!ok) throw new CheckFailedException(what);
    }
}
public sealed class CheckFailedException(string message) : System.Exception(message);
EOF
cat > tool/tool.csproj <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable><ImplicitUsings>enable</ImplicitUsings><AssemblyName>tool</AssemblyName></PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../harness/Harness.csproj" />
    <Reference Include="Microsoft.CodeAnalysis"><HintPath>/usr/lib/dotnet/sdk/10.0.115/Roslyn/bincore/Microsoft.CodeAnalysis.dll</HintPath></Reference>
    <Reference Include="Microsoft.CodeAnalysis.CSharp"><HintPath>/usr/lib/dotnet/sdk/10.0.115/Roslyn/bincore/Microsoft.CodeAnalysis.CSharp.dll</HintPath></Reference>
  </ItemGroup>
</Project>
EOF
cat > tool/Program.cs <<'CS'
using Csharpling;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Reflection;
using System.Runtime.Loader;

var refPack = Directory.GetDirectories("/usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref").OrderByDescending(d => d).First() + "/ref/net10.0";
var refs = Directory.GetFiles(refPack, "*.dll").Select(f => MetadataReference.CreateFromFile(f)).ToList();

// the harness assembly produced by its own csproj, the same one this process loaded
var harnessDll = Path.Combine(AppContext.BaseDirectory, "Csharpling.Harness.dll");
Console.WriteLine($"harness dll   {harnessDll}  exists={File.Exists(harnessDll)}");
refs.Add(MetadataReference.CreateFromFile(harnessDll));

const string usings = """
global using global::System;
global using global::System.Collections.Generic;
global using global::System.IO;
global using global::System.Linq;
global using global::System.Threading;
global using global::System.Threading.Tasks;
""";

const string learner = """
using Csharpling;
Check.That(1 + 1 == 3, "one plus one is three");
""";

var trees = new[] {
    CSharpSyntaxTree.ParseText(usings, path: "obj/GlobalUsings.g.cs"),
    CSharpSyntaxTree.ParseText(learner, new CSharpParseOptions(LanguageVersion.Latest), path: "exercises/x.cs"),
};
var opts = new CSharpCompilationOptions(OutputKind.ConsoleApplication)
    .WithGeneralDiagnosticOption(ReportDiagnostic.Error)
    .WithNullableContextOptions(NullableContextOptions.Enable);

using var ms = new MemoryStream();
var emit = CSharpCompilation.Create("ex", trees, refs, opts).Emit(ms);
Console.WriteLine($"emit ok       {emit.Success}");

var alc = new AssemblyLoadContext("exercise", isCollectible: true);
alc.Resolving += (ctx, name) => {
    var beside = Path.Combine(AppContext.BaseDirectory, name.Name + ".dll");
    if (File.Exists(beside)) return ctx.LoadFromAssemblyPath(beside);
    var harnessBeside = Path.Combine(AppContext.BaseDirectory, "Csharpling.Harness.dll");
    return name.Name == "Csharpling.Harness" ? ctx.LoadFromAssemblyPath(harnessBeside) : null;
};
ms.Position = 0;
var asm = alc.LoadFromStream(ms);
var entry = asm.EntryPoint!;

try {
    entry.Invoke(null, new object?[] { Array.Empty<string>() });
    Console.WriteLine("RESULT        no exception (unexpected)");
}
catch (TargetInvocationException tie) when (tie.InnerException is Csharpling.CheckFailedException cfe) {
    Console.WriteLine($"RESULT        caught BY TYPE: {cfe.GetType().FullName}");
    Console.WriteLine($"              message: {cfe.Message}");
    Console.WriteLine($"              same type as the worker's: {cfe.GetType() == typeof(CheckFailedException)}");
}
catch (TargetInvocationException tie) {
    Console.WriteLine($"RESULT        caught by base: {tie.InnerException?.GetType().FullName}");
}
alc.Unload();
CS
cd tool && dotnet build -v q --nologo 2>&1 | tail -3
echo "== run:"
dotnet bin/Debug/net10.0/tool.dll 2>&1 | head -10
echo "== harness dll beside the tool:"
ls bin/Debug/net10.0/Csharpling.Harness.dll 2>/dev/null && echo "  yes, one copy"
