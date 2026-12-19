using System.Text.Json.Nodes;
using BlazorBlocks.Blocks.ButtonBlock;
using BlazorBlocks.Customization;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Tests.Model;

/// <summary>The button block (issue #66).</summary>
public sealed class ButtonBlockTests : TestContext
{
    private const string Saved = """{"type":"bb.button","data":{"text":"Go","url":"/start","style":"Secondary","alignment":"Right","openInNewTab":true}}""";
    private const string Plain = """{"type":"bb.button","data":{"text":"Go","url":"/start"}}""";

    private readonly CancellationTokenSource _cts = new();
    private int _updates;

    public ButtonBlockTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks();
    }

    protected override void Dispose(bool disposing)
    {
        _cts.Dispose();
        base.Dispose(disposing);
    }

    private Task<string> Render(ButtonBlockModel model) => TestPages.Default.GetHtml(model, _cts.Token);

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(params string[] blocks)
    {
        var columns = string.Join(",", blocks.Select(b => $$"""{"width":6,"blocks":[{{b}}]}"""));
        var model = TestPages.Default.Load($$"""{"version":1,"groups":[{"layout":"bb.two-columns","columns":[{{columns}}]}]}""");
        return RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, model)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => _updates++)));
    }

    // ---- JSON ----

    [Fact]
    public void Json_HasAStableFormatAndSurvivesARoundTrip()
    {
        var model = new ButtonBlockModel
        {
            Text = "Go", Url = "/start", Style = ButtonStyle.Secondary, Alignment = ButtonAlignment.Right, OpenInNewTab = true,
        };

        var json = TestPages.Default.GetJson(TestPages.With(model));

        var expected = $$"""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{{Saved}}]}]}]}""";
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(json)), json);

        var loaded = Assert.IsType<ButtonBlockModel>(Assert.Single(TestPages.BlocksOf(TestPages.Default.Load(json))));
        Assert.Equal("Go", loaded.Text);
        Assert.Equal("/start", loaded.Url);
        Assert.Equal(ButtonStyle.Secondary, loaded.Style);
        Assert.Equal(ButtonAlignment.Right, loaded.Alignment);
        Assert.True(loaded.OpenInNewTab);
        Assert.Equal(json, TestPages.Default.GetJson(TestPages.With(loaded)));
    }

    [Fact]
    public void Json_WithOnlyTextAndUrl_UsesTheDefaults()
    {
        var page = TestPages.Default.Load($$"""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{{Plain}}]}]}]}""");

        var model = Assert.IsType<ButtonBlockModel>(Assert.Single(TestPages.BlocksOf(page)));
        Assert.Equal(ButtonStyle.Primary, model.Style);
        Assert.Equal(ButtonAlignment.Left, model.Alignment);
        Assert.False(model.OpenInNewTab);
    }

    // ---- Rendering ----

    [Fact]
    public async Task Render_DefaultOptions() =>
        Assert.Equal(
            """<div class="bb-button-block bb-button-block--left"><a class="bb-button-block__link bb-button-block__link--primary" href="/start">Go</a></div>""",
            await Render(new ButtonBlockModel { Text = "Go", Url = "/start" }));

    [Theory]
    [InlineData(ButtonStyle.Primary, "primary")]
    [InlineData(ButtonStyle.Secondary, "secondary")]
    public async Task Render_Style(ButtonStyle style, string cssClass) =>
        Assert.Contains($"bb-button-block__link--{cssClass}", await Render(new ButtonBlockModel { Text = "Go", Url = "/", Style = style }));

    [Theory]
    [InlineData(ButtonAlignment.Left, "left")]
    [InlineData(ButtonAlignment.Center, "center")]
    [InlineData(ButtonAlignment.Right, "right")]
    public async Task Render_Alignment(ButtonAlignment alignment, string cssClass) =>
        Assert.Contains($"""class="bb-button-block bb-button-block--{cssClass}">""", await Render(new ButtonBlockModel { Text = "Go", Url = "/", Alignment = alignment }));

    [Fact]
    public async Task Render_NewTab_AddsTargetAndNoopener() =>
        Assert.Contains("""href="/start" target="_blank" rel="noopener">""",
            await Render(new ButtonBlockModel { Text = "Go", Url = "/start", OpenInNewTab = true }));

    [Fact]
    public async Task Render_SameTab_HasNoTargetOrRel()
    {
        var html = await Render(new ButtonBlockModel { Text = "Go", Url = "/start" });

        Assert.DoesNotContain("target", html);
        Assert.DoesNotContain("rel=", html);
    }

    [Theory]
    [InlineData("https://example.com/a?b=1")]
    [InlineData("mailto:me@example.com")]
    [InlineData("tel:+4612345")]
    [InlineData("#top")]
    public async Task Render_AllowedLinks_AreWrittenAsTheyAre(string url) =>
        Assert.Equal(url, new AngleSharp.Html.Parser.HtmlParser().ParseDocument(await Render(new ButtonBlockModel { Text = "Go", Url = url }))
            .QuerySelector("a")!.GetAttribute("href"));

    // ---- Hostile input ----

    [Fact]
    public async Task Render_EncodesTheText() =>
        Assert.Contains(">&lt;script&gt;alert(1)&lt;/script&gt;</a>",
            await Render(new ButtonBlockModel { Text = "<script>alert(1)</script>", Url = "/" }));

    [Fact]
    public async Task Render_EncodesTheLink()
    {
        var html = await Render(new ButtonBlockModel { Text = "Go", Url = "/\"><script>alert(1)</script>" });

        Assert.DoesNotContain("<script", html);
        Assert.Single(new AngleSharp.Html.Parser.HtmlParser().ParseDocument(html).QuerySelectorAll("a"));
    }

    // ---- Unsafe links ----

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("JaVaScRiPt:alert(1)")]
    [InlineData("  javascript:alert(1)")]
    [InlineData("java\nscript:alert(1)")]
    [InlineData("data:text/html,<script>alert(1)</script>")]
    [InlineData("vbscript:x")]
    public async Task Render_UnsafeLink_RendersNothing(string url) =>
        Assert.Equal("", await Render(new ButtonBlockModel { Text = "Go", Url = url }));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Render_WithoutALink_RendersNothing(string? url) =>
        Assert.Equal("", await Render(new ButtonBlockModel { Text = "Go", Url = url }));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Render_WithoutText_RendersNothing(string text) =>
        Assert.Equal("", await Render(new ButtonBlockModel { Text = text, Url = "/" }));

    // ---- Editor ----

    [Fact]
    public void Editor_FieldsHaveUniqueIdsAndLabels()
    {
        var editor = RenderEditor(Saved, Saved);

        var fields = editor.FindAll("input, select").ToList();
        Assert.Equal(10, fields.Count);
        Assert.Equal(fields.Count, fields.Select(f => f.Id).Distinct().Count());
        foreach (var field in fields)
        {
            Assert.False(string.IsNullOrEmpty(field.Id));
            var label = Assert.Single(editor.FindAll("label"), l => l.GetAttribute("for") == field.Id);
            Assert.False(string.IsNullOrWhiteSpace(label.TextContent));
        }
    }

    [Fact]
    public void Editor_LinkField_IsDescribedByItsHelp()
    {
        var editor = RenderEditor(Saved);

        var help = editor.Find("#" + editor.Find("[id$=-url]").GetAttribute("aria-describedby"));

        Assert.NotEmpty(help.TextContent);
    }

    [Fact]
    public void Editor_WithoutALink_ExplainsThatNothingIsShown()
    {
        var editor = RenderEditor("""{"type":"bb.button","data":{"text":"Go"}}""");

        Assert.Contains("no link", editor.Find(".bb-field__hint[role=status]").TextContent);
    }

    [Fact]
    public void Editor_WithAnUnsafeLink_ShowsAnError()
    {
        var editor = RenderEditor("""{"type":"bb.button","data":{"text":"Go","url":"javascript:alert(1)"}}""");

        Assert.Contains("not allowed", editor.Find("[role=alert]").TextContent);
    }

    [Fact]
    public void Editor_WithoutText_ExplainsThatNothingIsShown()
    {
        var editor = RenderEditor("""{"type":"bb.button","data":{"url":"/start"}}""");

        Assert.Contains("no text", editor.Find(".bb-field__hint[role=status]").TextContent);
    }

    [Fact]
    public void Editor_WithALinkAndText_ShowsNoMessage()
    {
        var editor = RenderEditor(Saved);

        Assert.Empty(editor.FindAll(".bb-field__hint[role=status], .bb-field__error"));
    }

    // ---- OnModelUpdated ----

    [Theory]
    [InlineData("[id$=-text]", "changed")]
    [InlineData("[id$=-url]", "/other")]
    [InlineData("[id$=-style]", nameof(ButtonStyle.Secondary))]
    [InlineData("[id$=-alignment]", nameof(ButtonAlignment.Center))]
    public void ChangingAField_RaisesOnModelUpdated(string selector, string value)
    {
        var editor = RenderEditor(Plain);

        editor.Find(selector).Change(value);

        Assert.Equal(1, _updates);
    }

    [Fact]
    public void ChangingTheNewTabOption_RaisesOnModelUpdated()
    {
        var editor = RenderEditor(Plain);

        editor.Find("[id$=-new-tab]").Change(true);

        Assert.Equal(1, _updates);
    }

    [Fact]
    public void ChangingAField_ChangesTheModel()
    {
        var model = TestPages.Default.Load($$"""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{{Plain}}]}]}]}""");
        var editor = RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, model));

        editor.Find("[id$=-style]").Change(nameof(ButtonStyle.Secondary));
        editor.Find("[id$=-alignment]").Change(nameof(ButtonAlignment.Center));
        editor.Find("[id$=-new-tab]").Change(true);

        var button = Assert.IsType<ButtonBlockModel>(Assert.Single(TestPages.BlocksOf(model)));
        Assert.Equal(ButtonStyle.Secondary, button.Style);
        Assert.Equal(ButtonAlignment.Center, button.Alignment);
        Assert.True(button.OpenInNewTab);
    }
}
