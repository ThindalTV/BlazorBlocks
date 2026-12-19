using BlazorBlocks.Blocks.ButtonBlock;
using BlazorBlocks.Blocks.DividerBlock;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.RawTextBlock;
using BlazorBlocks.Blocks.SvgBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Blocks.VideoBlock;
using BlazorBlocks.Customization;
using BlazorBlocks.Models;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorBlocks.Tests.Model;

/// <summary>The component that shows a saved page (issue #65).</summary>
public sealed class BlazorBlocksViewTests : TestContext
{
    private readonly CancellationTokenSource _cts = new();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cts.Dispose();
        }

        base.Dispose(disposing);
    }

    private static readonly string[] Layouts =
        ["bb.one-column", "bb.two-columns", "bb.three-columns", "bb.four-columns", "bb.one-two", "bb.one-two-full"];

    private static BaseBlockModel[] OneOfEachBlock() =>
    [
        new QuoteBlockModel { Quote = "<q>" },
        new QuoteBlockModel { Quote = "One", Attribution = "A", Source = "B", SourceUrl = "/b" },
        new VideoBlockModel { Url = "https://youtu.be/dQw4w9WgXcQ?t=90", Title = "T" },
        new TitleBlockModel { Title = "Hi", TitleSize = TitleSize.Medium },
        new ImageBlockModel { ImageUrl = "u.png", AltText = "A cat", Height = 80 },
        new ImageBlockModel { Source = ImageSourceMode.Embedded, EmbeddedContentType = "image/png", EmbeddedData = "AAAA" },
        new SvgBlockModel { Markup = """<svg xmlns="http://www.w3.org/2000/svg"><circle r="4"/></svg>""", AltText = "dot" },
        new RawTextBlockModel { Content = "Some <b>raw</b> text" },
        new ButtonBlockModel { Text = "Go", Url = "/start", OpenInNewTab = true },
        new DividerBlockModel(),
        new DividerBlockModel { Kind = DividerKind.Space, Size = DividerSize.Large },
    ];

    private static EditorGroupModel Group(string layoutId, params BaseBlockModel[] blocks)
    {
        var widths = layoutId switch
        {
            "bb.one-column" => new[] { 12 },
            "bb.two-columns" => [6, 6],
            "bb.three-columns" => [4, 4, 4],
            "bb.four-columns" => [3, 3, 3, 3],
            "bb.one-two" => [4, 8],
            "bb.one-two-full" => [4, 8, 12],
            _ => [12],
        };
        return new EditorGroupModel
        {
            LayoutId = layoutId,
            Columns =
            [
                .. widths.Select((w, i) => new EditorColumnModel
                {
                    Width = w,
                    // Spread the blocks over the columns.
                    Blocks = [.. blocks.Where((_, n) => n % widths.Length == i).Select(b => new EditorBlockModel { Block = b })],
                }),
            ],
        };
    }

    private IRenderedComponent<BlazorBlocksView> Show(BlazorBlocksModel model, string? name = null)
    {
        Services.AddBlazorBlocks();
        return RenderComponent<BlazorBlocksView>(p => p.Add(v => v.Model, model).Add(v => v.Name, name));
    }

    [Fact]
    public async Task Markup_EqualsGetHtml_ForEveryBlockAndLayout()
    {
        var page = new BlazorBlocksModel { Groups = [.. Layouts.Select(l => Group(l, OneOfEachBlock()))] };

        var cut = Show(page);

        Assert.Equal(await TestPages.Default.GetHtml(page, _cts.Token), cut.Markup);
    }

    [Fact]
    public void CustomGroupClasses_AreUsed_AndHostileNamesSanitized()
    {
        Services.AddBlazorBlocks()
            .AddGroup("sidebar", "Sidebar", "my-grid \"><script>", new GroupColumn(4, "my-side<>"), new GroupColumn(8));
        var page = new BlazorBlocksModel
        {
            Groups = [new EditorGroupModel { LayoutId = "sidebar", Columns = [new EditorColumnModel { Width = 4 }, new EditorColumnModel { Width = 8 }] }],
        };

        var cut = RenderComponent<BlazorBlocksView>(p => p.Add(v => v.Model, page));

        Assert.Equal(
            """<div class="my-grid script"><div class="my-side"></div><div class="bb-layout-column--8"></div></div>""",
            cut.Markup);
        Assert.Empty(cut.FindAll("script"));
    }

    [Fact]
    public void UnknownBlocks_AreSkipped()
    {
        Services.AddBlazorBlocks();
        var service = Services.BuildServiceProvider().GetRequiredService<BlazorBlocksService>();
        var page = service.Load(
            """{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{"type":"x.gone","data":{}},{"type":"bb.quote","data":{"quote":"kept"}}]}]}]}""");

        var cut = RenderComponent<BlazorBlocksView>(p => p.Add(v => v.Model, page));

        Assert.Equal("""<div class="bb-layout-grid"><div class="bb-layout-column--12"><figure class="bb-quote"><blockquote class="bb-quote__text">kept</blockquote></figure></div></div>""", cut.Markup);
    }

    [Fact]
    public void NamedConfiguration_UsesItsBlocksAndGroups()
    {
        Services.AddBlazorBlocks();
        Services.AddBlazorBlocks("custom").AddBlock<TrackedModel, TrackedEditor, TrackedRenderer>("t", "Tracked")
            .AddGroup("wide", "Wide", "wide-grid", new GroupColumn(12, "wide-col"));
        var page = new BlazorBlocksModel
        {
            Groups = [new EditorGroupModel
            {
                LayoutId = "wide",
                Columns = [new EditorColumnModel { Blocks = [new EditorBlockModel { Block = new TrackedModel() }] }],
            }],
        };

        var cut = RenderComponent<BlazorBlocksView>(p => p.Add(v => v.Model, page).Add(v => v.Name, "custom"));

        Assert.Equal("wide-grid", cut.Find("div").ClassName);
        Assert.Equal("wide-col", cut.Find("div > div").ClassName);
        Assert.Equal("0", cut.Find("button").TextContent);
    }

    [Fact]
    public void UnknownName_ThrowsTheSameErrorAsTheEditor()
    {
        Services.AddBlazorBlocks();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            RenderComponent<BlazorBlocksView>(p => p.Add(v => v.Model, new BlazorBlocksModel()).Add(v => v.Name, "nope")));

        Assert.Contains("'nope'", ex.Message);
        Assert.Contains("is not registered", ex.Message);
        Assert.Contains("Registered configurations", ex.Message);
    }

    private sealed class UnregisteredModel : BaseBlockModel;

    [Fact]
    public void UnregisteredBlock_Throws()
    {
        Services.AddBlazorBlocks();
        var page = TestPages.With(new UnregisteredModel());

        var ex = Assert.Throws<InvalidOperationException>(() => RenderComponent<BlazorBlocksView>(p => p.Add(v => v.Model, page)));

        Assert.Contains("UnregisteredModel", ex.Message);
        Assert.Contains("is not registered", ex.Message);
    }

    [Fact]
    public void EmptyPage_RendersNothing() => Assert.Equal("", Show(new BlazorBlocksModel()).Markup);

    [Fact]
    public void UpdatedModel_ReRenders()
    {
        var cut = Show(TestPages.With(new QuoteBlockModel { Quote = "one" }));
        Assert.Contains(">one</blockquote>", cut.Markup);

        cut.SetParametersAndRender(p => p.Add(v => v.Model, TestPages.With(new QuoteBlockModel { Quote = "two" })));

        Assert.Contains(">two</blockquote>", cut.Markup);
        Assert.DoesNotContain("one", cut.Markup);
    }

    [Fact]
    public void MovedBlocks_KeepTheirComponentInstances()
    {
        Services.AddBlazorBlocks().AddBlock<TrackedModel, TrackedEditor, TrackedRenderer>("t", "Tracked");
        var a = new TrackedModel { Label = "a" };
        var b = new TrackedModel { Label = "b" };
        var page = TestPages.With(a, b);
        var cut = RenderComponent<BlazorBlocksView>(p => p.Add(v => v.Model, page));
        cut.FindAll("button").First().Click();
        Assert.Equal("a:1", cut.FindAll("button").First().TextContent);

        var blocks = page.Groups[0].Columns[0].Blocks;
        blocks.Reverse();
        cut.SetParametersAndRender(p => p.Add(v => v.Model, page));

        // The instance that was clicked moved with its block, so it kept its state.
        Assert.Equal("b:0", cut.FindAll("button").First().TextContent);
        Assert.Equal("a:1", cut.FindAll("button").Skip(1).First().TextContent);
    }

    [Fact]
    public void BlockRenderer_WithClickHandler_Works()
    {
        Services.AddBlazorBlocks().AddBlock<TrackedModel, TrackedEditor, TrackedRenderer>("t", "Tracked");
        var cut = RenderComponent<BlazorBlocksView>(p => p.Add(v => v.Model, TestPages.With(new TrackedModel { Label = "x" })));

        cut.Find("button").Click();
        cut.Find("button").Click();

        Assert.Equal("x:2", cut.Find("button").TextContent);
    }

    [Fact]
    public async Task HtmlRenderer_WithoutJsRuntime_Works()
    {
        var services = new ServiceCollection();
        services.AddBlazorBlocks();
        await using var provider = services.BuildServiceProvider();
        Assert.Null(provider.GetService<Microsoft.JSInterop.IJSRuntime>());
        await using var renderer = new HtmlRenderer(provider, NullLoggerFactory.Instance);
        var page = TestPages.With(new TitleBlockModel { Title = "T" });

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
            (await renderer.RenderComponentAsync<BlazorBlocksView>(
                ParameterView.FromDictionary(new Dictionary<string, object?> { ["Model"] = page }))).ToHtmlString());

        Assert.Equal("""<div class="bb-layout-grid"><div class="bb-layout-column--12"><h1>T</h1></div></div>""", html);
    }

    private sealed class TrackedModel : BaseBlockModel
    {
        public string Label { get; set; } = "";
    }

    private sealed class TrackedEditor : BlockEditor<TrackedModel>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
        }
    }

    private sealed class TrackedRenderer : BlockRenderer<TrackedModel>
    {
        private int _clicks;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "button");
            builder.AddAttribute(1, "class", "tracked");
            builder.AddAttribute(2, "onclick", EventCallback.Factory.Create(this, () => _clicks++));
            builder.AddContent(3, string.IsNullOrEmpty(Model.Label) ? $"{_clicks}" : $"{Model.Label}:{_clicks}");
            builder.CloseElement();
        }
    }
}
