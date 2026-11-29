#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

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

Check.Eq(string.Join(",", log), "work,disposed,caught", "disposing happens on the way out");

sealed class Resource(List<string> log) : IDisposable
{
    public void Dispose() => log.Add("disposed");
}
