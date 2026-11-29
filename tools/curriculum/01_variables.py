ROWS = [
    dict(
        name="variables1",
        hint="A local declared with var has to take its type from a value on the same line.",
        broken='''
// TODO: this does not compile. The declaration has no value to take a type from.
var answer;

answer = 42;

Check.Eq(answer, 42, "answer should be 42");
''',
        fixed='''
int answer = 42;

Check.Eq(answer, 42, "answer should be 42");
''',
    ),
    dict(
        name="variables2",
        hint="A name has to be declared before the line that uses it.",
        broken='''
// TODO: fix the compile error. Something is used before it exists.
Console.WriteLine(greeting);

string greeting = "hello";

Check.Eq(greeting, "hello", "greeting should be hello");
''',
        fixed='''
string greeting = "hello";

Console.WriteLine(greeting);

Check.Eq(greeting, "hello", "greeting should be hello");
''',
    ),
    dict(
        name="variables3",
        hint="A const is fixed when the program is compiled. A value that only exists while the program runs cannot be one.",
        broken='''
// TODO: this does not compile. One of these cannot be const.
const int secondsInAMinute = 60;
int minutes = int.Parse("5");
const int total = secondsInAMinute * minutes;

Check.Eq(total, 300, "five minutes is 300 seconds");
''',
        fixed='''
const int secondsInAMinute = 60;
int minutes = int.Parse("5");
int total = secondsInAMinute * minutes;

Check.Eq(total, 300, "five minutes is 300 seconds");
''',
    ),
    dict(
        name="variables4",
        hint="A double literal is written with a decimal point. The compiler will not read 1.2 as a decimal for you.",
        broken='''
// TODO: this does not compile. Read the type on the left of the last line.
decimal unitPrice = 2.5m;
decimal quantity = 4;
decimal total = unitPrice * quantity * 1.2;

Check.Eq(total, 12m, "four units cost twelve");
''',
        fixed='''
decimal unitPrice = 2.5m;
decimal quantity = 4;
decimal total = unitPrice * quantity * 1.2m;

Check.Eq(total, 12m, "four units cost twelve");
''',
    ),
]
