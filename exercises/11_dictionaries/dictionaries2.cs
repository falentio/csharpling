#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. The key is already present.
var counts = new Dictionary<string, int>();
counts.Add("a", 1);
counts.Add("a", 2);

Check.Eq(counts["a"], 2, "the second write wins");
