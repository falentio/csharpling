#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. The bang only hides the warning.
string? name = null;
int length = name?.Length ?? 0;

Check.Eq(length, 0, "no name, no length");
