#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and throws. There is no value in count, and Value refuses to invent one.
int? count = null;
int doubled = (count ?? 0) * 2;

Check.Eq(doubled, 0, "nothing counted is nothing doubled");
