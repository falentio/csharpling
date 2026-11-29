#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. A dictionary does not keep insertion order.
var ages = new Dictionary<string, int>
{
    ["carol"] = 30,
    ["alice"] = 25,
    ["bob"] = 20,
};

string[] names = ages.Keys.ToArray();

Check.Eq(string.Join(",", names), "alice,bob,carol", "names in alphabetical order");
