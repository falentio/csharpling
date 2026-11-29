namespace Csharpling;

/// <summary>One row of the full map: the path, whether it is done, and whether it is the current one.</summary>
internal sealed record MapRow(string Path, bool Done, bool Current);
