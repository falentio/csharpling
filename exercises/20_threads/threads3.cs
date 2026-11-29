#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and does nothing. The task returns the action instead of running it.
var log = new List<string>();
var task = Task.Run(() => Record(log));
task.Wait();

Check.Eq(log.Count, 1, "the task recorded once");

static Action Record(List<string> log) => () => log.Add("ran");
