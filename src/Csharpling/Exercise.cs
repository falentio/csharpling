namespace Csharpling;

/// <summary>One catalog entry: the name the learner types, the topic directory, and its hint.</summary>
internal sealed record Exercise(string Name, string Directory, string Hint)
{
    public override string ToString() => $"{Directory}/{Name}";
}
