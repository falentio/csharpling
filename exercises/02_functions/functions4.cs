#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The caller's variable never changes.
int count = 0;
count = AddOne(count);

Check.Eq(count, 1, "count should be one after adding one");

int AddOne(int value)
{
    return value + 1;
}
