#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. The count runs past the end of the string.
string word = "csharpling";

string middle = word.Substring(2, 9);

Check.Eq(middle, "harpling", "everything after the cs");
