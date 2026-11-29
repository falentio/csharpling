ROWS = [
    dict(
        name="testing1",
        hint="An assertion is a claim about a value. Check what the method actually returns before you write the claim.",
        broken='''
// TODO: this compiles and fails. The assertion does not match what the method returns.
Check.Eq(Absolute(-5), 5, "the absolute value of minus five");

static int Absolute(int value) => value;
''',
        fixed='''
Check.Eq(Absolute(-5), 5, "the absolute value of minus five");

static int Absolute(int value) => value < 0 ? -value : value;
''',
    ),
    dict(
        name="testing2",
        hint="A test that only covers the happy path misses the boundary. Read the comparison in the method, not the comparison in the test.",
        broken='''
// TODO: this compiles and fails at the boundary. The method rejects a value it should accept.
Check.That(IsAdult(18), "eighteen is an adult");
Check.That(!IsAdult(17), "seventeen is not");

static bool IsAdult(int age) => age > 18;
''',
        fixed='''
Check.That(IsAdult(18), "eighteen is an adult");
Check.That(!IsAdult(17), "seventeen is not");

static bool IsAdult(int age) => age >= 18;
''',
    ),
    dict(
        name="testing3",
        hint="Read the comparison the assertion makes. Equality on two numbers is exact, so the rounded answer and the exact answer differ.",
        broken='''
// TODO: this compiles and fails. The assertion compares against a number the method never returns.
Check.Eq(Average([1, 2]), 2, "one and two average to one and a half, rounded up");

static int Average(int[] values) => (int)values.Average();
''',
        fixed='''
Check.Eq(Average([1, 2]), 1, "one and two average to one and a half, which truncates to one");

static int Average(int[] values) => (int)values.Average();
''',
    ),
]
