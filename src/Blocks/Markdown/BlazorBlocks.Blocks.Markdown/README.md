# BlazorBlocks.Blocks.Markdown

A Markdown block for [BlazorBlocks](https://github.com/ThindalTV/BlazorBlocks), rendered with [Markdig](https://github.com/xoofx/markdig).

```
dotnet add package BlazorBlocks.Blocks.Markdown
```

This package depends on the `BlazorBlocks` package and is versioned and released separately from it.

## Register the block

```csharp
using BlazorBlocks.Blocks.Markdown;

builder.Services.AddBlazorBlocks()
    .AddMarkdownBlock();
```

## Raw HTML is not passed through

HTML written inside the Markdown is not rendered as HTML. Only the output of the Markdown converter is shown, so content authors can't inject markup or scripts through this block. Use the rich text block (`BlazorBlocks.Blocks.Wysiwyg`) or the Raw Text block if you need HTML.

Licensed under the MIT licence.
