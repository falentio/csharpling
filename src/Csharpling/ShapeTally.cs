namespace Csharpling;

/// <summary>How many exercises of each shape the curriculum holds, so a skew is visible per gate run.</summary>
internal sealed class ShapeTally
{
    private readonly SortedDictionary<string, int> _counts = new(StringComparer.Ordinal);

    public void Add(string shape)
    {
        _counts.TryGetValue(shape, out var count);
        _counts[shape] = count + 1;
    }

    public override string ToString() =>
        string.Join(", ", _counts.Select(pair => $"{pair.Value} {pair.Key}"));
}
