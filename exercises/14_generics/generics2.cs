#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. TFirst and TSecond are unrelated, so no cast reconciles them.
static TResult First<TFirst, TSecond, TResult>(TFirst first, TSecond second)
{
    return (TResult)(object)first;
}

Check.Eq(First<int, string, int>(1, "one"), 1, "the first of the two");
