#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. A double does not become an int without a cast.
double measurement = 3.99;
int whole = (int)measurement;

Check.Eq(whole, 3, "the cast drops the fraction");
