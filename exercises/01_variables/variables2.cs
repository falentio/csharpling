#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: fix the compile error. Something is used before it exists.
string greeting = "hello";

Console.WriteLine(greeting);

Check.Eq(greeting, "hello", "greeting should be hello");
