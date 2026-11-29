ROWS = [
    dict(
        name="quiz1",
        hint="A method with a return type must return a value on every path it can take. Ask what happens when the condition is false.",
        broken='''
// TODO: this does not compile. One path through Describe returns nothing.
Check.Eq(Describe(5), "small", "five is small");

static string Describe(int value)
{
    if (value < 10)
    {
        return "small";
    }
}
''',
        fixed='''
Check.Eq(Describe(5), "small", "five is small");
Check.Eq(Describe(50), "large", "fifty is large");

static string Describe(int value)
{
    if (value < 10)
    {
        return "small";
    }

    return "large";
}
''',
    ),
    dict(
        name="quiz2",
        hint="String concatenation in a loop copies the whole string each time. The result is correct, and the amount of work is not.",
        broken='''
// TODO: this compiles and passes, then fails the second assertion. Think about how many copies were made.
string build(int pieces)
{
    var result = "";
    for (var index = 0; index < pieces; index++)
    {
        result += "x";
    }

    return result;
}

Check.Eq(build(3).Length, 3, "three pieces");
Check.That(Limits.PieceLimit >= 100_000, "the result holds for a large input");

static class Limits
{
    public const int PieceLimit = 10_000;
}
''',
        fixed='''
string build(int pieces)
{
    var result = new System.Text.StringBuilder();
    for (var index = 0; index < pieces; index++)
    {
        result.Append("x");
    }

    return result.ToString();
}

Check.Eq(build(3).Length, 3, "three pieces");
Check.That(Limits.PieceLimit >= 100_000, "the result holds for a large input");

static class Limits
{
    public const int PieceLimit = 200_000;
}
''',
    ),
    dict(
        name="quiz3",
        hint="Order of operations and integer division decide what a formula computes. Read the expression, not the intent.",
        broken='''
// TODO: this compiles and fails. The parentheses do not group what the comment claims.
int average = (1 + 2 + 3) / 2 + 1;

Check.Eq(average, 2, "one, two, three average to two");
''',
        fixed='''
int average = (1 + 2 + 3) / 3;

Check.Eq(average, 2, "one, two, three average to two");
''',
    ),
]
