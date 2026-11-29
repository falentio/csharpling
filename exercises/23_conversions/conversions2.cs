#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. The text is not a number.
int value = int.Parse("abc");

Check.Eq(value, 0, "unparseable text reads as zero");
