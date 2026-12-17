#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. Connection has no Dispose, so using has nothing to call.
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
