#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int Double(int value)
{
    return value * 2;
}

Check.Eq(Double(21), 42, "doubling 21 is 42");
