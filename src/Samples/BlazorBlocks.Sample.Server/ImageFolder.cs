namespace BlazorBlocks.Sample.Server;

/// <summary>Saves uploaded images in a folder. See docs/image-storage.md for what else a real app has to think about.</summary>
public sealed class ImageFolder(IWebHostEnvironment environment)
{
    public string Path { get; } = Directory.CreateDirectory(
        System.IO.Path.Combine(environment.ContentRootPath, "App_Data", "images")).FullName;

    /// <summary>Saves an image and returns its address, or null when the file is not a PNG, JPEG, GIF or WebP image.</summary>
    public async Task<string?> Save(Stream content, CancellationToken ct)
    {
        var header = new byte[12];
        var length = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        if (GetExtension(header) is not { } extension)
        {
            return null;
        }

        // A name of our own: the user's could overwrite a file, leave the folder or have another extension.
        var name = $"{Guid.NewGuid():N}{extension}";
        var path = System.IO.Path.Combine(Path, name);
        try
        {
            await using var file = File.Create(path);
            await file.WriteAsync(header.AsMemory(0, length), ct);
            await content.CopyToAsync(file, ct);
        }
        catch
        {
            File.Delete(path); // Too large, cancelled or disconnected: don't keep half a file.
            throw;
        }

        return $"/images/{name}";
    }

    private static string? GetExtension(byte[] header) => header switch
    {
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, ..] => ".png",
        [0xFF, 0xD8, 0xFF, ..] => ".jpg",
        [0x47, 0x49, 0x46, 0x38, ..] => ".gif",
        [0x52, 0x49, 0x46, 0x46, _, _, _, _, 0x57, 0x45, 0x42, 0x50, ..] => ".webp",
        _ => null,
    };
}

/// <summary>Gives the images that are uploaded in the editor to <see cref="ImageFolder"/>.</summary>
public sealed class FolderImageStore(ImageFolder folder) : IImageStore
{
    public async Task<string> Store(ImageUpload upload, CancellationToken ct) =>
        await folder.Save(upload.Content, ct)
        ?? throw new InvalidOperationException("The file is not an image of a supported type.");
}
