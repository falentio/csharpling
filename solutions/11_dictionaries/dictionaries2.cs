#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var counts = new Dictionary<string, int>();
counts["a"] = 1;
counts["a"] = 2;

Check.Eq(counts["a"], 2, "the second write wins");
