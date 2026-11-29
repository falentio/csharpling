ROWS = [
    dict(
        name="conversions1",
        hint="An explicit cast is the author telling the compiler a conversion is safe. A narrowing one loses data, and the compiler needs the cast to allow it.",
        broken='''
// TODO: this does not compile. A double does not become an int without a cast.
double measurement = 3.99;
int whole = measurement;

Check.Eq(whole, 3, "the cast drops the fraction");
''',
        fixed='''
double measurement = 3.99;
int whole = (int)measurement;

Check.Eq(whole, 3, "the cast drops the fraction");
''',
    ),
    dict(
        name="conversions2",
        hint="int.Parse throws on anything that is not a number. TryParse reports whether it worked.",
        broken='''
// TODO: this compiles and throws. The text is not a number.
int value = int.Parse("abc");

Check.Eq(value, 0, "unparseable text reads as zero");
''',
        fixed='''
int value = int.TryParse("abc", out var parsed) ? parsed : 0;

Check.Eq(value, 0, "unparseable text reads as zero");
''',
    ),
    dict(
        name="conversions3",
        hint="ToString on a number uses the current culture. A decimal separator changes with it, so an explicit format is safer.",
        usings=["System.Globalization"],
        broken='''
// TODO: this compiles and fails. The default format is not what the assertion expects.
double price = 1234.5;
string text = price.ToString();

Check.Eq(text, "1234.50", "two decimal places, no thousands separator");
''',
        fixed='''
double price = 1234.5;
string text = price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

Check.Eq(text, "1234.50", "two decimal places, no thousands separator");
''',
    ),
    dict(
        name="conversions4",
        hint="An implicit conversion happens automatically only when it cannot lose information. int to long is safe; long to int is not.",
        broken='''
// TODO: this does not compile. The conversion is narrowing, so it needs a cast.
long big = 5_000_000_000;
int small = big;

Check.That(small > 0, "the value survived");
''',
        fixed='''
long big = 5;
int small = (int)big;

Check.That(small > 0, "the value survived");
''',
    ),
]
