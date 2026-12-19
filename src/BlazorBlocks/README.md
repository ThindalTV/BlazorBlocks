# BlazorBlocks

A block-based page editor for Blazor. Authors build a page from groups, columns and blocks in a visual editor. Your app saves the page as JSON and shows it as HTML.

```
dotnet add package BlazorBlocks
```

This package has the editor, the view, the service and the built-in blocks (Title, Quote, Image, Video, Button, Divider, SVG and Raw Text). It has no third-party dependencies. It targets .NET 10.

Markdown and rich text are separate packages, because they bring third-party dependencies. Each package is versioned on its own:

- `BlazorBlocks.Blocks.Markdown`: a Markdown block, with Markdig.
- `BlazorBlocks.Blocks.Wysiwyg`: a rich text block, with TinyMCE and HtmlSanitizer.

## Quick start

```csharp
builder.Services.AddBlazorBlocks();
```

```html
<link rel="stylesheet" href="_content/BlazorBlocks/blazorblocks-editor.css" />
<link rel="stylesheet" href="YourApp.styles.css" />
```

`YourApp.styles.css` is your app's own style bundle, named after your project. It brings in the styles of the editor's own components. The Blazor templates already link it, so only add it if it is missing. A page that only shows content doesn't need it.

```razor
<BlazorBlocksEditor Model="_page" OnModelUpdated="Save" />
```

Save with `BlazorBlocksService.GetJson`, load with `Load`, and show a page with `<BlazorBlocksView>` or `GetHtml`.

## Documentation

- [Getting started](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/getting-started.md)
- [Built-in blocks](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/blocks.md)
- [Custom blocks](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/custom-blocks.md)
- [Security](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/security.md)
- [All pages](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/README.md)

Demo: https://thindaltv.github.io/BlazorBlocks/demo/. Source and issues: https://github.com/ThindalTV/BlazorBlocks. Licensed under the MIT licence.
