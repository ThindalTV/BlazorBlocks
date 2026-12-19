# Custom blocks

You can add your own blocks. A block has four parts:

1. A **model**, which holds the data and is saved with the page.
2. An **editor** component, which authors use to change the data.
3. A **renderer** component, which writes the public HTML.
4. A **registration**, which gives the block an ID and a name.

This page builds a product block. Put the files anywhere in your app, or in a Razor class library.

## The model

The model derives from `BaseBlockModel`. It needs a public constructor without parameters. Its public properties are saved as JSON. See [JSON format](./json-format.md#blocks) for the rules.

```csharp
using BlazorBlocks.Customization;

namespace Acme.Blocks;

public class ProductBlockModel : BaseBlockModel
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? Url { get; set; }
}
```

The model is plain data. Don't put rendering in it. Mark properties that you work out from others with `[JsonIgnore]`, so they aren't saved.

### OnValuesChanged on the model

`BaseBlockModel` has a virtual method `OnValuesChanged(CancellationToken ct)`. It runs after the author has changed the block, before the host is told. Override it to update derived values:

```csharp
public override Task OnValuesChanged(CancellationToken ct)
{
    Name = Name.Trim();
    return Task.CompletedTask;
}
```

## The editor

The editor inherits `BlockEditor<TModel>`. It gets the model as the `Model` parameter. Change the model directly, and call `OnValuesChanged` after every change. That calls the model's method, and then tells the page editor, which raises `OnModelUpdated` on `BlazorBlocksEditor`.

```razor
@using Acme.Blocks
@using BlazorBlocks.Customization
@inherits BlockEditor<ProductBlockModel>

<div class="bb-field">
    <label class="bb-field__label" for="@FieldId("name")">Name</label>
    <input type="text" id="@FieldId("name")" @bind="Model.Name" @bind:after="OnValuesChanged" />
</div>
<div class="bb-field">
    <label class="bb-field__label" for="@FieldId("price")">Price</label>
    <input type="number" step="0.01" id="@FieldId("price")" @bind="Model.Price" @bind:after="OnValuesChanged" />
</div>
<div class="bb-field">
    <label class="bb-field__label" for="@FieldId("url")">Link</label>
    <input type="text" id="@FieldId("url")" @bind="Model.Url" @bind:after="OnValuesChanged" />
</div>
```

`bb-field` and `bb-field__label` are the editor's own classes for a labelled field. They are in `blazorblocks-editor.css`.

### FieldId

Several editors of the same kind can be on one page, and an element ID has to be unique. `FieldId("name")` gives an ID that is unique to this editor instance. Use it for `id` and `for`, so that every label belongs to its input.

### DisposalToken

When the author removes or moves the block, the editor component is disposed. Anything it awaits should stop then. `DisposalToken` is cancelled at that moment. Pass it to what you await:

```razor
@inject IProductCatalog Catalog

<button type="button" class="bb-button bb-button--secondary" @onclick="FillFromCatalog">Fill in from the catalog</button>

@code {
    private async Task FillFromCatalog()
    {
        var product = await Catalog.Find(Model.Name, DisposalToken);
        if (product is not null)
        {
            Model.Price = product.Price;
            await OnValuesChanged();
        }
    }
}
```

If you override `Dispose`, call `base.Dispose()`. If you also implement `IAsyncDisposable`, call it from `DisposeAsync` as well, because Blazor then only calls `DisposeAsync`.

## The renderer

The renderer inherits `BlockRenderer<TModel>`. It writes the HTML that visitors get. It is a normal component: it can inject services, and it can contain other components.

```razor
@using Acme.Blocks
@using BlazorBlocks.Customization
@inherits BlockRenderer<ProductBlockModel>

<div class="acme-product">
    <h3 class="acme-product__name">@Model.Name</h3>
    <p class="acme-product__price">@Model.Price.ToString("C")</p>
    @if (Link is not null)
    {
        <a class="acme-product__link" href="@Link">Buy</a>
    }
</div>

@code {
    // Only absolute http and https addresses are written to the page.
    private string? Link =>
        Uri.TryCreate(Model.Url, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https" ? uri.AbsoluteUri : null;
}
```

Razor encodes `@Model.Name`. Never write author content with `MarkupString` unless you have sanitized it. A link needs more care, because Razor doesn't change a `javascript:` address in `href`. The renderer above writes only absolute `http` and `https` addresses. The built-in blocks also allow relative links, `mailto` and `tel`. See [Security](./security.md#writing-a-custom-block).

## Registering it

Register the block when you add BlazorBlocks. The type arguments are the model, the editor and the renderer, in that order:

```csharp
builder.Services.AddBlazorBlocks()
    .AddBlock<ProductBlockModel, ProductBlockEditor, ProductBlockRenderer>(
        "acme.product",
        "Product",
        description: "A product with a price and a link.",
        iconUrl: "_content/Acme.Blocks/icons/product.svg");
```

| Parameter | Meaning |
|---|---|
| `typeId` | Identifies the block in saved JSON. Use a prefix of your own, such as `acme.`. Names that start with `bb.` are used by BlazorBlocks. **Never change it** once pages have been saved. See [Renaming and removing](./renaming-and-removing.md). |
| `name` | The name in the editor. |
| `description` | Optional. One line under the name in the "Add new block" dialog. |
| `iconUrl` | Optional. The address of an image for the dialog. |

A type ID belongs to one model, in every configuration. Using the same ID for two models, or two IDs for one model, throws an `InvalidOperationException` when the app starts. Registering the same ID again in the same configuration replaces the earlier registration, so you can change the name, icon, editor or renderer of a built-in block.

### The icon

The icon is shown as an image in the dialog. Use a file in your own package or site, for example in the `wwwroot` of a Razor class library, which is served as `_content/<package name>/icons/product.svg`. Don't point at another website. An SVG used this way can't use `currentColor`, so give it colours of its own. A block without an icon gets none.

### In an add-on package

To share a block, wrap the registration in an extension method on `BlazorBlocksBuilder`, as the Markdown package does:

```csharp
using BlazorBlocks;

namespace Acme.Blocks;

public static class ProductBlockBuilderExtensions
{
    public static BlazorBlocksBuilder AddProductBlock(this BlazorBlocksBuilder builder) =>
        builder.AddBlock<ProductBlockModel, ProductBlockEditor, ProductBlockRenderer>(
            "acme.product", "Product", "A product with a price and a link.");
}
```

Then `builder.Services.AddBlazorBlocks().AddProductBlock()` works, and so does `editor.AddProductBlock()` inside a named configuration. A block that needs services or options can add them through `builder.Services`.

## Testing

A block can be tested without a browser. `BlazorBlocksService.GetHtml(block, ct)` renders one block, and `GetJson` and `Load` check that it survives a round trip:

```csharp
using BlazorBlocks;
using Microsoft.Extensions.DependencyInjection;

public class ProductBlockTests
{
    private static readonly BlazorBlocksService Blocks = new ServiceCollection()
        .AddBlazorBlocks().AddProductBlock().Services
        .BuildServiceProvider()
        .GetRequiredService<BlazorBlocksService>();

    [Fact]
    public async Task Encodes_the_name()
    {
        var html = await Blocks.GetHtml(
            new ProductBlockModel { Name = "<script>x</script>" },
            TestContext.Current.CancellationToken);

        Assert.DoesNotContain("<script>", html);
    }

    [Fact]
    public void Survives_a_round_trip()
    {
        var page = Blocks.Load("""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{"type":"acme.product","data":{"name":"Chair","price":19.5,"url":null}}]}]}]}""");

        var block = Assert.IsType<ProductBlockModel>(page.Groups[0].Columns[0].Blocks[0].Block);
        Assert.Equal("Chair", block.Name);
        Assert.Contains("\"name\":\"Chair\"", Blocks.GetJson(page));
    }
}
```

`TestContext.Current.CancellationToken` is the token of xUnit v3. Use your test framework's own token.

Test the encoding of every text property with hostile input, such as `<script>` and `"><img onerror=x>`. Test the round trip of every property.
