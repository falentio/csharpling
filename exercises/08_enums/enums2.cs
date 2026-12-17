#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. An enum value is not an int.
Colour colour = Colour.Green;
int order = (int)colour;

Check.Eq(order, 2, "green comes third");

enum Colour
{
    Red,
    Amber,
    Green,
}
