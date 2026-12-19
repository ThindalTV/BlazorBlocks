namespace BlazorBlocks.Blocks.Markdown;

/// <summary>Adds the Markdown block to an editor configuration.</summary>
public static class MarkdownBlockBuilderExtensions
{
    /// <summary>Adds the Markdown block.</summary>
    public static BlazorBlocksBuilder AddMarkdownBlock(this BlazorBlocksBuilder builder) =>
        builder.AddBlock<MarkdownBlockModel, MarkdownBlockEditor, MarkdownBlockRenderer>("bb.markdown", "Markdown",
            "Write with Markdown: headings, lists, links and emphasis. Published as safe HTML.",
            "_content/BlazorBlocks.Blocks.Markdown/icons/markdown.svg");
}
