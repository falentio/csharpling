#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The nullable is used as if it were the plain type.
int? score = null;
int plain = score ?? 0;

Check.Eq(plain, 0, "no score means zero");
