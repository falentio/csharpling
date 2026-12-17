#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and the exception escapes. The catch names the wrong type.
string text = "not a number";
int value = 0;

try
{
    value = int.Parse(text);
}
catch (IOException)
{
    value = -1;
}
catch (FormatException)
{
    value = -1;
}

Check.Eq(value, -1, "a bad number reads as minus one");
