namespace Csharpling;

/// <summary>
/// Key presses, from a terminal or from a pipe. A piped run cannot use <c>Console.ReadKey</c>, so it
/// reads lines instead — a script that answers "n" is the same loop with a different source.
/// </summary>
internal sealed class Keys
{
    private readonly bool _redirected = Console.IsInputRedirected;

    public bool IsRedirected => _redirected;

    public bool Available() => _redirected ? HasBufferedLine() : Console.KeyAvailable;

    /// <summary>The next key as a lower-case character, or null at end of input.</summary>
    public char? Read()
    {
        if (!_redirected)
        {
            return char.ToLowerInvariant(Console.ReadKey(intercept: true).KeyChar);
        }

        var line = Console.ReadLine();
        if (line is null)
        {
            return null;
        }

        foreach (var character in line)
        {
            if (!char.IsWhiteSpace(character))
            {
                return char.ToLowerInvariant(character);
            }
        }

        return '\n';
    }

    private static bool HasBufferedLine() => Console.In.Peek() >= 0;
}
