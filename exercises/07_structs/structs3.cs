#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. == on two class instances compares references unless the type says otherwise.
var left = new Money(5, "EUR");
var right = new Money(5, "EUR");

Check.That(left == right, "five euros is five euros");

sealed record Money(int Amount, string Currency);
