using System.Text.Json.Nodes;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.RawTextBlock;
using BlazorBlocks.Blocks.SvgBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Blocks.UnknownBlock;
using BlazorBlocks.Customization;

namespace BlazorBlocks.Tests.Model;

/// <summary>Covers the saved JSON, as described in docs/json-format.md (issue #40).</summary>
public sealed class LoadTests : IDisposable
{
    private readonly CancellationTokenSource _cts = new();

    public void Dispose() => _cts.Dispose();

    private static string PageWith(string blocks) =>
        $$"""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{{blocks}}]}]}]}""";

    // ---- Saving ----

    public static TheoryData<BaseBlockModel, string> BuiltInBlocks => new()
    {
        { new QuoteBlockModel { Quote = "q" }, """{"type":"bb.quote","data":{"quote":"q"}}""" },
        { new TitleBlockModel { Title = "t", TitleSize = TitleSize.Small }, """{"type":"bb.title","data":{"titleSize":"Small","title":"t"}}""" },
        { new RawTextBlockModel { Content = "c" }, """{"type":"bb.raw-text","data":{"content":"c"}}""" },
        { new SvgBlockModel { Markup = "m", AltText = "a" }, """{"type":"bb.svg","data":{"markup":"m","altText":"a"}}""" },
        {
            new ImageBlockModel { ImageUrl = "u.png", AltText = null, Height = 120 },
            """{"type":"bb.image","data":{"source":"Url","imageUrl":"u.png","embeddedData":null,"embeddedContentType":null,"altText":null,"caption":null,"linkUrl":null,"height":120}}"""
        },
        {
            new ImageBlockModel { Source = ImageSourceMode.Embedded, EmbeddedContentType = "image/png", EmbeddedData = "AQID", AltText = "a" },
            """{"type":"bb.image","data":{"source":"Embedded","imageUrl":null,"embeddedData":"AQID","embeddedContentType":"image/png","altText":"a","caption":null,"linkUrl":null,"height":null}}"""
        },
    };

