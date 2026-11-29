#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

static int Count<T>(IEnumerable<T> value) => value.Count();

Check.Eq(Count("abcd"), 4, "four characters");
