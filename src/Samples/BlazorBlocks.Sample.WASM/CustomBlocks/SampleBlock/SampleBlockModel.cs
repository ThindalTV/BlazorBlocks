using BlazorBlocks.Customization;

namespace BlazorBlocks.Sample.WASM.CustomBlocks.SampleBlock;

public enum NoteTone
{
    Info,
    Tip,
    Warning,
}

/// <summary>The data of the block. Its public properties are saved with the page.</summary>
public class SampleBlockModel : BaseBlockModel
{
    public NoteTone Tone { get; set; } = NoteTone.Info;
    public string Title { get; set; } = "Good to know";
    public string? Text { get; set; }
}
