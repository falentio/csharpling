#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and runs, but the average comes out wrong. The types decide the division.
double total = 7;
double count = 2;

double average = total / count;

Check.Eq(average, 3.5, "seven divided by two is three and a half");
