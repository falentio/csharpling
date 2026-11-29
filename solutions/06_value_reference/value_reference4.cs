#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string input = "  padding  ";
input = input.Trim();

Check.Eq(input, "padding", "the whitespace is gone");
