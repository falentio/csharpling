#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The conversion is narrowing, so it needs a cast.
long big = 5_000_000_000;
int small = (int)big;

Check.That(small > 0, "the value survived");
