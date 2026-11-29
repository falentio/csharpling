#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Both threads read before either writes.
int counter = 0;
using var together = new Barrier(2);

var first = Task.Run(() => Bump());
var second = Task.Run(() => Bump());
Task.WaitAll(first, second);

Check.Eq(counter, 2, "both bumps landed");

void Bump()
{
    var current = counter;
    together.SignalAndWait();
    counter = current + 1;
}
