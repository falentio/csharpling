#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string word = "csharpling";

string middle = word[2..];

Check.Eq(middle, "harpling", "everything after the cs");
