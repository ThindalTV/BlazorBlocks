# BlazorBlocks roadmap

The work to 1.0 is tracked as GitHub issues, grouped in milestones: <https://github.com/ThindalTV/BlazorBlocks/milestones>. That is the place to look for what is done and what is next. This file only records what 1.0 means, what has been decided and what we are leaving for later.

## What 1.0 means

1. **Easy to adopt.** Install from NuGet, call `AddBlazorBlocks()`, put `<BlazorBlocksEditor>` on a page, save and load JSON, render HTML. It works in Blazor WebAssembly and in interactive server rendering.
2. **Safe by default.** Every built-in block encodes its output. Raw Text is the exception: it writes HTML as given and is documented as trusted input only. SVG and rich text output is sanitised.
3. **Content survives.** Every block round-trips through JSON. A block type that is no longer registered loads as a placeholder and is saved back unchanged.
4. **No dead ends in the editor.** It works with mouse and keyboard, and the host is told about every change.
5. **Responsive, and the CSS stays in its own markup.** Linking the stylesheets does not restyle anything outside `bb-` elements.
6. **CI is green and the tests cover the main flows.**
7. **A reviewed, documented public API.** Semantic versioning from 1.0.0 on.

## Decisions

- **Names.** The engine is `BlazorBlocks`. Add-on blocks that bring third-party dependencies are separate packages named `BlazorBlocks.Blocks.*` (Markdown and rich text today). No `Thindal.*` prefix.
- **Several editor configurations.** You can register more than one named set of blocks and groups, and there is always an unnamed default (#55).
- **No `Async` suffix** on method names, unless a framework fixes the name (#56).
- **Group, not "row".** The layout unit is a group. A group can span several visual rows when its columns stack.
- **Rendering lives in renderers**, not in the models. Models are plain data.
- **net10.0 only.** .NET 8 and 9 reach end of support in November 2026. .NET 10 is supported until November 2028.
- **The carousel block was dropped.** It never worked. A real one is an idea for after 1.0.

## After 1.0

Ideas that are not planned for 1.0:

- Undo and redo
- Duplicating a block
- A real carousel (CSS scroll-snap)
- Dark mode
- Translatable editor text
- A code block
- A read-only preview mode
- A Blazor component renderer as an alternative to the HTML string
- Playwright end-to-end tests for drag and drop
- A registry that belongs to the dependency injection container instead of being static
