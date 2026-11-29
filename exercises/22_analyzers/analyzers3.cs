#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The catch turns a specific failure into a useless one.
string text = "not a number";
int value = 0;

try
{
    value = int.Parse(text);
}
catch (Exception)
{
    throw new InvalidOperationException("something went wrong");
}

Check.Eq(value, -1, "a bad number reads as minus one");
