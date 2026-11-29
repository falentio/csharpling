ROWS = [
    dict(
        name="enums1",
        hint="An enum member is reached through the enum's name, not through a bare identifier.",
        broken='''
// TODO: this does not compile. The member has to be qualified.
var colour = Red;

Check.That(colour == TrafficLight.Red, "red is red");

enum TrafficLight
{
    Red,
    Amber,
    Green,
}
''',
        fixed='''
var colour = TrafficLight.Red;

Check.That(colour == TrafficLight.Red, "red is red");

enum TrafficLight
{
    Red,
    Amber,
    Green,
}
''',
    ),
    dict(
        name="enums2",
        hint="An enum is not an int. Comparing the two needs a cast, and the cast is the bug worth seeing.",
        broken='''
// TODO: this does not compile. An enum value is not an int.
Colour colour = Colour.Green;
int order = colour;

Check.Eq(order, 2, "green comes third");

enum Colour
{
    Red,
    Amber,
    Green,
}
''',
        fixed='''
Colour colour = Colour.Green;
int order = (int)colour;

Check.Eq(order, 2, "green comes third");

enum Colour
{
    Red,
    Amber,
    Green,
}
''',
    ),
    dict(
        name="enums3",
        hint="A switch over an enum needs a case for every member, or a default. A missing case is a warning, and warnings are errors here.",
        broken='''
// TODO: this does not compile. The switch does not handle every member.
Colour colour = Colour.Green;

string instruction = colour switch
{
    Colour.Red => "stop",
    Colour.Amber => "wait",
};

Check.Eq(instruction, "go", "green means go");

enum Colour
{
    Red,
    Amber,
    Green,
}
''',
        fixed='''
Colour colour = Colour.Green;

string instruction = colour switch
{
    Colour.Red => "stop",
    Colour.Amber => "wait",
    Colour.Green => "go",
    _ => throw new ArgumentOutOfRangeException(nameof(colour)),
};

Check.Eq(instruction, "go", "green means go");

enum Colour
{
    Red,
    Amber,
    Green,
}
''',
    ),
]
