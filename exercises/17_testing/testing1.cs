#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The assertion does not match what the method returns.
Check.Eq(Absolute(-5), -5, "the absolute value of minus five");

static int Absolute(int value) => value;
