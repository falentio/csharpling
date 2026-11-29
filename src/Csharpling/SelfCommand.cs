namespace Csharpling;

/// <summary>Path plus any leading arguments needed to start this tool again as a worker.</summary>
internal sealed record SelfCommand(string FileName, IReadOnlyList<string> PrefixArguments)
{
    public static SelfCommand Resolve()
    {
        var processPath = Environment.ProcessPath
            ?? throw new ExecutorException("Environment.ProcessPath is unavailable; cannot re-execute the worker");
        var isMuxer = Path.GetFileNameWithoutExtension(processPath).Equals("dotnet", StringComparison.OrdinalIgnoreCase);
        if (!isMuxer)
        {
            return new SelfCommand(processPath, []);
        }

        var assembly = typeof(SelfCommand).Assembly.Location;
        if (string.IsNullOrEmpty(assembly))
        {
            throw new ExecutorException("the tool was started from the dotnet muxer with no assembly path");
        }

        return new SelfCommand(processPath, [assembly]);
    }
}
