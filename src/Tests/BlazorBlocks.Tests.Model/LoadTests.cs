using System.Text.Json.Nodes;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.UnknownBlock;

namespace BlazorBlocks.Tests.Model;

public sealed class LoadTests : IDisposable
{
    private readonly CancellationTokenSource _cts = new();

    public void Dispose() => _cts.Dispose();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Load_Blank_GivesAnEmptyPage(string? json) => Assert.Empty(TestPages.Default.Load(json).Groups);

    [Fact]
    public void ImageHeight_SurvivesSaveAndLoad()
    {
        var json = TestPages.Default.GetJson(TestPages.With(new ImageBlockModel { ImageUrl = "u.png", Height = 120 }));

        var image = Assert.IsType<ImageBlockModel>(Assert.Single(TestPages.BlocksOf(TestPages.Default.Load(json))));
        Assert.Equal(120, image.Height);
    }

    private const string WithRemovedBlock =
"""{"Groups":[{"Columns":[{"ColumnClass":"bb-layout-column--6","Blocks":[{"Block":{"$modelType":"QuoteBlockModel","Quote":"abc123"}},{"Block":{"$modelType":"GoneBlockModel","Text":"keep me","Nested":{"a":[1,2,3]}}}]}],"GroupTypeName":"1 column","CssClass":"bb-layout-grid"}]}""";

    [Fact]
    public void UnknownBlockType_LoadsAsPlaceholder()
    {
        var blocks = TestPages.BlocksOf(TestPages.Default.Load(WithRemovedBlock));

        Assert.IsType<QuoteBlockModel>(blocks[0]);
        var unknown = Assert.IsType<UnknownBlockModel>(blocks[1]);
        Assert.Equal("GoneBlockModel", unknown.OriginalType);
    }

    [Fact]
    public void UnknownBlockType_IsWrittenBackUnchanged()
    {
        var saved = JsonNode.Parse(TestPages.Default.GetJson(TestPages.Default.Load(WithRemovedBlock)))!;
        var original = JsonNode.Parse(WithRemovedBlock)!;

        Assert.True(JsonNode.DeepEquals(
            original["Groups"]![0]!["Columns"]![0]!["Blocks"]![1],
            saved["Groups"]![0]!["Columns"]![0]!["Blocks"]![1]));
    }

    [Fact]
    public async Task UnknownBlockType_IsSkippedInRenderedOutput()
    {
        var html = await TestPages.Default.GetHtml(TestPages.Default.Load(WithRemovedBlock), _cts.Token);

        Assert.Contains("abc123", html);
        Assert.DoesNotContain("keep me", html);
        Assert.DoesNotContain("Unknown", html);
    }
}
