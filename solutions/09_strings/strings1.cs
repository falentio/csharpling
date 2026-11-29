#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string answer = "Yes";

Check.That(string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase), "yes is yes");
