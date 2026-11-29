#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

decimal unitPrice = 2.5m;
decimal quantity = 4;
decimal total = unitPrice * quantity * 1.2m;

Check.Eq(total, 12m, "four units cost twelve");
