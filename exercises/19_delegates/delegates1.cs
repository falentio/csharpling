#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. Describe returns a string and the Action has nowhere to put it.
Action<string> describe = v => Describe(v);

describe("hello");

Check.That(true, "described");

static string Describe(string value) => value.ToUpperInvariant();
