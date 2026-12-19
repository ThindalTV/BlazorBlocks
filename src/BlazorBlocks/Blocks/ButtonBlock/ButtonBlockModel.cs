using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.ButtonBlock;

/// <summary>How a button looks. The names are saved in the page JSON, so they never change.</summary>
public enum ButtonStyle
{
    /// <summary>A filled button, for the main action.</summary>
    Primary,

    /// <summary>A quieter, outlined button.</summary>
    Secondary,
}

/// <summary>Where a button sits in its column. The names are saved in the page JSON, so they never change.</summary>
public enum ButtonAlignment
{
    Left,
    Center,
    Right,
}

public class ButtonBlockModel : BaseBlockModel
{
    /// <summary>The text on the button.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Where the button goes. Only relative links and http, https, mailto and tel links are written to the page.</summary>
    public string? Url { get; set; }

    public ButtonStyle Style { get; set; } = ButtonStyle.Primary;

    public ButtonAlignment Alignment { get; set; } = ButtonAlignment.Left;

    /// <summary>Opens the link in a new tab, with <c>rel="noopener"</c>.</summary>
    public bool OpenInNewTab { get; set; }
}
