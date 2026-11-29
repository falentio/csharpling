namespace Csharpling;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == WorkerProtocol.Verb)
        {
            return Worker.Run();
        }

        if (args is ["--check-file", var path])
        {
            var repo = Repo.Locate(Environment.CurrentDirectory);
            var result = Checker.Create(repo).Check(Path.GetFullPath(path));
            Render(repo, result);
            return result.Passed ? 0 : 1;
        }

        Console.Error.WriteLine("usage: csharpling --check-file <path>");
        return 2;
    }

    private static void Render(Repo repo, CheckResult result)
    {
        switch (result)
        {
            case CheckResult.Pass:
                Console.WriteLine($"pass  {repo.ToRelative(Environment.CurrentDirectory)}");
                break;
            case CheckResult.CompileError error:
                foreach (var diagnostic in error.Diagnostics)
                {
                    Console.WriteLine($"{diagnostic.Path}({diagnostic.Line},{diagnostic.Column}): error {diagnostic.Id}: {diagnostic.Message}");
                }

                break;
            case CheckResult.RuntimeFailure failure:
                Console.WriteLine($"runtime {failure.Kind}: {failure.Detail.TrimEnd()}");
                break;
        }
    }
}
