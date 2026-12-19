using BlazorBlocks.Blocks;

namespace BlazorBlocks.Internals.Images;

internal static class ImageStoreExtensions
{
    /// <summary>Stores an image and checks the address the store returns.</summary>
    /// <exception cref="InvalidOperationException">The store returned something that can't be used as the address of an image.</exception>
    public static async Task<string> StoreAndCheck(this IImageStore store, Stream content, string fileName, string contentType, CancellationToken ct)
    {
        var url = await store.Store(
            new ImageUpload
            {
                Content = content,
                // Browsers leave out the folder, but a tampered one could send it and try to escape the app's folder.
                FileName = fileName[(fileName.LastIndexOfAny(['/', '\\']) + 1)..],
                ContentType = contentType.ToLowerInvariant(),
            },
            ct);

        return CleanUrl(url) ?? throw new InvalidOperationException(
            $"{store.GetType().Name} returned '{url}', which is not a relative, http or https address.");
    }

    private static string? CleanUrl(string? url) =>
        SafeLink.Clean(url) is { } clean
        && !clean.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase)
        && !clean.StartsWith("tel:", StringComparison.OrdinalIgnoreCase)
            ? clean
            : null;
}
