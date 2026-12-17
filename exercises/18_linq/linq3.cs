#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. There is no first element.
int[] values = [];

int first = values.FirstOrDefault();

Check.Eq(first, 0, "an empty list has no first value");
