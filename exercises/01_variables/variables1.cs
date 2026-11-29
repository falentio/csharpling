#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: the check wants 10. Work out what the code below actually does.
int x = 5;
x = x + 1;
x = x + 1;

Check.Eq(x, 10, "x should be 10");
