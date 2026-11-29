#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

IAnimal animal = new Spider();

Check.Eq(((Spider)animal).Legs, 8, "a spider has eight legs");

interface IAnimal
{
    string Name { get; }
}

sealed class Spider : IAnimal
{
    public string Name => "spider";

    public int Legs => 8;
}
