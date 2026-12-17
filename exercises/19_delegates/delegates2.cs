#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The block lambda returns no value, and the Func promises one.
Func<int, int> doubled = value =>
{
    return value * 2;
};

Check.Eq(doubled(21), 42, "doubled twenty one");
