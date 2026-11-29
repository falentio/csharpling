#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int? count = null;
int doubled = count.GetValueOrDefault() * 2;

Check.Eq(doubled, 0, "nothing counted is nothing doubled");
