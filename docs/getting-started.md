# Getting started

This page takes you from an empty Blazor app to an editor that saves a page and shows it again.

BlazorBlocks targets .NET 10.

## 1. Install

```
dotnet add package BlazorBlocks
```

Markdown and rich text blocks are separate packages. See [Markdown](./markdown.md) and [Rich text](./rich-text.md) when you need them.

## 2. Register the services

In `Program.cs`:

```csharp
using BlazorBlocks;

builder.Services.AddBlazorBlocks();
```

This adds the default editor configuration with all built-in [blocks](./blocks.md) and group layouts. To choose your own, see [Several editors](./multiple-editors.md).

## 3. Link the stylesheet

The editor needs `blazorblocks-editor.css`. A page that only shows a saved page needs `blazorblocks.css`. Link the one you need in the HTML head:

```html
<link rel="stylesheet" href="_content/BlazorBlocks/blazorblocks-editor.css" />
<link rel="stylesheet" href="YourApp.styles.css" />
```

`YourApp.styles.css` is your app's own style bundle, named after your project. It brings in the styles of the editor's own components. The Blazor templates already link it, so only add it if it is missing. A page that only shows content doesn't need it.

- In a Blazor WebAssembly app, this goes in `wwwroot/index.html`.
- In a Blazor Web App, it goes in `App.razor`.

The styles only touch elements and variables that start with `bb-`, so they don't change the rest of your site. See [Theming](./theming.md).

## 4. Add the editor

Add these lines to the `_Imports.razor` of your app, so that the components and the model are found:

```razor
@using BlazorBlocks
@using BlazorBlocks.Models
```

Create a page, for example `Pages/Editor.razor`:

```razor
@page "/editor"
@implements IDisposable
@inject BlazorBlocksService Blocks

<BlazorBlocksEditor Model="_page" OnModelUpdated="Changed" />

<h2>Preview</h2>
<div>@((MarkupString)_html)</div>

@code {
    private readonly CancellationTokenSource _disposal = new();
    private BlazorBlocksModel _page = new();
    private string _html = string.Empty;

    private async Task Changed()
    {
        // Store this JSON in your database or a file.
        var json = Blocks.GetJson(_page);

        _html = await Blocks.GetHtml(_page, _disposal.Token);
    }

    public void Dispose()
    {
        _disposal.Cancel();
        _disposal.Dispose();
    }
}
```

`BlazorBlocksModel` is the page. The editor changes it directly. `OnModelUpdated` is raised after every change, so this is where you save.

In a Blazor Web App, the page needs an interactive render mode. See [Render modes](./render-modes.md).

## 5. Load a saved page

`Load` turns saved JSON into a page. Null or blank text gives an empty page:

```razor
@code {
    protected override void OnInitialized()
    {
        string? json = null; // Read it from your database or a file.
        _page = Blocks.Load(json);
    }
}
```

`Load` throws a `BlazorBlocksFormatException` if the JSON is invalid. See [Saving and displaying](./saving-and-displaying.md).

## 6. Show the page to visitors

Visitors don't need the editor. Show the saved page with `BlazorBlocksView`:

```razor
@page "/article"
@inject BlazorBlocksService Blocks

<BlazorBlocksView Model="_page" />

@code {
    private BlazorBlocksModel _page = new();

    protected override void OnInitialized() => _page = Blocks.Load(/* the saved JSON */ null);
}
```

It needs no JavaScript. Link `_content/BlazorBlocks/blazorblocks.css` on this page.

## Next

- [Saving and displaying](./saving-and-displaying.md): the three ways to get output, and when to use which.
- [Built-in blocks](./blocks.md)
- [Custom blocks](./custom-blocks.md)
- [Security](./security.md)
