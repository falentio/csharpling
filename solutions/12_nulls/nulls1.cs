#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int? score = null;
int plain = score ?? 0;

Check.Eq(plain, 0, "no score means zero");
