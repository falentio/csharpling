#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var meter = new Meter();
meter.Add(10);
meter.Add(20);

Check.Eq(meter.Total, 30, "ten and twenty make thirty");

sealed class Meter
{
    public int Total { get; private set; }

    public void Add(int value) => Total += value;
}
