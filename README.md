# BlazorBlocks

A block-based page editor for Blazor. Authors build a page from groups, columns and blocks in a visual editor. Your app saves the page as JSON and shows it as clean HTML.

Try the demo: <https://thindaltv.github.io/BlazorBlocks/demo/>

> **Status: pre-release.** BlazorBlocks has not had a stable release yet, and the API and the JSON format may still change before 1.0. See [ROADMAP.md](./ROADMAP.md).

## What it does

- A page is a list of **groups**. A group is a layout with one or more columns. Columns hold **blocks**.
- Authors add, move, collapse and delete groups and blocks, by mouse or keyboard.
- Built-in blocks: Title, Quote, Image, Video, Button, Divider, SVG and Raw Text.
- Optional blocks in separate packages: Markdown and rich text.
- You can add your own blocks and group layouts, and have several editors with different blocks in one app.
- Works in Blazor WebAssembly and in Blazor Web Apps with an interactive render mode.
- Output is encoded or sanitized, except in the Raw Text block, which is for trusted authors.
- Style it with `--bb-*` CSS properties.

## Install

BlazorBlocks targets .NET 10.

```
dotnet add package BlazorBlocks
```

| Package | |
|---|---|
| `BlazorBlocks` | The editor, the view, the service and the built-in blocks. |
| `BlazorBlocks.Blocks.Markdown` | A Markdown block. |
| `BlazorBlocks.Blocks.Wysiwyg` | A rich text block, with TinyMCE. |

Markdown and rich text are separate packages because they bring third-party dependencies (Markdig, TinyMCE and HtmlSanitizer), and the core package has none. Each package is versioned on its own.

## A minimal example

`Program.cs`:

```csharp
builder.Services.AddBlazorBlocks();
```

Link the stylesheet in the HTML head:

```html
<link rel="stylesheet" href="_content/BlazorBlocks/blazorblocks-editor.css" />
<link rel="stylesheet" href="YourApp.styles.css" />
```

`YourApp.styles.css` is your app's own style bundle, named after your project. It brings in the styles of the editor's own components. The Blazor templates already link it, so only add it if it is missing. A page that only shows content doesn't need it.

A page with the editor:

```razor
@page "/editor"
@implements IDisposable
@inject BlazorBlocksService Blocks

<BlazorBlocksEditor Model="_page" OnModelUpdated="Save" />

@code {
    private readonly CancellationTokenSource _disposal = new();
    private BlazorBlocksModel _page = new();

    private async Task Save()
    {
        string json = Blocks.GetJson(_page);                          // Store this.
        string html = await Blocks.GetHtml(_page, _disposal.Token);   // Or show this.
    }

    public void Dispose()
    {
        _disposal.Cancel();
        _disposal.Dispose();
    }
}
```

Load a saved page with `Blocks.Load(json)`, and show it to visitors with `<BlazorBlocksView Model="_page" />`.

## Documentation

Start with [Getting started](./docs/getting-started.md). The [documentation index](./docs/README.md) lists everything:

- [Render modes](./docs/render-modes.md), [saving and displaying](./docs/saving-and-displaying.md)
- [Built-in blocks](./docs/blocks.md), [Markdown](./docs/markdown.md), [rich text](./docs/rich-text.md), [image storage](./docs/image-storage.md)
- [Groups](./docs/groups.md), [custom blocks](./docs/custom-blocks.md), [several editors](./docs/multiple-editors.md)
- [JSON format](./docs/json-format.md), [theming](./docs/theming.md), [security](./docs/security.md)

## Project layout

| Path | Contents |
|---|---|
| `src/BlazorBlocks` | The library: editor, models, built-in blocks and groups |
| `src/Blocks` | The Markdown and rich text packages, each with its own tests |
| `src/Samples` | Sample apps |
| `src/Tests` | xUnit tests |
| `docs` | Documentation |
| `Web` | Source of the project's GitHub Pages site |

## Contributing

Read [CONTRIBUTING.md](./CONTRIBUTING.md) for how to build and test, then open an issue or a pull request. Report security problems as described in [SECURITY.md](./SECURITY.md).

## Licence

MIT. See [LICENSE](./LICENSE). TinyMCE, which the rich text package loads, has its own licence. See [Rich text](./docs/rich-text.md#tinymce-licence).
