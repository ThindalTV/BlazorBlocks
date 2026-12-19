using BlazorBlocks.Blocks.ImageBlock;
using Bunit;

namespace BlazorBlocks.Tests.Model;

/// <summary>The image block's link and caption (issue #69).</summary>
public sealed class ImageLinkAndCaptionTests : TestContext
{
    private const string Image = """<img class="bb-image" src="u.png" alt="A" />""";
    private const string Caption = """<figcaption class="bb-image-figure__caption">C</figcaption>""";

    private readonly CancellationTokenSource _cts = new();

    public ImageLinkAndCaptionTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks();
    }

    protected override void Dispose(bool disposing)
    {
        _cts.Dispose();
        base.Dispose(disposing);
    }

    private Task<string> Render(string? link, string? caption) => TestPages.Default.GetHtml(
        new ImageBlockModel { ImageUrl = "u.png", AltText = "A", LinkUrl = link, Caption = caption }, _cts.Token);

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(ImageBlockModel image) =>
        RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, TestPages.With(image)));

    [Theory]
    [InlineData(null, null, Image)]
    [InlineData("", " ", Image)]
    [InlineData("/a", null, $"""<a href="/a">{Image}</a>""")]
    [InlineData(null, "C", $"""<figure class="bb-image-figure">{Image}{Caption}</figure>""")]
    [InlineData("/a", "C", $"""<figure class="bb-image-figure"><a href="/a">{Image}</a>{Caption}</figure>""")]
    public async Task RendersEveryCombination(string? link, string? caption, string expected) =>
        Assert.Equal(expected, await Render(link, caption));

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData(" java\nscript:alert(1)")]
    [InlineData("data:text/html,x")]
    public async Task UnsafeLink_IsLeftOut(string link)
    {
        Assert.Equal(Image, await Render(link, null));
        Assert.DoesNotContain("<a", await Render(link, "C"));
    }

    [Fact]
    public async Task LinkAndCaption_AreEncoded()
    {
        var html = await Render("/a\"><script>", "<script>\"C\"");

        Assert.DoesNotContain("<script>", html);
        Assert.Contains("href=\"/a&quot;>", html.Replace("&gt;", ">"));
        Assert.Contains("&lt;script&gt;", html);
    }

    [Fact]
    public async Task WithoutAnImage_LinkAndCaptionRenderNothing() =>
        Assert.Equal("", await TestPages.Default.GetHtml(new ImageBlockModel { LinkUrl = "/a", Caption = "C" }, _cts.Token));

    [Fact]
    public void LinkAndCaption_SurviveARoundTrip()
    {
        var json = TestPages.Default.GetJson(TestPages.With(new ImageBlockModel { ImageUrl = "u.png", LinkUrl = "/a", Caption = "C" }));

        var image = Assert.IsType<ImageBlockModel>(Assert.Single(TestPages.BlocksOf(TestPages.Default.Load(json))));
        Assert.Equal("/a", image.LinkUrl);
        Assert.Equal("C", image.Caption);
        Assert.Contains("\"linkUrl\":\"/a\"", json);
        Assert.Contains("\"caption\":\"C\"", json);
    }

    [Fact]
    public void Editor_ExplainsAnUnsafeLink()
    {
        var editor = RenderEditor(new ImageBlockModel { ImageUrl = "u.png", AltText = "A", LinkUrl = "/ok" });
        Assert.Empty(editor.FindAll("[role=alert]"));

        editor.Find("[id$=-link]").Change("javascript:alert(1)");

        Assert.Contains("can't be used", editor.Find("[role=alert]").TextContent);
    }

    [Fact]
    public void Editor_AsksForAltText_WhenAnImageWithALinkHasNone() =>
        Assert.Contains("screen readers", RenderEditor(new ImageBlockModel { ImageUrl = "u.png", LinkUrl = "/a" }).Find(".bb-field__hint").TextContent);
}
