#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// A program that never returns must be killed at the deadline.
while (true)
{
}

Check.That(true, "unreachable");
