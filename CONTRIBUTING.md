# Contributing to BlazorBlocks

Thanks for helping out. Bug reports, ideas and pull requests are all welcome. For an idea that touches the public API or the JSON format, open an issue first so we can talk it through before you write code.

## Build and test

You need the .NET 10 SDK. `src/global.json` pins the version. The JavaScript tests need Node.js 22, but no packages.

```bash
dotnet build src/BlazorBlocks.slnx
dotnet test src/BlazorBlocks.slnx
node --test "src/**/*.test.mjs"
```

To try the editor in a browser, run the sample:

```bash
dotnet run --project src/Samples/BlazorBlocks.Sample.WASM
```

## Project layout

| Path | Contents |
|---|---|
| `src/BlazorBlocks` | The library: editor, document model, built-in blocks and groups, stylesheets |
| `src/Blocks/Markdown`, `src/Blocks/Wysiwyg` | Optional block packages, each with a test project next to it |
| `src/Samples/BlazorBlocks.Sample.WASM` | Blazor WebAssembly demo app, including a custom block |
| `src/Samples/BlazorBlocks.Sample.Server` | Blazor Web App with static pages and an interactive server editor |
| `src/Tests/BlazorBlocks.Tests.Model` | Tests for the core library |
| `Web` | The GitHub Pages site |

Blocks that need a third-party dependency belong in their own `BlazorBlocks.Blocks.*` project. The core library has no such dependencies.

## Conventions

- **No `Async` suffix on method names.** `GetPage`, not `GetPageAsync`. The exception is a member whose name is fixed by a framework base class or interface, such as `OnInitializedAsync` or `DisposeAsync`.
- **Cancellation tokens.** A method that returns `Task`, `Task<T>`, `ValueTask` or `ValueTask<T>` takes a `CancellationToken ct` as its last parameter, with no default value, and passes it on to what it awaits. If you can't add the parameter because a framework fixes the signature (a Blazor `@onclick` handler, for example), get the token from the component instead.
- **Group, never "row".** The layout unit that holds columns is called a group, in code, comments, docs and UI text.
- **Models are plain data.** Output is produced by a renderer component, not by the model.
- **Output is encoded.** A renderer must not write unencoded user content. Raw Text is the only block that does, on purpose.
- **Class names are plain kebab-case**, with single hyphens: `bb-quote-caption` for a part, `bb-button-primary` for a variant.
- Keep the stylesheet inside `bb-` classes and `--bb-*` variables, so linking it never restyles the host page.

## Adding a block

A block is a model, an editor component and a renderer component, registered with `AddBlock<TModel, TEditor, TRenderer>` and a type ID that never changes. An add-on package wraps that call in an extension method on `BlazorBlocksBuilder`. The [custom blocks page](./docs/custom-blocks.md) has an example, and the Markdown package is a small real one.

A new block needs tests before it is merged:

1. **The shared checks.** Add a class that derives from `BlockContractTests<TModel>` (in `src/Tests/Shared`) and returns a block with every property filled in. It checks saving and loading, hostile input in every text property, that every field has a label, and that every field reports its changes. A test fails if a built-in block has no such class.
2. **What only this block does.** Check the rendered HTML, and everything special about the editor.

If you change the public API of the core library on purpose, run the tests once with the environment variable `UPDATE_PUBLIC_API=1` and commit the updated `PublicApi.txt`. A change to the saved JSON must also be made in [docs/json-format.md](./docs/json-format.md).

Look at the existing tests in `src/Tests/BlazorBlocks.Tests.Model` and the two block test projects for how these are written.

## Pull requests

- Branch from `main` and keep each pull request about one thing.
- Run the tests before you push. CI runs them on every pull request.
- Say what changed and why. Link the issue if there is one (`Fixes #123`).
- Use plain commit messages that describe the change.
