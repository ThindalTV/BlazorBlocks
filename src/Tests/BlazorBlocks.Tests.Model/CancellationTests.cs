using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.SvgBlock;
using BlazorBlocks.Customization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;

namespace BlazorBlocks.Tests.Model;

/// <summary>Block editors pass on a token that is cancelled when they are removed (issue #56).</summary>
public sealed class CancellationTests : TestContext
{
    private sealed class TrackedModel : BaseBlockModel
    {
        public CancellationToken Token { get; private set; }

        public override Task OnValuesChanged(CancellationToken ct)
        {
            Token = ct;
            return Task.CompletedTask;
        }
    }

    private sealed class TrackedEditor : BlockEditor<TrackedModel>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "button");
            builder.AddAttribute(1, "class", "tracked");
            builder.AddAttribute(2, "onclick", EventCallback.Factory.Create(this, OnValuesChanged));
            builder.CloseElement();
        }
    }

    private sealed class TrackedRenderer : BlockRenderer<TrackedModel>;

    private sealed class SlowFile(string contentType) : IBrowserFile
    {
        public CancellationToken Token { get; private set; }
        public string Name => "file";
        public DateTimeOffset LastModified => default;
        public long Size => 10;
        public string ContentType => contentType;

        public Stream OpenReadStream(long maxAllowedSize, CancellationToken cancellationToken)
        {
            Token = cancellationToken;
            return new NeverEndingStream();
        }
    }

    private sealed class NeverEndingStream : MemoryStream
    {
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return 0;
        }

        public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken) =>
            Task.Delay(Timeout.Infinite, cancellationToken);
    }

    public CancellationTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks().AddBlock<TrackedModel, TrackedEditor, TrackedRenderer>("test.tracked", "Tracked");
    }

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(BaseBlockModel block) =>
        RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, TestPages.With(block)));

    [Fact]
    public void ModelHook_GetsATokenThatIsCancelledWithTheEditor()
    {
        var model = new TrackedModel();
        RenderEditor(model).Find(".tracked").Click();
        Assert.True(model.Token.CanBeCanceled);
        Assert.False(model.Token.IsCancellationRequested);

        DisposeComponents();

        Assert.True(model.Token.IsCancellationRequested);
    }

    [Fact]
    public async Task FileReads_StopWhenTheEditorIsRemoved()
    {
        foreach (var block in new BaseBlockModel[] { new ImageBlockModel { Source = ImageSourceMode.Embedded }, new SvgBlockModel() })
        {
            var file = new SlowFile("image/png");
            var editor = RenderEditor(block);
            var input = editor.FindComponent<InputFile>().Instance;
            var read = editor.InvokeAsync(() => input.OnChange.InvokeAsync(new InputFileChangeEventArgs([file])));
            Assert.False(file.Token.IsCancellationRequested);

            DisposeComponents();

            Assert.True(file.Token.IsCancellationRequested);
            await Task.WhenAny(read).WaitAsync(TimeSpan.FromSeconds(10));
            Assert.True(read.IsCompleted);
        }
    }
}
