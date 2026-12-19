using System.Text;

namespace BlazorBlocks.Blocks.Wysiwyg;

/// <summary>
/// Puts content together again that arrives in parts. With interactive server rendering, a message from the browser may be
/// 32 KB by default, and a larger one closes the connection.
/// </summary>
/// <param name="maxLength">The most characters to accept, so that a browser can't fill the server's memory.</param>
internal sealed class ContentParts(int maxLength)
{
    public const int DefaultMaxLength = 10_000_000;

    private readonly StringBuilder _received = new();
    private int _next;

    /// <summary>True when the content that is being received, or was received last, is longer than allowed.</summary>
    public bool TooLong { get; private set; }

    /// <summary>
    /// Adds a part. Part 0 always starts over, because the parts before it may be what was left of content that got lost
    /// together with the connection.
    /// </summary>
    /// <returns>The content when this was its last part and no part is missing, otherwise null.</returns>
    public string? Add(string part, int index, int count)
    {
        if (index == 0)
        {
            Clear();
            TooLong = false;
        }

        if (index != _next || TooLong)
        {
            return null;
        }

        if (part.Length > maxLength - _received.Length)
        {
            Clear();
            TooLong = true;
            return null;
        }

        _received.Append(part);
        _next++;
        if (_next < count)
        {
            return null;
        }

        var content = _received.ToString();
        Clear();
        return content;
    }

    private void Clear()
    {
        _received.Clear();
        _received.Capacity = 0;
        _next = 0;
    }
}
