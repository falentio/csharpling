#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string name = "Ferris";

// TODO: the greeting does not compile. The name inside the braces is misspelled.
Console.WriteLine($"Hello, {nmae}!");

Check.Eq(name, "Ferris", "the name must not change");
