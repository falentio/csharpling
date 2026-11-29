#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int answer = 42;

Check.Eq(answer, 42, "answer should be 42");
