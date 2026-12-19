using BlazorBlocks.Blocks.ButtonBlock;
using BlazorBlocks.Blocks.DividerBlock;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.RawTextBlock;
using BlazorBlocks.Blocks.SvgBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Blocks.VideoBlock;
using Bunit;

namespace BlazorBlocks.Tests.Model;

public sealed class FieldIdTests : TestContext
{
    [Fact]
    public void FieldIds_AreUnique_AcrossDifferentBlocks()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks();

        var editor = RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, TestPages.With(
            new QuoteBlockModel(), new TitleBlockModel(), new ImageBlockModel(), new SvgBlockModel(),
            new RawTextBlockModel(), new ButtonBlockModel(), new DividerBlockModel(), new VideoBlockModel())));

        // Every editor has its own prefix, whatever it calls its fields.
        var prefixes = editor.FindAll("input[id^=bb-f], select[id^=bb-f], textarea[id^=bb-f]").Select(e => e.Id!.Split('-')[1]).Distinct();
        Assert.Equal(8, prefixes.Count());
    }
}
