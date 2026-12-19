# BlazorBlocks documentation

BlazorBlocks is a block-based page editor for Blazor. Authors build a page from groups, columns and blocks. Your app saves the page as JSON and shows it as HTML.

## Start here

- [Getting started](./getting-started.md): install, register, add the editor, save, load and display.
- [Render modes](./render-modes.md): WebAssembly and Blazor Web Apps.
- [Saving and displaying](./saving-and-displaying.md): `Load`, `GetJson`, `GetHtml` and `BlazorBlocksView`.

## Blocks and layouts

- [Built-in blocks](./blocks.md): what each block does and the HTML it writes. Includes when to use Raw Text.
- [Markdown](./markdown.md): the Markdown block.
- [Rich text](./rich-text.md): the rich text block, the TinyMCE licence and self-hosting.
- [Image storage](./image-storage.md): keep uploaded images outside the page.
- [Groups](./groups.md): the built-in layouts and your own.
- [Custom blocks](./custom-blocks.md): model, editor, renderer and registration.
- [Several editors](./multiple-editors.md): different blocks for different pages.

## Reference

- [JSON format](./json-format.md): what is saved.
- [Renaming and removing](./renaming-and-removing.md): what happens to saved pages when blocks or layouts change.
- [Theming](./theming.md): the `--bb-*` properties and the output classes.
- [Security](./security.md): what is encoded, sanitized or published as it is.

## Packages

| Package | Contents |
|---|---|
| `BlazorBlocks` | The editor, the view, the service and the built-in blocks. No third-party dependencies. |
| `BlazorBlocks.Blocks.Markdown` | The Markdown block. Uses Markdig. |
| `BlazorBlocks.Blocks.Wysiwyg` | The rich text block. Uses TinyMCE and HtmlSanitizer. |

The add-on blocks are separate packages because they bring third-party dependencies, and the core package has none. Each package has its own version and its own section in the [changelog](../CHANGELOG.md).
