# Several editors with different blocks

An app can have more than one **editor configuration**: a named set of blocks, group layouts and image settings. Use it when different kinds of pages need different tools, for example:

- Articles: titles, images, Markdown.
- Product pages: product blocks and wide layouts.
- Notes by users: text and images only, and no Raw Text.

## Register

```csharp
using BlazorBlocks;
using BlazorBlocks.Blocks.Markdown;

// The default configuration: all built-in blocks and groups.
builder.Services.AddBlazorBlocks();

// Everything you add in the callback, and nothing else.
builder.Services.AddBlazorBlocks("Articles", editor => editor
    .AddDefaultGroups()
    .AddDefaultBlocks()
    .AddMarkdownBlock());

builder.Services.AddBlazorBlocks("Products", editor => editor
    .AddGroup("acme.sidebar", "Sidebar", 3, 9)
    .AddBlock<ProductBlockModel, ProductBlockEditor, ProductBlockRenderer>("acme.product", "Product"));
```

- `AddBlazorBlocks()` without a name is the default configuration. `AddBlazorBlocks("name")` is a named one. Names are case-sensitive.
- With a callback, the configuration has exactly what you add. Call `AddDefaultBlocks()` and `AddDefaultGroups()` to keep the built-in ones. Without a callback, it has all of them.
- Calling it again with the same name adds to the same configuration.
- Each call returns a builder, so you can chain more calls on it, as with `AddBlazorBlocks().AddMarkdownBlock()`.

A block type ID belongs to one model in the whole app, so a block that is in two configurations is the same block. See [Custom blocks](./custom-blocks.md#registering-it).

## Use

Give the editor and the view the name:

```razor
<BlazorBlocksEditor Name="Articles" Model="_article" />
<BlazorBlocksView Name="Articles" Model="_article" />
```

Inject the service with the same name as the key:

```razor
@inject BlazorBlocksService Default

@code {
    [Inject(Key = "Articles")]
    private BlazorBlocksService Articles { get; set; } = default!;
}
```

In a constructor use `[FromKeyedServices("Articles")]`.

Load, save and render a page with the service of the configuration that it is edited in:

```csharp
var article = Articles.Load(json);
var html = await Articles.GetHtml(article, ct);
```

An unknown name throws an exception that says so.

## Rules

- **Editors on one page don't mix.** A drag stays in the editor where it started. Each editor can only add its own configuration's blocks and groups.
- **Options are per configuration.** Image stores, image limits and the rich text options belong to the configuration that you set them on. See [Image storage](./image-storage.md#several-editor-configurations).
- **Pages need their configuration.** A page that has blocks the configuration doesn't have still loads. The blocks are kept, shown as placeholders, and left out of the HTML. See [Renaming and removing](./renaming-and-removing.md).
- **Keep it to what you need.** A block that isn't in a configuration can't be added by authors there. This is the way to keep a block, such as Raw Text, away from some authors. Anyone who can call your save endpoint can still send JSON, so check what you store. See [Security](./security.md).
