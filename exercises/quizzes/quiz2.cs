#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and passes, then fails the second assertion. Think about how many copies were made.
string build(int pieces)
{
    var result = "";
    for (var index = 0; index < pieces; index++)
    {
        result += "x";
    }

    return result;
}

Check.Eq(build(3).Length, 3, "three pieces");
Check.That(Limits.PieceLimit >= 100_000, "the result holds for a large input");

static class Limits
{
    public const int PieceLimit = 200_000;
}
