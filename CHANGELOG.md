# Changelog

Each package is versioned and released on its own, so every package has its own section. Versions follow [Semantic Versioning](https://semver.org/). A release is made by pushing a tag named after the package, for example `BlazorBlocks-v1.0.0`.

Nothing has been released yet. Each section describes what the first release contains.

## BlazorBlocks

### Unreleased (first release)

A block-based page editor for Blazor, for .NET 10.

**Editor and pages**

- `BlazorBlocksEditor`, a component that edits a page: add, move, collapse and delete groups, add, move and delete blocks, by mouse or keyboard, with announcements for screen readers. It raises `OnModelUpdated` after every change.
- `BlazorBlocksModel`, plain data for a page: groups, with columns, with blocks.
- `BlazorBlocksView`, a component that shows a page. It needs no JavaScript.
- `BlazorBlocksService`, to load, save and render pages: `Load`, `GetJson`, `GetHtml` for a page and for one block.
- Saved pages use a versioned [JSON format](./docs/json-format.md). `Load` throws a `BlazorBlocksFormatException` for invalid JSON or a newer format version.

**Blocks and layouts**

- Built-in blocks: Title, Quote, Image (with caption, link, upload and a height), Video (YouTube and Vimeo), Button, Divider, SVG and Raw Text.
- Six built-in group layouts: one to four equal columns, 1+2, and 1+2 with a full-width column.
- Your own blocks, with `AddBlock<TModel, TEditor, TRenderer>` and a stable type ID, a description and an icon. `BaseBlockModel`, `BlockEditor<T>` (with `FieldId`, `OnValuesChanged` and `DisposalToken`) and `BlockRenderer<T>` are the base types.
- Your own group layouts, with column widths, or with your own CSS classes (`GroupColumn`).
- Blocks and layouts that a configuration doesn't have are kept: blocks load as `UnknownBlockModel` placeholders that are saved back unchanged, and groups use the built-in grid.

**Configuration**

- `AddBlazorBlocks()` registers the default editor configuration. `AddBlazorBlocks("name", editor => ...)` registers a named one, with its own blocks, layouts and image settings. Use it with `Name` on the editor and the view, and with a keyed `BlazorBlocksService`.
- `BlazorBlocksBuilder` returns from the registration, and add-on packages extend it.
- Image uploads are embedded in the page as base64, or stored by your app with `AddImageStore<TStore>` and `IImageStore`. Size limits and allowed types are set per configuration. See [Image storage](./docs/image-storage.md).

**Output and style**

- Every built-in block encodes or sanitizes its output, except Raw Text. Links are limited to relative, `http`, `https`, `mailto` and `tel`. SVG markup is sanitized. Video links are turned into a player address that is built from a checked video ID.
- Stylesheets `blazorblocks.css` (output) and `blazorblocks-editor.css` (editor), themed with `--bb-*` properties and `bb-` classes that don't touch the rest of the page.
- Documentation for every public type and member, and a [documentation](./docs/README.md) section.
- Package metadata, symbols, Source Link and XML documentation for NuGet.

## BlazorBlocks.Blocks.Markdown

### Unreleased (first release)

- A Markdown block, `bb.markdown`, converted with Markdig 1.8.0 (advanced extensions on).
- Raw HTML in the Markdown is not passed through, and `javascript:`, `vbscript:` and `data:` links are replaced.
- `AddMarkdownBlock()` extends `BlazorBlocksBuilder`, so it can be added to any editor configuration.
- Package metadata, symbols, Source Link and XML documentation for NuGet.

## BlazorBlocks.Blocks.Wysiwyg

### Unreleased (first release)

- A rich text block, `bb.rich-text`, edited with TinyMCE and sanitized with HtmlSanitizer 11.0.90 when it is rendered.
- `AddWysiwygBlock(options => ...)` extends `BlazorBlocksBuilder`. Each editor configuration has its own `WysiwygBlockOptions`: `ScriptUrl` (to host TinyMCE yourself), `LicenseKey` (`gpl` by default) and `Height`.
- TinyMCE is loaded from jsDelivr, version 7.9.3, unless `ScriptUrl` is set.
- Works with interactive server rendering, also with long texts: the content is sent in parts, and again if it gets lost with the connection. At most 10 million characters.
- Images need an address. Pasted or dropped image files and `data:` or `blob:` images are not accepted.
- Package metadata, symbols, Source Link and XML documentation for NuGet.
