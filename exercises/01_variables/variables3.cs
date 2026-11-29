#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. One of these cannot be const.
const int secondsInAMinute = 60;
int minutes = int.Parse("5");
const int total = secondsInAMinute * minutes;

Check.Eq(total, 300, "five minutes is 300 seconds");
