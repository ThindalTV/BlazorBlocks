using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.RawTextBlock;

/// <summary>
/// The data of the Raw Text block. Saved with the type ID <c>bb.raw-text</c>. The content is written to the page
/// exactly as it is, without encoding or sanitizing.
/// </summary>
public class RawTextBlockModel : BaseBlockModel
{
    /// <summary>The text or HTML to publish, exactly as written.</summary>
    public string Content { get; set; } = string.Empty;
}
