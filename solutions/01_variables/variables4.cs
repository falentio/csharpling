#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int total = 7;
int count = 2;

double average = (double)total / count;

Check.Eq(average, 3.5, "seven divided by two is three and a half");
