ROWS = [
    dict(
        name="generics1",
        hint="A generic parameter stands for a type, and only what the method's own signature promises is available on it.",
        broken='''
// TODO: this does not compile. T has no Length to read.
static int Count<T>(T value) => value.Length;

Check.Eq(Count("abcd"), 4, "four characters");
''',
        fixed='''
static int Count<T>(IEnumerable<T> value) => value.Count();

Check.Eq(Count("abcd"), 4, "four characters");
''',
    ),
    dict(
        name="generics2",
        hint="One method with one type parameter answers for every type. Two unrelated type parameters cannot become one.",
        broken='''
// TODO: this does not compile. TFirst and TSecond are unrelated, so no cast reconciles them.
static TResult First<TFirst, TSecond, TResult>(TFirst first, TSecond second)
{
    return (TResult)(object)first;
}

Check.Eq(First<int, string, int>(1, "one"), 1, "the first of the two");
''',
        fixed='''
static T First<T>(T first, T second) => first;

Check.Eq(First(1, 1), 1, "the first of the two");
Check.Eq(First("one", "one"), "one", "the first of the two");
''',
    ),
    dict(
        name="generics3",
        hint="Addition is not available on an unconstrained type parameter. A constraint has to promise it.",
        broken='''
// TODO: this does not compile. Nothing promises T can be added.
static T Add<T>(T left, T right) => left + right;

Check.Eq(Add(1, 2), 3, "one and two");
''',
        fixed='''
static T Add<T>(T left, T right) where T : INumber<T> => left + right;

Check.Eq(Add(1, 2), 3, "one and two");
Check.Eq(Add(1.5, 2.5), 4.0, "one and a half plus two and a half");
''',
        usings=["System.Numerics"],
    ),
]
