# BlazorBlocks.Blocks.Wysiwyg

A rich text (WYSIWYG) block for [BlazorBlocks](https://github.com/ThindalTV/BlazorBlocks). Editing uses [TinyMCE](https://www.tiny.cloud/); saved HTML is sanitised with HtmlSanitizer before it is rendered.

```
dotnet add package BlazorBlocks.Blocks.Wysiwyg
```

This package depends on the `BlazorBlocks` package and is versioned and released separately from it.

## Register the block

```csharp
using BlazorBlocks.Blocks.Wysiwyg;

builder.Services.AddBlazorBlocks()
    .AddWysiwygBlock();
```

## TinyMCE

TinyMCE is not bundled in this package. It is loaded in the browser from a CDN (jsDelivr) by default, so editors need access to that CDN. To avoid the CDN, host `tinymce.min.js` yourself (skins, plugins and icons are resolved next to it) and point `WysiwygBlockOptions.ScriptUrl` at it.

## TinyMCE licence

By default the block sets TinyMCE's `license_key` to `gpl`, which selects TinyMCE's open-source GPL licence. That choice is yours to make: GPL terms apply to the TinyMCE editor itself, separately from this package's MIT licence. If you hold a commercial TinyMCE licence, set `WysiwygBlockOptions.LicenseKey` to your own key. Read TinyMCE's licensing terms before you ship.

This package's own code is licensed under the MIT licence.
