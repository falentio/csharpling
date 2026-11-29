#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: fix the compile error. Something is used before it exists.
Console.WriteLine(greeting);

string greeting = "hello";

Check.Eq(greeting, "hello", "greeting should be hello");
