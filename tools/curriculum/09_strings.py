ROWS = [
    dict(
        name="strings1",
        hint="A string is immutable and its comparison is ordinal by default. Case matters unless you say otherwise.",
        broken='''
// TODO: this compiles and fails. The two strings differ in case.
string answer = "Yes";

Check.That(answer == "yes", "yes is yes");
''',
        fixed='''
string answer = "Yes";

Check.That(string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase), "yes is yes");
''',
    ),
    dict(
        name="strings2",
        hint="String.Format has an overload that takes an object array. Interpolation is the shorter path.",
        broken='''
// TODO: this compiles and fails. The placeholder counting is off by one.
string name = "Ada";
int year = 1843;

string line = string.Format("In {1}, {2} wrote the first program.", year, name);

Check.Eq(line, "In 1843, Ada wrote the first program.", "the sentence");
''',
        fixed='''
string name = "Ada";
int year = 1843;

string line = $"In {year}, {name} wrote the first program.";

Check.Eq(line, "In 1843, Ada wrote the first program.", "the sentence");
''',
    ),
    dict(
        name="strings3",
        hint="Join puts the pieces back together with a separator. Check which overload you are calling.",
        broken='''
// TODO: this compiles and fails. Read what Join puts between the pieces.
string[] parts = ["a", "b", "c"];

string joined = string.Join("", parts);

Check.Eq(joined, "a, b, c", "three pieces joined with a comma and a space");
''',
        fixed='''
string[] parts = ["a", "b", "c"];

string joined = string.Join(", ", parts);

Check.Eq(joined, "a, b, c", "three pieces joined with a comma and a space");
''',
    ),
    dict(
        name="strings4",
        hint="Substring's second argument is a count, not an end index.",
        broken='''
// TODO: this compiles and throws. The count runs past the end of the string.
string word = "csharpling";

string middle = word.Substring(2, 9);

Check.Eq(middle, "harpling", "everything after the cs");
''',
        fixed='''
string word = "csharpling";

string middle = word[2..];

Check.Eq(middle, "harpling", "everything after the cs");
''',
    ),
]
