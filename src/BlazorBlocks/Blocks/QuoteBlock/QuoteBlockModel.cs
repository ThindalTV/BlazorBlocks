using System.Text.Json.Serialization;
using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.QuoteBlock;

/// <summary>The data of the Quote block. Saved with the type ID <c>bb.quote</c>.</summary>
public class QuoteBlockModel : BaseBlockModel
{
    /// <summary>The quoted text. Line breaks are kept when the block is rendered.</summary>
    public string Quote { get; set; } = string.Empty;

    /// <summary>Who said it. Optional.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Attribution { get; set; }

    /// <summary>The title of the work or page the quote comes from. Optional.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Source { get; set; }

    /// <summary>A link to the source. Only used when it is relative or uses http, https, mailto or tel.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SourceUrl { get; set; }
}
