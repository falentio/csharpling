#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int Square(int value) => value * value;

string input = "7";

Check.Eq(Square(int.Parse(input)), 49, "seven squared is 49");
