using BlazorBlocks.Blocks.SvgBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Internals.Support;
using BlazorBlocks.Models;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace BlazorBlocks.Tests.Model;

/// <summary>Paths of the base system that the other tests don't reach.</summary>
public sealed class EdgeCaseTests : TestContext
{
    private readonly CancellationTokenSource _cts = new();
    private int _updates;

    public EdgeCaseTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks();
    }

    protected override void Dispose(bool disposing)
    {
        _cts.Dispose();
        base.Dispose(disposing);
    }

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(BlazorBlocksModel page) =>
        RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, page)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => _updates++)));

    // ---- SVG files ----

    private sealed class BrokenFile : IBrowserFile
    {
        public string Name => "a.svg";
        public DateTimeOffset LastModified => default;
        public long Size => 10;
        public string ContentType => "image/svg+xml";
        public Stream OpenReadStream(long maxAllowedSize, CancellationToken cancellationToken) => throw new IOException("secret detail");
    }

    private Task ChooseFile(IRenderedComponent<BlazorBlocksEditor> editor, params IBrowserFile[] files)
    {
        var input = editor.FindComponent<InputFile>();
        return input.InvokeAsync(() => input.Instance.OnChange.InvokeAsync(new InputFileChangeEventArgs(files)));
    }

    [Fact]
    public void SvgFile_ReplacesTheMarkup()
    {
        var block = new SvgBlockModel { Markup = "<svg/>" };
        var editor = RenderEditor(TestPages.With(block));

        editor.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("<svg><g/></svg>", "a.svg", contentType: "image/svg+xml"));

        editor.WaitForAssertion(() => Assert.Equal("<svg><g/></svg>", block.Markup));
        Assert.Equal(1, _updates);
    }

    [Fact]
    public void SvgFile_ThatIsTooLarge_IsRefused()
    {
        var block = new SvgBlockModel { Markup = "<svg/>" };
        var editor = RenderEditor(TestPages.With(block));

        editor.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText(new string(' ', (int)SvgBlockModel.MaxUploadBytes + 1), "a.svg"));

        editor.WaitForAssertion(() => Assert.Contains("larger than 256 KB", editor.Find("[role=alert]").TextContent));
        Assert.Equal("<svg/>", block.Markup);
        Assert.Equal(0, _updates);
    }

    [Fact]
    public async Task SvgFile_ThatCannotBeRead_ShowsAMessageAndKeepsTheMarkup()
    {
        var block = new SvgBlockModel { Markup = "<svg/>" };
        var editor = RenderEditor(TestPages.With(block));

        await ChooseFile(editor, new BrokenFile());

        var message = editor.Find("[role=alert]").TextContent;
        Assert.Contains("couldn't be read", message);
        Assert.DoesNotContain("secret", message);
        Assert.Equal("<svg/>", block.Markup);
    }

    [Fact]
    public async Task ClosingTheFileDialog_WithoutAFile_ChangesNothing()
    {
        var block = new SvgBlockModel { Markup = "<svg/>" };
        var editor = RenderEditor(TestPages.With(block));

        await ChooseFile(editor);

        Assert.Equal("<svg/>", block.Markup);
        Assert.Equal(0, _updates);
    }

    // ---- Expanded view ----

    [Fact]
    public void ExpandedView_MovesTheBlocksEditorIntoTheDialog_AndBack()
    {
        var block = new TitleBlockModel { Title = "a" };
        var editor = RenderEditor(TestPages.With(block));

        editor.Find("button[aria-label*='in expanded view']").Click();

        Assert.Contains("Editing in expanded view", editor.Find(".bb-draggable--block").TextContent);
        editor.Find(".bb-dialog--expanded input").Change("b"); // Fails if the editor were there twice and this was the wrong one.
        Assert.Equal("b", block.Title);
        Assert.Single(editor.FindAll("input[type=text]"));

        editor.Find(".bb-dialog--expanded .bb-dialog__close").Click();

        Assert.Empty(editor.FindAll(".bb-block__expanded-note"));
        Assert.Empty(editor.FindAll(".bb-dialog--expanded input"));
        Assert.Equal("b", editor.Find(".bb-draggable--block input").GetAttribute("value"));
    }

    // ---- Drag and drop ----

    [Fact]
    public void ABlock_CannotBeDroppedWhereGroupsGo()
    {
        var page = TestPages.With(new TitleBlockModel(), new QuoteBlockModel());
        var before = TestPages.Default.GetJson(page);
        var editor = RenderEditor(page);

        editor.FindAll(".bb-draggable--block [draggable=true]").First().DragStart();
        var target = DropTarget(editor, "group");
        target.DragEnter();
        DropTarget(editor, "group").Drop();

        Assert.Equal(before, TestPages.Default.GetJson(page));
        Assert.Equal(0, _updates);
    }

    [Fact]
    public void LeavingADropTarget_RemovesItsHighlight()
    {
        var editor = RenderEditor(TestPages.With(new TitleBlockModel(), new QuoteBlockModel()));
        editor.FindAll(".bb-draggable--block [draggable=true]").First().DragStart();
        var idle = DropTarget(editor, "block").ParentElement!.OuterHtml;

        DropTarget(editor, "block").DragEnter();
        Assert.NotEqual(idle, DropTarget(editor, "block").ParentElement!.OuterHtml);

        DropTarget(editor, "block").DragLeave();
        Assert.Equal(idle, DropTarget(editor, "block").ParentElement!.OuterHtml);
    }

    private static AngleSharp.Dom.IElement DropTarget(IRenderedComponent<BlazorBlocksEditor> editor, string kind) =>
        editor.FindAll("[blazor\\:ondrop]").Last(e => e.QuerySelector($".bb-editor__add-row-button--{kind}") is not null || e.ClassList.Contains($"bb-editor__add-row-button--{kind}"));

    // ---- Document operations ----

    [Fact]
    public void Move_OfSomethingThatIsNotThere_DoesNothing()
    {
        List<string> from = ["a"], to = ["b"];

        Assert.False(DocumentOperations.Move(from, to, "x", 0));

        Assert.Equal(["a"], from);
        Assert.Equal(["b"], to);
    }

    [Fact]
    public void ColumnName_OfAColumnThatIsNotInTheDocument_HasAFallback() =>
        Assert.Equal("column", DocumentOperations.ColumnName(new BlazorBlocksModel(), new EditorColumnModel()));

    [Fact]
    public async Task AnUnknownBlock_OnItsOwn_RendersNothing()
    {
        var page = TestPages.Default.Load(
            """{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{"type":"x.gone","data":{}}]}]}]}""");

        Assert.Equal("", await TestPages.Default.GetHtml(TestPages.BlocksOf(page)[0], _cts.Token));
    }

    // ---- Registration ----

    [Fact]
    public void AGroupWithoutColumns_IsRejected() =>
        Assert.Contains("at least one column", Assert.Throws<ArgumentException>(
            () => TestPages.Create(s => s.AddBlazorBlocks("x", e => e.AddGroup("a.b", "Empty", "css", [])), "x")).Message);

    // ---- Lost connection ----

    private sealed class ThrowingJs(Exception exception) : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => throw exception;
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => throw exception;
    }

    [Fact]
    public async Task Focus_IgnoresAnElementOrConnectionThatIsGone()
    {
        foreach (var exception in new Exception[] { new JSException("gone"), new JSDisconnectedException("gone"), new TaskCanceledException() })
        {
            await new ElementReference("x", new WebElementReferenceContext(new ThrowingJs(exception))).TryFocus(_cts.Token);
        }
    }

    [Fact]
    public async Task Focus_IsNotTried_AfterCancellation()
    {
        await _cts.CancelAsync();

        await new ElementReference("x", new WebElementReferenceContext(new ThrowingJs(new InvalidOperationException()))).TryFocus(_cts.Token);
    }
}
