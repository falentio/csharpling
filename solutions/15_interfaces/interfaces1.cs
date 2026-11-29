#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var speaker = new Dog();

Check.Eq(speaker.Speak(), "woof", "a dog speaks");

interface IAnimal
{
    string Speak();
}

sealed class Dog : IAnimal
{
    public string Speak() => "woof";
}
