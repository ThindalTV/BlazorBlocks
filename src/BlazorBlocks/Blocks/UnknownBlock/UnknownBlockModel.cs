using System.Text.Json.Nodes;
using BlazorBlocks.Customization;

namespace BlazorBlocks.Blocks.UnknownBlock;

/// <summary>
/// Stands in for a block whose type the editor configuration does not have, for example because it was removed
/// or because the page was saved with another configuration.
/// It keeps the original JSON and writes it back unchanged on save, and the rendered output skips it.
/// </summary>
public sealed class UnknownBlockModel : BaseBlockModel
{

    /// <summary>The <c>$modelType</c> the saved block had, or null if it had none.</summary>
    public string? OriginalType { get; }

    /// <summary>The block's original JSON.</summary>
    public JsonObject Json { get; }

    internal UnknownBlockModel(string? originalType, JsonObject json)
    {
        OriginalType = originalType;
        Json = json;
    }
}
