ROWS = [
    dict(
        name="disposable1",
        hint="A using statement needs a type that implements IDisposable. A class with a Close method is not enough.",
        broken='''
// TODO: this does not compile. Connection has no Dispose, so using has nothing to call.
using (var connection = new Connection())
{
    Console.WriteLine(connection.Name);
}

Check.That(true, "the connection opened and closed");

sealed class Connection
{
    public string Name => "db";

    public void Close()
    {
    }
}
''',
        fixed='''
using (var connection = new Connection())
{
    Console.WriteLine(connection.Name);
}

Check.That(true, "the connection opened and closed");

sealed class Connection : IDisposable
{
    public string Name => "db";

    public void Dispose()
    {
    }
}
''',
    ),
    dict(
        name="disposable2",
        hint="Dispose is what releases the resource, and the using block calls it exactly once, at the end.",
        broken='''
// TODO: this compiles and fails. Opening is not the same as releasing.
var handle = new Handle();

Check.That(handle.Released, "the handle was released when the block ended");

sealed class Handle : IDisposable
{
    public bool Released { get; private set; }

    public void Open() => Released = false;

    public void Dispose() => Released = true;
}
''',
        fixed='''
var handle = new Handle();
using (handle)
{
    handle.Open();
}

Check.That(handle.Released, "the handle was released when the block ended");

sealed class Handle : IDisposable
{
    public bool Released { get; private set; }

    public void Open() => Released = false;

    public void Dispose() => Released = true;
}
''',
    ),
    dict(
        name="disposable3",
        hint="Work in a finally block runs on the way out of an exception, after a using block has already disposed. Read the order the log records.",
        broken='''
// TODO: this compiles and fails. The order of the log is the lesson.
var log = new List<string>();

try
{
    using (var resource = new Resource(log))
    {
        log.Add("work");
    }

    throw new InvalidOperationException("boom");
}
catch (InvalidOperationException)
{
    log.Add("caught");
}

Check.Eq(string.Join(",", log), "work,caught,disposed", "the resource outlives the work");

sealed class Resource(List<string> log) : IDisposable
{
    public void Dispose() => log.Add("disposed");
}
''',
        fixed='''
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
''',
    ),
]
