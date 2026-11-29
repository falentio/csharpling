#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

Colour colour = Colour.Green;
int order = (int)colour;

Check.Eq(order, 2, "green comes third");

enum Colour
{
    Red,
    Amber,
    Green,
}
