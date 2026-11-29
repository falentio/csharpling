#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int value = int.TryParse("abc", out var parsed) ? parsed : 0;

Check.Eq(value, 0, "unparseable text reads as zero");
