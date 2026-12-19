using System.Text.Json.Serialization;
using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.Markdown;

/// <summary>The data of the Markdown block. Saved with the type ID <c>bb.markdown</c>.</summary>
public class MarkdownBlockModel : BaseBlockModel
{
    /// <summary>The Markdown text, as the author wrote it.</summary>
    public string Markdown { get; set; } = string.Empty;

    /// <summary>The Markdown converted to HTML. Raw HTML inside the Markdown is not passed through.</summary>
    [JsonIgnore]
    public string Html => MarkdownConverter.ToHtml(Markdown);
}
