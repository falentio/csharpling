ROWS = [
    dict(
        name="exceptions1",
        hint="A catch clause names the type it handles. Catch the one that will actually be thrown.",
        broken='''
// TODO: this compiles and the exception escapes. The catch names the wrong type.
string text = "not a number";
int value = 0;

try
{
    value = int.Parse(text);
}
catch (IOException)
{
    value = -1;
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
    dict(
        name="exceptions2",
        hint="When a statement throws, everything after it in the try block is skipped. Whatever has to happen on the way out belongs in the catch.",
        broken='''
// TODO: this compiles and fails. Nothing sets the status when the parse throws.
string status = "unknown";

try
{
    int.Parse("bad");
    status = "parsed";
}
catch (FormatException)
{
}

Check.Eq(status, "failed", "a bad number is recorded as failed");
''',
        fixed='''
string status = "unknown";

try
{
    int.Parse("bad");
    status = "parsed";
}
catch (FormatException)
{
    status = "failed";
}

Check.Eq(status, "failed", "a bad number is recorded as failed");
''',
    ),
    dict(
        name="exceptions3",
        hint="Catch the base type to catch a subclass, not the other way round. What you throw is what has to be caught.",
        broken='''
// TODO: this compiles and the exception escapes. The throw and the catch disagree.
try
{
    Withdraw(100, 10);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("declined");
}

Check.That(true, "the withdrawal was declined");

static void Withdraw(int amount, int balance)
{
    if (amount > balance)
    {
        throw new InvalidOperationException("insufficient funds");
    }
}
''',
        fixed='''
try
{
    Withdraw(100, 10);
}
catch (InvalidOperationException exception)
{
    Console.WriteLine($"declined: {exception.Message}");
}

Check.That(true, "the withdrawal was declined");

static void Withdraw(int amount, int balance)
{
    if (amount > balance)
    {
        throw new InvalidOperationException("insufficient funds");
    }
}
''',
    ),
    dict(
        name="exceptions4",
        hint="A catch block runs only when something in the try threw. Count the blocks that actually run.",
        broken='''
// TODO: this compiles and fails. Nothing here throws, so one of the appended words never happens.
string log = "";

try
{
    log += "try ";
}
catch (InvalidOperationException)
{
    log += "catch ";
}
finally
{
    log += "finally ";
}

Check.Eq(log, "try catch finally ", "without a throw the catch never runs");
''',
        fixed='''
string log = "";

try
{
    log += "try ";
    throw new InvalidOperationException("boom");
}
catch (InvalidOperationException)
{
    log += "catch ";
}
finally
{
    log += "finally ";
}

Check.Eq(log, "try catch finally ", "the whole sequence ran");
''',
    ),
]
