# Render modes

Blazor can run your components on the server, in the browser (WebAssembly), or as static HTML. BlazorBlocks has two kinds of components, and they differ in what they need.

| Component | Needs interactivity | Needs JavaScript |
|---|---|---|
| `BlazorBlocksEditor` | Yes | Yes. It handles events and uses JavaScript interop. |
| `BlazorBlocksView` | No | No |
| `BlazorBlocksService` (`Load`, `GetJson`, `GetHtml`) | No | No |

So the editor has to run in an interactive render mode, and everything that shows a page works in every mode.

## Blazor WebAssembly

Register the services in the `Program.cs` of the WebAssembly app, and link the stylesheet in `wwwroot/index.html`:

```csharp
using BlazorBlocks;

builder.Services.AddBlazorBlocks();
```

```html
<link rel="stylesheet" href="_content/BlazorBlocks/blazorblocks-editor.css" />
```

Nothing else is needed. Saving means sending the JSON to your server, for example with `HttpClient`:

```razor
@page "/editor"
@implements IDisposable
@inject BlazorBlocksService Blocks
@inject HttpClient Http

<BlazorBlocksEditor Model="_page" OnModelUpdated="Save" />

@code {
    private readonly CancellationTokenSource _disposal = new();
    private BlazorBlocksModel _page = new();

    private async Task Save()
    {
        var json = Blocks.GetJson(_page);
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        using var response = await Http.PutAsync("api/pages/home", content, _disposal.Token);
        response.EnsureSuccessStatusCode();
    }

    public void Dispose()
    {
        _disposal.Cancel();
        _disposal.Dispose();
    }
}
```

`OnModelUpdated` is raised after every change: when the author leaves a text field, and while they type in the Markdown, SVG and rich text blocks. If a request for each change is too much, save when the user presses a button, or wait a moment after the last change.

Everything the page needs, including the page's JSON, runs in the browser. Validate and authorize the request on the server, because anyone can call the endpoint without the editor. See [Security](./security.md).

## Blazor Web App

A Blazor Web App renders pages on the server first. Components that need interactivity choose a render mode.

### Static server rendering

Pages without a render mode are rendered once, as HTML. `BlazorBlocksView` and `BlazorBlocksService` work there, so a public page that shows saved content needs no interactivity:

```razor
@page "/article"
@inject BlazorBlocksService Blocks

<BlazorBlocksView Model="_page" />

@code {
    private BlazorBlocksModel _page = new();

    protected override void OnInitialized() => _page = Blocks.Load(/* the saved JSON */ null);
}
```

Link `blazorblocks.css` in `App.razor`.

### The editor page

Give the editor's page an interactive render mode:

```razor
@page "/editor"
@rendermode InteractiveServer
```

or `InteractiveWebAssembly`, or `InteractiveAuto`.

Register `AddBlazorBlocks()` in every project that runs the components:

- Interactive server: in the server project.
- Interactive WebAssembly: in the client project. The server project needs it too, because the page is also rendered there first.
- Auto: in both.

Register the same blocks everywhere a page is loaded or rendered, because a page can only be loaded with blocks that the configuration has.

Link `blazorblocks-editor.css` in `App.razor`, on pages that have the editor.

<!-- SERVER NOTES -->
<!-- Details about interactive server (connection lifetime, scoped services, image stores, TinyMCE and prerendering) are added here after they have been tested. -->
