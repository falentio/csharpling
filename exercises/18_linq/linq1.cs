#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The predicate picks the wrong half.
int[] numbers = [1, 2, 3, 4];

var even = numbers.Where(number => number % 2 == 1);

Check.Eq(string.Join(",", even), "2,4", "the even numbers");
