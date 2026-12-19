# Renaming and removing blocks and layouts

Saved pages refer to blocks and layouts by ID, not by class name. This page says what happens when the IDs in a saved page no longer match your code.

| You do this | What happens to saved pages |
|---|---|
| Rename the model, editor or renderer class | Nothing. The ID is what counts. |
| Change the display name, description or icon | Nothing. They aren't saved. |
| Change the ID of a block | Old pages have a block that the configuration doesn't have. See below. |
| Remove a block from the configuration | The same. |
| Add a property to a model | Old pages get the property's default value. |
| Rename or remove a property of a model | The saved value is lost, unless you keep the old name with `[JsonPropertyName("oldName")]`. |
| Change the ID of a group layout | The layout is not registered any more. See below. |
| Remove a layout from the configuration | The same. |

## Blocks that the configuration doesn't have

`Load` does not fail. The block becomes an `UnknownBlockModel`, which holds the block's original JSON:

- The editor shows a placeholder with the type ID, for example `Unknown block: acme.product`. The user can move or delete it.
- `GetHtml` and `BlazorBlocksView` leave it out.
- `GetJson` writes the original JSON back unchanged, so saving a page doesn't lose it.

You can open a page in a configuration with fewer blocks, edit it, and save it. The blocks that the configuration doesn't know stay in the page.

When you register a block with the old ID again, the next `Load` reads it as a normal block. Nothing was lost.

To find them in code:

```csharp
using BlazorBlocks.Blocks.UnknownBlock;

var unknown = page.Groups
    .SelectMany(g => g.Columns)
    .SelectMany(c => c.Blocks)
    .Select(b => b.Block)
    .OfType<UnknownBlockModel>();

foreach (var block in unknown)
{
    Console.WriteLine($"{block.TypeId}: {block.Json}");
}
```

### Moving to a new ID

To change an ID for good, rewrite the stored JSON once, with a script that replaces `"type":"old.id"` with the new ID. Keep a backup. The rest of a block's JSON doesn't change.

## Block data that doesn't fit the model

If the type ID is known but `data` doesn't fit the model, for example a text where the model now expects a number, `Load` throws a `BlazorBlocksFormatException`. The message gives the path, such as `$.groups[0].columns[0].blocks[2].data`. Properties that are missing or that the model no longer has are not a problem.

## Layouts that the configuration doesn't have

A group keeps its layout ID and its saved column widths. When the layout is not registered:

- The group is shown and rendered with the built-in grid and the widths that were saved, so the page still looks right.
- The editor shows the layout ID as the group's title.
- Saving writes the ID back.

Register a layout with the same ID again to get its own CSS classes back.

## Using the wrong configuration

`GetHtml` and `GetJson` need the same configuration that loaded the page. A block model that the configuration doesn't have, but that you put into a page yourself, throws an `InvalidOperationException`, because there is no ID to save it under.
