#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. The task failed, and the result is read anyway.
var task = Task.Run(() => int.Parse("bad"));

Check.Eq(task.Result, 0, "a bad number reads as zero");
