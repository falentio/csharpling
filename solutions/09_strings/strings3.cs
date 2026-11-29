#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string[] parts = ["a", "b", "c"];

string joined = string.Join(", ", parts);

Check.Eq(joined, "a, b, c", "three pieces joined with a comma and a space");
