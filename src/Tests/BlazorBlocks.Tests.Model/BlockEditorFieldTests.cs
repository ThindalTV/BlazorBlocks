using AngleSharp.Dom;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.SvgBlock;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Tests.Model;

/// <summary>Field IDs, label connections and the editor messages of the core blocks (issues #34, #58, #60).</summary>
public class BlockEditorFieldTests : TestContext
{
    private const string Quote = """{"$modelType":"QuoteBlockModel","Quote":"q"}""";
    private const string Title = """{"$modelType":"TitleBlockModel","Title":"t","TitleSize":0}""";
    private const string RawText = """{"$modelType":"RawTextBlockModel","Content":"c"}""";
    private const string Image = """{"$modelType":"ImageBlockModel","ImageUrl":"u.png","AltText":"a"}""";
    private const string EmptyImage = """{"$modelType":"ImageBlockModel"}""";
    private const string Svg = """{"$modelType":"SvgBlockModel","Markup":"<svg/>","AltText":"a"}""";
    private const string BadSvg = """{"$modelType":"SvgBlockModel","Markup":"not xml"}""";

    public BlockEditorFieldTests()
    {
        TestRegistration.EnsureRegistered();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks(includeDefaultGroups: false, includeDefaultBlocks: false);
    }

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(params string[] blocks)
    {
        var columns = string.Join(",", blocks.Select(b => $$"""{"ColumnClass":"bb-layout-column--6","Blocks":[{"Block":{{b}}}]}"""));
        var model = new BlazorBlocksModel();
        model.Load($$"""{"Groups":[{"Columns":[{{columns}}],"GroupTypeName":"group","CssClass":"bb-layout-grid"}]}""");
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
        Assert.Empty(RenderEditor("""{"$modelType":"SvgBlockModel"}""").FindAll("[role=alert]"));
    }
}
