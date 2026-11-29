#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int count = 0;
count = AddOne(count);

Check.Eq(count, 1, "count should be one after adding one");

int AddOne(int value) => value + 1;
