namespace Csharpling;

/// <summary>Thrown when an exercise's assertion does not hold.</summary>
public sealed class CheckFailedException(string message) : Exception(message);

public static class Check
{
    public static void That(bool condition, string message)
    {
        if (!condition)
        {
            throw new CheckFailedException(message);
        }
    }

    public static void Eq<T>(T actual, T expected, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected))
        {
            throw new CheckFailedException(
                $"{message}{Environment.NewLine}  expected: {Describe(expected)}{Environment.NewLine}  actual:   {Describe(actual)}");
        }
    }

    private static string Describe<T>(T value) => value switch
    {
        null => "null",
        string s => $"\"{s}\"",
        _ => value.ToString() ?? "null",
    };
}
