#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The order of the log is the lesson.
var log = new List<string>();

try
{
    using (var resource = new Resource(log))
    {
        log.Add("work");
        throw new InvalidOperationException("boom");
    }

}
catch (InvalidOperationException)
{
    log.Add("caught");
}

Check.Eq(string.Join(",", log), "work,disposed,caught", "the resource outlives the work");

sealed class Resource(List<string> log) : IDisposable
{
    public void Dispose() => log.Add("disposed");
}
