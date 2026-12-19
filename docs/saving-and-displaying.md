# Saving and displaying

A page is a `BlazorBlocksModel`: a list of groups, with columns, with blocks. It is plain data. `BlazorBlocksService` loads, saves and renders it with the blocks that you registered.

Inject the service. It is scoped:

```csharp
@inject BlazorBlocksService Blocks
```

For a named editor configuration, inject it with a key. See [Several editors](./multiple-editors.md).

## Load

```csharp
BlazorBlocksModel page = Blocks.Load(json);
```

- Null or blank text gives an empty page.
- Invalid JSON, or JSON from a newer version of BlazorBlocks, throws a `BlazorBlocksFormatException`. Its message says what is wrong and where.
- A block whose type the configuration doesn't have becomes an `UnknownBlockModel`. See [Renaming and removing](./renaming-and-removing.md).

JSON that comes from a user is untrusted. See [Security](./security.md).

## Save: GetJson

```csharp
string json = Blocks.GetJson(page);
```

Store the string in a text column or a file. The format is described in [JSON format](./json-format.md). The JSON holds the content that the authors wrote, not the HTML, so a later version of your site can render it differently.

`GetJson` throws an `InvalidOperationException` if the page has a block that the configuration doesn't have, except unknown blocks, which are written back unchanged.

## Display: three options

| | Use it when |
|---|---|
| `<BlazorBlocksView Model="page" />` | You show a page in a Razor component. It's the usual choice. |
| `Blocks.GetHtml(page, ct)` | You need a string: e-mail, RSS, a cache, a search index, a minimal API or a static file. |
| `Blocks.GetHtml(block, ct)` | You need one block, for example in a unit test or a preview. |

### BlazorBlocksView

```razor
<BlazorBlocksView Model="_page" Name="Articles" />
```

- `Model` is the page. `Name` is the configuration, and is left out for the default.
- It adds no wrapper element. Put it in your own `<article>` or `<div>`.
- It needs no JavaScript and no editor styles, so it works with static server rendering, interactive server and WebAssembly.
- Components inside blocks stay components, so a custom block can be interactive.
- Blocks the configuration doesn't have are left out.

### GetHtml

```csharp
string html = await Blocks.GetHtml(page, ct);
```

The output is the same as the output of `BlazorBlocksView`. It works anywhere you can get the service, including a minimal API endpoint or a background service that creates a scope.

Output of a custom block that needs a service is rendered with the service provider that the `BlazorBlocksService` came from.

Show the string in a component with `(MarkupString)html`. That is safe for output of the built-in blocks only because they encode or sanitize their content. See [Security](./security.md).

A single block:

```csharp
string html = await Blocks.GetHtml(new TitleBlockModel { Title = "Hello" }, ct);
```

This returns `<h1>Hello</h1>`.

## An example: save to a file and show it

```csharp
app.MapGet("/pages/{name}", async (string name, BlazorBlocksService blocks, CancellationToken ct) =>
{
    var json = await File.ReadAllTextAsync($"pages/{Path.GetFileName(name)}.json", ct);
    var html = await blocks.GetHtml(blocks.Load(json), ct);
    return Results.Content(html, "text/html");
});
```

## Cache the HTML

Rendering is fast, but a page that many visitors read can be rendered once, when it is saved, and stored next to the JSON. Keep the JSON as the source, because it can be rendered again after an upgrade.
