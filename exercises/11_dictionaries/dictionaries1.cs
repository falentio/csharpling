#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. The key "pear" was never added.
var stock = new Dictionary<string, int> { ["apple"] = 3, ["pear"] = 0 };

int pears = stock["pear"];

Check.Eq(pears, 0, "there are no pears in stock");
