#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;
using System.Numerics;

// TODO: this does not compile. Nothing promises T can be added.
static T Add<T >(T left, T right) where T : INumber<T> => left + right;

Check.Eq(Add(1, 2), 3, "one and two");
