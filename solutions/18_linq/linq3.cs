#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int[] values = [];

int first = values.FirstOrDefault();

Check.Eq(first, 0, "an empty list has no first value");
