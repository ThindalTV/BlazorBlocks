namespace BlazorBlocks;

/// <summary>
/// Thrown when saved JSON cannot be loaded: it is not valid JSON, it does not follow the BlazorBlocks format, or it was
/// saved by a newer version of BlazorBlocks. The message says what is wrong and where.
/// </summary>
public sealed class BlazorBlocksFormatException : FormatException
{
    internal BlazorBlocksFormatException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}
