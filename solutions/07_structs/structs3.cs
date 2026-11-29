#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var left = new Money(5, "EUR");
var right = new Money(5, "EUR");

Check.That(left == right, "five euros is five euros");

sealed record Money(int Amount, string Currency);
