namespace BlazorBlocks;

/// <summary>An image file that the user has chosen in the editor. Passed to <see cref="IImageStore.Store"/>.</summary>
public sealed class ImageUpload
{
    /// <summary>
    /// The bytes of the file. Can be read once, from start to end, with asynchronous methods only. Reading throws when
    /// the file is larger than the configured limit. Valid until <see cref="IImageStore.Store"/> has finished.
    /// </summary>
    public required Stream Content { get; init; }

    /// <summary>The name of the file on the user's computer, without folders. Don't use it as the name to store the file under.</summary>
    public required string FileName { get; init; }

    /// <summary>
    /// The MIME type in lower case, one of the allowed types. The browser derives it from the file name, so it doesn't
    /// prove what the file contains.
    /// </summary>
    public required string ContentType { get; init; }
}
