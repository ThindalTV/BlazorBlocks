// Razor components are generated from .razor files, which cannot carry XML documentation on the class itself.
// The empty partial declarations below hold it. They add no code.

namespace BlazorBlocks
{
    /// <summary>
    /// The page editor. Shows the groups, columns and blocks of a <see cref="BlazorBlocksModel"/> and lets the user change
    /// them. It needs interactivity, so on a Blazor Web App put it on a page with an interactive render mode.
    /// Link <c>_content/BlazorBlocks/blazorblocks-editor.css</c> for its styles.
    /// </summary>
    public partial class BlazorBlocksEditor;
}

namespace BlazorBlocks.Blocks.ButtonBlock
{
    /// <summary>The editor of the Button block.</summary>
    public partial class ButtonBlockEditor;

    /// <summary>Writes the Button block to the page as a link with button styling.</summary>
    public partial class ButtonBlockRenderer;
}

namespace BlazorBlocks.Blocks.DividerBlock
{
    /// <summary>The editor of the Divider block.</summary>
    public partial class DividerBlockEditor;

    /// <summary>Writes the Divider block to the page as a horizontal rule or an empty element.</summary>
    public partial class DividerBlockRenderer;
}

namespace BlazorBlocks.Blocks.ImageBlock
{
    /// <summary>The editor of the Image block, with address, upload, alternative text, caption and link fields.</summary>
    public partial class ImageBlockEditor;

    /// <summary>Writes the Image block to the page as an <c>img</c> element, with an optional link and caption.</summary>
    public partial class ImageBlockRenderer;
}

namespace BlazorBlocks.Blocks.QuoteBlock
{
    /// <summary>The editor of the Quote block.</summary>
    public partial class QuoteBlockEditor;

    /// <summary>Writes the Quote block to the page as a figure with a block quote and an optional caption.</summary>
    public partial class QuoteBlockRenderer;
}

namespace BlazorBlocks.Blocks.RawTextBlock
{
    /// <summary>The editor of the Raw Text block.</summary>
    public partial class RawTextBlockEditor;

    /// <summary>Writes the Raw Text block to the page without encoding or sanitizing it.</summary>
    public partial class RawTextBlockRenderer;
}

namespace BlazorBlocks.Blocks.SvgBlock
{
    /// <summary>The editor of the SVG block.</summary>
    public partial class SvgBlockEditor;

    /// <summary>Writes the sanitized markup of the SVG block to the page.</summary>
    public partial class SvgBlockRenderer;
}

namespace BlazorBlocks.Blocks.TitleBlock
{
    /// <summary>The editor of the Title block.</summary>
    public partial class TitleBlockEditor;

    /// <summary>Writes the Title block to the page as an <c>h1</c>, <c>h2</c>, <c>h3</c> or <c>h4</c> element.</summary>
    public partial class TitleBlockRenderer;
}

namespace BlazorBlocks.Blocks.UnknownBlock
{
    /// <summary>Shows the placeholder for a block that the editor configuration does not have.</summary>
    public partial class UnknownBlockEditor;
}

namespace BlazorBlocks.Blocks.VideoBlock
{
    /// <summary>The editor of the Video block.</summary>
    public partial class VideoBlockEditor;

    /// <summary>Writes the Video block to the page as an <c>iframe</c> with the YouTube or Vimeo player.</summary>
    public partial class VideoBlockRenderer;
}
