namespace BlazorBlocks;

/// <summary>Which image files the editor accepts.</summary>
public sealed class ImageUploadOptions
{
    internal ImageUploadOptions(long maxBytes, params string[] allowedTypes)
    {
        MaxBytes = maxBytes;
        AllowedTypes = [.. allowedTypes];
    }

    /// <summary>The largest file to accept, in bytes. 10 MB for an image store and 1 MB for embedded images unless changed.</summary>
    public long MaxBytes { get; set; }

    /// <summary>
    /// The MIME types to accept, such as <c>image/png</c>. PNG, JPEG, GIF and WebP unless changed, and SVG too for embedded images.
    /// <para>
    /// An image store doesn't accept SVG by default. An SVG file can contain scripts, which run with access to your site
    /// when the file is opened directly from its domain. Only add <c>image/svg+xml</c> if you serve such files from
    /// another domain, with a Content-Security-Policy that blocks scripts, or sanitized.
    /// </para>
    /// </summary>
    public IList<string> AllowedTypes { get; set; }
}
