#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var log = new List<string>();
var task = Task.Run(Record(log));
task.Wait();

Check.Eq(log.Count, 1, "the task recorded once");

static Action Record(List<string> log) => () => log.Add("ran");