    [Theory]
    [MemberData(nameof(BuiltInBlocks))]
    public void BuiltInBlock_HasAStableFormatAndSurvivesARoundTrip(BaseBlockModel block, string expected)
    {
        var json = TestPages.Default.GetJson(TestPages.With(block));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(PageWith(expected)), JsonNode.Parse(json)), json);

        var loaded = TestPages.Default.Load(json);
        Assert.IsType(block.GetType(), Assert.Single(TestPages.BlocksOf(loaded)));
        Assert.Equal(json, TestPages.Default.GetJson(loaded));
    }

    // ---- Loading ----

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Blank_GivesAnEmptyPage(string? json) => Assert.Empty(TestPages.Default.Load(json).Groups);

    [Fact]
    public void MissingData_KeepsTheModelsDefaults()
    {
        var page = TestPages.Default.Load(PageWith("""{"type":"bb.title","data":{"title":"t","addedLater":1}}"""));

        var title = Assert.IsType<TitleBlockModel>(Assert.Single(TestPages.BlocksOf(page)));
        Assert.Equal("t", title.Title);
        Assert.Equal(TitleSize.Huge, title.TitleSize);
    }

    [Theory]
    [InlineData("{", "not valid JSON")]
    [InlineData("null", "$ must be an object")]
    [InlineData("[]", "$ must be an object")]
    [InlineData("""{"version":1,"version":1,"groups":[]}""", "not valid JSON")]
    [InlineData("""{"groups":[]}""", "$.version must be")]
    [InlineData("""{"version":"1","groups":[]}""", "$.version must be")]
    [InlineData("""{"version":0,"groups":[]}""", "$.version must be")]
    [InlineData("""{"version":2,"somethingNew":[]}""", "saved in version 2")]
    [InlineData("""{"version":1}""", "$.groups must be an array")]
    [InlineData("""{"version":1,"groups":null}""", "$.groups must be an array")]
    [InlineData("""{"version":1,"groups":[null]}""", "$.groups[0] must be an object")]
    [InlineData("""{"version":1,"groups":[{"columns":[]}]}""", "$.groups[0].layout must be")]
    [InlineData("""{"version":1,"groups":[{"layout":"a","columns":null}]}""", "$.groups[0].columns must be an array")]
    [InlineData("""{"version":1,"groups":[{"layout":"a","columns":[null]}]}""", "$.groups[0].columns[0] must be an object")]
    [InlineData("""{"version":1,"groups":[{"layout":"a","columns":[{"blocks":[]}]}]}""", "$.groups[0].columns[0].width must be")]
    [InlineData("""{"version":1,"groups":[{"layout":"a","columns":[{"width":13,"blocks":[]}]}]}""", "$.groups[0].columns[0].width must be")]
    [InlineData("""{"version":1,"groups":[{"layout":"a","columns":[{"width":6,"blocks":null}]}]}""", "$.groups[0].columns[0].blocks must be an array")]
    public void InvalidPage_HasAClearError(string json, string expected)
    {
        var error = Assert.Throws<BlazorBlocksFormatException>(() => TestPages.Default.Load(json));
        Assert.Contains(expected, error.Message);
    }

    [Theory]
    [InlineData("null", "blocks[0] must be an object")]
    [InlineData("""{"data":{}}""", "blocks[0].type must be")]
    [InlineData("""{"type":null,"data":{}}""", "blocks[0].type must be")]
    [InlineData("""{"type":"bb.quote"}""", "blocks[0].data must have a value")]
    [InlineData("""{"type":"bb.quote","data":null}""", "blocks[0].data must have a value")]
    [InlineData("""{"type":"bb.quote","data":"text"}""", "blocks[0].data is not valid for a 'bb.quote' block")]
    [InlineData("""{"type":"bb.quote","data":{"quote":1}}""", "blocks[0].data is not valid for a 'bb.quote' block")]
    [InlineData("""{"type":"bb.title","data":{"titleSize":0}}""", "blocks[0].data is not valid for a 'bb.title' block")]
    public void InvalidBlock_HasAClearError(string block, string expected)
    {
        var error = Assert.Throws<BlazorBlocksFormatException>(() => TestPages.Default.Load(PageWith(block)));
        Assert.Contains(expected, error.Message);
    }

    // ---- Blocks the configuration does not have ----

    private static readonly string WithRemovedBlock = PageWith(
        """{"type":"bb.quote","data":{"quote":"abc123"}},{"type":"acme.gone","data":{"text":"keep me","nested":{"a":[1,2.50,3]}},"extra":true}""");

    [Fact]
    public void UnknownBlock_LoadsAsPlaceholder()
    {
        var blocks = TestPages.BlocksOf(TestPages.Default.Load(WithRemovedBlock));

        Assert.IsType<QuoteBlockModel>(blocks[0]);
        Assert.Equal("acme.gone", Assert.IsType<UnknownBlockModel>(blocks[1]).TypeId);
    }

    [Fact]
    public void UnknownBlock_IsWrittenBackUnchanged() =>
        Assert.Equal(WithRemovedBlock, TestPages.Default.GetJson(TestPages.Default.Load(WithRemovedBlock)));

    [Fact]
    public async Task UnknownBlock_IsSkippedInRenderedOutput()
    {
        var html = await TestPages.Default.GetHtml(TestPages.Default.Load(WithRemovedBlock), _cts.Token);

        Assert.Contains("abc123", html);
        Assert.DoesNotContain("keep me", html);
        Assert.DoesNotContain("Unknown", html);
    }

    [Fact]
    public void UnregisteredLayout_IsKept()
    {
        const string json = """{"version":1,"groups":[{"layout":"acme.gone","columns":[{"width":5,"blocks":[]},{"width":7,"blocks":[]}]}]}""";

        Assert.Equal(json, TestPages.Default.GetJson(TestPages.Default.Load(json)));
    }
}
