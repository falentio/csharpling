namespace Csharpling;

/// <summary>The whole vocabulary of what checking one exercise can mean.</summary>
internal abstract record CheckResult
{
    public abstract bool Passed { get; }

    public sealed record Pass : CheckResult
    {
        public override bool Passed => true;
    }

    public sealed record CompileError(IReadOnlyList<Diagnostic> Diagnostics) : CheckResult
    {
        public override bool Passed => false;
    }

    public sealed record RuntimeFailure(RuntimeFailureKind Kind, string Detail) : CheckResult
    {
        public override bool Passed => false;

        public static RuntimeFailure Assertion(string message) => new(RuntimeFailureKind.Assertion, message);

        public static RuntimeFailure Error(string detail) => new(RuntimeFailureKind.Error, detail);
    }
}

internal enum RuntimeFailureKind
{
    /// <summary>The executed program ended without finishing: a hang, a crash, or a deliberate exit.</summary>
    Halted,

    /// <summary>A <c>Check</c> helper's assertion did not hold.</summary>
    Assertion,

    /// <summary>The program threw something the learner did not catch.</summary>
    Error,
}

/// <summary>A compiler diagnostic already reduced to the learner's terms.</summary>
internal sealed record Diagnostic(string Id, string Message, string Path, int Line, int Column);
