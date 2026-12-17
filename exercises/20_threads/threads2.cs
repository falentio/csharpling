#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. The task failed, and the result is read anyway.
var task = Task.Run(() => int.Parse("bad"));
int value;
try
{
    value = task.Result;
}
catch (AggregateException exception) when (exception.InnerException is FormatException)
{
    value = 0;
}


Check.Eq(value, 0, "a bad number reads as zero");
