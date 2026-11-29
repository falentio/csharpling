ROWS = [
    dict(
        name="arrays_lists1",
        hint="An array's length is fixed when it is created, and its indexes run from 0 to length - 1.",
        broken='''
// TODO: this compiles and throws. Count the elements before you read the last one.
int[] scores = [1, 2, 3];

int last = scores[3];

Check.Eq(last, 3, "the last score");
''',
        fixed='''
int[] scores = [1, 2, 3];

int last = scores[^1];

Check.Eq(last, 3, "the last score");
''',
    ),
    dict(
        name="arrays_lists2",
        hint="A list grows with Add. It has no Add to an index, and no index to write past its length.",
        broken='''
// TODO: this does not compile. The index is past the end, and an empty list has nothing at it.
List<string> names = [];

names[0] = "Ada";

Check.Eq(names.Count, 1, "one name");
''',
        fixed='''
List<string> names = [];

names.Add("Ada");

Check.Eq(names.Count, 1, "one name");
''',
    ),
    dict(
        name="arrays_lists3",
        hint="Looping with <= an array's length reads one element past the end.",
        broken='''
// TODO: this compiles and throws. The upper bound is one too far.
int[] values = [10, 20, 30];
int total = 0;

for (int index = 0; index <= values.Length; index++)
{
    total += values[index];
}

Check.Eq(total, 60, "the values add up to sixty");
''',
        fixed='''
int[] values = [10, 20, 30];
int total = 0;

for (int index = 0; index < values.Length; index++)
{
    total += values[index];
}

Check.Eq(total, 60, "the values add up to sixty");
''',
    ),
]
