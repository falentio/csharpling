#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The assertion compares against a number the method never returns.
Check.Eq(Average([1, 2]), 2, "one and two average to one and a half, rounded up");

static int Average(int[] values) => (int)values.Average();
