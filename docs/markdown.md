# Markdown

The Markdown block lets authors write with [Markdown](https://commonmark.org/help/): headings, lists, links, emphasis, code and tables. It publishes safe HTML.

## Why a separate package

Markdown conversion needs a third-party library, [Markdig](https://github.com/xoofx/markdig). The core `BlazorBlocks` package has no third-party dependencies, so the block is in `BlazorBlocks.Blocks.Markdown`. Each package is versioned and released on its own, so a Markdig update doesn't force a new engine release.

## Install and register

```
dotnet add package BlazorBlocks.Blocks.Markdown
```

```csharp
using BlazorBlocks;
using BlazorBlocks.Blocks.Markdown;

builder.Services.AddBlazorBlocks()
    .AddMarkdownBlock();
```

Add it to a named configuration in the same way:

```csharp
builder.Services.AddBlazorBlocks("Articles", editor => editor
    .AddDefaultGroups()
    .AddDefaultBlocks()
    .AddMarkdownBlock());
```

The block has the type ID `bb.markdown`, and saves one property, `markdown`. In Blazor WebAssembly and Blazor Web Apps with WebAssembly, register it in the client project too.

## What it writes

```html
<div class="bb-markdown"><h2>Title</h2>
<p>Some <strong>bold</strong> text.</p>
</div>
```

The extensions in Markdig's "advanced" set are on, such as pipe tables, task lists, footnotes and definition lists. The editor is a plain text area.

## Safety

The block is meant for authors that you don't fully trust:

- **Raw HTML is not passed through.** HTML typed in the Markdown is written as text, so `<script>` shows up as `&lt;script&gt;`. Use [Raw Text](./blocks.md#raw-text) or [rich text](./rich-text.md) if you need HTML.
- **Links with a script-capable scheme are replaced.** `javascript:`, `vbscript:` and `data:` become `#`. This covers links and images.
- **Heading IDs are off.** Markdig's automatic IDs would clash when several Markdown blocks are on one page.

Other links stay as written. An image in Markdown (`![alt](https://other.example/a.png)`) is loaded from the address it names, so an author can make visitors' browsers contact another site.

## Markdown, rich text or Raw Text

| | Markdown | [Rich text](./rich-text.md) | [Raw Text](./blocks.md#raw-text) |
|---|---|---|---|
| Authors write | Markdown syntax | In a visual editor | HTML |
| Third-party code in the browser | No | TinyMCE | No |
| Output is cleaned | Raw HTML is dropped | Sanitized | No |
| Good for | Developers, documentation, technical authors | Editors who want to see the result | Trusted developers |
