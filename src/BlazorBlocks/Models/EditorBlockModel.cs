using BlazorBlocks.Customization;

namespace BlazorBlocks.Models;

/// <summary>A block's place in a column.</summary>
public sealed class EditorBlockModel : BaseModel
{
    /// <summary>The block itself.</summary>
    public required BaseBlockModel Block { get; set; }
}
