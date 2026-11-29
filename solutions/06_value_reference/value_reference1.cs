#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int[] original = [1, 2, 3];
int[] copy = (int[])original.Clone();

copy[0] = 99;

Check.Eq(original[0], 1, "the original is untouched");
Check.Eq(copy[0], 99, "the copy took the change");
