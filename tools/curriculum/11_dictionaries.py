ROWS = [
    dict(
        name="dictionaries1",
        hint="Indexing a dictionary with a key it does not hold throws. TryGetValue asks without throwing.",
        broken='''
// TODO: this compiles and throws. The key "pear" was never added.
var stock = new Dictionary<string, int> { ["apple"] = 3 };

int pears = stock["pear"];

Check.Eq(pears, 0, "there are no pears in stock");
''',
        fixed='''
var stock = new Dictionary<string, int> { ["apple"] = 3 };

int pears = stock.GetValueOrDefault("pear");

Check.Eq(pears, 0, "there are no pears in stock");
''',
    ),
    dict(
        name="dictionaries2",
        hint="Add refuses a key that is already there. The indexer replaces.",
        broken='''
// TODO: this compiles and throws. The key is already present.
var counts = new Dictionary<string, int>();
counts.Add("a", 1);
counts.Add("a", 2);

Check.Eq(counts["a"], 2, "the second write wins");
''',
        fixed='''
var counts = new Dictionary<string, int>();
counts["a"] = 1;
counts["a"] = 2;

Check.Eq(counts["a"], 2, "the second write wins");
''',
    ),
    dict(
        name="dictionaries3",
        hint="A dictionary's keys are unordered. Sorting is a separate step, and it has to change what you do, not just what you read.",
        broken='''
// TODO: this compiles and fails. A dictionary does not keep insertion order.
var ages = new Dictionary<string, int>
{
    ["carol"] = 30,
    ["alice"] = 25,
    ["bob"] = 20,
};

string[] names = ages.Keys.ToArray();

Check.Eq(string.Join(",", names), "alice,bob,carol", "names in alphabetical order");
''',
        fixed='''
var ages = new Dictionary<string, int>
{
    ["carol"] = 30,
    ["alice"] = 25,
    ["bob"] = 20,
};

string[] names = ages.Keys.Order(StringComparer.Ordinal).ToArray();

Check.Eq(string.Join(",", names), "alice,bob,carol", "names in alphabetical order");
''',
    ),
]
