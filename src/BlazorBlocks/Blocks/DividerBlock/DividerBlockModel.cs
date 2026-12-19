using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.DividerBlock;

/// <summary>What a divider shows. The names are saved in the page JSON, so they never change.</summary>
public enum DividerKind
{
    /// <summary>A horizontal line.</summary>
    Line,

    /// <summary>Empty space.</summary>
    Space,
}

/// <summary>How much room a divider takes. The names are saved in the page JSON, so they never change.</summary>
public enum DividerSize
{
    Small,
    Medium,
    Large,
}

public class DividerBlockModel : BaseBlockModel
{
    public DividerKind Kind { get; set; } = DividerKind.Line;

    public DividerSize Size { get; set; } = DividerSize.Medium;
}
