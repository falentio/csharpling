ROWS = [
    dict(
        name="functions1",
        hint="A method whose return type is not void has to return a value on every path.",
        broken='''
// TODO: this does not compile. Read what the compiler says about returning a value.
int Double(int value)
{
    value * 2;
}

Check.Eq(Double(21), 42, "doubling 21 is 42");
''',
        fixed='''
int Double(int value)
{
    return value * 2;
}

Check.Eq(Double(21), 42, "doubling 21 is 42");
''',
    ),
    dict(
        name="functions2",
        hint="Look at the type the method declares for its parameter, and the type being passed in.",
        broken='''
// TODO: this does not compile. One argument has the wrong type.
int Square(int value) => value * value;

string input = "7";

Check.Eq(Square(input), 49, "seven squared is 49");
''',
        fixed='''
int Square(int value) => value * value;

string input = "7";

Check.Eq(Square(int.Parse(input)), 49, "seven squared is 49");
''',
    ),
    dict(
        name="functions3",
        hint="A recursive method needs a case that stops. Trace what happens with the smallest input.",
        broken='''
// TODO: this compiles and then fails. Sum(1) should be 1, not something enormous.
int Sum(int upTo) => upTo + Sum(upTo - 1);

Check.Eq(Sum(1), 1, "the sum of the numbers up to one");
Check.Eq(Sum(4), 10, "one plus two plus three plus four");
''',
        fixed='''
int Sum(int upTo) => upTo == 0 ? 0 : upTo + Sum(upTo - 1);

Check.Eq(Sum(1), 1, "the sum of the numbers up to one");
Check.Eq(Sum(4), 10, "one plus two plus three plus four");
''',
    ),
    dict(
        name="functions4",
        hint="An int is a value. Handing it to a method copies it, so the method's work only reaches the caller through what it returns.",
        broken='''
// TODO: this compiles and fails. The caller's variable never changes.
int count = 0;
AddOne(count);

Check.Eq(count, 1, "count should be one after adding one");

void AddOne(int value)
{
    value = value + 1;
}
''',
        fixed='''
int count = 0;
count = AddOne(count);

Check.Eq(count, 1, "count should be one after adding one");

int AddOne(int value) => value + 1;
''',
    ),
]
