ROWS = [
    dict(
        name="intro1",
        hint="C# is case-sensitive. Compare the method name in the file with the ones Console actually has.",
        broken='''
// TODO: this file does not compile. Read the compiler's message and fix the call.
Console.Writeline("Hello, C#!");

Check.That(true, "intro1 reached its check");
''',
        fixed='''
Console.WriteLine("Hello, C#!");

Check.That(true, "intro1 reached its check");
''',
    ),
    dict(
        name="intro2",
        hint="An interpolated string needs its braces to match, and the name inside the braces has to exist.",
        broken='''
string name = "Ferris";

// TODO: the greeting does not compile. The name inside the braces is misspelled.
Console.WriteLine($"Hello, {nmae}!");

Check.Eq(name, "Ferris", "the name must not change");
''',
        fixed='''
string name = "Ferris";

Console.WriteLine($"Hello, {name}!");

Check.Eq(name, "Ferris", "the name must not change");
''',
    ),
]
