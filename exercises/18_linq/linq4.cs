#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Join over a sequence of sequences does not flatten them.
int[][] groups = [[1, 2], [3, 4]];

var flat = groups.SelectMany(group => group);

Check.Eq(string.Join(",", flat), "1,2,3,4", "everything in one row");
