using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.RawTextBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Customization;
using BlazorBlocks.Models;

namespace BlazorBlocks.Tests.Model;

/// <summary>
/// Pins the HTML produced by each block's renderer and by the group/column wrappers.
/// </summary>
public sealed class RenderGoldenTests : IDisposable
{
    private readonly CancellationTokenSource _cts = new();

    public void Dispose() => _cts.Dispose();

    private Task<string> Render(BaseBlockModel model) => TestPages.Default.GetHtml(model, _cts.Token);

    private Task<string> Render(EditorGroupModel group) =>
        TestPages.Default.GetHtml(new BlazorBlocksModel { Groups = [group] }, _cts.Token);

    // ---- Quote ----

    [Fact]
    public async Task Quote_RendersBlockquote() =>
        Assert.Equal("""<figure class="bb-quote"><blockquote class="bb-quote__text">abc123</blockquote></figure>""", await Render(new QuoteBlockModel { Quote = "abc123" }));

    [Fact]
    public async Task Quote_Empty() =>
        Assert.Equal("""<figure class="bb-quote"><blockquote class="bb-quote__text"></blockquote></figure>""", await Render(new QuoteBlockModel()));

    [Fact]
    public async Task Quote_EncodesHtml() =>
        Assert.Equal("""<figure class="bb-quote"><blockquote class="bb-quote__text">&lt;b&gt;x&lt;/b&gt;</blockquote></figure>""", await Render(new QuoteBlockModel { Quote = "<b>x</b>" }));

    // ---- RawText ----

    [Fact]
    public async Task RawText_PassesContentThroughUnencoded() =>
        Assert.Equal("<div>Here's some <b>Raw</b> text</div>",
            await Render(new RawTextBlockModel { Content = "Here's some <b>Raw</b> text" }));

    [Fact]
    public async Task RawText_Empty() =>
        Assert.Equal("<div></div>", await Render(new RawTextBlockModel()));

    // ---- Title ----

    [Theory]
    [InlineData(TitleSize.Huge, "h1")]
    [InlineData(TitleSize.Big, "h2")]
    [InlineData(TitleSize.Medium, "h3")]
    [InlineData(TitleSize.Small, "h4")]
    public async Task Title_UsesTagForSize(TitleSize size, string tag) =>
        Assert.Equal($"<{tag}>Hello</{tag}>", await Render(new TitleBlockModel { Title = "Hello", TitleSize = size }));

    [Fact]
    public async Task Title_DefaultsToH1() =>
        Assert.Equal("<h1></h1>", await Render(new TitleBlockModel()));

    // ---- Image ----

    [Fact]
    public async Task Image_NoUrl_RendersNothing()
    {
        Assert.Equal("", await Render(new ImageBlockModel()));
        Assert.Equal("", await Render(new ImageBlockModel { ImageUrl = "" }));
    }

    [Fact]
    public async Task Image_WithAlt_HasAriaLabel() =>
        Assert.Equal("""<img src="u.png" alt="A cat" aria-label="A cat" aria-hidden="false" /><br>""",
            await Render(new ImageBlockModel { ImageUrl = "u.png", AltText = "A cat" }));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task Image_WithoutAlt_IsAriaHidden(string? alt) =>
        Assert.Equal($"""<img src="u.png" alt="{alt}" aria-hidden="true" /><br>""",
            await Render(new ImageBlockModel { ImageUrl = "u.png", AltText = alt }));

    [Fact]
    public async Task Image_WithHeight_AddsHeightAttribute() =>
        Assert.Equal("""<img src="u.png" alt="A" aria-label="A" aria-hidden="false" height="120" /><br>""",
            await Render(new ImageBlockModel { ImageUrl = "u.png", AltText = "A", Height = 120 }));

    // ---- Column / group wrappers ----

