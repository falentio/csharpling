#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The index is past the end, and an empty list has nothing at it.
List<string> names = [];

names[0] = "Ada";

Check.Eq(names.Count, 1, "one name");
