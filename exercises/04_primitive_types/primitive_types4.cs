#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. bool has exactly two values, and neither is 1.
bool ready = true;

Check.That(ready, "ready is true");
