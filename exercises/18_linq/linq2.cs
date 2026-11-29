#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The sort key is the text, not the number.
int[] values = [30, 10, 200];

var sorted = values.OrderBy(value => value.ToString());

Check.Eq(string.Join(",", sorted), "10,30,200", "smallest first");
