using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Blocks.UnknownBlock;
using BlazorBlocks.Customization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Tests.Model;

/// <summary>Covers the default and named editor configurations (issue #55).</summary>
public sealed class ConfigurationTests : TestContext
{
    private readonly CancellationTokenSource _cts = new();

    public sealed class NoteModel : BaseBlockModel
    {
        public string Text { get; set; } = string.Empty;
    }

    public sealed class NoteEditor : BlockEditor<NoteModel>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddMarkupContent(0, "<i>note editor</i>");
    }

    public sealed class NoteRenderer : BlockRenderer<NoteModel>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "aside");
            builder.AddContent(1, Model.Text);
            builder.CloseElement();
        }
    }

    public sealed class OtherQuoteEditor : BlockEditor<QuoteBlockModel>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddMarkupContent(0, "<i>other quote editor</i>");
    }

    private static readonly string[] BuiltInBlocks = ["Quote", "Title", "Image", "SVG", "Raw Text", "Button", "Divider", "Video"];

    public ConfigurationTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    protected override void Dispose(bool disposing)
    {
        _cts.Dispose();
        base.Dispose(disposing);
    }

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(string? name = null, BlazorBlocksModel? model = null) =>
        RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, model ?? TestPages.With()).Add(c => c.Name, name));

    private static string[] OfferedBlocks(IRenderedComponent<BlazorBlocksEditor> editor)
    {
        editor.Find(".bb-editor__add-row-button--block").Click();
        return Tiles(editor, ".bb-editor button.bb-dialog-tile");
    }

    private static string[] OfferedGroups(IRenderedComponent<BlazorBlocksEditor> editor)
    {
        editor.Find(".bb-editor__add-row-button--group").Click();
        // The group dialog is outside the editor element, the block dialogs are inside it.
        return Tiles(editor, "dialog:not(.bb-editor dialog) button.bb-dialog-tile");
    }

    private static string[] Tiles(IRenderedComponent<BlazorBlocksEditor> editor, string selector) =>
        [.. editor.FindAll(selector).Select(b => (b.QuerySelector(".bb-dialog-tile__name") ?? b).TextContent.Trim())];

    [Fact]
    public void Default_HasAllBuiltInBlocksAndGroups()
    {
        Services.AddBlazorBlocks();

        var editor = RenderEditor();

        Assert.Equal(BuiltInBlocks, OfferedBlocks(editor));
        Assert.Equal(6, OfferedGroups(editor).Length);
    }

    [Fact]
    public void Default_CanBeExtendedAfterwards()
    {
        Services.AddBlazorBlocks().AddBlock<NoteModel, NoteEditor, NoteRenderer>("test.note", "Note");

        Assert.Equal([.. BuiltInBlocks, "Note"], OfferedBlocks(RenderEditor()));
    }

    [Fact]
    public async Task NamedOnly_WorksByNameAndHasNoDefault()
    {
        Services.AddBlazorBlocks("A", editor => editor
            .AddGroup("sidebar", "Sidebar", "my-grid", new GroupColumn(4, "my-side"), new GroupColumn(8, "my-main"))
            .AddBlock<NoteModel, NoteEditor, NoteRenderer>("test.note", "Note"));

        var editor = RenderEditor("A", TestPages.With(new NoteModel { Text = "x" }));

        Assert.Equal(["Note"], OfferedBlocks(editor));
        Assert.Equal(["Sidebar"], OfferedGroups(editor));
        Assert.Contains("note editor", editor.Markup);
        var service = Services.GetRequiredKeyedService<BlazorBlocksService>("A");
        Assert.Equal("A", service.Name);
        Assert.Equal("<aside>x</aside>", await service.GetHtml(new NoteModel { Text = "x" }, _cts.Token));

        var error = Assert.Throws<InvalidOperationException>(() => Services.GetRequiredService<BlazorBlocksService>());
        Assert.Contains("The default BlazorBlocks configuration is not registered", error.Message);
        Assert.Contains("'A'", error.Message);
    }

    [Fact]
    public void DefaultAndNamed_CanBeUsedOnTheSamePage()
    {
        Services.AddBlazorBlocks();
        Services.AddBlazorBlocks("A", editor => editor.AddDefaultGroups().AddBlock<NoteModel, NoteEditor, NoteRenderer>("test.note", "Note"));

        Assert.Equal(BuiltInBlocks, OfferedBlocks(RenderEditor()));
        Assert.Equal(["Note"], OfferedBlocks(RenderEditor("A")));
        Assert.Null(Services.GetRequiredService<BlazorBlocksService>().Name);
    }

    [Fact]
    public void Name_CanChangeWhileTheEditorIsShown()
    {
        Services.AddBlazorBlocks();
        Services.AddBlazorBlocks("A", editor => editor.AddBlock<NoteModel, NoteEditor, NoteRenderer>("test.note", "Note"));
        var editor = RenderEditor();

        editor.SetParametersAndRender(p => p.Add(c => c.Name, "A"));

        Assert.Equal(["Note"], OfferedBlocks(editor));
    }

    [Theory]
    [InlineData("block", ".bb-editor__column .bb-editor__add-row")]
    [InlineData("group", ".bb-editor > .bb-editor__add-row")]
    public void ADrag_StaysWithinItsOwnEditor(string kind, string target)
    {
        Services.AddBlazorBlocks();
        Services.AddBlazorBlocks("A", editor => editor.AddDefaultGroups().AddBlock<NoteModel, NoteEditor, NoteRenderer>("test.note", "Note"));
        var sourcePage = new BlazorBlocksModel { Groups = [.. TestPages.With(new TitleBlockModel()).Groups, .. TestPages.With().Groups] };
        var otherPage = TestPages.With();
        var updates = 0;
        IRenderedComponent<BlazorBlocksEditor> Render(BlazorBlocksModel page, string? name) => RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, page).Add(c => c.Name, name)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => updates++)));
        var source = Render(sourcePage, null);
        var other = Render(otherPage, "A");

        source.Find($".bb-draggable--{kind} .bb-draggable__handle").TriggerEvent("ondragstart", new DragEventArgs());

        // The drop targets show up in the editor the drag started in, and nowhere else.
        Assert.NotEmpty(source.FindAll(".bb-editor__add-row--dragging"));
        Assert.Empty(other.FindAll(".bb-editor__add-row--dragging, .bb-editor__add-row--droppable"));

        other.FindAll(target).Last().TriggerEvent("ondragenter", new DragEventArgs());
        Assert.Empty(other.FindAll(".bb-editor__add-row--over"));

        other.FindAll(target).Last().TriggerEvent("ondrop", new DragEventArgs());
        Assert.Equal(0, updates);
        Assert.Equal(2, sourcePage.Groups.Count);
        Assert.Single(TestPages.BlocksOf(sourcePage));
        Assert.Single(otherPage.Groups);
        Assert.Empty(TestPages.BlocksOf(otherPage));

        // The drag is still on, so it can be finished where it started.
        source.FindAll(target).Last().TriggerEvent("ondrop", new DragEventArgs());
        Assert.Equal(1, updates);
        Assert.Equal(2, sourcePage.Groups.Count);
        Assert.Single(otherPage.Groups);
    }

    [Fact]
    public void TwoContainersInOneProcess_DoNotShareRegistrations()
    {
        var first = TestPages.Create(s => s.AddBlazorBlocks());
        var second = TestPages.Create(s => s.AddBlazorBlocks(editor => editor.AddBlock<NoteModel, NoteEditor, NoteRenderer>("test.note", "Note")));

        var note = second.GetJson(TestPages.With(new NoteModel()));
        Assert.IsType<UnknownBlockModel>(Assert.Single(TestPages.BlocksOf(first.Load(note))));
        Assert.IsType<NoteModel>(Assert.Single(TestPages.BlocksOf(second.Load(note))));
    }

    [Fact]
    public void RegisteringTwice_DoesNotDuplicateAndTheLastOneWinsInPlace()
    {
        Services.AddBlazorBlocks();
        Services.AddBlazorBlocks()
            .AddBlock<QuoteBlockModel, OtherQuoteEditor, QuoteBlockRenderer>("bb.quote", "Pull quote")
            .AddGroup("sidebar", "Sidebar", "my-grid", new GroupColumn(6, "a"))
            .AddGroup("sidebar", "Sidebar", "my-grid", new GroupColumn(6, "b"));

        var editor = RenderEditor(model: TestPages.With(new QuoteBlockModel()));

        Assert.Equal(["Pull quote", .. BuiltInBlocks[1..]], OfferedBlocks(editor));
        Assert.Equal(7, OfferedGroups(editor).Length);
        Assert.Contains("other quote editor", editor.Markup);
    }

    [Fact]
    public void UnknownName_ListsTheRegisteredNames()
    {
        Services.AddBlazorBlocks();
        Services.AddBlazorBlocks("EditorB");
        Services.AddBlazorBlocks("EditorA");

        var fromService = Assert.Throws<InvalidOperationException>(() => Services.GetRequiredKeyedService<BlazorBlocksService>("editora"));
        var fromEditor = Assert.Throws<InvalidOperationException>(() => RenderEditor("editora"));

        Assert.Contains("'editora'", fromService.Message);
        Assert.Contains("(default), 'EditorA', 'EditorB'", fromService.Message);
        Assert.Equal(fromService.Message, fromEditor.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void BlankName_IsRejected(string name) =>
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddBlazorBlocks(name));

    [Fact]
    public void UnknownBlock_SurvivesAVisitToAnotherConfiguration()
    {
        Services.AddBlazorBlocks();
        Services.AddBlazorBlocks("A", editor => editor.AddDefaultGroups().AddBlock<NoteModel, NoteEditor, NoteRenderer>("test.note", "Note"));
        var standard = Services.GetRequiredService<BlazorBlocksService>();
        var named = Services.GetRequiredKeyedService<BlazorBlocksService>("A");

        var visited = standard.Load(named.GetJson(TestPages.With(new NoteModel { Text = "keep" })));
        Assert.IsType<UnknownBlockModel>(Assert.Single(TestPages.BlocksOf(visited)));
        Assert.Contains("Unknown", RenderEditor(model: visited).Markup);

        var back = named.Load(standard.GetJson(visited));
        Assert.Equal("keep", Assert.IsType<NoteModel>(Assert.Single(TestPages.BlocksOf(back))).Text);
    }

    [Fact]
    public void UnregisteredModel_HasAClearError()
    {
        var service = TestPages.Create(s => s.AddBlazorBlocks("A", _ => { }), "A");

        var error = Assert.Throws<InvalidOperationException>(() => service.GetJson(TestPages.With(new TitleBlockModel())));
        Assert.Contains("TitleBlockModel", error.Message);
    }

    [Fact]
    public void TypeId_CannotMeanTwoDifferentBlocks_InOneConfiguration()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Services.AddBlazorBlocks()
            .AddBlock<NoteModel, NoteEditor, NoteRenderer>("bb.quote", "Note"));

        Assert.Contains("'bb.quote'", error.Message);
        Assert.Contains(nameof(NoteModel), error.Message);
        Assert.Contains(nameof(QuoteBlockModel), error.Message);
    }

    [Fact]
    public void TypeId_CannotMeanTwoDifferentBlocks_AcrossConfigurations()
    {
        Services.AddBlazorBlocks();

        Assert.Throws<InvalidOperationException>(() => Services.AddBlazorBlocks("A", editor => editor
            .AddBlock<NoteModel, NoteEditor, NoteRenderer>("bb.quote", "Note")));
    }

    [Fact]
    public void Model_CannotHaveTwoTypeIds() =>
        Assert.Throws<InvalidOperationException>(() => Services.AddBlazorBlocks()
            .AddBlock<QuoteBlockModel, OtherQuoteEditor, QuoteBlockRenderer>("test.quote", "Quote 2"));

    [Fact]
    public async Task Service_CanBeUsedFromSeveralThreads()
    {
        var page = TestPages.With(new TitleBlockModel { Title = "T" }, new QuoteBlockModel { Quote = "Q" });
        var json = TestPages.Default.GetJson(page);

        var results = await Task.WhenAll(Enumerable.Range(0, 50).Select(_ => Task.Run(
            () => TestPages.Default.GetHtml(TestPages.Default.Load(json), _cts.Token), _cts.Token)));

        Assert.Single(results.Distinct());
    }

    [Fact]
    public async Task GetHtml_StopsWhenCancelled()
    {
        await _cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            TestPages.Default.GetHtml(TestPages.With(new TitleBlockModel()), _cts.Token));
    }
}
