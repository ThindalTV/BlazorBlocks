using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.TitleBlock;

/// <summary>The size of a title. The names are saved in the page JSON, so they never change.</summary>
public enum TitleSize
{
    /// <summary>The largest title, written as an <c>h1</c> element.</summary>
    Huge,

    /// <summary>A big title, written as an <c>h2</c> element.</summary>
    Big,

    /// <summary>A medium title, written as an <c>h3</c> element.</summary>
    Medium,

    /// <summary>A small title, written as an <c>h4</c> element.</summary>
    Small
}

/// <summary>The data of the Title block: a heading. Saved with the type ID <c>bb.title</c>.</summary>
public class TitleBlockModel : BaseBlockModel
{
    /// <summary>The size of the heading, which decides its heading level.</summary>
    public TitleSize TitleSize { get; set; } = TitleSize.Huge;

    /// <summary>The text of the heading.</summary>
    public string Title { get; set; } = string.Empty;
}
