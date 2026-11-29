using System.Text;

namespace Csharpling;

internal enum Tone
{
    Text,
    Dim,
    Strong,
    Good,
    Bad,
    Warn,
    Accent,
}

internal sealed class Palette(bool colored)
{
    public static Palette None { get; } = new(false);

    public static Palette Ansi { get; } = new(true);

    public bool Colored { get; } = colored;

    public string Code(Tone tone) => !Colored
        ? string.Empty
        : tone switch
        {
            Tone.Dim => "\u001b[2m",
            Tone.Strong => "\u001b[1m",
            Tone.Good => "\u001b[32m",
            Tone.Bad => "\u001b[31m",
            Tone.Warn => "\u001b[33m",
            Tone.Accent => "\u001b[36m",
            _ => "\u001b[0m",
        };
}

internal readonly record struct Span(string Text, Tone Tone = Tone.Text);

/// <summary>
/// One row as styled spans. Style stays out of the text, so the same row can be fitted to a width and
/// printed with or without colour from one composer.
/// </summary>
internal sealed record Line(IReadOnlyList<Span> Spans)
{
    public static readonly Line Blank = new([]);

    public int Width
    {
        get
        {
            var width = 0;
            foreach (var span in Spans)
            {
                width += span.Text.Length;
            }

            return width;
        }
    }

    public static Line Of(string text, Tone tone = Tone.Text) => new([new Span(text, tone)]);

    public static Line Join(params Span[] spans) => new(spans);

    public string PlainText
    {
        get
        {
            var text = new StringBuilder(Width);
            foreach (var span in Spans)
            {
                text.Append(span.Text);
            }

            return text.ToString();
        }
    }

    /// <summary>
    /// A row wider than the terminal wraps, and a wrapped row breaks the cursor arithmetic that keeps
    /// the block in place. A width of 0 means the surface does not wrap, so nothing is cut.
    /// </summary>
    public Line Fit(int width)
    {
        if (width <= 0 || Width <= width)
        {
            return this;
        }

        var limit = width - 1;
        var kept = new List<Span>(Spans.Count);
        var used = 0;
        foreach (var span in Spans)
        {
            if (used >= limit)
            {
                break;
            }

            var take = Math.Min(span.Text.Length, limit - used);
            kept.Add(span with { Text = span.Text[..take] });
            used += take;
        }

        kept.Add(new Span("\u2026", Tone.Dim));
        return new Line(kept);
    }

    public void AppendTo(StringBuilder output, Palette palette)
    {
        if (!palette.Colored)
        {
            foreach (var span in Spans)
            {
                output.Append(span.Text);
            }

            return;
        }

        var current = Tone.Text;
        foreach (var span in Spans)
        {
            if (span.Tone != current)
            {
                output.Append(palette.Code(span.Tone));
                current = span.Tone;
            }

            output.Append(span.Text);
        }

        output.Append(palette.Code(Tone.Text));
    }

    /// <summary>The styled bytes of this row, memoised per frame so a diff compares strings.</summary>
    public string Styled(Palette palette)
    {
        if (!palette.Colored)
        {
            return PlainText;
        }

        var text = new StringBuilder(Width + 16);
        AppendTo(text, palette);
        return text.ToString();
    }

    /// <summary>Wraps on newlines first, then on the character count: neither the terminal nor the caller wraps.</summary>
    public static IEnumerable<Line> Wrap(string text, int width, Tone tone)
    {
        foreach (var paragraph in text.Replace("\r\n", "\n").Split('\n'))
        {
            if (width <= 0 || paragraph.Length <= width)
            {
                yield return Of(paragraph, tone);
                continue;
            }

            for (var at = 0; at < paragraph.Length; at += width)
            {
                yield return Of(paragraph.Substring(at, Math.Min(width, paragraph.Length - at)), tone);
            }
        }
    }
}
