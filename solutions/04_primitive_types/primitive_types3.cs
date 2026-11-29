#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int passed = 7;
int attempted = 2;

double rate = (double)passed / attempted;

Check.Eq(rate, 3.5, "seven out of two");
