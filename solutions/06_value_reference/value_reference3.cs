#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var start = new Point(1, 1);
var end = start;

end.X = 5;

Check.Eq(start.X, 1, "the start did not move");
Check.Eq(end.X, 5, "the end moved");

struct Point(int x, int y)
{
    public int X { get; set; } = x;

    public int Y { get; set; } = y;
}
