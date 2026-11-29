#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. Read the type on the left of the last line.
decimal unitPrice = 2.5m;
decimal quantity = 4;
decimal total = unitPrice * quantity * 1.2;

Check.Eq(total, 12m, "four units cost twelve");
