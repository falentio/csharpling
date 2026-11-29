#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

Func<int, int> doubled = value =>
{
    return value * 2;
};

Check.Eq(doubled(21), 42, "doubled twenty one");
