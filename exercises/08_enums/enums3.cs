#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The switch does not handle every member.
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
