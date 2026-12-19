namespace BlazorBlocks.Models;

/// <summary>A column in a group.</summary>
public sealed class EditorColumnModel : BaseModel
{
    /// <summary>The width in twelfths of the group, from 1 to 12. The default is the full width.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is not from 1 to 12.</exception>
    public int Width
    {
        get;
        set
        {
            GroupColumn.CheckWidth(value);
            field = value;
        }
    } = GroupColumn.MaxWidth;

    /// <summary>The blocks in the column, from top to bottom.</summary>
    public List<EditorBlockModel> Blocks { get; set; } = [];

    internal void AddBlock(EditorBlockModel block, int index) => Blocks.Insert(index, block);

    internal void RemoveBlock(EditorBlockModel block) => Blocks.Remove(block);
}
