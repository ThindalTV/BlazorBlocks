namespace BlazorBlocks.Blocks;

/// <summary>Decides which links blocks may write to the page.</summary>
internal static class SafeLink
{
    private static readonly string[] AllowedSchemes = ["http", "https", "mailto", "tel"];

    /// <summary>
    /// Returns the link when it is relative or uses an allowed scheme, and null when it is empty or could run script,
    /// as <c>javascript:</c> and <c>data:</c> links can.
    /// </summary>
    public static string? Clean(string? url)
    {
        // Browsers ignore control characters and surrounding spaces when they read the scheme, so "java\nscript:" must not pass.
        var cleaned = new string([.. (url ?? string.Empty).Where(c => !char.IsControl(c))]).Trim();
        if (cleaned.Length == 0)
        {
            return null;
        }

        var end = cleaned.IndexOfAny([':', '/', '?', '#']);
        var hasScheme = end >= 0 && cleaned[end] == ':';
        return !hasScheme || AllowedSchemes.Contains(cleaned[..end], StringComparer.OrdinalIgnoreCase) ? cleaned : null;
    }
}
