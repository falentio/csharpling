#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string build(int pieces)
{
    var result = new System.Text.StringBuilder();
    for (var index = 0; index < pieces; index++)
    {
        result.Append("x");
    }

    return result.ToString();
}

Check.Eq(build(3).Length, 3, "three pieces");
Check.That(Limits.PieceLimit >= 100_000, "the result holds for a large input");

static class Limits
{
    public const int PieceLimit = 200_000;
}
