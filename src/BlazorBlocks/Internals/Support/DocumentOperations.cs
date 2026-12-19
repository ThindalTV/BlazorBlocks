using BlazorBlocks.Internals.Configuration;
using BlazorBlocks.Models;

namespace BlazorBlocks.Internals.Support;

/// <summary>Moves and names groups and blocks. Dragging and the move buttons both go through here.</summary>
internal static class DocumentOperations
{
    /// <summary>
    /// Moves an item within a list or to another list.
    /// </summary>
    /// <param name="from">The list the item is in.</param>
    /// <param name="to">The list to move it to, which may be the same one.</param>
    /// <param name="item">The item to move.</param>
    /// <param name="insertIndex">
    /// Where to insert the item, counted before it is taken out of its old place. This is the index of the gap it is dropped in.
    /// </param>
    /// <returns>False when the item isn't in <paramref name="from"/> or is already in that place, so nothing changed.</returns>
    public static bool Move<T>(List<T> from, List<T> to, T item, int insertIndex)
    {
        var oldIndex = from.IndexOf(item);
        if (oldIndex < 0)
        {
            return false;
        }

        if (ReferenceEquals(from, to))
        {
            // The gaps right before and right after an item are both where it already is.
            if (insertIndex == oldIndex || insertIndex == oldIndex + 1)
            {
                return false;
            }

            if (insertIndex > oldIndex)
            {
                insertIndex--;
            }
        }

        from.RemoveAt(oldIndex);
        to.Insert(insertIndex, item);
        return true;
    }

    /// <summary>A name for a group that tells it apart from others with the same layout, such as "group 2 (1+2 columns)".</summary>
    public static string GroupName(EditorConfiguration configuration, EditorGroupModel group, int index) =>
        $"group {index + 1} ({configuration.GetTitle(group)})";

    /// <summary>A name for a block that tells it apart from others of its kind in the column, such as "Quote (block 2)".</summary>
    public static string BlockName(EditorConfiguration configuration, EditorBlockModel block, int index) =>
        $"{configuration.GetTitle(block.Block)} (block {index + 1})";

    /// <summary>The column a block is in, or null when it isn't in the document.</summary>
    public static EditorColumnModel? FindColumn(BlazorBlocksModel document, EditorBlockModel block) =>
        document.Groups.SelectMany(g => g.Columns).FirstOrDefault(c => c.Blocks.Contains(block));

    /// <summary>The place of a column in the document, such as "group 2, column 1".</summary>
    public static string ColumnName(BlazorBlocksModel document, EditorColumnModel column)
    {
        var groupIndex = document.Groups.FindIndex(g => g.Columns.Contains(column));
        return groupIndex < 0
            ? "column"
            : $"group {groupIndex + 1}, column {document.Groups[groupIndex].Columns.IndexOf(column) + 1}";
    }
}
