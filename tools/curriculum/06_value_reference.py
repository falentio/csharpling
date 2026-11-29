ROWS = [
    dict(
        name="value_reference1",
        hint="An array is a reference. Assigning it to another name copies the reference, not the elements.",
        broken='''
// TODO: this compiles and fails. Both names point at the same array.
int[] original = [1, 2, 3];
int[] copy = original;

copy[0] = 99;

Check.Eq(original[0], 1, "the original is untouched");
''',
        fixed='''
int[] original = [1, 2, 3];
int[] copy = (int[])original.Clone();

copy[0] = 99;

Check.Eq(original[0], 1, "the original is untouched");
Check.Eq(copy[0], 99, "the copy took the change");
''',
    ),
    dict(
        name="value_reference2",
        hint="A class instance is a reference. A method that changes one changes it for everyone holding it.",
        broken='''
// TODO: this compiles and fails. Think about what Reset actually receives.
var counter = new Counter { Value = 5 };
Reset(counter);

Check.Eq(counter.Value, 0, "reset put the counter back to zero");

void Reset(Counter target)
{
    target = new Counter();
}

sealed class Counter
{
    public int Value { get; set; }
}
''',
        fixed='''
var counter = new Counter { Value = 5 };
Reset(counter);

Check.Eq(counter.Value, 0, "reset put the counter back to zero");

void Reset(Counter target)
{
    target.Value = 0;
}

sealed class Counter
{
    public int Value { get; set; }
}
''',
    ),
    dict(
        name="value_reference3",
        hint="A struct is copied when it is assigned. A record struct is a struct.",
        broken='''
// TODO: this compiles and fails. A Point is a value, so the assignment copies it.
var start = new Point(1, 1);
var end = start;

end.X = 5;

Check.Eq(start.X, 1, "the start did not move");
''',
        fixed='''
var start = new Point(1, 1);
var end = start;

end.X = 5;

Check.Eq(start.X, 1, "the start did not move");
Check.Eq(end.X, 5, "the end moved");

struct Point(int x, int y)
{
    public int X { get; set; } = x;

    public int Y { get; set; } = y;
}
''',
    ),
    dict(
        name="value_reference4",
        hint="Strings look like they change, but every method returns a new one. The old string keeps its value.",
        broken='''
// TODO: this compiles and fails. Trim returns a new string.
string input = "  padding  ";
input.Trim();

Check.Eq(input, "padding", "the whitespace is gone");
''',
        fixed='''
string input = "  padding  ";
input = input.Trim();

Check.Eq(input, "padding", "the whitespace is gone");
''',
    ),
]
