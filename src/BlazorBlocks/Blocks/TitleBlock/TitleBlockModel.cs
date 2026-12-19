using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.TitleBlock;

public enum TitleSize
{
    Huge,
    Big,
    Medium,
    Small
}

public class TitleBlockModel : BaseBlockModel
{
    public TitleSize TitleSize { get; set; } = TitleSize.Huge;

    public string Title { get; set; } = string.Empty;
}
