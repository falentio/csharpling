#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int[][] groups = [[1, 2], [3, 4]];

var flat = groups.SelectMany(group => group);

Check.Eq(string.Join(",", flat), "1,2,3,4", "everything in one row");
