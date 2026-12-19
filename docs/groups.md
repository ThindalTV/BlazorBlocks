# Groups

A page is a list of **groups**. A group is a layout: it holds one or more **columns**, side by side. Each column holds **blocks**, one under the other.

```
Page
  Group (layout "bb.one-two": 4 + 8)
    Column (width 4)  -> blocks
    Column (width 8)  -> blocks
  Group (layout "bb.one-column": 12)
    Column (width 12) -> blocks
```

Authors add a group with the add button between groups, and choose a layout from the list. They can then move, collapse and delete the group, and move blocks between columns.

## Built-in layouts

| ID | Name | Column widths |
|---|---|---|
| `bb.one-column` | 1 column | 12 |
| `bb.two-columns` | 2 columns | 6, 6 |
| `bb.three-columns` | 3 columns | 4, 4, 4 |
| `bb.four-columns` | 4 columns | 3, 3, 3, 3 |
| `bb.one-two` | 1+2 columns | 4, 8 |
| `bb.one-two-full` | 1+2+full columns | 4, 8, 12 |

Widths are in twelfths of the group. Columns that add up to more than 12 wrap to a new line, as in the last layout. `AddDefaultGroups()` adds these, and `AddBlazorBlocks()` calls it for you when you give no callback.

On screens narrower than 768 pixels the columns stack, each at the full width.

## Your own layouts

### Different widths

`AddGroup` takes an ID, a name and the widths:

```csharp
using BlazorBlocks;

builder.Services.AddBlazorBlocks()
    .AddGroup("acme.sidebar", "Sidebar", 3, 9)
    .AddGroup("acme.centered", "Centered", 2, 8, 2);
```

The ID is saved in the page, so choose it once. Use a prefix of your own. Each width is a whole number from 1 to 12. The built-in grid styles every width, so you don't need CSS.

The widths are saved with each group, too. Changing a layout's widths later doesn't change pages that exist, which keep the widths that they were saved with.

### Your own CSS classes

To use your own CSS, for example a different grid, pass a class for the group, and a class for each column:

```csharp
builder.Services.AddBlazorBlocks()
    .AddGroup("acme.hero", "Hero", "acme-hero",
        new GroupColumn(8, "acme-hero__text"),
        new GroupColumn(4, "acme-hero__image"));
```

```css
.acme-hero {
    display: grid;
    grid-template-columns: 2fr 1fr;
    gap: 2rem;
}

@media (max-width: 767px) {
    .acme-hero {
        grid-template-columns: 1fr;
    }
}
```

- The group gets the class, and each column gets its own class. A `GroupColumn` without a class gets the built-in `bb-layout-column--N` class for its width.
- Classes are not saved. You can rename them or restyle them at any time.
- A class name may only have letters, digits, `-` and `_`, with spaces between several classes. Other characters are removed.
- Link your CSS on every page that shows these pages, and in the editor's page too, because the editor previews the groups.

The `width` still counts: it is saved, and it decides the column's class when you don't give one.

### Replacing a built-in layout

Adding a layout with an ID that the configuration already has replaces it, and keeps its place in the list. To remove a built-in layout, don't call `AddDefaultGroups()`, and add the ones you want:

```csharp
builder.Services.AddBlazorBlocks(editor => editor
    .AddGroup("bb.one-column", "1 column", 12)
    .AddGroup("bb.two-columns", "2 columns", 6, 6)
    .AddDefaultBlocks());
```

A page that has a layout that you removed still works. See [Renaming and removing](./renaming-and-removing.md#layouts-that-the-configuration-doesnt-have).

## What the HTML looks like

```html
<div class="bb-layout-grid">
  <div class="bb-layout-column--4">...</div>
  <div class="bb-layout-column--8">...</div>
</div>
```

The real output has no extra white space. See [Theming](./theming.md) for the grid's CSS.

## In code

```csharp
using BlazorBlocks;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Models;

var page = new BlazorBlocksModel
{
    Groups =
    [
        new EditorGroupModel
        {
            LayoutId = "bb.two-columns",
            Columns =
            [
                new EditorColumnModel
                {
                    Width = 6,
                    Blocks = [new EditorBlockModel { Block = new TitleBlockModel { Title = "Left" } }],
                },
                new EditorColumnModel { Width = 6 },
            ],
        },
    ],
};
```

Create the columns yourself, with widths that match the layout. The editor does this when an author adds a group.
