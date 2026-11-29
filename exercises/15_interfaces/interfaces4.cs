#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The class replaced the default with an empty string.
IAnimal animal = new Cat();

Check.Eq(animal.Speak(), "generic noise", "the cat kept the default");

interface IAnimal
{
    string Speak() => "generic noise";
}

sealed class Cat : IAnimal
{
    public string Speak() => "";
}
