using System.Globalization;

namespace BlazorBlocks.Internals.Images;

/// <summary>What an editor configuration does with image files: the finished <see cref="ImageUploadOptions"/> and the store.</summary>
/// <param name="GetStore">Gets the app's image store, or null when images are embedded in the page.</param>
/// <param name="MaxBytes">The largest file to accept.</param>
/// <param name="AllowedTypes">The MIME types to accept, in lower case.</param>
internal sealed record ImageUploadSettings(Func<IServiceProvider, IImageStore>? GetStore, long MaxBytes, IReadOnlyList<string> AllowedTypes)
{
    private const int Kilobyte = 1024;
    private const int Megabyte = 1024 * Kilobyte;

    private const string Svg = "image/svg+xml";
    private static readonly string[] BitmapTypes = ["image/png", "image/jpeg", "image/gif", "image/webp"];

    public static ImageUploadSettings Embedded(Action<ImageUploadOptions>? configure = null) =>
        Create(null, new ImageUploadOptions(Megabyte, [.. BitmapTypes, Svg]), configure);

    public static ImageUploadSettings Stored(Func<IServiceProvider, IImageStore> getStore, Action<ImageUploadOptions>? configure) =>
        Create(getStore, new ImageUploadOptions(10 * Megabyte, BitmapTypes), configure);

    private static ImageUploadSettings Create(
        Func<IServiceProvider, IImageStore>? getStore, ImageUploadOptions options, Action<ImageUploadOptions>? configure)
    {
        configure?.Invoke(options);
        if (options.MaxBytes <= 0)
        {
            throw new ArgumentException($"{nameof(ImageUploadOptions.MaxBytes)} must be more than 0.", nameof(configure));
        }

        if (options.AllowedTypes is not { Count: > 0 })
        {
            throw new ArgumentException($"{nameof(ImageUploadOptions.AllowedTypes)} needs at least one type.", nameof(configure));
        }

        if (options.AllowedTypes.FirstOrDefault(t => !IsImageType(t)) is { } invalid)
        {
            throw new ArgumentException($"'{invalid}' is not an image type. Use full MIME types, such as image/png.", nameof(configure));
        }

        return new ImageUploadSettings(getStore, options.MaxBytes, [.. options.AllowedTypes.Select(t => t.ToLowerInvariant()).Distinct()]);
    }

    public bool Allows(string? contentType) => contentType is not null && AllowedTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase);

    /// <summary>True for a plain <c>image/...</c> type. Anything else must not end up in a <c>data:</c> address.</summary>
    public static bool IsImageType(string? contentType) =>
        contentType is not null
        && contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
        && contentType.Length > "image/".Length
        && contentType["image/".Length..].All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '+' or '-');

    /// <summary>The allowed types for people, for example "PNG, JPEG or SVG".</summary>
    public string DescribeTypes()
    {
        var names = AllowedTypes.Select(t => t switch
        {
            Svg => "SVG",
            "image/webp" => "WebP",
            _ => t["image/".Length..].ToUpperInvariant(),
        }).ToList();
        return names.Count == 1 ? names[0] : $"{string.Join(", ", names[..^1])} or {names[^1]}";
    }

    public static string DescribeSize(long bytes) => bytes switch
    {
        >= Megabyte => string.Create(CultureInfo.InvariantCulture, $"{bytes / (double)Megabyte:0.#} MB"),
        >= Kilobyte => $"{bytes / Kilobyte} KB",
        _ => $"{bytes} bytes",
    };
}
