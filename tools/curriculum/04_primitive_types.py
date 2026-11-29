ROWS = [
    dict(
        name="primitive_types1",
        hint="A char literal uses single quotes. A string literal uses double quotes.",
        broken='''
// TODO: this does not compile. Look at the quotes.
char initial = "F";

Check.Eq(initial, 'F', "the initial is a single character");
''',
        fixed='''
char initial = 'F';

Check.Eq(initial, 'F', "the initial is a single character");
''',
    ),
    dict(
        name="primitive_types2",
        hint="An int holds whole numbers. A double has a fractional part, and a literal needs the dot to be read as one.",
        broken='''
// TODO: this does not compile. The type on the left cannot hold what is on the right.
int share = 0.5;

Check.Eq(share, 0.5, "half of a whole");
''',
        fixed='''
double share = 0.5;

Check.Eq(share, 0.5, "half of a whole");
''',
    ),
    dict(
        name="primitive_types3",
        hint="Adding two ints gives an int, and an int has no room for a fraction. One operand has to be a double.",
        broken='''
// TODO: this compiles and fails. Both operands are whole numbers, so the division is whole too.
int passed = 7;
int attempted = 2;

double rate = passed / attempted;

Check.Eq(rate, 3.5, "seven out of two");
''',
        fixed='''
int passed = 7;
int attempted = 2;

double rate = (double)passed / attempted;

Check.Eq(rate, 3.5, "seven out of two");
''',
    ),
    dict(
        name="primitive_types4",
        hint="bool is not a number in C# and bool cannot become an int. Use the values true and false.",
        broken='''
// TODO: this does not compile. bool has exactly two values, and neither is 1.
bool ready = 1;

Check.That(ready, "ready is true");
''',
        fixed='''
bool ready = true;

Check.That(ready, "ready is true");
''',
    ),
]
