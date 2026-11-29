#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

List<string> names = [];

names.Add("Ada");

Check.Eq(names.Count, 1, "one name");
