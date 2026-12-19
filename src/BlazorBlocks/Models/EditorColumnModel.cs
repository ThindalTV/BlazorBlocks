namespace BlazorBlocks.Models;

/// <summary>A column in a group.</summary>
public sealed class EditorColumnModel : BaseModel
{
    public string? ColumnClass { get; set; }

    /// <summary>The blocks in the column, from top to bottom.</summary>
    public List<EditorBlockModel> Blocks { get; set; } = [];

    internal void AddBlock(EditorBlockModel block, int index) => Blocks.Insert(index, block);

    internal void RemoveBlock(EditorBlockModel block) => Blocks.Remove(block);
}
