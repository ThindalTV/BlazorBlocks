using BlazorBlocks;
using BlazorBlocks.Blocks.ButtonBlock;
using BlazorBlocks.Blocks.DividerBlock;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Blocks.Markdown;
using BlazorBlocks.Blocks.Wysiwyg;
using BlazorBlocks.Sample.WASM;
using BlazorBlocks.Sample.WASM.CustomBlocks.SampleBlock;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// The default editor: every built-in block and group, Markdown, rich text and the custom block.
builder.Services.AddBlazorBlocks()
    .AddMarkdownBlock()
    .AddWysiwygBlock()
    .AddBlock<SampleBlockModel, SampleBlockEditor, SampleBlockRenderer>(
        "acme.sample", "Note", "A highlighted note: information, a tip or a warning.", "icons/note.svg");

// Named editors get exactly the blocks and groups added here.
builder.Services.AddBlazorBlocks("article", editor => editor
    .AddGroup("demo.one", "1 column", 12)
    .AddGroup("demo.two", "2 columns", 6, 6)
    .AddBlock<TitleBlockModel, TitleBlockEditor, TitleBlockRenderer>("bb.title", "Title", "A heading.", "_content/BlazorBlocks/icons/title.svg")
    .AddMarkdownBlock()
    .AddBlock<ImageBlockModel, ImageBlockEditor, ImageBlockRenderer>("bb.image", "Image", "A picture.", "_content/BlazorBlocks/icons/image.svg")
    .AddBlock<QuoteBlockModel, QuoteBlockEditor, QuoteBlockRenderer>("bb.quote", "Quote", "A highlighted quotation.", "_content/BlazorBlocks/icons/quote.svg"));

builder.Services.AddBlazorBlocks("promo", editor => editor
    .AddGroup("demo.one", "1 column", 12)
    .AddGroup("demo.side", "Small and large", 4, 8)
    .AddBlock<TitleBlockModel, TitleBlockEditor, TitleBlockRenderer>("bb.title", "Title", "A heading.", "_content/BlazorBlocks/icons/title.svg")
    .AddBlock<ButtonBlockModel, ButtonBlockEditor, ButtonBlockRenderer>("bb.button", "Button", "A link that looks like a button.", "_content/BlazorBlocks/icons/button.svg")
    .AddBlock<DividerBlockModel, DividerBlockEditor, DividerBlockRenderer>("bb.divider", "Divider", "A line or empty space.", "_content/BlazorBlocks/icons/divider.svg"));

builder.Services.AddScoped<DemoPage>();

await builder.Build().RunAsync();
