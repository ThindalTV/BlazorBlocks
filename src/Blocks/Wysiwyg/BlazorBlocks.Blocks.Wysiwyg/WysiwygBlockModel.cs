using System.Text.Json.Serialization;
using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.Wysiwyg;

/// <summary>The data of the rich text block. Saved with the type ID <c>bb.rich-text</c>.</summary>
public class WysiwygBlockModel : BaseBlockModel
{
    /// <summary>The HTML as authored in the editor. Sanitized when rendered, never emitted as-is.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary><see cref="Content"/> with anything script-capable removed.</summary>
    [JsonIgnore]
    public string Html => HtmlContentSanitizer.Sanitize(Content);
}
