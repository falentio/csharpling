#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// Unbounded recursion must be contained by the worker, not by the tool.
Console.WriteLine(Recurse(0));

Check.That(true, "unreachable");

static int Recurse(int depth) => Recurse(depth + 1) + 1;
