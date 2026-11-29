#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The property is init-only.
var point = new Point { X = 1, Y = 2 };
point.X = 5;

Check.Eq(point.X, 5, "the point moved");

struct Point
{
    public int X { get; init; }

    public int Y { get; init; }
}
