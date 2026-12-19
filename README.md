# BlazorBlocks

**A block-based page editor for Blazor.** Let your users build rich, structured pages by arranging blocks in a visual editor, while you keep full control of what blocks exist and how content is stored and rendered.

BlazorBlocks is a Razor class library. Drop the `BlazorBlocksEditor` component into any Blazor app, give it a model, and you get an editor that produces clean HTML and round-trips to JSON.

> **Status: pre-release.** BlazorBlocks is a working prototype and has not been published to NuGet yet. APIs and the JSON format may still change. See [ROADMAP.md](./ROADMAP.md) for what 1.0 means and where the work is tracked.

## How it works

Content is organised in three levels:

- **Groups** are the layout containers on a page (1, 2, 3 or 4 columns, 1+2, and so on).
- **Columns** live inside a group.
- **Blocks** live inside columns and hold the actual content.

Editors add, remove, collapse and drag & drop groups and blocks, edit each block's properties, and see the rendered result as they go. Your app persists the result as JSON and renders it as HTML.

## Features

- Drag and drop groups and blocks, including moving blocks between columns
- Six built-in group layouts
- Built-in blocks: Title, Quote, Image, SVG and Raw Text, plus optional Markdown and rich text blocks in separate packages
- Live HTML preview of the page being edited
- JSON import and export of the whole page, in a [documented and versioned format](./docs/json-format.md)
- Custom block types: register your own model, editor and renderer components
- Several editor configurations in one app, each with its own blocks and group layouts
- Theming through `--bb-*` CSS custom properties and `bb-`-prefixed class names

## Getting started

BlazorBlocks targets .NET 10. Until a stable release is on NuGet, clone the repository and reference the project directly:

```bash
git clone https://github.com/ThindalTV/BlazorBlocks.git
```

Open `src/BlazorBlocks.slnx` in Visual Studio or Rider and run `BlazorBlocks.Sample.WASM` to see the editor in action.

To use it in your own app, add a project reference to `src/BlazorBlocks/BlazorBlocks.csproj`, then register the services in `Program.cs`:

```csharp
builder.Services.AddBlazorBlocks();
```

and use the editor in a page:

```razor
@implements IDisposable
@inject BlazorBlocksService Blocks

<BlazorBlocksEditor Model="_page" OnModelUpdated="Save" />

@code {
    private readonly CancellationTokenSource _disposal = new();
    private BlazorBlocksModel _page = new();
    private string? _json;
    private string? _html;

    protected override void OnInitialized() => _page = Blocks.Load(_json); // null or blank gives an empty page

    private async Task Save()
    {
        _json = Blocks.GetJson(_page);
        _html = await Blocks.GetHtml(_page, _disposal.Token);
    }

    public void Dispose()
    {
        _disposal.Cancel();
        _disposal.Dispose();
    }
}
```

`Load` throws a `BlazorBlocksFormatException` if the JSON is invalid or comes from a newer version of the format.

The sample's [Index.razor](./src/Samples/BlazorBlocks.Sample.WASM/Pages/Index.razor) shows rendering to HTML and JSON import/export.

## Optional blocks

Blocks that need third-party libraries live in their own projects, so the core stays free of dependencies:

| Project | Block | Registration |
|---|---|---|
| `src/Blocks/Markdown/BlazorBlocks.Blocks.Markdown` | Markdown (rendered with Markdig) | `.AddMarkdownBlock()` |
| `src/Blocks/Wysiwyg/BlazorBlocks.Blocks.Wysiwyg` | Rich text (TinyMCE editor, sanitised output) | `.AddWysiwygBlock()` |

Reference the project, then chain the call after `AddBlazorBlocks()`:

```csharp
builder.Services.AddBlazorBlocks()
    .AddMarkdownBlock()
    .AddWysiwygBlock();
```

## Several editors with different blocks

`AddBlazorBlocks()` sets up the default configuration with all built-in blocks and groups. Add more configurations by giving them a name. A configuration with a callback gets exactly what you add in it:

