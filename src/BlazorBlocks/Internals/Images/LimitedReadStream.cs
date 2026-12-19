namespace BlazorBlocks.Internals.Images;

/// <summary>
/// Reads a file that comes from the browser and stops at a limit. The size the browser reports isn't enough to go on,
/// because it can be wrong.
/// </summary>
/// <param name="inner">The file. Disposed together with this stream.</param>
/// <param name="maxBytes">The most bytes that may be read.</param>
/// <param name="onRead">Called with the total number of bytes after every read.</param>
internal sealed class LimitedReadStream(Stream inner, long maxBytes, Action<long> onRead) : Stream
{
    private long _total;

    /// <summary>True once the limit has been passed. A store may hide the exception, so this is what counts.</summary>
    public bool LimitExceeded { get; private set; }

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => _total;
        set => throw new NotSupportedException();
    }

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        ThrowIfLimitExceeded();
        var read = await inner.ReadAsync(buffer, cancellationToken);
        _total += read;
        LimitExceeded = _total > maxBytes;
        ThrowIfLimitExceeded();
        onRead(_total);
        return read;
    }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
        ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

    public override int Read(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException("The file is sent by the browser, so it can only be read with asynchronous methods.");

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override void Flush() { }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            inner.Dispose();
        }

        base.Dispose(disposing);
    }

    private void ThrowIfLimitExceeded()
    {
        if (LimitExceeded)
        {
            throw new IOException($"The file is larger than {maxBytes} bytes.");
        }
    }
}
