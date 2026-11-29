#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The declaration has no value to take a type from.
var answer;

answer = 42;

Check.Eq(answer, 42, "answer should be 42");
