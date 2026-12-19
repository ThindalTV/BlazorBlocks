using BlazorBlocks.Blocks.ImageBlock;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BlazorBlocks.Tests.Model;

/// <summary>Uploading images in the image block, with and without an image store of the app (issue #71).</summary>
public sealed class ImageUploadTests : TestContext
{
    private const string OldUrl = "/old.png";

    private sealed class TestFile(string contentType, byte[] content, string name = "photo.png", long? reportedSize = null) : IBrowserFile
    {
        public string Name => name;
        public DateTimeOffset LastModified => default;
        public long Size => reportedSize ?? content.Length;
        public string ContentType => contentType;
        public Stream OpenReadStream(long maxAllowedSize, CancellationToken cancellationToken) => new MemoryStream(content);
    }

    /// <summary>Reads each file, and then waits for the test to finish the upload.</summary>
    private class TestStore : IImageStore
    {
        public List<(ImageUpload Upload, byte[] Content, TaskCompletionSource<string> Result, CancellationToken Token)> Uploads { get; } = [];

        public async Task<string> Store(ImageUpload upload, CancellationToken ct)
        {
            using var content = new MemoryStream();
            await upload.Content.CopyToAsync(content, ct);
            var result = new TaskCompletionSource<string>();
            Uploads.Add((upload, content.ToArray(), result, ct));
            return await Finish(result.Task, ct);
        }

        protected virtual Task<string> Finish(Task<string> result, CancellationToken ct) => result.WaitAsync(ct);
    }

    private sealed class StubbornStore : TestStore
    {
        protected override Task<string> Finish(Task<string> result, CancellationToken ct) => result;
    }

    private sealed class SwallowingStore : IImageStore
    {
        public async Task<string> Store(ImageUpload upload, CancellationToken ct)
        {
            try
            {
                await upload.Content.CopyToAsync(Stream.Null, ct);
            }
            catch (IOException)
            {
            }

            return "/cut-off.png";
        }
    }

    private sealed class BrokenStore : IImageStore
    {
        public BrokenStore() => throw new InvalidOperationException("secret constructor");

        public Task<string> Store(ImageUpload upload, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class ErrorLog : ILoggerProvider, ILogger
    {
        public List<Exception?> Errors { get; } = [];
        public ILogger CreateLogger(string categoryName) => this;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Dispose() { }

        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (level == LogLevel.Error)
            {
                Errors.Add(exception);
            }
        }
    }

    private readonly TestStore _store = new();
    private readonly ErrorLog _log = new();
    private readonly ImageBlockModel _image = new() { ImageUrl = OldUrl, AltText = "A" };
    private int _updates;

