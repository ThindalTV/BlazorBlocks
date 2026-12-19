namespace BlazorBlocks;

/// <summary>
/// Stores images that are uploaded in the editor, for example on disk, in blob storage or through an API of the app.
/// Register it with <see cref="BlazorBlocksBuilder.AddImageStore{TStore}"/>.
/// </summary>
public interface IImageStore
{
    /// <summary>Stores an image and returns the address it can be loaded from.</summary>
    /// <param name="upload">The file. Everything in it comes from the browser, so check it before it is trusted.</param>
    /// <param name="ct">Cancelled when the user picks another file, or when the block's editor is removed from the page.</param>
    /// <returns>
    /// An <c>http</c> or <c>https</c> address, or one that is relative to the site, such as <c>/images/3f2a.png</c>.
    /// It is saved with the page, so it must keep working.
    /// </returns>
    /// <remarks>
    /// Throw an exception when the image can't be stored. The user keeps the previous image, sees a general message and
    /// can try again. The exception is logged and never shown.
    /// </remarks>
    Task<string> Store(ImageUpload upload, CancellationToken ct);
}
