#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string text = "not a number";
int value = 0;

try
{
    value = int.Parse(text);
}
catch (FormatException)
{
    value = -1;
}

Check.Eq(value, -1, "a bad number reads as minus one");