    public ImageUploadTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddLogging(l => l.AddProvider(_log));
        Services.AddSingleton(_store);
    }

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(string? name = null) =>
        RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, TestPages.With(_image))
            .Add(c => c.Name, name)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => _updates++)));

    private IRenderedComponent<BlazorBlocksEditor> RenderEditorWithStore(Action<ImageUploadOptions>? configure = null)
    {
        Services.AddBlazorBlocks().AddImageStore<TestStore>(configure);
        return RenderEditor();
    }

    private IRenderedComponent<BlazorBlocksEditor> RenderEditorWithoutStore(Action<ImageUploadOptions>? configure = null)
    {
        var builder = Services.AddBlazorBlocks();
        if (configure is not null)
        {
            builder.ConfigureEmbeddedImages(configure);
        }

        _image.Source = ImageSourceMode.Embedded;
        return RenderEditor();
    }

    private static Task Choose(IRenderedComponent<BlazorBlocksEditor> editor, params IBrowserFile[] files)
    {
        var input = editor.FindComponent<InputFile>().Instance;
        return editor.InvokeAsync(() => input.OnChange.InvokeAsync(new InputFileChangeEventArgs(files)));
    }

    private static TestFile Png(params byte[] content) => new("image/png", content);

    private static string Error(IRenderedComponent<BlazorBlocksEditor> editor) => editor.Find("[role=alert]").TextContent;

    private void AssertUnchanged()
    {
        Assert.Equal(OldUrl, _image.ImageUrl);
        Assert.Equal(ImageSourceMode.Url, _image.Source);
        Assert.Equal(0, _updates);
    }

    // ---- With a store ----

    [Fact]
    public async Task Upload_GoesToTheStore_AndBecomesANormalUrlImage()
    {
        var editor = RenderEditorWithStore();

        var upload = Choose(editor, new TestFile("IMAGE/PNG", [1, 2, 3], @"..\..\a/photo.png"));
        Assert.StartsWith("Uploading ", editor.Find(".bb-field__hint[role=status]").TextContent);
        Assert.NotNull(editor.Find("progress"));
        AssertUnchanged();

        var stored = Assert.Single(_store.Uploads);
        Assert.Equal([1, 2, 3], stored.Content);
        Assert.Equal("photo.png", stored.Upload.FileName);
        Assert.Equal("image/png", stored.Upload.ContentType);
        stored.Result.SetResult("/images/1.png");
        await upload;

        Assert.Equal("/images/1.png", _image.ImageUrl);
        Assert.Equal(1, _updates);
        Assert.Equal("/images/1.png", editor.Find("[id$=-url]").GetAttribute("value"));
        Assert.Empty(editor.FindAll("progress"));
        Assert.Empty(editor.FindAll("[role=alert]"));
        Assert.Contains("has been uploaded", editor.Find(".bb-field__hint[role=status]").TextContent);
        Assert.Contains("\"source\":\"Url\",\"imageUrl\":\"/images/1.png\",\"embeddedData\":null", TestPages.Default.GetJson(TestPages.With(_image)));
    }

    [Fact]
    public async Task Upload_ReplacesAnEmbeddedImage()
    {
        _image.SetEmbeddedImage("image/png", [1]);
        var editor = RenderEditorWithStore();
        Assert.Contains("saved inside the page", editor.Find(".bb-field__hint").TextContent);
        Assert.Empty(editor.FindAll("select"));

        var upload = Choose(editor, Png(2));
        Assert.NotNull(_image.EmbeddedData);
        _store.Uploads[0].Result.SetResult("https://cdn.example.com/1.png");
        await upload;

        Assert.Equal(ImageSourceMode.Url, _image.Source);
        Assert.Null(_image.EmbeddedData);
        Assert.Null(_image.EmbeddedContentType);
    }

    [Fact]
    public void EnteringAUrl_ReplacesAnEmbeddedImage_ButAnEmptyOneDoesNot()
    {
        _image.SetEmbeddedImage("image/png", [1]);
        var editor = RenderEditorWithStore();

        editor.Find("[id$=-url]").Change(" ");
        Assert.NotNull(_image.EmbeddedData);
        Assert.Equal(0, _updates);

        editor.Find("[id$=-url]").Change("/new.png");
        Assert.Equal("/new.png", _image.ResolvedSource);
        Assert.Null(_image.EmbeddedData);
        Assert.Equal(1, _updates);
    }

    [Fact]
    public async Task FailedUpload_KeepsTheImage_HidesTheDetails_AndCanBeTriedAgain()
    {
        var editor = RenderEditorWithStore();

        var upload = Choose(editor, Png(1));
        _store.Uploads[0].Result.SetException(new InvalidOperationException("secret path"));
        await upload;

        AssertUnchanged();
        Assert.Contains("couldn't be uploaded", Error(editor));
        Assert.DoesNotContain("secret", editor.Markup);
        Assert.Equal("secret path", Assert.Single(_log.Errors)!.Message);

        var retry = editor.Find(".bb-field button").ClickAsync(new());
        Assert.Empty(editor.FindAll("[role=alert]"));
        Assert.Equal([1], _store.Uploads[1].Content);
        _store.Uploads[1].Result.SetResult("/2.png");
        await retry;

        Assert.Equal("/2.png", _image.ImageUrl);
        Assert.Empty(editor.FindAll(".bb-field button"));
    }

    [Fact]
    public async Task TimeoutInTheStore_IsAFailure_NotACancellation()
    {
        var editor = RenderEditorWithStore();

        var upload = Choose(editor, Png(1));
        _store.Uploads[0].Result.SetException(new TaskCanceledException("timeout"));
        await upload;

        AssertUnchanged();
        Assert.Contains("couldn't be uploaded", Error(editor));
    }

    [Fact]
    public async Task StoreThatCannotBeCreated_DoesNotBreakTheEditor()
    {
        Services.AddBlazorBlocks().AddImageStore<BrokenStore>();
        var editor = RenderEditor();

        await Choose(editor, Png(1));

        AssertUnchanged();
        Assert.Contains("couldn't be uploaded", Error(editor));
        Assert.Single(_log.Errors);
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("data:image/png;base64,AQID")]
    [InlineData(@"C:\uploads\1.png")]
    [InlineData("mailto:a@example.com")]
    [InlineData("")]
    [InlineData(null)]
    public async Task UnusableUrlFromTheStore_IsAFailure(string? url)
    {
        var editor = RenderEditorWithStore();

        var upload = Choose(editor, Png(1));
        _store.Uploads[0].Result.SetResult(url!);
        await upload;

        AssertUnchanged();
        Assert.Contains("couldn't be uploaded", Error(editor));
        Assert.Contains("TestStore", Assert.Single(_log.Errors)!.Message);
    }

    // ---- Limits ----

    [Fact]
    public async Task TooLargeFile_IsRejectedBeforeItIsSent()
    {
        var editor = RenderEditorWithStore(o => o.MaxBytes = 2048);

        await Choose(editor, Png(new byte[2049]));

        AssertUnchanged();
        Assert.Equal("The image is larger than 2 KB.", Error(editor));
        Assert.Empty(_store.Uploads);
        Assert.Empty(editor.FindAll(".bb-field button"));
    }

    [Fact]
    public async Task TooLargeFile_IsStoppedWhileReading_WhenTheBrowserReportsASmallerSize()
    {
        var editor = RenderEditorWithStore(o => o.MaxBytes = 4);

        await Choose(editor, new TestFile("image/png", [1, 2, 3, 4, 5], reportedSize: 3));

        AssertUnchanged();
        Assert.Equal("The image is larger than 4 bytes.", Error(editor));
        Assert.Empty(_store.Uploads);
    }

    [Fact]
    public async Task TooLargeFile_IsRejected_EvenWhenTheStoreHidesTheError()
    {
        Services.AddBlazorBlocks().AddImageStore<SwallowingStore>(o => o.MaxBytes = 4);
        var editor = RenderEditor();

        await Choose(editor, new TestFile("image/png", [1, 2, 3, 4, 5], reportedSize: 3));

        AssertUnchanged();
        Assert.Contains("larger than", Error(editor));
    }

    [Fact]
    public async Task FileOfExactlyTheLimit_IsAccepted()
    {
        var editor = RenderEditorWithStore(o => o.MaxBytes = 4);

        var upload = Choose(editor, Png(1, 2, 3, 4));
        _store.Uploads[0].Result.SetResult("/1.png");
        await upload;

        Assert.Equal("/1.png", _image.ImageUrl);
    }

    [Theory]
    [InlineData("image/svg+xml")]
    [InlineData("application/pdf")]
    [InlineData("")]
    public async Task WrongType_IsRejected_AndSvgIsOneByDefault(string contentType)
    {
        var editor = RenderEditorWithStore();

        await Choose(editor, new TestFile(contentType, [1]));

        AssertUnchanged();
        Assert.Equal("Unsupported file type. Use PNG, JPEG, GIF or WebP.", Error(editor));
        Assert.Empty(_store.Uploads);
        Assert.Equal("image/png,image/jpeg,image/gif,image/webp", editor.Find("input[type=file]").GetAttribute("accept"));
    }

    [Fact]
    public void Svg_CanBeAllowed()
    {
        var editor = RenderEditorWithStore(o => o.AllowedTypes.Add("image/SVG+xml"));

        _ = Choose(editor, new TestFile("image/svg+xml", [1]));

        Assert.Single(_store.Uploads);
    }

    [Fact]
    public async Task EmptyFile_IsRejected()
    {
        var editor = RenderEditorWithStore();

        await Choose(editor, Png());

        AssertUnchanged();
        Assert.Equal("The file is empty.", Error(editor));
    }

    [Fact]
    public void InvalidOptions_AreReportedAtStartup()
    {
        var builder = new ServiceCollection().AddBlazorBlocks();

        Assert.Throws<ArgumentException>(() => builder.AddImageStore<TestStore>(o => o.MaxBytes = 0));
        Assert.Throws<ArgumentException>(() => builder.AddImageStore<TestStore>(o => o.AllowedTypes = []));
        Assert.Throws<ArgumentException>(() => builder.AddImageStore<TestStore>(o => o.AllowedTypes = ["image/*"]));
        Assert.Throws<ArgumentException>(() => builder.ConfigureEmbeddedImages(o => o.AllowedTypes.Add("text/html")));
    }

    // ---- Cancellation and replacement ----

    [Fact]
    public async Task RemovingTheEditor_CancelsTheUpload()
    {
        var editor = RenderEditorWithStore();
        var upload = Choose(editor, Png(1));
        Assert.False(_store.Uploads[0].Token.IsCancellationRequested);

        DisposeComponents();
        await upload.WaitAsync(TimeSpan.FromSeconds(10));

        Assert.True(_store.Uploads[0].Token.IsCancellationRequested);
        AssertUnchanged();
        Assert.Empty(_log.Errors);
    }

    [Fact]
    public async Task ChoosingAnotherFile_CancelsTheFirstUpload()
    {
        var editor = RenderEditorWithStore();
        var first = Choose(editor, Png(1));

        var second = Choose(editor, Png(2));
        await first;
        Assert.True(_store.Uploads[0].Token.IsCancellationRequested);
        Assert.False(_store.Uploads[1].Token.IsCancellationRequested);
        Assert.NotNull(editor.Find("progress"));
        Assert.Empty(editor.FindAll("[role=alert]"));

        _store.Uploads[1].Result.SetResult("/2.png");
        await second;

        Assert.Equal("/2.png", _image.ImageUrl);
        Assert.Equal(1, _updates);
        Assert.Empty(_log.Errors);
    }

    [Fact]
    public async Task ReplacedUpload_IsIgnored_WhenTheStoreFinishesItAnyway()
    {
        var store = new StubbornStore();
        Services.AddSingleton(store);
        Services.AddBlazorBlocks().AddImageStore<StubbornStore>();
        var editor = RenderEditor();
        var first = Choose(editor, Png(1));
        var second = Choose(editor, Png(2));

        store.Uploads[1].Result.SetResult("/2.png");
        await second;
        store.Uploads[0].Result.SetResult("/1.png");
        await first;

        Assert.Equal("/2.png", _image.ImageUrl);
        Assert.Equal(1, _updates);
    }

    [Fact]
    public async Task EnteringAUrl_CancelsTheUpload()
    {
        var editor = RenderEditorWithStore();
        var upload = Choose(editor, Png(1));

        editor.Find("[id$=-url]").Change("/typed.png");
        await upload;

        Assert.True(_store.Uploads[0].Token.IsCancellationRequested);
        Assert.Equal("/typed.png", _image.ImageUrl);
        Assert.Empty(editor.FindAll("progress"));
    }

    [Fact]
    public async Task ClosingTheFileDialogWithoutAFile_ChangesNothing()
    {
        var editor = RenderEditorWithStore();
        _ = Choose(editor, Png(1));

        await Choose(editor);

        Assert.False(_store.Uploads[0].Token.IsCancellationRequested);
        Assert.NotNull(editor.Find("progress"));
    }

    // ---- Without a store ----

    [Fact]
    public async Task WithoutAStore_TheImageIsEmbedded()
    {
        var editor = RenderEditorWithoutStore();
        Assert.Contains("image/svg+xml", editor.Find("input[type=file]").GetAttribute("accept"));

        await Choose(editor, Png(1, 2, 3));

        Assert.Equal("data:image/png;base64,AQID", _image.ResolvedSource);
        Assert.Equal(1, _updates);
        Assert.Empty(_store.Uploads);
    }

    [Fact]
    public async Task WithoutAStore_OneMegabyteIsTheDefaultLimit()
    {
        var editor = RenderEditorWithoutStore();

        await Choose(editor, Png(new byte[(1024 * 1024) + 1]));
        Assert.Equal("The image is larger than 1 MB.", Error(editor));
        Assert.Null(_image.EmbeddedData);

        await Choose(editor, Png(new byte[1024 * 1024]));
        Assert.NotNull(_image.EmbeddedData);
        Assert.Empty(editor.FindAll("[role=alert]"));
    }

    [Fact]
    public async Task WithoutAStore_TheLimitsCanBeChanged()
    {
        var editor = RenderEditorWithoutStore(o =>
        {
            o.MaxBytes = 2 * 1024 * 1024;
            o.AllowedTypes = ["image/avif"];
        });

        await Choose(editor, Png(1));
        Assert.Equal("Unsupported file type. Use AVIF.", Error(editor));

        await Choose(editor, new TestFile("image/avif", new byte[(1024 * 1024) + 1]));
        Assert.StartsWith("data:image/avif;", _image.ResolvedSource);
    }

    [Fact]
    public async Task WithoutAStore_AFailedReadKeepsTheImage()
    {
        var editor = RenderEditorWithoutStore();
        _image.SetEmbeddedImage("image/png", [1]);

        await Choose(editor, new TestFile("image/png", new byte[(1024 * 1024) + 1], reportedSize: 5));

        Assert.Equal("data:image/png;base64,AQ==", _image.ResolvedSource);
        Assert.Equal("The image is larger than 1 MB.", Error(editor));
    }

    // ---- Configurations and registration ----

    [Fact]
    public void StoresAndLimits_BelongToOneConfiguration()
    {
        var other = new StubbornStore();
        Services.AddSingleton(other);
        Services.AddBlazorBlocks();
        Services.AddBlazorBlocks("A").AddImageStore<TestStore>();
        Services.AddBlazorBlocks("B").AddImageStore<StubbornStore>(o => o.AllowedTypes = ["image/gif"]);

        Assert.NotNull(RenderEditor().Find("select[id$=-source]"));

        _ = Choose(RenderEditor("A"), Png(1));
        Assert.Single(_store.Uploads);
        Assert.Empty(other.Uploads);

        var b = RenderEditor("B");
        _ = Choose(b, Png(1));
        Assert.Contains("Use GIF", Error(b));
        _ = Choose(b, new TestFile("image/gif", [1]));
        Assert.Single(other.Uploads);
        Assert.Single(_store.Uploads);
    }

    [Fact]
    public void Store_IsScopedByDefault_AndKeepsTheAppsOwnRegistration()
    {
        var services = new ServiceCollection();
        services.AddBlazorBlocks().AddImageStore<StubbornStore>();
        services.AddSingleton<TestStore>();
        services.AddBlazorBlocks("A").AddImageStore<TestStore>();

        Assert.Equal(ServiceLifetime.Scoped, Assert.Single(services, d => d.ServiceType == typeof(StubbornStore)).Lifetime);
        Assert.Equal(ServiceLifetime.Singleton, Assert.Single(services, d => d.ServiceType == typeof(TestStore)).Lifetime);
    }

    [Fact]
    public void EveryField_HasALabel_AndItsOwnId()
    {
        var editor = RenderEditorWithStore();

        var fields = editor.FindAll("input, select").ToList();
        Assert.Equal(6, fields.Count);
        Assert.Equal(6, fields.Select(f => f.Id).Distinct().Count());
        Assert.All(fields, f => Assert.Single(editor.FindAll("label"), l => l.GetAttribute("for") == f.Id));
    }

    [Fact]
    public void ChangingTheUrl_RaisesOnModelUpdated()
    {
        RenderEditorWithStore().Find("[id$=-url]").Change("/new.png");

        Assert.Equal("/new.png", _image.ImageUrl);
        Assert.Equal(1, _updates);
    }
}
