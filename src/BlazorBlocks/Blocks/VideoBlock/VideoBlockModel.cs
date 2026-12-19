using System.Text.Json.Serialization;
using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.VideoBlock;

/// <summary>The data of the Video block: a YouTube or Vimeo video. Saved with the type ID <c>bb.video</c>.</summary>
public class VideoBlockModel : BaseBlockModel
{
    /// <summary>The link the author pasted, from YouTube or Vimeo. The embed address is worked out from it when the block is rendered.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Describes the video to screen reader users. Used as the title of the frame.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The address of the video player, or null when <see cref="Url"/> is empty or is not a supported video link.</summary>
    [JsonIgnore]
    public string? EmbedUrl => VideoLink.ToEmbedUrl(Url);
}
