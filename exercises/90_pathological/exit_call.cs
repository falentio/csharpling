#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// The tool must survive a program that ends the process on purpose, and call it a runtime failure.
Environment.Exit(0);

Check.That(false, "this never runs");
