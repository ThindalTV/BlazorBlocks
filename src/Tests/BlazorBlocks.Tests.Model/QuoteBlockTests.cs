using BlazorBlocks.Blocks.QuoteBlock;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Tests.Model;

/// <summary>The quote block: attribution, source, line breaks and old pages (issue #70).</summary>
public sealed class QuoteBlockTests : TestContext
{
    private readonly CancellationTokenSource _cts = new();
    private int _updates;

    public QuoteBlockTests()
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

    private Task<string> Render(QuoteBlockModel model) => TestPages.Default.GetHtml(model, _cts.Token);

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(string data, int blocks = 1)
    {
        var block = $$"""{"type":"bb.quote","data":{{data}}}""";
        var columns = string.Join(",", Enumerable.Repeat($$"""{"width":6,"blocks":[{{block}}]}""", blocks));
        var model = TestPages.Default.Load($$"""{"version":1,"groups":[{"layout":"bb.two-columns","columns":[{{columns}}]}]}""");
        return RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, model)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => _updates++)));
    }

    // ---- Saving and loading ----

    [Fact]
    public void RoundTrip_KeepsEveryField()
    {
        var page = TestPages.With(new QuoteBlockModel { Quote = "a\nb", Attribution = "Ann", Source = "A book", SourceUrl = "https://example.com/b" });

        var loaded = TestPages.Default.Load(TestPages.Default.GetJson(page));

        var quote = Assert.IsType<QuoteBlockModel>(Assert.Single(TestPages.BlocksOf(loaded)));
        Assert.Equal("a\nb", quote.Quote);
        Assert.Equal("Ann", quote.Attribution);
        Assert.Equal("A book", quote.Source);
        Assert.Equal("https://example.com/b", quote.SourceUrl);
    }

    [Fact]
    public void PageSavedBeforeTheNewFields_StillLoads()
    {
        var page = TestPages.Default.Load("""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{"type":"bb.quote","data":{"quote":"old"}}]}]}]}""");

        var quote = Assert.IsType<QuoteBlockModel>(Assert.Single(TestPages.BlocksOf(page)));
        Assert.Equal("old", quote.Quote);
        Assert.Null(quote.Attribution);
    }

    // ---- Rendering ----

    [Fact]
    public async Task QuoteOnly_HasNoCaption()
    {
        var html = await Render(new QuoteBlockModel { Quote = "q" });

        Assert.DoesNotContain("figcaption", html);
    }

    [Fact]
    public async Task Attribution_IsRenderedInACaption() =>
        Assert.Equal(
            """<figure class="bb-quote"><blockquote class="bb-quote__text">q</blockquote><figcaption class="bb-quote__caption"><span class="bb-quote__attribution">Ann</span></figcaption></figure>""",
            await Render(new QuoteBlockModel { Quote = "q", Attribution = "Ann" }));

    [Fact]
    public async Task SourceWithoutLink_IsRenderedAsText() =>
        Assert.Equal(
            """<figure class="bb-quote"><blockquote class="bb-quote__text">q</blockquote><figcaption class="bb-quote__caption"><cite class="bb-quote__source">Book</cite></figcaption></figure>""",
            await Render(new QuoteBlockModel { Quote = "q", Source = "Book" }));

    [Fact]
    public async Task AttributionSourceAndLink_AreAllRendered() =>
        Assert.Equal(
            """<figure class="bb-quote"><blockquote class="bb-quote__text">q</blockquote><figcaption class="bb-quote__caption"><span class="bb-quote__attribution">Ann</span>, <cite class="bb-quote__source"><a href="https://example.com/x">Book</a></cite></figcaption></figure>""",
            await Render(new QuoteBlockModel { Quote = "q", Attribution = "Ann", Source = "Book", SourceUrl = "https://example.com/x" }));

    [Fact]
    public async Task LinkWithoutSourceTitle_UsesTheLinkAsText()
    {
        var html = await Render(new QuoteBlockModel { Quote = "q", SourceUrl = "/about" });

        Assert.Contains("""<cite class="bb-quote__source"><a href="/about">/about</a></cite>""", html);
    }

    [Fact]
    public async Task LineBreaks_AreKeptAsTextAndNotAsBr()
    {
        var html = await Render(new QuoteBlockModel { Quote = "one\ntwo" });

        Assert.Contains("one&#xA;two", html); // a line feed, written as a character reference
        Assert.DoesNotContain("<br", html);
    }

    [Fact]
    public async Task HostileText_IsEncodedInEveryField()
    {
        var html = await Render(new QuoteBlockModel
        {
            Quote = "<script>q</script>",
            Attribution = "<b>a</b>",
            Source = "<i>s</i>",
            SourceUrl = "https://example.com/?a=\"><img src=x onerror=1>",
        });

        Assert.DoesNotContain("<script", html);
        Assert.DoesNotContain("<b>", html);
        Assert.DoesNotContain("<i>", html);
        Assert.DoesNotContain("<img", html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData(" JaVaScRiPt:alert(1)")]
    [InlineData("java\nscript:alert(1)")]
    [InlineData("data:text/html,<script>alert(1)</script>")]
    [InlineData("vbscript:x")]
    public async Task UnsafeLink_IsNotWrittenToThePage(string url)
    {
        var html = await Render(new QuoteBlockModel { Quote = "q", Source = "Book", SourceUrl = url });

        Assert.DoesNotContain("href", html);
        Assert.DoesNotContain("<a", html);
        Assert.Contains("""<cite class="bb-quote__source">Book</cite>""", html);
    }

    [Fact]
    public async Task UnsafeLinkWithoutSourceTitle_LeavesNoCaption()
    {
        var html = await Render(new QuoteBlockModel { Quote = "q", SourceUrl = "javascript:alert(1)" });

        Assert.DoesNotContain("figcaption", html);
    }

    // ---- Editor ----

    [Fact]
    public void Editor_FieldsHaveUniqueIdsAndLabels()
    {
        var editor = RenderEditor("{}", blocks: 2);

        var fields = editor.FindAll("input, textarea").ToList();
        Assert.Equal(8, fields.Count);
        Assert.Equal(fields.Count, fields.Select(f => f.Id).Distinct().Count());
        foreach (var field in fields)
        {
            var label = editor.FindAll("label").SingleOrDefault(l => l.GetAttribute("for") == field.Id);
            Assert.NotNull(label);
            Assert.False(string.IsNullOrWhiteSpace(label.TextContent));
        }
    }

    [Fact]
    public void Editor_QuoteIsAMultiLineTextBox() =>
        Assert.NotNull(RenderEditor("""{"quote":"a"}""").Find("textarea[id$=-quote]"));

    [Theory]
    [InlineData("textarea[id$=-quote]", "changed")]
    [InlineData("[id$=-attribution]", "changed")]
    [InlineData("[id$=-source]", "changed")]
    [InlineData("[id$=-source-url]", "https://example.com")]
    public void ChangingAField_RaisesOnModelUpdated(string selector, string value)
    {
        var editor = RenderEditor("{}");

        var field = editor.Find(selector);
        if (field.TagName == "TEXTAREA")
        {
            field.Input(value);
        }
        else
        {
            field.Change(value);
        }

        Assert.Equal(1, _updates);
    }

    [Fact]
    public void Editor_WithAnUnsafeLink_ShowsAnError()
    {
        Assert.Contains("not allowed", RenderEditor("""{"sourceUrl":"javascript:alert(1)"}""").Find("[role=alert]").TextContent);
        Assert.Empty(RenderEditor("""{"sourceUrl":"https://example.com"}""").FindAll("[role=alert]"));
        Assert.Empty(RenderEditor("{}").FindAll("[role=alert]"));
    }
}
