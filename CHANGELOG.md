# Changelog

Each package is versioned and released on its own, so every package has its own section. Versions follow [Semantic Versioning](https://semver.org/). A release is made by pushing a tag named after the package, for example `BlazorBlocks-v1.0.0`.

## BlazorBlocks

### Unreleased

- Package metadata, symbols, Source Link and XML documentation for NuGet.
- Updated `Microsoft.AspNetCore.Components.Web` to 10.0.16 (fixes the `Microsoft.Extensions.Validation` advisory GHSA-rqwp-67g9-2w53).
- Named editor configurations: `AddBlazorBlocks("name", editor => ...)` with `<BlazorBlocksEditor Name="name">`. Registrations live in the service container instead of static lists.
- **Breaking:** blocks and groups are registered with `AddBlock` and `AddGroup` on the builder that `AddBlazorBlocks` returns, each with a stable ID. A model no longer has `EditorName` or a constructor argument.
- **Breaking:** `BlazorBlocksModel` is plain data. Load, save and render it with `BlazorBlocksService` (`Load`, `GetJson`, `GetHtml`), which also replaces `BlockHtmlRenderer`.
- **Breaking:** new JSON format with a version, type IDs, layout IDs and column widths. See [docs/json-format.md](./docs/json-format.md). Invalid JSON throws a `BlazorBlocksFormatException`.
- **Breaking:** no `Async` suffixes, and methods that return a task take a `CancellationToken`. Block editors have a `DisposalToken`.
- **Breaking:** the document model is in `BlazorBlocks.Models`, and helper types are internal.
- A drag stays within the editor it started in.

## BlazorBlocks.Blocks.Markdown

### Unreleased

- Package metadata, symbols, Source Link and XML documentation for NuGet.
- `AddMarkdownBlock` extends `BlazorBlocksBuilder`, so the block can be added to any editor configuration.
- Updated Markdig to 1.8.0 and `Microsoft.AspNetCore.Components.Web` to 10.0.16.

## BlazorBlocks.Blocks.Wysiwyg

### Unreleased

- Package metadata, symbols, Source Link and XML documentation for NuGet.
- `AddWysiwygBlock` extends `BlazorBlocksBuilder`, so the block can be added to any editor configuration, each with its own options.
- Updated HtmlSanitizer to 11.0.90 and `Microsoft.AspNetCore.Components.Web` to 10.0.16.
