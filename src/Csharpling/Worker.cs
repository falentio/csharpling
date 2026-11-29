using System.Reflection;
using System.Runtime.Loader;
using System.Text;

namespace Csharpling;

/// <summary>
/// The child end of the check: load the image the parent sent, run it, report one result. This process
/// is disposable — a hang, a stack overflow, or <c>Environment.Exit</c> kills the worker, not the tool.
/// </summary>
internal static class Worker
{
    public static int Run()
    {
        using var stdin = Console.OpenStandardInput();
        var (assemblyPath, image) = WorkerProtocol.ReadFrame(stdin);

        using (var stdout = Console.OpenStandardOutput())
        {
            using var captured = new StreamWriter(new MemoryStream(), new UTF8Encoding(false));
            var originalOut = Console.Out;
            var originalError = Console.Error;
            Console.SetOut(captured);
            Console.SetError(captured);
            try
            {
                Execute(assemblyPath, image, stdout);
            }
            finally
            {
                Console.SetOut(originalOut);
                Console.SetError(originalError);
            }
        }

        return 0;
    }

    private static void Execute(string assemblyPath, byte[] image, Stream stdout)
    {
        var context = new AssemblyLoadContext("csharpling-exercise", isCollectible: true);
        var assemblyStream = new MemoryStream(image, writable: false);
        try
        {
            var assembly = context.LoadFromStream(assemblyStream);
            var entryPoint = assembly.EntryPoint
                ?? throw new MissingEntryPointException("the exercise defines no entry point");

            var arguments = entryPoint.GetParameters().Length == 1 ? new object?[] { Array.Empty<string>() } : [];
            try
            {
                entryPoint.Invoke(null, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null);
                WorkerProtocol.WriteResult(stdout, WorkerResult.Pass());
            }
            catch (Exception exception) when (IsAssertion(exception))
            {
                WorkerProtocol.WriteResult(stdout, WorkerResult.Assertion(exception.Message));
            }
            catch (Exception exception)
            {
                WorkerProtocol.WriteResult(stdout, WorkerResult.Error(Describe(exception)));
            }
        }
        finally
        {
            context.Unload();
        }
    }

    private static bool IsAssertion(Exception exception) =>
        exception.GetType().FullName == "Csharpling.CheckFailedException";

    private static string Describe(Exception exception)
    {
        var builder = new StringBuilder();
        builder.Append(exception.GetType().FullName).Append(": ").Append(exception.Message);
        var frames = (exception.StackTrace ?? "").Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        foreach (var frame in frames.Take(4))
        {
            builder.Append(Environment.NewLine).Append(frame.Trim());
        }

        return builder.ToString();
    }
}

internal sealed class MissingEntryPointException(string message) : Exception(message);
