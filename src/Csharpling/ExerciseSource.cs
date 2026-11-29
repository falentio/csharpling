using System.Text;

namespace Csharpling;

/// <summary>
/// One exercise's source as the compiler must see it: the authored text, its repo-relative path, and
/// the same text with file-based-app directives blanked, so no diagnostic offset moves.
/// </summary>
internal sealed record ExerciseSource(string RelativePath, string Text)
{
    public static ExerciseSource Load(Repo repo, string absolutePath)
    {
        var authored = File.ReadAllText(absolutePath);
        return new ExerciseSource(repo.ToRelative(absolutePath), BlankFileDirectives(authored));
    }

    /// <summary>
    /// .NET 10 file-based apps may open with <c>#:project</c> or <c>#:property</c>; Roslyn answers CS9298.
    /// Blanking <c>#:</c> to <c>//</c> and the rest of the line to spaces makes the line a comment of
    /// exactly the original length, so every diagnostic keeps the column the learner sees.
    /// </summary>
    internal static string BlankFileDirectives(string text)
    {
        var buffer = new StringBuilder(text);
        var lineStart = 0;
        while (lineStart < buffer.Length)
        {
            var newline = buffer.ToString().IndexOf('\n', lineStart);
            var lineEnd = newline < 0 ? buffer.Length : newline;
            var contentEnd = lineEnd > lineStart && buffer[lineEnd - 1] == '\r' ? lineEnd - 1 : lineEnd;
            if (contentEnd - lineStart >= 2 && buffer[lineStart] == '#' && buffer[lineStart + 1] == ':')
            {
                buffer[lineStart] = '/';
                buffer[lineStart + 1] = '/';
                for (var index = lineStart + 2; index < contentEnd; index++)
                {
                    buffer[index] = ' ';
                }
            }

            lineStart = lineEnd + 1;
        }

        return buffer.ToString();
    }
}
