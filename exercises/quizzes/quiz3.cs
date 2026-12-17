#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The parentheses do not group what the comment claims.
int average = (1 + 2 + 3) / (2 + 1);

Check.Eq(average, 2, "one, two, three average to two");
