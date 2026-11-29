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
        hint="Read the types of the two numbers being divided. An int divided by an int gives an int, and the remainder is dropped before the result is stored.",
        broken='''
// TODO: this compiles and runs, but the average comes out wrong. The types decide the division.
int total = 7;
int count = 2;

double average = total / count;

Check.Eq(average, 3.5, "seven divided by two is three and a half");
''',
        fixed='''
int total = 7;
int count = 2;

double average = (double)total / count;

Check.Eq(average, 3.5, "seven divided by two is three and a half");
''',
    ),
]
