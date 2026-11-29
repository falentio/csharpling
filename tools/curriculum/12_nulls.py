ROWS = [
    dict(
        name="nulls1",
        hint="A nullable value type is a different type from the value it may hold. Compare against null, not against a magic value.",
        broken='''
// TODO: this does not compile. The nullable is used as if it were the plain type.
int? score = null;
int plain = score;

Check.Eq(plain, 0, "no score means zero");
''',
        fixed='''
int? score = null;
int plain = score ?? 0;

Check.Eq(plain, 0, "no score means zero");
''',
    ),
    dict(
        name="nulls2",
        hint="Nullability is on. A reference that may be null has to be proved not-null before it is used.",
        broken='''
// TODO: this does not compile. Nullability is enabled, so the compiler sees the possible null.
string? name = null;
int length = name.Length;

Check.Eq(length, 0, "no name, no length");
''',
        fixed='''
string? name = null;
int length = name?.Length ?? 0;

Check.Eq(length, 0, "no name, no length");
''',
    ),
    dict(
        name="nulls3",
        hint="The null-forgiving operator does not check anything; it only silences the compiler. The throw still happens.",
        broken='''
// TODO: this compiles and throws. The bang only hides the warning.
string? name = null;
int length = name!.Length;

Check.Eq(length, 0, "no name, no length");
''',
        fixed='''
string? name = null;
int length = name?.Length ?? 0;

Check.Eq(length, 0, "no name, no length");
''',
    ),
    dict(
        name="nulls4",
        hint="Value on a nullable with no value throws. Anything that reads the value has to decide what absence means first.",
        broken='''
// TODO: this compiles and throws. There is no value in count, and Value refuses to invent one.
int? count = null;
int doubled = count.Value * 2;

Check.Eq(doubled, 0, "nothing counted is nothing doubled");
''',
        fixed='''
int? count = null;
int doubled = count.GetValueOrDefault() * 2;

Check.Eq(doubled, 0, "nothing counted is nothing doubled");
''',
    ),
]