```csharp
builder.Services.AddBlazorBlocks();

builder.Services.AddBlazorBlocks("Articles", editor => editor
    .AddDefaultGroups()
    .AddDefaultBlocks()
    .AddMarkdownBlock());

builder.Services.AddBlazorBlocks("Products", editor => editor
    .AddGroup("acme.sidebar", "Sidebar", 3, 9) // column widths in twelfths
    .AddBlock<SampleBlockModel, SampleBlockEditor, SampleBlockRenderer>("acme.sample", "Sample"));
```

Use the name on the editor, and as the key of the service that loads, saves and renders its pages:

```razor
<BlazorBlocksEditor Name="Articles" Model="_article" />

@code {
    [Inject(Key = "Articles")]
    private BlazorBlocksService Articles { get; set; } = default!;
}
```

If a page has blocks that a configuration doesn't have, the editor shows a placeholder for them and saves them back unchanged.

## Stylesheets

The host page has to link a stylesheet from the library:

- For the editor, link `_content/BlazorBlocks/blazorblocks-editor.css`. In a WebAssembly app that is a `<link href="_content/BlazorBlocks/blazorblocks-editor.css" rel="stylesheet" />` in `wwwroot/index.html`.
- For a page that only shows the rendered output, link `_content/BlazorBlocks/blazorblocks.css` instead.

## Writing a custom block

A custom block has three parts: a model that holds the data, an editor component used while editing, and a renderer component that produces the output. All three are registered at startup.

The model derives from `BaseBlockModel`. Its public properties are saved with the page:

```csharp
using BlazorBlocks.Customization;

public class SampleBlockModel : BaseBlockModel
{
    public string? Content { get; set; }
}
```

The editor inherits `BlockEditor<TModel>`. Call `OnValuesChanged` after a value changes, so the host is notified:

```razor
@using BlazorBlocks.Customization
@inherits BlockEditor<SampleBlockModel>

<label for="@FieldId("content")">Content</label>
<input type="text" id="@FieldId("content")" @bind="Model.Content" @bind:after="OnValuesChanged" />
```

The renderer inherits `BlockRenderer<TModel>` and writes the output. Razor HTML-encodes `@Model.Content` for you:

```razor
@using BlazorBlocks.Customization
@inherits BlockRenderer<SampleBlockModel>

<p>@Model.Content</p>
```

If the editor awaits something, such as reading a file, pass on `DisposalToken`. It is cancelled when the editor is removed.

Then register them in `Program.cs`. The type arguments are model, editor and renderer, in that order:

```csharp
builder.Services.AddBlazorBlocks()
    .AddBlock<SampleBlockModel, SampleBlockEditor, SampleBlockRenderer>("acme.sample", "Sample");
```

The first argument is the ID that identifies the block in saved JSON. Start it with a prefix of your own, and don't change it once pages have been saved. The second is the name shown in the editor. A description and an icon address are optional.

The sample app has a complete example: [SampleBlockModel](./src/Samples/BlazorBlocks.Sample.WASM/CustomBlocks/SampleBlock/SampleBlockModel.cs), [SampleBlockEditor](./src/Samples/BlazorBlocks.Sample.WASM/CustomBlocks/SampleBlock/SampleBlockEditor.razor) and [SampleBlockRenderer](./src/Samples/BlazorBlocks.Sample.WASM/CustomBlocks/SampleBlock/SampleBlockRenderer.razor). Fuller documentation is tracked in [#73](https://github.com/ThindalTV/BlazorBlocks/issues/73).

## Project layout

| Path | Contents |
|---|---|
| `src/BlazorBlocks` | The library: editor component, models, built-in blocks and groups |
| `src/Blocks` | Optional block packages (Markdown, rich text), each with its own tests |
| `src/Samples/BlazorBlocks.Sample.WASM` | Blazor WebAssembly demo app |
| `src/Tests` | xUnit tests |
| `Web` | Source of the project's GitHub Pages site |

## Contributing

Contributions are welcome. Read [CONTRIBUTING.md](./CONTRIBUTING.md) for how to build and test, then open an issue or a pull request. Report security problems as described in [SECURITY.md](./SECURITY.md).

## License

BlazorBlocks is licensed under the MIT License. See [LICENSE](./LICENSE) for details.
