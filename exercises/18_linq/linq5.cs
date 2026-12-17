#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The query has not run yet when the list is changed.
var source = new List<int> { 1, 2, 3 };

var evens = source.Where(value => value % 2 == 0).ToList();

source.Add(4);

Check.Eq(string.Join(",", evens), "2", "only two was even when the query was written");
