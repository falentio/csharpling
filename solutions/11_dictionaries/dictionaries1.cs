#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var stock = new Dictionary<string, int> { ["apple"] = 3 };

int pears = stock.GetValueOrDefault("pear");

Check.Eq(pears, 0, "there are no pears in stock");
