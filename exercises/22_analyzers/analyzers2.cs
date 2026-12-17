#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The compiler cannot prove the lookup succeeded.
var lookup = new Dictionary<string, string> { ["a"] = "alpha" };
string? found = lookup.GetValueOrDefault("missing");
int len = found?.Length ?? 0;

Check.Eq(len, 0, "nothing found, nothing to measure");
