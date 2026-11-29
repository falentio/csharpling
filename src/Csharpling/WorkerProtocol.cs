using System.Buffers.Binary;
using System.Text;

namespace Csharpling;

/// <summary>
/// The parent-to-worker frame: a length-prefixed image, a length-prefixed assembly path, then the
/// child's own stdin. Nothing else crosses, so the worker never needs an argument parser.
/// </summary>
internal static class WorkerProtocol
{
    internal const string Verb = "__run-exercise";

    /// <summary>How long a worker may sit between the bytes it is given before it is killed.</summary>
    internal const int ExecutionTimeoutSeconds = 10;

    public static void WriteFrame(Stream destination, string assemblyPath, byte[] image)
    {
        WriteString(destination, assemblyPath);
        WriteBytes(destination, image);
        destination.Flush();
    }

    public static void WriteResult(Stream destination, WorkerResult result)
    {
        WriteString(destination, result.Serialize());
        destination.Flush();
    }

    public static (string AssemblyPath, byte[] Image) ReadFrame(Stream source)
    {
        var assemblyPath = ReadString(source)
            ?? throw new WorkerProtocolException("no frame before stdin ended");
        var image = ReadBytes(source) ?? throw new WorkerProtocolException("frame ended before the image");
        return (assemblyPath, image);
    }

    public static WorkerResult? ReadResult(Stream source)
    {
        var text = ReadString(source);
        return text is null ? null : WorkerResult.Parse(text);
    }

    private static void WriteBytes(Stream destination, byte[] payload)
    {
        Span<byte> header = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(header, payload.Length);
        destination.Write(header);
        destination.Write(payload);
    }

    private static void WriteString(Stream destination, string value) =>
        WriteBytes(destination, Encoding.UTF8.GetBytes(value));

    private static byte[]? ReadBytes(Stream source)
    {
        Span<byte> header = stackalloc byte[4];
        if (source.ReadAtLeast(header, 4, throwOnEndOfStream: false) < 4)
        {
            return null;
        }

        var length = BinaryPrimitives.ReadInt32LittleEndian(header);
        if (length is < 0 or > 256 * 1024 * 1024)
        {
            throw new WorkerProtocolException($"frame length out of range: {length}");
        }

        var payload = new byte[length];
        if (source.ReadAtLeast(payload, length, throwOnEndOfStream: false) < length)
        {
            return null;
        }

        return payload;
    }

    private static string? ReadString(Stream source)
    {
        var bytes = ReadBytes(source);
        return bytes is null ? null : Encoding.UTF8.GetString(bytes);
    }
}

internal sealed class WorkerProtocolException(string message) : Exception(message);

/// <summary>What the worker saw the exercise's program do.</summary>
internal sealed record WorkerResult(string Kind, string Detail)
{
    public static WorkerResult Pass() => new("pass", "");

    public static WorkerResult Assertion(string message) => new("assertion", message);

    public static WorkerResult Error(string detail) => new("error", detail);

    public string Serialize() => Kind + "\n" + Detail;

    public static WorkerResult Parse(string text)
    {
        var separator = text.IndexOf('\n');
        var kind = separator < 0 ? text : text[..separator];
        var detail = separator < 0 ? "" : text[(separator + 1)..];
        return new WorkerResult(kind, detail);
    }
}
