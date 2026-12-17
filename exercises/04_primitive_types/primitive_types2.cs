#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The type on the left cannot hold what is on the right.
double share = 0.5;

Check.Eq(share, 0.5, "half of a whole");
