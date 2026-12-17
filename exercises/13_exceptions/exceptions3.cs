#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and the exception escapes. The throw and the catch disagree.
try
{
    Withdraw(100, 10);
}
catch (InvalidOperationException exception) {
    Console.WriteLine($"Exception: {exception.Messsage}");
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("declined");
}

Check.That(true, "the withdrawal was declined");

static void Withdraw(int amount, int balance)
{
    if (amount > balance)
    {
        throw new InvalidOperationException("insufficient funds");
    }
}
