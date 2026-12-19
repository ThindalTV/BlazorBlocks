using BlazorBlocks.Models;

namespace BlazorBlocks;

/// <summary>
/// The content of a page: groups, with columns, with blocks. Plain data, so it knows nothing about which blocks are
/// registered; use <see cref="BlazorBlocksService"/> to load, save and render it.
/// </summary>
public sealed class BlazorBlocksModel
{
    /// <summary>The groups on the page, from top to bottom.</summary>
    public List<EditorGroupModel> Groups { get; set; } = [];

    internal void AddGroup(EditorGroupModel group, int index) => Groups.Insert(index, group);

    internal void RemoveGroup(EditorGroupModel group) => Groups.Remove(group);
}
