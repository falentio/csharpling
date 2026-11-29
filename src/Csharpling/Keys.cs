namespace Csharpling;

/// <summary>The named presses the loop reacts to. Anything not listed is dropped, not echoed as text.</summary>
internal enum SpecialKey
{
    None,
    Up,
    Down,
    PageUp,
    PageDown,
    Enter,
    Escape,
    Backspace,
}

/// <summary>
/// Keys from a terminal or a pipe. A piped run cannot use <c>Console.ReadKey</c>, so it reads lines
/// instead: a script that answers "n" drives the same loop from a different source. The character
/// contract is the one the shipped loop had, so a pipe that drove it still drives this.
///
/// The terminal path goes through <c>Console.ReadKey</c> rather than a raw byte pump. It decodes arrow
/// and paging sequences into key values, which deletes a CSI parser. <see cref="Terminal"/> snapshots
/// termios before the first read because that call leaves the pty at <c>-icanon -echo</c>.
/// </summary>
internal sealed class Keys
{
    private readonly bool _redirected = Console.IsInputRedirected;

    public bool IsRedirected => _redirected;

    public bool Available() => _redirected ? Console.In.Peek() >= 0 : Console.KeyAvailable;

    /// <summary>
    /// A whole line, for the one prompt that takes text. A pipe answers it with the line the script
    /// wrote, which is the contract the shipped loop had; reading it key by key from a pipe would eat
    /// the rest of the script one character at a time.
    /// </summary>
    public string? ReadLine()
    {
        if (!_redirected)
        {
            return null;
        }

        return Console.ReadLine();
    }

    /// <summary>The next press, or null at end of input.</summary>
    public Press? Read()
    {
        if (_redirected)
        {
            var line = Console.ReadLine();
            if (line is null)
            {
                return null;
            }

            foreach (var character in line)
            {
                if (!char.IsWhiteSpace(character))
                {
                    return Press.Of(char.ToLowerInvariant(character));
                }
            }

            return Press.Of('\n');
        }

        var key = Console.ReadKey(intercept: true);
        return key.Key switch
        {
            ConsoleKey.Escape => Press.Named(SpecialKey.Escape),
            ConsoleKey.Enter => Press.Named(SpecialKey.Enter),
            ConsoleKey.Backspace => Press.Named(SpecialKey.Backspace),
            ConsoleKey.UpArrow => Press.Named(SpecialKey.Up),
            ConsoleKey.DownArrow => Press.Named(SpecialKey.Down),
            ConsoleKey.PageUp => Press.Named(SpecialKey.PageUp),
            ConsoleKey.PageDown => Press.Named(SpecialKey.PageDown),
            _ => key.KeyChar switch
            {
                '\0' => null,
                // Once the runtime owns the terminal, Ctrl-C arrives as a key and not as a signal. The
                // loop reads it as a quit so the restore path always runs.
                '\u0003' => Press.Of('q'),
                var character => Press.Of(char.ToLowerInvariant(character)),
            },
        };
    }
}

/// <summary>
/// One press: a typed character or a named key. Two cases rather than a nullable char with magic
/// values, so the map's esc handler cannot mistake it for a letter.
/// </summary>
internal readonly record struct Press(char Character, SpecialKey Special)
{
    public static Press Of(char character) => new(character, SpecialKey.None);

    public static Press Named(SpecialKey key) => new('\0', key);

    public bool Is(SpecialKey key) => Special == key;

    public bool Is(char character) => Special == SpecialKey.None && Character == character;
}
