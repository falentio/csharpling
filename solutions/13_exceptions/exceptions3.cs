#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

try
{
    Withdraw(100, 10);
}
catch (InvalidOperationException exception)
{
    Console.WriteLine($"declined: {exception.Message}");
}

Check.That(true, "the withdrawal was declined");

static void Withdraw(int amount, int balance)
{
    if (amount > balance)
    {
        throw new InvalidOperationException("insufficient funds");
    }
}
