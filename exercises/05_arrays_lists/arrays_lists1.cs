#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. Count the elements before you read the last one.
int[] scores = [1, 2, 3];

int last = scores[3];

Check.Eq(last, 3, "the last score");
