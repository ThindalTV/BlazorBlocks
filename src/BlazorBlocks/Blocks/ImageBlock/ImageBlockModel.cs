using System.Text.Json.Serialization;
using BlazorBlocks.Customization;
using BlazorBlocks.Internals.Images;

namespace BlazorBlocks.Blocks.ImageBlock;

/// <summary>Where an <see cref="ImageBlockModel"/> gets its image from.</summary>
public enum ImageSourceMode
{
    /// <summary>The image is loaded from <see cref="ImageBlockModel.ImageUrl"/>.</summary>
    Url = 0,

    /// <summary>The image is stored inside the block as base64 and rendered as a <c>data:</c> URI.</summary>
    Embedded = 1,
}

/// <summary>The data of the Image block. Saved with the type ID <c>bb.image</c>.</summary>
public class ImageBlockModel : BaseBlockModel
{
    /// <summary>Whether the image is loaded from an address or stored inside the block.</summary>
    public ImageSourceMode Source { get; set; } = ImageSourceMode.Url;
    /// <summary>The address of the image. Used when <see cref="Source"/> is <see cref="ImageSourceMode.Url"/>.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>The image bytes as base64. Only used when <see cref="Source"/> is <see cref="ImageSourceMode.Embedded"/>.</summary>
    public string? EmbeddedData { get; set; }

    /// <summary>The MIME type of <see cref="EmbeddedData"/>, for example <c>image/png</c>.</summary>
    public string? EmbeddedContentType { get; set; }

    /// <summary>Describes the image for people who can't see it. Leave it empty for an image that is only decoration.</summary>
    public string? AltText { get; set; } = string.Empty;

    /// <summary>Text shown below the image, or null for none.</summary>
    public string? Caption { get; set; }

    /// <summary>
    /// Where the image links to, or null for no link. Links that could run script, such as <c>javascript:</c>, are kept
    /// here but never written to the page.
    /// </summary>
    public string? LinkUrl { get; set; }

    /// <summary>The height of the image in pixels, or null to use the image's own height.</summary>
    public int? Height { get; set; }

    /// <summary>The value for the <c>src</c> attribute, or null when the block has no usable image.</summary>
    [JsonIgnore]
    public string? ResolvedSource => Source == ImageSourceMode.Embedded
        ? ToDataUri(EmbeddedContentType, EmbeddedData)
        : (string.IsNullOrEmpty(ImageUrl) ? null : ImageUrl);

    /// <summary>Builds a <c>data:</c> URI, or returns null when the type is not an image type or there is no data.</summary>
    internal static string? ToDataUri(string? contentType, string? base64) =>
        ImageUploadSettings.IsImageType(contentType) && !string.IsNullOrEmpty(base64)
            ? $"data:{contentType!.ToLowerInvariant()};base64,{base64}"
            : null;

    /// <summary>
    /// Puts an image inside the block, as base64, and switches to <see cref="ImageSourceMode.Embedded"/>. The size is not
    /// limited here, but the image becomes a third larger and is part of the saved JSON.
    /// </summary>
    /// <param name="contentType">The MIME type, for example <c>image/png</c>.</param>
    /// <param name="bytes">The contents of the image file.</param>
    /// <exception cref="ArgumentException">The type is not an image type.</exception>
    public void SetEmbeddedImage(string contentType, ReadOnlySpan<byte> bytes)
    {
        if (!ImageUploadSettings.IsImageType(contentType))
        {
            throw new ArgumentException($"'{contentType}' is not an image type.", nameof(contentType));
        }

        EmbeddedContentType = contentType.ToLowerInvariant();
        EmbeddedData = Convert.ToBase64String(bytes);
        Source = ImageSourceMode.Embedded;
    }

    /// <summary>Uses the image at an address, and drops an embedded image so that the page doesn't keep its weight.</summary>
    internal void ReplaceWithUrl(string url)
    {
        ImageUrl = url;
        EmbeddedContentType = null;
        EmbeddedData = null;
        Source = ImageSourceMode.Url;
    }
}
