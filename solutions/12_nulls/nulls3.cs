#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string? name = null;
int length = name?.Length ?? 0;

Check.Eq(length, 0, "no name, no length");
