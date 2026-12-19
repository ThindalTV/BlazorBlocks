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
    /// <summary>At the left edge of the column.</summary>
    Left,

    /// <summary>In the middle of the column.</summary>
    Center,

    /// <summary>At the right edge of the column.</summary>
    Right,
}

/// <summary>The data of the Button block: a link that looks like a button. Saved with the type ID <c>bb.button</c>.</summary>
public class ButtonBlockModel : BaseBlockModel
{
    /// <summary>The text on the button.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Where the button goes. Only relative links and http, https, mailto and tel links are written to the page.</summary>
    public string? Url { get; set; }

    /// <summary>How the button looks.</summary>
    public ButtonStyle Style { get; set; } = ButtonStyle.Primary;

    /// <summary>Where the button sits in its column.</summary>
    public ButtonAlignment Alignment { get; set; } = ButtonAlignment.Left;

    /// <summary>Opens the link in a new tab, with <c>rel="noopener"</c>.</summary>
    public bool OpenInNewTab { get; set; }
}
