#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

Func<int, string> render = value => Describe(value.ToString());

Check.Eq(render(3), "3", "three described");

static string Describe(string value) => value;
