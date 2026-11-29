#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var ages = new Dictionary<string, int>
{
    ["carol"] = 30,
    ["alice"] = 25,
    ["bob"] = 20,
};

string[] names = ages.Keys.Order(StringComparer.Ordinal).ToArray();

Check.Eq(string.Join(",", names), "alice,bob,carol", "names in alphabetical order");