    [Fact]
    public async Task Column_WrapsBlocksInClassedDiv()
    {
        var column = new EditorColumnModel
        {
            Width = 6,
            Blocks =
            [
                new EditorBlockModel { Block = new TitleBlockModel { Title = "T" } },
                new EditorBlockModel { Block = new QuoteBlockModel { Quote = "Q" } },
            ]
        };

        Assert.Equal("""<div class="bb-layout-grid"><div class="bb-layout-column--6"><h1>T</h1><figure class="bb-quote"><blockquote class="bb-quote__text">Q</blockquote></figure></div></div>""",
            await Render(new EditorGroupModel { LayoutId = "bb.one-column", Columns = [column] }));
    }

    [Fact]
    public async Task CustomLayout_UsesItsOwnClasses()
    {
        var service = TestPages.Create(s => s.AddBlazorBlocks()
            .AddGroup("sidebar", "Sidebar", "my-grid \"><script>", new GroupColumn(4, "my-side<>"), new GroupColumn(8)));
        var group = new EditorGroupModel
        {
            LayoutId = "sidebar",
            Columns = [new EditorColumnModel { Width = 4 }, new EditorColumnModel { Width = 8 }],
        };

        Assert.Equal(
            """<div class="my-grid script"><div class="my-side"></div><div class="bb-layout-column--8"></div></div>""",
            await service.GetHtml(new BlazorBlocksModel { Groups = [group] }, _cts.Token));
    }

    [Fact]
    public async Task UnregisteredLayout_FallsBackToTheBuiltInGrid() =>
        Assert.Equal("""<div class="bb-layout-grid"><div class="bb-layout-column--5"></div></div>""",
            await Render(new EditorGroupModel { LayoutId = "gone", Columns = [new EditorColumnModel { Width = 5 }] }));

    [Fact]
    public async Task Group_WrapsColumns()
    {
        var group = new EditorGroupModel
        {
            LayoutId = "bb.two-columns",
            Columns =
            [
                new EditorColumnModel
                {
                    Width = 6,
                    Blocks = [new EditorBlockModel { Block = new RawTextBlockModel { Content = "x" } }]
                },
                new EditorColumnModel { Width = 6 },
            ]
        };

        Assert.Equal(
            """<div class="bb-layout-grid"><div class="bb-layout-column--6"><div>x</div></div><div class="bb-layout-column--6"></div></div>""",
            await Render(group));
    }

    // ---- Unregistered models ----

    private sealed class UnregisteredModel : BaseBlockModel;

    [Fact]
    public async Task UnregisteredModel_Throws() =>
        await Assert.ThrowsAsync<InvalidOperationException>(() => Render(new UnregisteredModel()));

    // ---- Full pipeline from JSON ----

    [Fact]
    public async Task Pipeline_LoadedJson_ProducesExpectedHtml()
    {
        const string json =
"""{"version":1,"groups":[{"layout":"bb.two-columns","columns":[{"width":6,"blocks":[{"type":"bb.quote","data":{"quote":"abc123"}}]},{"width":6,"blocks":[]}]},{"layout":"bb.one-two","columns":[{"width":4,"blocks":[{"type":"bb.raw-text","data":{"content":"Here's some <b>Raw</b> text"}}]},{"width":8,"blocks":[{"type":"bb.image","data":{"imageUrl":"https://example.com/i.jpg","altText":""}}]}]}]}""";

        var model = TestPages.Default.Load(json);

        Assert.Equal(
            """<div class="bb-layout-grid"><div class="bb-layout-column--6"><figure class="bb-quote"><blockquote class="bb-quote__text">abc123</blockquote></figure></div><div class="bb-layout-column--6"></div></div>""" +
            """<div class="bb-layout-grid"><div class="bb-layout-column--4"><div>Here's some <b>Raw</b> text</div></div><div class="bb-layout-column--8"><img src="https://example.com/i.jpg" alt="" aria-hidden="true" /><br></div></div>""",
            await TestPages.Default.GetHtml(model, _cts.Token));
    }
}
