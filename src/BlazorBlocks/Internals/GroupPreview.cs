using BlazorBlocks.Internals.Configuration;

namespace BlazorBlocks.Internals;

/// <summary>Works out the miniature layout shown for a group in the "add group" dialog.</summary>
internal static class GroupPreview
{
    /// <summary>Splits the widths of the group's columns into lines that wrap when they exceed the full width.</summary>
    public static IReadOnlyList<IReadOnlyList<int>> GetRows(GroupRegistration group)
    {
        var rows = new List<IReadOnlyList<int>>();
        var current = new List<int>();
        foreach (var column in group.Columns)
        {
            if (current.Sum() + column.Width > GroupColumn.MaxWidth)
            {
                rows.Add(current);
                current = [];
            }

            current.Add(column.Width);
        }

        if (current.Count > 0)
        {
            rows.Add(current);
        }

        return rows;
    }
}
