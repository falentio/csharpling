ROWS = [
    dict(
        name="if1",
        hint="A condition has to be a bool. One equals sign assigns; two compare.",
        broken='''
// TODO: this does not compile. Look at the operator inside the if.
int temperature = 30;

if (temperature = 30)
{
    Console.WriteLine("it is warm");
}

Check.Eq(temperature, 30, "the temperature must not change");
''',
        fixed='''
int temperature = 30;

if (temperature == 30)
{
    Console.WriteLine("it is warm");
}

Check.Eq(temperature, 30, "the temperature must not change");
''',
    ),
    dict(
        name="if2",
        hint="Read the two halves of the condition and ask whether any number can satisfy both at once.",
        broken='''
// TODO: this compiles and the branch never runs. Something is wrong with the condition.
int age = 20;
string category = "neither";

if (age >= 18 && age < 13)
{
    category = "out of school or working";
}

Check.Eq(category, "out of school or working", "twenty is an adult or a child, never neither");
''',
        fixed='''
int age = 20;
string category = "neither";

if (age >= 18 || age < 13)
{
    category = "out of school or working";
}

Check.Eq(category, "out of school or working", "twenty is an adult or a child, never neither");
''',
    ),
    dict(
        name="if3",
        hint="Conditions are tested top to bottom and the first match wins. Put the narrower test first.",
        broken='''
// TODO: this compiles and fails. Order decides which branch a score hits.
int score = 95;
string grade = "";

if (score >= 60)
{
    grade = "pass";
}
else if (score >= 90)
{
    grade = "distinction";
}

Check.Eq(grade, "distinction", "95 out of 100 is a distinction");
''',
        fixed='''
int score = 95;
string grade = "";

if (score >= 90)
{
    grade = "distinction";
}
else if (score >= 60)
{
    grade = "pass";
}
else
{
    grade = "fail";
}

Check.Eq(grade, "distinction", "95 out of 100 is a distinction");
''',
    ),
]
