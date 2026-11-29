#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int x = 5;
x = x + 1;
x = x + 1;
x = x + 3;

Check.Eq(x, 10, "x should be 10");
