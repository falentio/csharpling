#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. One path through Describe returns nothing.
Check.Eq(Describe(5), "small", "five is small");

static string Describe(int value)
{
    if (value < 6)
    {
        return "small";
    }
    return "big";
}
