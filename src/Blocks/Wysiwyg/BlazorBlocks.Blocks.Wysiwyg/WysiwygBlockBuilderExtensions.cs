using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Blocks.Wysiwyg;

/// <summary>Adds the rich text block to an editor configuration.</summary>
public static class WysiwygBlockBuilderExtensions
{
    /// <summary>Adds the rich text (TinyMCE) block.</summary>
    /// <param name="builder">The editor configuration.</param>
    /// <param name="configure">Sets options for this editor configuration only; others keep their own.</param>
    public static BlazorBlocksBuilder AddWysiwygBlock(this BlazorBlocksBuilder builder, Action<WysiwygBlockOptions>? configure = null)
    {
        // Named options: the editor reads the ones that belong to its own configuration. The default has the empty name.
        var options = builder.Services.AddOptions<WysiwygBlockOptions>(builder.Name);
        if (configure is not null)
        {
            options.Configure(configure);
        }

        return builder.AddBlock<WysiwygBlockModel, WysiwygBlockEditor, WysiwygBlockRenderer>("bb.rich-text", "Rich text",
            "A visual editor for formatted text: bold, lists, links and more.",
            "_content/BlazorBlocks.Blocks.Wysiwyg/icons/rich-text.svg");
    }
}
