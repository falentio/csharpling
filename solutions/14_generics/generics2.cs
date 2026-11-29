#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

static T First<T>(T first, T second) => first;

Check.Eq(First(1, 1), 1, "the first of the two");
Check.Eq(First("one", "one"), "one", "the first of the two");
