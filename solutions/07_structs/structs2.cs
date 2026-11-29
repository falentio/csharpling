#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var point = new Point { X = 5, Y = 2 };

Check.Eq(point.X, 5, "the point moved");
Check.Eq(point.Y, 2, "the y did not move");

struct Point
{
    public int X { get; init; }

    public int Y { get; init; }
}
