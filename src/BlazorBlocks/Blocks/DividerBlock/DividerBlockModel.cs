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
    /// <summary>A little room around the line, or a short space.</summary>
    Small,

    /// <summary>A medium amount of room.</summary>
    Medium,

    /// <summary>A lot of room.</summary>
    Large,
}

/// <summary>The data of the Divider block: a line or empty space. Saved with the type ID <c>bb.divider</c>.</summary>
public class DividerBlockModel : BaseBlockModel
{
    /// <summary>Whether to show a line or empty space.</summary>
    public DividerKind Kind { get; set; } = DividerKind.Line;

    /// <summary>How much room the divider takes.</summary>
    public DividerSize Size { get; set; } = DividerSize.Medium;
}
