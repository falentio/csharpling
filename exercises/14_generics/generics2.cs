#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. TFirst and TSecond are unrelated, so no cast reconciles them.
static T First<T>(T first, T second)
{
    return first;
}

Check.Eq(First<int>(1, 2), 1, "the first of the two");
