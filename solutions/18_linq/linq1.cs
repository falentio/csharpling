#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int[] numbers = [1, 2, 3, 4];

var even = numbers.Where(number => number % 2 == 0);

Check.Eq(string.Join(",", even), "2,4", "the even numbers");
