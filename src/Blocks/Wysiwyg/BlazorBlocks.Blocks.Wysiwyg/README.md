# BlazorBlocks.Blocks.Wysiwyg

A rich text block for [BlazorBlocks](https://github.com/ThindalTV/BlazorBlocks). Authors edit with [TinyMCE](https://www.tiny.cloud/). The saved HTML is sanitized with HtmlSanitizer each time it is shown.

```
dotnet add package BlazorBlocks.Blocks.Wysiwyg
```

This package is separate from the `BlazorBlocks` package because it brings third-party dependencies, which the core package avoids. It depends on `BlazorBlocks`, and each is versioned and released on its own.

## Register the block

```csharp
using BlazorBlocks;
using BlazorBlocks.Blocks.Wysiwyg;

builder.Services.AddBlazorBlocks()
    .AddWysiwygBlock(options =>
    {
        options.ScriptUrl = "/lib/tinymce/tinymce.min.js"; // Optional. See below.
        options.Height = 400;
    });
```

The block has the type ID `bb.rich-text`. Each editor configuration has its own options. In WebAssembly, register it in the client project.

## TinyMCE

TinyMCE is not bundled. By default, the author's browser loads it from the jsDelivr CDN. To avoid the CDN, host the `tinymce` folder yourself, keep its structure, and set `ScriptUrl` to its `tinymce.min.js`. Keep it up to date.

## TinyMCE licence

By default the block sets TinyMCE's `license_key` to `gpl`, which selects TinyMCE's open-source GPL licence. GPL terms apply to the TinyMCE editor itself, separately from this package's MIT licence, and the choice is yours. If you have a commercial TinyMCE licence, set `WysiwygBlockOptions.LicenseKey` to your key. Read TinyMCE's licensing terms before you ship.

## Images

The image button needs the address of a picture. Image files that are pasted or dropped, and images with `data:` or `blob:` addresses, are removed, because they can't be published.

See the [rich text page](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/rich-text.md) and [Security](https://github.com/ThindalTV/BlazorBlocks/blob/main/docs/security.md) in the documentation. This package's own code is licensed under the MIT licence.
