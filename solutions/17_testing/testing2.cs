#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

Check.That(IsAdult(18), "eighteen is an adult");
Check.That(!IsAdult(17), "seventeen is not");

static bool IsAdult(int age) => age >= 18;
