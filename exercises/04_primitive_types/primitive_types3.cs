#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Both operands are whole numbers, so the division is whole too.
double passed = 7;
double attempted = 2;

double rate = passed / attempted;

Check.Eq(rate, 3.5, "seven out of two");
