#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

const int secondsInAMinute = 60;
int minutes = int.Parse("5");
int total = secondsInAMinute * minutes;

Check.Eq(total, 300, "five minutes is 300 seconds");
