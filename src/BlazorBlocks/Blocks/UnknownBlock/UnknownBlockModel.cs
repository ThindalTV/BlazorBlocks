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

    /// <summary>The type ID the block was saved with.</summary>
    public string TypeId { get; }

    /// <summary>The block's original JSON, with its <c>type</c> and <c>data</c>.</summary>
    public JsonObject Json { get; }

    internal UnknownBlockModel(string typeId, JsonObject json)
    {
        TypeId = typeId;
        Json = json;
    }
}
