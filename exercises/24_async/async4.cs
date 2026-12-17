#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The tasks are started but never awaited, so nothing has finished.
var log = new List<string>();

var first = Record(log, "a");
var second = Record(log, "b");
await Task.WhenAll(first, second);
Check.Eq(log.Count, 2, "both writes finished");

static async Task Record(List<string> log, string value)
{
    await Task.Yield();
    log.Add(value);
}
