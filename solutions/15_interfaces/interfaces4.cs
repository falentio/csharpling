#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

IAnimal animal = new Cat();

Check.Eq(animal.Speak(), "generic noise", "the cat kept the default");

interface IAnimal
{
    string Speak() => "generic noise";
}

sealed class Cat : IAnimal
{
}
