#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int[] scores = [1, 2, 3];

int last = scores[^1];

Check.Eq(last, 3, "the last score");
