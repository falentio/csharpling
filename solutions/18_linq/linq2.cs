#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int[] values = [30, 10, 200];

var sorted = values.OrderBy(value => value);

Check.Eq(string.Join(",", sorted), "10,30,200", "smallest first");
