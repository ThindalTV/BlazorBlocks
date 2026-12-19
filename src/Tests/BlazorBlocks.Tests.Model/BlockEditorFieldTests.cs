using AngleSharp.Dom;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.SvgBlock;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Tests.Model;

/// <summary>Field IDs, label connections and the editor messages of the core blocks (issues #34, #58, #60).</summary>
public class BlockEditorFieldTests : TestContext
{
    private const string Quote = """{"type":"bb.quote","data":{"quote":"q"}}""";
    private const string Title = """{"type":"bb.title","data":{"title":"t","titleSize":"Huge"}}""";
    private const string RawText = """{"type":"bb.raw-text","data":{"content":"c"}}""";
    private const string Image = """{"type":"bb.image","data":{"imageUrl":"u.png","altText":"a"}}""";
    private const string EmptyImage = """{"type":"bb.image","data":{}}""";
    private const string Svg = """{"type":"bb.svg","data":{"markup":"<svg/>","altText":"a"}}""";
    private const string BadSvg = """{"type":"bb.svg","data":{"markup":"not xml"}}""";

    public BlockEditorFieldTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks();
    }

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(params string[] blocks)
    {
        var columns = string.Join(",", blocks.Select(b => $$"""{"width":6,"blocks":[{{b}}]}"""));
        var model = TestPages.Default.Load($$"""{"version":1,"groups":[{"layout":"bb.two-columns","columns":[{{columns}}]}]}""");
        return RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, model));
    }

    private static IEnumerable<IElement> Fields(IRenderedComponent<BlazorBlocksEditor> editor) =>
        editor.FindAll("input:not([type=file]), select, textarea, input[type=file]");

    [Theory]
    [InlineData(Quote)]
    [InlineData(Title)]
    [InlineData(RawText)]
    [InlineData(Image)]
    [InlineData(Svg)]
    public void TwoBlocksOfTheSameKind_DoNotShareIds(string block)
    {
        var editor = RenderEditor(block, block);

        var ids = Fields(editor).Select(e => e.Id).ToList();

        Assert.NotEmpty(ids);
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Theory]
    [InlineData(Quote)]
    [InlineData(Title)]
    [InlineData(RawText)]
    [InlineData(Image)]
    [InlineData(Svg)]
    public void EveryField_HasALabelPointingAtIt(string block)
    {
        var editor = RenderEditor(block, block);

        var fields = Fields(editor).ToList();
        Assert.NotEmpty(fields);
        foreach (var field in fields)
        {
            Assert.False(string.IsNullOrEmpty(field.Id), $"{field.OuterHtml} has no id");
            var label = editor.FindAll("label").SingleOrDefault(l => l.GetAttribute("for") == field.Id);
            Assert.NotNull(label);
            Assert.False(string.IsNullOrWhiteSpace(label.TextContent));
        }
    }

    [Fact]
    public void RawTextEditor_ExplainsThatHtmlIsWrittenAsIs()
    {
        var editor = RenderEditor(RawText);

        var textarea = editor.Find("textarea");
        var help = editor.Find("#" + textarea.GetAttribute("aria-describedby"));

        Assert.Contains("HTML is added to the page exactly as written", help.TextContent);
    }

    [Fact]
    public void ImageEditor_WithoutAnImage_ShowsAMessage()
    {
        var editor = RenderEditor(EmptyImage);

        Assert.Contains("No image", editor.Find(".bb-field__hint[role=status]").TextContent);
    }

    [Fact]
    public void ImageEditor_WithAnImage_ShowsNoMessage()
    {
        var editor = RenderEditor(Image);

        Assert.Empty(editor.FindAll(".bb-field__hint[role=status]"));
    }

    [Fact]
    public void SvgEditor_WithInvalidMarkup_ShowsTheError()
    {
        var editor = RenderEditor(BadSvg);

        Assert.StartsWith("Invalid SVG:", editor.Find("[role=alert]").TextContent);
    }

    [Fact]
    public void SvgEditor_WithValidOrEmptyMarkup_ShowsNoError()
    {
        Assert.Empty(RenderEditor(Svg).FindAll("[role=alert]"));
        Assert.Empty(RenderEditor("""{"type":"bb.svg","data":{}}""").FindAll("[role=alert]"));
    }
}
