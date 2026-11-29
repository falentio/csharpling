#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int average = (1 + 2 + 3) / 3;

Check.Eq(average, 2, "one, two, three average to two");
