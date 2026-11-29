#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// A program that never returns must be killed at the deadline. Nothing may follow the loop, or the
// compiler rejects this file for unreachable code and the containment never gets tested.
var spins = 0;
while (true)
{
    spins++;
    Thread.SpinWait(1);
}
