#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. One of these fields is never read.
var meter = new Meter();
meter.Add(10);
meter.Add(20);

Check.Eq(meter.Total, 30, "ten and twenty make thirty");

sealed class Meter
{
    private int _writes = 0;

    public int Total { get; private set; }

    public void Add(int value) => Total += value;
}
