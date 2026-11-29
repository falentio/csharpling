#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int Sum(int upTo) => upTo == 0 ? 0 : upTo + Sum(upTo - 1);

Check.Eq(Sum(1), 1, "the sum of the numbers up to one");
Check.Eq(Sum(4), 10, "one plus two plus three plus four");
