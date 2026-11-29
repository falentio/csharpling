#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;
using System.Numerics;

static T Add<T>(T left, T right) where T : INumber<T> => left + right;

Check.Eq(Add(1, 2), 3, "one and two");
Check.Eq(Add(1.5, 2.5), 4.0, "one and a half plus two and a half");
