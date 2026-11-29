ROWS = [
    dict(
        name="analyzers1",
        hint="A private field that is assigned and never read is dead weight. The compiler warns about it, and this project turns warnings into errors.",
        broken='''
// TODO: this does not compile. One of these fields is never read.
var meter = new Meter();
meter.Add(10);
meter.Add(20);

Check.Eq(meter.Total, 30, "ten and twenty make thirty");

sealed class Meter
{
    private int _writes = 0;

    public int Total { get; private set; }

    public void Add(int value) => Total += value;
}
''',
        fixed='''
var meter = new Meter();
meter.Add(10);
meter.Add(20);

Check.Eq(meter.Total, 30, "ten and twenty make thirty");

sealed class Meter
{
    public int Total { get; private set; }

    public void Add(int value) => Total += value;
}
''',
    ),
    dict(
        name="analyzers2",
        hint="With nullability on, dereferencing something that may be null is an error. Prove it is not null, or handle the absence.",
        broken='''
// TODO: this does not compile. The compiler cannot prove the lookup succeeded.
var lookup = new Dictionary<string, string> { ["a"] = "alpha" };
string found = lookup["missing"];

Check.Eq(found.Length, 0, "nothing found, nothing to measure");
''',
        fixed='''
var lookup = new Dictionary<string, string> { ["a"] = "alpha" };
string? found = lookup.GetValueOrDefault("missing");
int length = found?.Length ?? 0;

Check.Eq(length, 0, "nothing found, nothing to measure");
''',
    ),
    dict(
        name="analyzers3",
        hint="Catching and rethrowing a new exception loses the original. Catch only what you can handle and let the rest pass through.",
        broken='''
// TODO: this compiles and fails. The catch turns a specific failure into a useless one.
string text = "not a number";
int value = 0;

try
{
    value = int.Parse(text);
}
catch (Exception)
{
    throw new InvalidOperationException("something went wrong");
}

Check.Eq(value, -1, "a bad number reads as minus one");
''',
        fixed='''
string text = "not a number";
int value = 0;

try
{
    value = int.Parse(text);
}
catch (FormatException)
{
    value = -1;
}

Check.Eq(value, -1, "a bad number reads as minus one");
''',
    ),
]
