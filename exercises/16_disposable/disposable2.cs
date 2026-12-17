#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Opening is not the same as releasing.
var handle = new Handle();
using (handle)
{
    handle.Open();
};

Check.That(handle.Released, "the handle was released when the block ended");

sealed class Handle : IDisposable
{
    public bool Released { get; private set; }

    public void Open() => Released = false;

    public void Dispose() => Released = true;
}
