# BlazorBlocks.Blocks.Markdown

A Markdown block for [BlazorBlocks](https://github.com/ThindalTV/BlazorBlocks), converted with [Markdig](https://github.com/xoofx/markdig).

```
dotnet add package BlazorBlocks.Blocks.Markdown
```

This package is separate from the `BlazorBlocks` package because it brings a third-party dependency, which the core package avoids. It depends on `BlazorBlocks`, and each is versioned and released on its own.

## Register the block

```csharp
using BlazorBlocks;
using BlazorBlocks.Blocks.Markdown;

builder.Services.AddBlazorBlocks()
    .AddMarkdownBlock();
```

Add it to a named configuration with `editor.AddMarkdownBlock()`. The block has the type ID `bb.markdown`. In WebAssembly, register it in the client project.

## Safety

- Raw HTML in the Markdown is not passed through. It is shown as text.
- `javascript:`, `vbscript:` and `data:` links are replaced.
- Images and links can still point to other sites.

Use the Raw Text block or the rich text package if you need HTML.

See the [Markdown page](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/markdown.md) and [Security](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/security.md) in the documentation. Licensed under the MIT licence.
