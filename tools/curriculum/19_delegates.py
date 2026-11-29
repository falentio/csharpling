ROWS = [
    dict(
        name="delegates1",
        hint="A delegate's declared type is checked against the method group it is given. The return types have to match, not just the parameters.",
        broken='''
// TODO: this does not compile. Describe returns a string and the Action has nowhere to put it.
Action<string> describe = Describe;

describe("hello");

Check.That(true, "described");

static string Describe(string value) => value.ToUpperInvariant();
''',
        fixed='''
Action<string> describe = value => Console.WriteLine(Describe(value));

describe("hello");

Check.That(true, "described");

static string Describe(string value) => value.ToUpperInvariant();
''',
    ),
    dict(
        name="delegates2",
        hint="A lambda's body decides its return type. A block lambda with a bare expression and no return hands nothing back.",
        broken='''
// TODO: this does not compile. The block lambda returns no value, and the Func promises one.
Func<int, int> doubled = value =>
{
    value * 2;
};

Check.Eq(doubled(21), 42, "doubled twenty one");
''',
        fixed='''
Func<int, int> doubled = value =>
{
    return value * 2;
};

Check.Eq(doubled(21), 42, "doubled twenty one");
''',
    ),
    dict(
        name="delegates3",
        hint="A lambda captures the variable, not the value it held when the lambda was written.",
        broken='''
// TODO: this compiles and fails. Every lambda reads the same variable when it runs.
var actions = new List<Func<int>>();
var counter = 0;

for (var index = 0; index < 3; index++)
{
    actions.Add(() => counter);
    counter++;
}

Check.Eq(string.Join(",", actions.Select(action => action())), "0,1,2", "each lambda saw its own moment");
''',
        fixed='''
var actions = new List<Func<int>>();

for (var index = 0; index < 3; index++)
{
    var captured = index;
    actions.Add(() => captured);
}

Check.Eq(string.Join(",", actions.Select(action => action())), "0,1,2", "each lambda saw its own moment");
''',
    ),
    dict(
        name="delegates4",
        hint="A method group converts to a delegate only when the shapes match. Parameter types are part of the shape.",
        broken='''
// TODO: this does not compile. The method takes a string, and the delegate passes an int.
Func<int, string> render = Describe;

Check.Eq(render(3), "3", "three described");

static string Describe(string value) => value;
''',
        fixed='''
Func<int, string> render = value => Describe(value.ToString());

Check.Eq(render(3), "3", "three described");

static string Describe(string value) => value;
''',
    ),
]
