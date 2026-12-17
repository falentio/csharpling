#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Trim returns a new string.
string input = "  padding  ";
input = input.Trim();

Check.Eq(input, "padding", "the whitespace is gone");
