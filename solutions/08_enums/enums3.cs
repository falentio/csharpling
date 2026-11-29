#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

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
