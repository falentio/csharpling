#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. Look at the quotes.
char initial = "F";

Check.Eq(initial, 'F', "the initial is a single character");
