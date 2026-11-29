ROWS = [
    dict(
        name="linq1",
        hint="Where keeps the elements whose predicate returns true. Read the predicate against the numbers, not the expected output.",
        broken='''
// TODO: this compiles and fails. The predicate picks the wrong half.
int[] numbers = [1, 2, 3, 4];

var even = numbers.Where(number => number % 2 == 1);

Check.Eq(string.Join(",", even), "2,4", "the even numbers");
''',
        fixed='''
int[] numbers = [1, 2, 3, 4];

var even = numbers.Where(number => number % 2 == 0);

Check.Eq(string.Join(",", even), "2,4", "the even numbers");
''',
    ),
    dict(
        name="linq2",
        hint="OrderBy takes the key to sort on. Sorting the text of a number sorts it alphabetically.",
        broken='''
// TODO: this compiles and fails. The sort key is the text, not the number.
int[] values = [30, 10, 200];

var sorted = values.OrderBy(value => value.ToString());

Check.Eq(string.Join(",", sorted), "10,30,200", "smallest first");
''',
        fixed='''
int[] values = [30, 10, 200];

var sorted = values.OrderBy(value => value);

Check.Eq(string.Join(",", sorted), "10,30,200", "smallest first");
''',
    ),
    dict(
        name="linq3",
        hint="First throws on an empty sequence. FirstOrDefault answers the default, and the default of an int is zero.",
        broken='''
// TODO: this compiles and throws. There is no first element.
int[] values = [];

int first = values.First();

Check.Eq(first, 0, "an empty list has no first value");
''',
        fixed='''
int[] values = [];

int first = values.FirstOrDefault();

Check.Eq(first, 0, "an empty list has no first value");
''',
    ),
    dict(
        name="linq4",
        hint="Select keeps one element per input. When each input is itself a sequence, something has to flatten it.",
        broken='''
// TODO: this compiles and fails. Join over a sequence of sequences does not flatten them.
int[][] groups = [[1, 2], [3, 4]];

var flat = groups.Select(group => group);

Check.Eq(string.Join(",", flat), "1,2,3,4", "everything in one row");
''',
        fixed='''
int[][] groups = [[1, 2], [3, 4]];

var flat = groups.SelectMany(group => group);

Check.Eq(string.Join(",", flat), "1,2,3,4", "everything in one row");
''',
    ),
    dict(
        name="linq5",
        hint="A LINQ query is lazy. It runs when something enumerates it, so a sequence that changes underneath changes the answer.",
        broken='''
// TODO: this compiles and fails. The query has not run yet when the list is changed.
var source = new List<int> { 1, 2, 3 };

var evens = source.Where(value => value % 2 == 0);

source.Add(4);

Check.Eq(string.Join(",", evens), "2", "only two was even when the query was written");
''',
        fixed='''
var source = new List<int> { 1, 2, 3 };

var evens = source.Where(value => value % 2 == 0).ToList();

source.Add(4);

Check.Eq(string.Join(",", evens), "2", "only two was even when the query was written");
''',
    ),
]
