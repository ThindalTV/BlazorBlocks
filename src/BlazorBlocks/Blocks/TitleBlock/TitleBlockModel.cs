using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.TitleBlock;

public enum TitleSizeEnum
{
    Huge,
    Big,
    Medium,
    Small
}

public partial class TitleBlockModel : BaseBlockModel
{
    public TitleSizeEnum TitleSize { get; set; } = TitleSizeEnum.Huge;

    public string Title { get; set; } = string.Empty;
}
