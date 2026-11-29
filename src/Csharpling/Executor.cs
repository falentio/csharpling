using System.Diagnostics;
using System.Text;

namespace Csharpling;

/// <summary>
/// The parent end of the check: one child process per run, fed a length-prefixed image, read back
/// with a deadline. A silent child is killed and reported, never joined.
/// </summary>
internal sealed class Executor(string executablePath, IReadOnlyList<string>? prefixArguments = null)
{
    public CheckResult Execute(byte[] image)
    {
        var startInfo = new ProcessStartInfo(executablePath)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (var argument in prefixArguments ?? [])
        {
            startInfo.ArgumentList.Add(argument);
        }

        startInfo.ArgumentList.Add(WorkerProtocol.Verb);
        startInfo.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";

        using var process = Process.Start(startInfo)
            ?? throw new ExecutorException($"could not start the worker at {executablePath}");

        var stderr = new StringBuilder();
        process.ErrorDataReceived += (_, args) =>
        {
            if (args.Data is { Length: > 0 } line)
            {
                lock (stderr)
                {
                    stderr.AppendLine(line);
                }
            }
        };
        process.BeginErrorReadLine();

        try
        {
            WorkerProtocol.WriteFrame(process.StandardInput.BaseStream, executablePath, image);
        }
        catch (IOException exception)
        {
            return CheckResult.RuntimeFailure.Error($"the worker closed its input: {exception.Message}");
        }

        var reply = Task.Run(() =>
        {
            try
            {
                return WorkerProtocol.ReadResult(process.StandardOutput.BaseStream);
            }
            catch (Exception exception) when (exception is IOException or WorkerProtocolException)
            {
                return null;
            }
        });

        if (!reply.Wait(TimeSpan.FromSeconds(WorkerProtocol.ExecutionTimeoutSeconds)))
        {
            Kill(process);
            return CheckResult.RuntimeFailure.Error(
                $"the exercise did not finish within {WorkerProtocol.ExecutionTimeoutSeconds}s and was stopped");
        }

        var result = reply.Result;
        Kill(process);
        if (result is null)
        {
            var detail = stderr.ToString().Trim();
            return CheckResult.RuntimeFailure.Error(
                string.IsNullOrEmpty(detail)
                    ? "the exercise ended without reporting a result (Environment.Exit or an unhandled fatal error)"
                    : detail);
        }

        return result.Kind switch
        {
            "pass" => new CheckResult.Pass(),
            "assertion" => CheckResult.RuntimeFailure.Assertion(result.Detail),
            _ => CheckResult.RuntimeFailure.Error(result.Detail),
        };
    }

    private static void Kill(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (InvalidOperationException)
        {
            // The child exited between the check and the kill; nothing left to stop.
        }
    }
}

internal sealed class ExecutorException(string message) : Exception(message);
