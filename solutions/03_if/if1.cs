#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int temperature = 30;

if (temperature == 30)
{
    Console.WriteLine("it is warm");
}

Check.Eq(temperature, 30, "the temperature must not change");
