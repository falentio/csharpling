#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Both names point at the same array.
int[] original = [1, 2, 3];
int[] copy = (int[])original.Clone();

copy[0] = 99;

Check.Eq(original[0], 1, "the original is untouched");
