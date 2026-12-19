using BlazorBlocks.Blocks.VideoBlock;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Tests.Model;

/// <summary>The video block: saving, rendering and editing (issue #68).</summary>
public sealed class VideoBlockTests : TestContext
{
    private const string Link = "https://www.youtube.com/watch?v=dQw4w9WgXcQ";
    private readonly CancellationTokenSource _cts = new();
    private int _updates;

    public VideoBlockTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cts.Dispose();
        }

        base.Dispose(disposing);
    }

    private Task<string> Render(VideoBlockModel model) => TestPages.Default.GetHtml(model, _cts.Token);

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(string data, int blocks = 1)
    {
        var block = $$"""{"type":"bb.video","data":{{data}}}""";
        var columns = string.Join(",", Enumerable.Repeat($$"""{"width":6,"blocks":[{{block}}]}""", blocks));
        var model = TestPages.Default.Load($$"""{"version":1,"groups":[{"layout":"bb.two-columns","columns":[{{columns}}]}]}""");
        return RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, model)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => _updates++)));
    }

    // ---- Saving and loading ----

    [Fact]
    public void Json_HasAStableFormat()
    {
        var json = TestPages.Default.GetJson(TestPages.With(new VideoBlockModel { Url = Link, Title = "A song" }));

        Assert.Contains("""{"type":"bb.video","data":{"url":"https://www.youtube.com/watch?v=dQw4w9WgXcQ","title":"A song"}}""", json);
    }

    [Fact]
    public void RoundTrip_KeepsThePastedLinkAndTheTitle()
    {
        var json = TestPages.Default.GetJson(TestPages.With(new VideoBlockModel { Url = "youtu.be/dQw4w9WgXcQ?t=5", Title = "A song" }));

        var video = Assert.IsType<VideoBlockModel>(Assert.Single(TestPages.BlocksOf(TestPages.Default.Load(json))));

        Assert.Equal("youtu.be/dQw4w9WgXcQ?t=5", video.Url);
        Assert.Equal("A song", video.Title);
        Assert.DoesNotContain("embed", json, StringComparison.OrdinalIgnoreCase);
    }

    // ---- Rendering ----

    [Fact]
    public async Task YouTubeLink_RendersALazyTitledIframe() =>
        Assert.Equal(
            """<iframe class="bb-video" src="https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ" title="A song" loading="lazy" allowfullscreen allow="encrypted-media; picture-in-picture" referrerpolicy="strict-origin-when-cross-origin"></iframe>""",
            await Render(new VideoBlockModel { Url = Link, Title = "A song" }));

    [Fact]
    public async Task VimeoLink_UsesTheNoTrackingPlayer()
    {
        var html = await Render(new VideoBlockModel { Url = "https://vimeo.com/76979871/abcdef1234", Title = "t" });

        Assert.Contains("""src="https://player.vimeo.com/video/76979871?h=abcdef1234&amp;dnt=1" """, html);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task WithoutATitle_UsesAGenericOne(string? title) =>
        Assert.Contains("""title="Embedded video" """, await Render(new VideoBlockModel { Url = Link, Title = title! }));

    [Fact]
    public async Task Title_IsEncoded()
    {
        var html = await Render(new VideoBlockModel { Url = Link, Title = "\"><script>alert(1)</script>" });

        Assert.DoesNotContain("<script", html);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(html, "<iframe"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("https://example.com/video")]
    [InlineData("https://youtube.com.evil.test/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://user@www.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("javascript:alert(1)")]
    [InlineData("\"><script>alert(1)</script>")]
    public async Task UnsupportedLink_RendersNothing(string url) =>
        Assert.Equal("", await Render(new VideoBlockModel { Url = url, Title = "t" }));

    // ---- Editor ----

    [Fact]
    public void Editor_FieldsHaveUniqueIdsAndLabels()
    {
        var editor = RenderEditor("{}", blocks: 2);

        var fields = editor.FindAll("input").ToList();
        Assert.Equal(4, fields.Count);
        Assert.Equal(fields.Count, fields.Select(f => f.Id).Distinct().Count());
        foreach (var field in fields)
        {
            var label = editor.FindAll("label").SingleOrDefault(l => l.GetAttribute("for") == field.Id);
            Assert.NotNull(label);
            Assert.False(string.IsNullOrWhiteSpace(label.TextContent));
        }
    }

    [Theory]
    [InlineData("[id$=-url]", Link)]
    [InlineData("[id$=-title]", "changed")]
    public void ChangingAField_RaisesOnModelUpdated(string selector, string value)
    {
        var editor = RenderEditor("{}");

        editor.Find(selector).Change(value);

        Assert.Equal(1, _updates);
    }

    [Fact]
    public void Editor_WithAnUnsupportedLink_ShowsAnError()
    {
        var editor = RenderEditor("""{"url":"https://example.com/video"}""");

        Assert.Contains("not a supported video link", editor.Find("[role=alert]").TextContent);
    }

    [Fact]
    public void Editor_WithASupportedOrEmptyLink_ShowsNoError()
    {
        Assert.Empty(RenderEditor($$"""{"url":"{{Link}}"}""").FindAll("[role=alert]"));
        Assert.Empty(RenderEditor("{}").FindAll("[role=alert]"));
    }

    [Fact]
    public void Editor_ClearsTheErrorWhenTheLinkIsFixed()
    {
        var editor = RenderEditor("""{"url":"nope.test/x"}""");
        Assert.NotEmpty(editor.FindAll("[role=alert]"));

        editor.Find("[id$=-url]").Change(Link);

        Assert.Empty(editor.FindAll("[role=alert]"));
    }
}
