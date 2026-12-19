using BlazorBlocks.Blocks.ButtonBlock;
using BlazorBlocks.Blocks.DividerBlock;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.RawTextBlock;
using BlazorBlocks.Blocks.SvgBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Blocks.VideoBlock;
using BlazorBlocks.Internals.Configuration;
using BlazorBlocks.Tests.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Tests.Model;

public sealed class QuoteBlockContractTests : BlockContractTests<QuoteBlockModel>
{
    protected override QuoteBlockModel Filled() =>
        new() { Quote = "One\nTwo", Attribution = "Ada", Source = "Notes", SourceUrl = "https://example.com/notes" };
}

public sealed class TitleBlockContractTests : BlockContractTests<TitleBlockModel>
{
    protected override TitleBlockModel Filled() => new() { Title = "Hi", TitleSize = TitleSize.Small };
}

public sealed class ImageBlockContractTests : BlockContractTests<ImageBlockModel>
{
    protected override ImageBlockModel Filled() => new()
    {
        Source = ImageSourceMode.Embedded,
        EmbeddedContentType = "image/png",
        EmbeddedData = "AAAA",
        ImageUrl = "/a.png",
        AltText = "A cat",
        Caption = "My cat",
        LinkUrl = "/cats",
        Height = 80,
    };

    protected override IEnumerable<ImageBlockModel> Variants() =>
        [new ImageBlockModel { ImageUrl = "/a.png", AltText = "A cat", Caption = "My cat", LinkUrl = "/cats", Height = 80 }];
}

public sealed class SvgBlockContractTests : BlockContractTests<SvgBlockModel>
{
    protected override SvgBlockModel Filled() =>
        new() { Markup = """<svg xmlns="http://www.w3.org/2000/svg"><circle r="4"/></svg>""", AltText = "A dot" };
}

public sealed class RawTextBlockContractTests : BlockContractTests<RawTextBlockModel>
{
    protected override RawTextBlockModel Filled() => new() { Content = "Some <b>bold</b> text" };

    protected override bool PublishesHtmlAsWritten => true;
}

public sealed class ButtonBlockContractTests : BlockContractTests<ButtonBlockModel>
{
    protected override ButtonBlockModel Filled() =>
        new() { Text = "Go", Url = "/start", Style = ButtonStyle.Secondary, Alignment = ButtonAlignment.Center, OpenInNewTab = true };
}

public sealed class DividerBlockContractTests : BlockContractTests<DividerBlockModel>
{
    protected override DividerBlockModel Filled() => new() { Kind = DividerKind.Space, Size = DividerSize.Large };
}

public sealed class VideoBlockContractTests : BlockContractTests<VideoBlockModel>
{
    protected override VideoBlockModel Filled() => new() { Url = "https://youtu.be/dQw4w9WgXcQ", Title = "A song" };
}

public class BlockContractCoverageTests
{
    [Fact]
    public void EveryBuiltInBlock_HasContractTests()
    {
        var services = new ServiceCollection();
        services.AddBlazorBlocks();
        var blocks = services.BuildServiceProvider().GetRequiredService<EditorConfigurations>().Get(null).Blocks;

        var tested = typeof(BlockContractCoverageTests).Assembly.GetTypes()
            .Where(t => t.BaseType is { IsGenericType: true } b && b.GetGenericTypeDefinition() == typeof(BlockContractTests<>))
            .Select(t => t.BaseType!.GetGenericArguments()[0]);

        Assert.Empty(blocks.Select(b => b.ModelType).Except(tested));
    }
}
