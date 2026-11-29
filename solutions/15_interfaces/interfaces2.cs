#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

IAnimal parrot = new Parrot();

Check.Eq(parrot.Say(), "hello", "the parrot talks");

interface IAnimal
{
    string Say();
}

sealed class Parrot : IAnimal
{
    string IAnimal.Say() => "hello";
}
