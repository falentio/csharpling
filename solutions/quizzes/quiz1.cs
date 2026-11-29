#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

Check.Eq(Describe(5), "small", "five is small");
Check.Eq(Describe(50), "large", "fifty is large");

static string Describe(int value)
{
    if (value < 10)
    {
        return "small";
    }

    return "large";
}
