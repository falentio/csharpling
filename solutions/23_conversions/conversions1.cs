#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

double measurement = 3.99;
int whole = (int)measurement;

Check.Eq(whole, 3, "the cast drops the fraction");
