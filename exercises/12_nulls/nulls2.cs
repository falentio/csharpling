#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. Nullability is enabled, so the compiler sees the possible null.
string? name = null;
int length = name == null ? 0 : name.Length;

Check.Eq(length, 0, "no name, no length");
