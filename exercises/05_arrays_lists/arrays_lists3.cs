#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. The upper bound is one too far.
int[] values = [10, 20, 30];
int total = 0;

for (int index = 0; index <= values.Length; index++)
{
    total += values[index];
}

Check.Eq(total, 60, "the values add up to sixty");
