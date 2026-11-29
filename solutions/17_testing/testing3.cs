#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

Check.Eq(Average([1, 2]), 1, "one and two average to one and a half, which truncates to one");

static int Average(int[] values) => (int)values.Average();
