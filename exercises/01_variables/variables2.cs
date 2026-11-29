#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string greeting = "hello";

Console.WriteLine(greeting);

Check.Eq(greeting, "hello", "greeting should be hello");
