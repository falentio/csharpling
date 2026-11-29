#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

long big = 5;
int small = (int)big;

Check.That(small > 0, "the value survived");
