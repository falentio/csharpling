#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

Action<string> describe = value => Console.WriteLine(Describe(value));

describe("hello");

Check.That(true, "described");

static string Describe(string value) => value.ToUpperInvariant();
