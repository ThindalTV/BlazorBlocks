# Rich text

The rich text block is a visual editor for formatted text: bold, lists, links, tables and more. Authors see the result while they type. The editor is [TinyMCE](https://www.tiny.cloud/). The saved HTML is sanitized when it is shown.

## Why a separate package

TinyMCE and the HTML sanitizer ([HtmlSanitizer](https://github.com/mganss/HtmlSanitizer)) are third-party code, and TinyMCE has a licence of its own. The core `BlazorBlocks` package has no third-party dependencies, so the block is in `BlazorBlocks.Blocks.Wysiwyg`. Each package is versioned and released on its own.

## Install and register

```
dotnet add package BlazorBlocks.Blocks.Wysiwyg
```

```csharp
using BlazorBlocks;
using BlazorBlocks.Blocks.Wysiwyg;

builder.Services.AddBlazorBlocks()
    .AddWysiwygBlock();
```

The block has the type ID `bb.rich-text`, and saves one property, `content`, which holds the HTML. In Blazor WebAssembly and Blazor Web Apps with WebAssembly, register it in the client project too.

## Options

`AddWysiwygBlock` takes an optional callback. Each editor configuration has its own options:

```csharp
builder.Services.AddBlazorBlocks()
    .AddWysiwygBlock(options =>
    {
        options.ScriptUrl = "/lib/tinymce/tinymce.min.js";
        options.LicenseKey = "gpl";
        options.Height = 400;
    });
```

| Option | Default | Meaning |
|---|---|---|
| `ScriptUrl` | jsDelivr, TinyMCE 7.9.3 | Where `tinymce.min.js` is loaded from. |
| `LicenseKey` | `gpl` | The TinyMCE `license_key`. |
| `Height` | `320` | Height of the editing area, in pixels. |

## TinyMCE licence

TinyMCE has its own licence. This package's code is MIT, but TinyMCE is not part of it.

- By default the block sets TinyMCE's `license_key` to `gpl`, which selects TinyMCE's open-source GPL licence. GPL obligations then apply to the TinyMCE editor in your application. Whether and how they apply to your app is for you to decide. Read TinyMCE's licensing terms before you ship.
- If you have a commercial licence from Tiny, set `LicenseKey` to your key.

## Self-hosting TinyMCE

TinyMCE is not in the package. By default the editor loads it in the author's browser from the jsDelivr CDN, so authors need access to that CDN, and jsDelivr sees their visits.

To avoid it:

1. Get TinyMCE, for example from the `tinymce` npm package.
2. Put the whole folder in your site, such as `wwwroot/lib/tinymce`. Keep its structure, because the skins, icons, themes and plugins are loaded from next to `tinymce.min.js`. The block uses the plugins `lists`, `link`, `image`, `table`, `code` and `autolink`.
3. Point `ScriptUrl` at it:

```csharp
builder.Services.AddBlazorBlocks()
    .AddWysiwygBlock(options => options.ScriptUrl = "/lib/tinymce/tinymce.min.js");
```

Keep TinyMCE up to date. The default address is a version that includes fixes for the TinyMCE security advisories known when it was chosen, and you have to update a self-hosted copy yourself.

The editor only loads on pages with an editor. Visitors never load TinyMCE, because the output is plain HTML.

## Images

The image button takes an **address** of a picture. The block doesn't accept image files that are pasted or dropped, nor images that are copied from another page with their data included (`data:` and `blob:` addresses). They are removed. Such images would be saved but not published, because the sanitizer removes those addresses.

To use a picture, upload it somewhere (see [Image storage](./image-storage.md) for the Image block), and give the editor its address. The rich text block doesn't use the image store.

## Safety

Content is cleaned every time the page is rendered. The HTML as the author saved it is kept unchanged in the JSON, and never published as it is:

- Scripts, event handlers and `javascript:` links are removed.
- Unsafe CSS is removed. Safe inline styles stay, because TinyMCE writes alignment, colours and sizes as styles.
- The `class` attribute stays, so authors can use your CSS classes.

Images and links that the author adds point wherever the author says. See [Security](./security.md).

## What it writes

```html
<div class="bb-wysiwyg"><p>Hello <strong>world</strong></p></div>
```

Style the text with your own CSS for `.bb-wysiwyg`. See [Theming](./theming.md).

## Rich text, Markdown or Raw Text

See the table in [Markdown](./markdown.md#markdown-rich-text-or-raw-text).
