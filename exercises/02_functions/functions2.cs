#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. One argument has the wrong type.
int Square(int value) => value * value;

string input = "7";

Check.Eq(Square(input), 49, "seven squared is 49");
