#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var lookup = new Dictionary<string, string> { ["a"] = "alpha" };
string? found = lookup.GetValueOrDefault("missing");
int length = found?.Length ?? 0;

Check.Eq(length, 0, "nothing found, nothing to measure");
