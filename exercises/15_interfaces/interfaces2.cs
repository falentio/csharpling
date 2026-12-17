#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. Say is not a member of Parrot, only of IAnimal.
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
