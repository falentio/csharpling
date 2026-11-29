#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string name = "Ferris";

Console.WriteLine($"Hello, {name}!");

Check.Eq(name, "Ferris", "the name must not change");
