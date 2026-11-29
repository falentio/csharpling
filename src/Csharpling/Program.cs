namespace Csharpling;

internal static class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (args.Length == 1 && args[0] == WorkerProtocol.Verb)
        {
            return Worker.Run();
        }

        var repo = Repo.Locate(Environment.CurrentDirectory);
        if (args.Length == 0)
        {
            return new LearnerLoop(repo).Run();
        }

        var command = args[0];
        var rest = args[1..];
        try
        {
            return command switch
            {
                "run" => Tool.Run(repo, rest),
                "list" => Tool.List(repo),
                "hint" => Tool.Hint(repo, rest),
                "solution" => Tool.Solution(repo, rest),
                "reset" => Tool.Reset(repo, rest),
                "check-all" => Tool.CheckAll(repo, rest),
                "doctor" => Tool.Doctor(repo),
                "__bench" => Tool.Bench(repo, rest),
                "__bench-tui" => TuiBench.Run(rest),
                "__tui-frames" => TuiReplay.Run(rest),
                "--help" or "-h" or "help" => Tool.Help(),
                _ when command.StartsWith("__", StringComparison.Ordinal) => Tool.Unknown(command),
                _ => Tool.Run(repo, args),
            };
        }
        catch (Exception exception) when (exception is CheckerException or SdkLayoutException or CatalogException or ExecutorException or WorkerProtocolException or ProgressException or PristineException)
        {
            Console.Error.WriteLine($"csharpling: {exception.Message}");
            return 2;
        }
    }
}
