# BlazorBlocks

A block-based content editor and renderer for Blazor. Pages are built from groups, columns and blocks. Editors drag blocks around in the browser; visitors get the rendered result.

This package is the engine with the built-in blocks. It has no dependency on the add-on packages or on their third-party libraries.

```
dotnet add package BlazorBlocks
```

Optional add-on blocks are separate packages with their own versions:

- `BlazorBlocks.Blocks.Markdown` - a Markdown block (uses Markdig)
- `BlazorBlocks.Blocks.Wysiwyg` - a rich text block (uses TinyMCE and HtmlSanitizer)

Documentation, samples and the source are at https://github.com/ThindalTV/BlazorBlocks. Licensed under the MIT licence.
