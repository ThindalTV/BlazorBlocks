using System.Text.Json.Nodes;
using BlazorBlocks.Blocks.DividerBlock;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Tests.Model;

/// <summary>The divider block (issue #67).</summary>
public sealed class DividerBlockTests : TestContext
{
    private const string Saved = """{"type":"bb.divider","data":{"kind":"Space","size":"Large"}}""";

    private readonly CancellationTokenSource _cts = new();
    private int _updates;

    public DividerBlockTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks();
    }

    protected override void Dispose(bool disposing)
    {
        _cts.Dispose();
        base.Dispose(disposing);
    }

    private Task<string> Render(DividerBlockModel model) => TestPages.Default.GetHtml(model, _cts.Token);

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(params string[] blocks)
    {
        var columns = string.Join(",", blocks.Select(b => $$"""{"width":6,"blocks":[{{b}}]}"""));
        var model = TestPages.Default.Load($$"""{"version":1,"groups":[{"layout":"bb.two-columns","columns":[{{columns}}]}]}""");
        return RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, model)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => _updates++)));
    }

    [Fact]
    public void Json_HasAStableFormatAndSurvivesARoundTrip()
    {
        var json = TestPages.Default.GetJson(TestPages.With(new DividerBlockModel { Kind = DividerKind.Space, Size = DividerSize.Large }));

        var expected = $$"""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{{Saved}}]}]}]}""";
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(json)), json);

        var loaded = Assert.IsType<DividerBlockModel>(Assert.Single(TestPages.BlocksOf(TestPages.Default.Load(json))));
        Assert.Equal(DividerKind.Space, loaded.Kind);
        Assert.Equal(DividerSize.Large, loaded.Size);
        Assert.Equal(json, TestPages.Default.GetJson(TestPages.With(loaded)));
    }

    [Fact]
    public void Json_WithoutData_UsesTheDefaults()
    {
        var page = TestPages.Default.Load("""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{"type":"bb.divider","data":{}}]}]}]}""");

        var model = Assert.IsType<DividerBlockModel>(Assert.Single(TestPages.BlocksOf(page)));
        Assert.Equal(DividerKind.Line, model.Kind);
        Assert.Equal(DividerSize.Medium, model.Size);
    }

    [Theory]
    [InlineData(DividerSize.Small, "small")]
    [InlineData(DividerSize.Medium, "medium")]
    [InlineData(DividerSize.Large, "large")]
    public async Task Render_Line_IsAnHr(DividerSize size, string cssClass) =>
        Assert.Equal($"""<hr class="bb-divider-block bb-divider-block--line bb-divider-block--{cssClass}" />""",
            await Render(new DividerBlockModel { Kind = DividerKind.Line, Size = size }));

    [Theory]
    [InlineData(DividerSize.Small, "small")]
    [InlineData(DividerSize.Medium, "medium")]
    [InlineData(DividerSize.Large, "large")]
    public async Task Render_Space_IsHiddenFromScreenReaders(DividerSize size, string cssClass) =>
        Assert.Equal($"""<div class="bb-divider-block bb-divider-block--space bb-divider-block--{cssClass}" aria-hidden="true"></div>""",
            await Render(new DividerBlockModel { Kind = DividerKind.Space, Size = size }));

    [Fact]
    public async Task Render_Default_IsAMediumLine() =>
        Assert.Equal("""<hr class="bb-divider-block bb-divider-block--line bb-divider-block--medium" />""", await Render(new DividerBlockModel()));

    [Fact]
    public void Editor_FieldsHaveUniqueIdsAndLabels()
    {
        var editor = RenderEditor(Saved, Saved);

        var fields = editor.FindAll("input, select").ToList();
        Assert.Equal(4, fields.Count);
        Assert.Equal(fields.Count, fields.Select(f => f.Id).Distinct().Count());
        foreach (var field in fields)
        {
            Assert.False(string.IsNullOrEmpty(field.Id));
            var label = Assert.Single(editor.FindAll("label"), l => l.GetAttribute("for") == field.Id);
            Assert.False(string.IsNullOrWhiteSpace(label.TextContent));
        }
    }

    [Theory]
    [InlineData("[id$=-kind]", nameof(DividerKind.Space))]
    [InlineData("[id$=-size]", nameof(DividerSize.Small))]
    public void ChangingAField_RaisesOnModelUpdated(string selector, string value)
    {
        var editor = RenderEditor("""{"type":"bb.divider","data":{}}""");

        editor.Find(selector).Change(value);

        Assert.Equal(1, _updates);
    }

    [Fact]
    public void ChangingAField_ChangesTheModel()
    {
        var model = TestPages.Default.Load("""{"version":1,"groups":[{"layout":"bb.one-column","columns":[{"width":12,"blocks":[{"type":"bb.divider","data":{}}]}]}]}""");
        var editor = RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, model));

        editor.Find("[id$=-kind]").Change(nameof(DividerKind.Space));
        editor.Find("[id$=-size]").Change(nameof(DividerSize.Large));

        var divider = Assert.IsType<DividerBlockModel>(Assert.Single(TestPages.BlocksOf(model)));
        Assert.Equal(DividerKind.Space, divider.Kind);
        Assert.Equal(DividerSize.Large, divider.Size);
    }
}
