#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The two strings differ in case.
string answer = "Yes";

Check.That(answer == "yes", "yes is yes");
