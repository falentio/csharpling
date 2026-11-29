ROWS = [
    dict(
        name="interfaces1",
        hint="A class that promises an interface has to implement every member of it, with a matching signature.",
        broken='''
// TODO: this does not compile. The class promises more than it delivers.
var speaker = new Dog();

Check.Eq(speaker.Speak(), "woof", "a dog speaks");

interface IAnimal
{
    string Speak();
}

sealed class Dog : IAnimal
{
    public string Bark() => "woof";
}
''',
        fixed='''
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
''',
    ),
    dict(
        name="interfaces2",
        hint="An interface's member belongs to the interface. Calling it through the class does not find it.",
        broken='''
// TODO: this does not compile. Say is not a member of Parrot, only of IAnimal.
var parrot = new Parrot();

Check.Eq(parrot.Say(), "hello", "the parrot talks");

interface IAnimal
{
    string Say();
}

sealed class Parrot : IAnimal
{
    string IAnimal.Say() => "hello";
}
''',
        fixed='''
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
''',
    ),
    dict(
        name="interfaces3",
        hint="Two classes that share an interface can be treated the same way. Anything beyond the interface needs a cast.",
        broken='''
// TODO: this does not compile. IAnimal has no Legs member.
IAnimal animal = new Spider();

Check.Eq(animal.Legs, 8, "a spider has eight legs");

interface IAnimal
{
    string Name { get; }
}

sealed class Spider : IAnimal
{
    public string Name => "spider";

    public int Legs => 8;
}
''',
        fixed='''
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
''',
    ),
    dict(
        name="interfaces4",
        hint="A default implementation runs only when the class does not provide its own. An empty override is still an override.",
        broken='''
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
''',
        fixed='''
IAnimal animal = new Cat();

Check.Eq(animal.Speak(), "generic noise", "the cat kept the default");

interface IAnimal
{
    string Speak() => "generic noise";
}

sealed class Cat : IAnimal
{
}
''',
    ),
]
