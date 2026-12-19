# JSON format

`BlazorBlocksService.GetJson` saves a page as JSON, and `Load` reads it back. This page describes version 1 of the format.

```json
{
  "version": 1,
  "groups": [
    {
      "layout": "bb.one-two",
      "columns": [
        {
          "width": 4,
          "blocks": [
            { "type": "bb.title", "data": { "titleSize": "Big", "title": "Welcome" } }
          ]
        },
        {
          "width": 8,
          "blocks": [
            { "type": "bb.quote", "data": { "quote": "To be, or not to be" } },
            { "type": "acme.product", "data": { "productId": 42 } }
          ]
        }
      ]
    }
  ]
}
```

The real output has no line breaks or indentation, and characters such as `<` are escaped (`\u003C`).

## Structure

Every property below is required.

| Where | Property | Value |
|---|---|---|
| Page | `version` | The format version, currently `1`. |
| Page | `groups` | The groups, from top to bottom. |
| Group | `layout` | The ID of the group's layout. |
| Group | `columns` | The columns, in order. |
| Column | `width` | The width in twelfths of the group, a whole number from 1 to 12. |
| Column | `blocks` | The blocks, from top to bottom. |
| Block | `type` | The type ID of the block. |
| Block | `data` | The content of the block. What it holds depends on the type. |

### Layouts

CSS classes are not saved. When a page is rendered:

1. The group gets the CSS class its layout is registered with.
2. A column gets its own CSS class if the layout sets one, otherwise the built-in class for its saved `width`.
3. A group whose layout is not registered uses the built-in grid and the saved widths. The layout ID is kept.

| ID | Widths |
|---|---|
| `bb.one-column` | 12 |
| `bb.two-columns` | 6, 6 |
| `bb.three-columns` | 4, 4, 4 |
| `bb.four-columns` | 3, 3, 3, 3 |
| `bb.one-two` | 4, 8 |
| `bb.one-two-full` | 4, 8, 12 |

### Blocks

`data` holds the public properties of the block's model:

- Names are in camel case (`ImageUrl` becomes `imageUrl`).
- Enums are saved by name, for example `"Huge"`. Numbers are not accepted.
- Properties with `[JsonIgnore]` are left out. Other `System.Text.Json` attributes work too.
- Properties missing from the JSON keep the model's default value. Properties the model does not have are ignored.

| ID | Block | Package |
|---|---|---|
| `bb.quote` | Quote | `BlazorBlocks` |
| `bb.title` | Title | `BlazorBlocks` |
| `bb.image` | Image | `BlazorBlocks` |
| `bb.svg` | SVG | `BlazorBlocks` |
| `bb.raw-text` | Raw Text | `BlazorBlocks` |
| `bb.button` | Button | `BlazorBlocks` |
| `bb.divider` | Divider | `BlazorBlocks` |
| `bb.video` | Video | `BlazorBlocks` |
| `bb.markdown` | Markdown | `BlazorBlocks.Blocks.Markdown` |
| `bb.rich-text` | Rich text | `BlazorBlocks.Blocks.Wysiwyg` |

## IDs

You choose the ID when you register a block or a layout:

```csharp
builder.Services.AddBlazorBlocks()
    .AddBlock<ProductModel, ProductEditor, ProductRenderer>("acme.product", "Product")
    .AddGroup("acme.sidebar", "Sidebar", 3, 9);
```

- Start it with a prefix of your own. IDs that start with `bb.` are for the blocks and layouts that come with BlazorBlocks.
- Don't change it once pages have been saved. You can rename classes, change the display name and swap the editor or
  renderer freely.
- IDs are case-sensitive.
- A block type ID and a model always belong together, in every editor configuration of the app. Registering the same ID
  for two models, or the same model with two IDs, throws an `InvalidOperationException` at startup.

Changing the model of a block also changes its data. Adding a property is safe. Renaming or removing one loses the saved
value, unless you keep the old name with `[JsonPropertyName]`.

## Blocks that are not registered

A block whose type ID the configuration doesn't have is loaded as an `UnknownBlockModel`. The editor shows a placeholder,
the HTML leaves it out, and saving writes its JSON back unchanged. A page can therefore be opened with a configuration
that has fewer blocks without losing anything.

## Errors

`Load` returns an empty page for null or blank text. For anything else that isn't a valid page it throws a
`BlazorBlocksFormatException`, whose message says what is wrong and where, for example
`$.groups[0].columns[1].width must be a whole number from 1 to 12`. That covers:

- text that isn't valid JSON, or that has the same property twice in an object
- a missing, null or wrong value for a required property, including null groups, columns and blocks
- `data` that doesn't fit the block's model
- a `version` newer than the installed package supports

## Versions

`version` goes up only when older packages could no longer read the format correctly. Properties can be added without a
new version, and unknown properties on the page, its groups, columns and registered blocks are ignored and not saved back.
