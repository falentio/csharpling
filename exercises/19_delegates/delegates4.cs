#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The method takes a string, and the delegate passes an int.
Func<int, string> render = i => Describe(i.ToString());

Check.Eq(render(3), "3", "three described");

static string Describe(string value) => value;
