#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. T has no Length to read.
static int Count<T>(IEnumerable<T> value) => value.Count();

Check.Eq(Count("abcd"), 4, "four characters");
