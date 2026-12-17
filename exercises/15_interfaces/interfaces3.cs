#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. IAnimal has no Legs member.
IAnimal animal = new Spider();

Check.Eq(animal.Legs, 8, "a spider has eight legs");

interface IAnimal
{
    string Name { get; }
    int Legs { get; }
}

sealed class Spider : IAnimal
{
    public string Name => "spider";

    public int Legs => 8;
}
