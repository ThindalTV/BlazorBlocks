# Storing uploaded images

Without any setup, an image that is uploaded in the image block is embedded in the saved JSON as base64. That is easy, but
it makes pages heavy. Add an image store to keep the files somewhere else, such as on disk, in blob storage or behind an
API. The page then only saves the address of the image.

```csharp
builder.Services.AddBlazorBlocks()
    .AddImageStore<MyImageStore>();
```

A store is one method. It gets the file and returns the address:

```csharp
public interface IImageStore
{
    Task<string> Store(ImageUpload upload, CancellationToken ct);
}
```

| `ImageUpload` | |
|---|---|
| `Content` | The bytes, as a stream. Read it once, with asynchronous methods, before `Store` finishes. |
| `FileName` | The name of the file on the user's computer, without folders. |
| `ContentType` | The MIME type, such as `image/png`. It is one of the allowed types. |

> [!IMPORTANT]
> **Your app must validate and authorize uploads itself.** The editor checks the type and the size so that users get a
> clear message, not to protect your server. The file name, the type and the content all come from the browser and can be
> made up, and anyone who finds an upload endpoint can call it without the editor. See the
> [checklist](#validate-and-authorize) below.

## Interactive server

The store runs in your app, so it can save the file directly. This class saves images in a folder and is used by both
examples on this page:

```csharp
public sealed class ImageFolder(IWebHostEnvironment environment)
{
    public string Path { get; } = Directory.CreateDirectory(
        System.IO.Path.Combine(environment.ContentRootPath, "uploads")).FullName;

    /// <summary>Saves an image and returns its address, or null when the file is not a PNG, JPEG, GIF or WebP image.</summary>
    public async Task<string?> Save(Stream content, CancellationToken ct)
    {
        var header = new byte[12];
        var length = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        if (GetExtension(header) is not { } extension)
        {
            return null;
        }

        // A name of our own: the user's could overwrite a file, leave the folder or have another extension.
        var name = $"{Guid.NewGuid():N}{extension}";
        var path = System.IO.Path.Combine(Path, name);
        try
        {
            await using var file = File.Create(path);
            await file.WriteAsync(header.AsMemory(0, length), ct);
            await content.CopyToAsync(file, ct);
        }
        catch
        {
            File.Delete(path); // Too large, cancelled or disconnected: don't keep half a file.
            throw;
        }

        return $"/images/{name}";
    }

    private static string? GetExtension(byte[] header) => header switch
    {
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, ..] => ".png",
        [0xFF, 0xD8, 0xFF, ..] => ".jpg",
        [0x47, 0x49, 0x46, 0x38, ..] => ".gif",
        [0x52, 0x49, 0x46, 0x46, _, _, _, _, 0x57, 0x45, 0x42, 0x50, ..] => ".webp",
        _ => null,
    };
}

public sealed class FolderImageStore(ImageFolder folder) : IImageStore
{
    public async Task<string> Store(ImageUpload upload, CancellationToken ct) =>
        await folder.Save(upload.Content, ct)
        ?? throw new InvalidOperationException("The file is not an image of a supported type.");
}
```

```csharp
builder.Services.AddSingleton<ImageFolder>();
builder.Services.AddBlazorBlocks().AddImageStore<FolderImageStore>();

var app = builder.Build();

// MapStaticAssets only knows the files that existed when the app was built, so uploads need this.
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(app.Services.GetRequiredService<ImageFolder>().Path),
    RequestPath = "/images",
    OnPrepareResponse = file => file.Context.Response.Headers.XContentTypeOptions = "nosniff",
});
```

Protect the page that has the editor, for example with `[Authorize(Policy = "EditPages")]`. If not everyone who can open
that page may upload images, check it in the store too.

## WebAssembly

The store runs in the browser, so it sends the file to an endpoint on your server:

```csharp
public sealed class ApiImageStore(HttpClient http) : IImageStore
{
    public async Task<string> Store(ImageUpload upload, CancellationToken ct)
    {
        using var content = new StreamContent(upload.Content);
        content.Headers.ContentType = new(upload.ContentType);

        using var response = await http.PostAsync("api/images", content, ct);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<string>(ct)
            ?? throw new InvalidOperationException("The server returned no address.");
    }
}
```

The endpoint, as a minimal API that uses the same `ImageFolder` and static files as above:

```csharp
app.MapPost("/api/images", async (HttpRequest request, ImageFolder folder, CancellationToken ct) =>
    {
        // Also keeps forms on other sites from posting here with the user's cookies: they can't send this type.
        if (request.ContentType?.StartsWith("image/", StringComparison.OrdinalIgnoreCase) != true)
        {
            return Results.StatusCode(StatusCodes.Status415UnsupportedMediaType);
        }

        return await folder.Save(request.Body, ct) is { } url ? Results.Ok(url) : Results.BadRequest();
    })
    .RequireAuthorization("EditPages")
    .WithMetadata(new RequestSizeLimitAttribute(10 * 1024 * 1024));
```

An app with both render modes registers a store in each project: `FolderImageStore` on the server and `ApiImageStore` in
the client.

## Validate and authorize

- **Who:** require a signed-in user who may edit pages, on the endpoint and not only on the page with the editor.
- **What:** look at the content of the file, as `GetExtension` above does, or decode and re-encode the image with an image
  library. Don't trust `ContentType` or the extension.
- **How much:** limit the size on the server, and consider a rate limit or a quota per user.
- **Where:** make up the name yourself, and store files outside the folders of the app's code and configuration. Never use
  `FileName` as a path.
- **Serving:** send `X-Content-Type-Options: nosniff`, and serve uploads from a domain of their own if you can.

## Limits

The editor's limits are set per editor configuration:

```csharp
builder.Services.AddBlazorBlocks()
    .AddImageStore<MyImageStore>(images =>
    {
        images.MaxBytes = 5 * 1024 * 1024;
        images.AllowedTypes = ["image/png", "image/jpeg"];
    });
```

| | With a store | Embedded |
|---|---|---|
| `MaxBytes` | 10 MB | 1 MB |
| `AllowedTypes` | PNG, JPEG, GIF, WebP | PNG, JPEG, GIF, WebP, SVG |

The size is checked before the upload starts, and again while the file is read, since the size the browser reports can be
wrong. Reading `Content` past the limit throws an exception. If your server has a lower limit than the editor, lower this
one too, so that users get the right message.

Without a store, change the limits for embedded images with `ConfigureEmbeddedImages(images => ...)`.

### SVG

An SVG file can contain scripts. They don't run when a page shows the file in an `<img>`, which is how the image block shows
it, so embedding SVG is safe. They do run when someone opens the file itself, and if that happens on your domain, the script
can act as that user. A store therefore doesn't accept SVG unless you add it:

```csharp
images.AllowedTypes.Add("image/svg+xml");
```

Only do that when your app does at least one of these:

- serves the files from a separate domain without cookies,
- sends `Content-Security-Policy: default-src 'none'; style-src 'unsafe-inline'; sandbox` with them,
- removes scripts from them before they are stored.

The SVG block is an alternative. It cleans the markup and saves it in the page.

## Several editor configurations

A store belongs to one configuration. The others keep embedding images until they get a store of their own:

```csharp
builder.Services.AddBlazorBlocks().AddImageStore<PageImageStore>();
builder.Services.AddBlazorBlocks("Articles").AddImageStore<ArticleImageStore>(images => images.MaxBytes = 2 * 1024 * 1024);
builder.Services.AddBlazorBlocks("Notes"); // Embeds images.
```

The store is created by dependency injection, as a scoped service. To use another lifetime or a factory, register the class
yourself, for example with `builder.Services.AddSingleton<MyImageStore>()`. On interactive server a scope lasts as long as
the user's connection, so use `IDbContextFactory` rather than a `DbContext`. Several image blocks can upload at the same
time through the same instance.

## What the editor does

- It shows progress, and an error with **Try again** if the store throws. The exception is logged and never shown to the
  user. The block keeps the image it had.
- It cancels `ct` when the user picks another file, types a URL, or removes or moves the block. A file that had already
  been stored by then is not used. Files of images that are later replaced or deleted are not removed either, so clean up
  files that no page refers to if that matters to you.
- It only accepts an `http` or `https` address, or one relative to your site, from the store. Return one that starts with
  `/` or `https://`. An address such as `images/1.png` depends on which page shows it.
- With a store, embedding is no longer offered. Pages with embedded images still work, and an embedded image is kept
  until the user replaces it.

The rich text block doesn't use the image store yet. It only takes images that have an address, so image files that are
pasted into it are ignored.
