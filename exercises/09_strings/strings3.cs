#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Read what Join puts between the pieces.
string[] parts = ["a", "b", "c"];

string joined = string.Join(", ", parts);

Check.Eq(joined, "a, b, c", "three pieces joined with a comma and a space");
