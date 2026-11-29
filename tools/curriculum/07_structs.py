ROWS = [
    dict(
        name="structs1",
        hint="A required property has to be given a value before the object exists. An object initializer is one way.",
        broken='''
// TODO: this does not compile. A required member was never set.
var book = new Book();

Check.Eq(book.Title, "Dune", "the title");

sealed class Book
{
    public required string Title { get; init; }
}
''',
        fixed='''
var book = new Book { Title = "Dune" };

Check.Eq(book.Title, "Dune", "the title");

sealed class Book
{
    public required string Title { get; init; }
}
''',
    ),
    dict(
        name="structs2",
        hint="An init-only property can be set while the object is being built, and not after.",
        broken='''
// TODO: this does not compile. The property is init-only.
var point = new Point { X = 1, Y = 2 };
point.X = 5;

Check.Eq(point.X, 5, "the point moved");

struct Point
{
    public int X { get; init; }

    public int Y { get; init; }
}
''',
        fixed='''
var point = new Point { X = 5, Y = 2 };

Check.Eq(point.X, 5, "the point moved");
Check.Eq(point.Y, 2, "the y did not move");

struct Point
{
    public int X { get; init; }

    public int Y { get; init; }
}
''',
    ),
    dict(
        name="structs3",
        hint="Two class instances with the same values are still two different objects. Equal values do not mean equal references.",
        broken='''
// TODO: this compiles and fails. == on two class instances compares references unless the type says otherwise.
var left = new Money(5, "EUR");
var right = new Money(5, "EUR");

Check.That(left == right, "five euros is five euros");

sealed class Money(int amount, string currency)
{
    public int Amount { get; } = amount;

    public string Currency { get; } = currency;
}
''',
        fixed='''
var left = new Money(5, "EUR");
var right = new Money(5, "EUR");

Check.That(left == right, "five euros is five euros");

sealed record Money(int Amount, string Currency);
''',
    ),
]
