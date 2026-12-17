#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. Look at the operator inside the if.
int temperature = 30;

if (temperature == 30)
{
    Console.WriteLine("it is warm");
}

Check.Eq(temperature, 30, "the temperature must not change");
