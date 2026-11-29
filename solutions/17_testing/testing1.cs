#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

Check.Eq(Absolute(-5), 5, "the absolute value of minus five");

static int Absolute(int value) => value < 0 ? -value : value;
