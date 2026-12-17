#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Nothing waits for the write to finish.
var log = new List<string>();
await Record(log);

Check.Eq(log.Count, 1, "the write already happened");

static async Task Record(List<string> log)
{
    await Task.Yield();
    log.Add("wrote");
}
