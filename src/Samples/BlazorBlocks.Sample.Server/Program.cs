using BlazorBlocks;
using BlazorBlocks.Blocks.Markdown;
using BlazorBlocks.Blocks.Wysiwyg;
using BlazorBlocks.Sample.Server;
using BlazorBlocks.Sample.Server.Components;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<PageStore>();
builder.Services.AddSingleton<ImageFolder>();

builder.Services.AddBlazorBlocks()
    .AddMarkdownBlock()
    .AddWysiwygBlock()
    .AddImageStore<FolderImageStore>();

var app = builder.Build();

app.UseAntiforgery();

app.MapStaticAssets();

// MapStaticAssets only knows the files that existed when the app was built, so uploaded images need this.
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(app.Services.GetRequiredService<ImageFolder>().Path),
    RequestPath = "/images",
    OnPrepareResponse = file => file.Context.Response.Headers.XContentTypeOptions = "nosniff",
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
