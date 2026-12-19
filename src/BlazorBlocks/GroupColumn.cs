namespace BlazorBlocks;

/// <summary>A column in a group layout, for <see cref="BlazorBlocksBuilder.AddGroup(string, string, string, IReadOnlyList{GroupColumn})"/>.</summary>
public sealed record GroupColumn
{
    /// <summary>The number of grid steps in a full-width column.</summary>
    internal const int MaxWidth = 12;

    /// <summary>Creates a column.</summary>
    /// <param name="width">
    /// The width in twelfths of the group, from 1 to 12. It is saved with the page, shown in the "add group" dialog, and
    /// decides the CSS class unless <paramref name="cssClass"/> is given.
    /// </param>
    /// <param name="cssClass">Your own CSS class for the column, instead of the built-in one for the width.</param>
    public GroupColumn(int width, string? cssClass = null)
    {
        CheckWidth(width);
        Width = width;
        CssClass = cssClass;
    }

    /// <summary>The width in twelfths of the group.</summary>
    public int Width { get; }

    /// <summary>The column's own CSS class, or null for the built-in one.</summary>
    public string? CssClass { get; }

    internal static void CheckWidth(int width)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MaxWidth);
    }
}
