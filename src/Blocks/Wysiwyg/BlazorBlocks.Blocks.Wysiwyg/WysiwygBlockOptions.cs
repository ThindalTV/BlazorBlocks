namespace BlazorBlocks.Blocks.Wysiwyg;

/// <summary>
/// Settings of the rich text block. Set them in the callback of <see cref="WysiwygBlockBuilderExtensions.AddWysiwygBlock"/>;
/// each editor configuration has its own.
/// </summary>
public class WysiwygBlockOptions
{
    /// <summary>
    /// Where TinyMCE is loaded from. Defaults to the jsDelivr copy of the GPL build, version 7.9.3 (the first 7.9.x
    /// release with the fixes for GHSA-vg35-5wq7-3x7w, GHSA-v98h-vmpc-fpqv and GHSA-q742-qvgc-gc2f).
    /// <para>
    /// To avoid the CDN, host TinyMCE yourself (for example the contents of the <c>tinymce</c> npm package) and point
    /// this at its <c>tinymce.min.js</c>, such as <c>/lib/tinymce/tinymce.min.js</c>. The skins, icons, themes and the
    /// plugins the block uses (lists, link, image, table, code and autolink) are resolved next to that file, so keep
    /// the folder structure intact.
    /// </para>
    /// <para>
    /// Keep TinyMCE up to date: the editor loads the stored HTML as it is, so an outdated editor version is a risk.
    /// </para>
    /// </summary>
    public string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/tinymce@7.9.3/tinymce.min.js";

    /// <summary>
    /// The TinyMCE <c>license_key</c>. The default, "gpl", selects the open-source GPL license, which comes with
    /// GPL obligations for your application. For a commercial license, set the key you got from Tiny.
    /// </summary>
    public string LicenseKey { get; set; } = "gpl";

    /// <summary>Height of the editing area in pixels.</summary>
    public int Height { get; set; } = 320;
}
