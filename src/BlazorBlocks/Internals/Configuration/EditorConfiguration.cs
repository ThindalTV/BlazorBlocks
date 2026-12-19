using BlazorBlocks.Blocks.UnknownBlock;
using BlazorBlocks.Customization;
using BlazorBlocks.Internals.Images;
using BlazorBlocks.Models;

namespace BlazorBlocks.Internals.Configuration;

/// <summary>The finished, immutable set of blocks and groups registered under one name.</summary>
internal sealed class EditorConfiguration
{
    internal const string DefaultGroupClass = "bb-layout-grid";

    private readonly Dictionary<Type, BlockRegistration> _blocksByModel;
    private readonly Dictionary<string, BlockRegistration> _blocksByTypeId;
    private readonly Dictionary<string, GroupRegistration> _groupsById;

    public EditorConfiguration(
        string? name, IEnumerable<BlockRegistration> blocks, IEnumerable<GroupRegistration> groups, ImageUploadSettings images)
    {
        Name = name;
        Images = images;
        Blocks = [.. blocks];
        Groups = [.. groups];
        _blocksByModel = Blocks.ToDictionary(b => b.ModelType);
        _blocksByTypeId = Blocks.ToDictionary(b => b.TypeId);
        _groupsById = Groups.ToDictionary(g => g.LayoutId);
    }

    /// <summary>The configuration's name, or null for the default.</summary>
    public string? Name { get; }

    /// <summary>The blocks, in the order they were registered.</summary>
    public IReadOnlyList<BlockRegistration> Blocks { get; }

    /// <summary>The group layouts, in the order they were registered.</summary>
    public IReadOnlyList<GroupRegistration> Groups { get; }

    /// <summary>What happens to image files the user chooses.</summary>
    public ImageUploadSettings Images { get; }

    /// <summary>Gets the registration for a block on a page.</summary>
    /// <exception cref="InvalidOperationException">The block's model is not registered in this configuration.</exception>
    public BlockRegistration GetBlock(BaseBlockModel block) =>
        _blocksByModel.GetValueOrDefault(block.GetType())
        ?? throw new InvalidOperationException(
            $"The block model '{block.GetType().Name}' is not registered in {Describe(Name)}. " +
            "Register it with AddBlock, and load the page with the same configuration as it is edited and rendered with.");

    /// <summary>Gets the block with a type ID, or null when the configuration does not have it.</summary>
    public BlockRegistration? FindBlock(string typeId) => _blocksByTypeId.GetValueOrDefault(typeId);

    /// <summary>The heading shown for a group in the editor.</summary>
    public string GetTitle(EditorGroupModel group) => _groupsById.GetValueOrDefault(group.LayoutId)?.Name ?? group.LayoutId;

    /// <summary>The CSS class of a group. A layout the configuration does not have uses the built-in grid.</summary>
    public string GetGroupClass(EditorGroupModel group) =>
        CssHelper.SanitizeCssClass(_groupsById.GetValueOrDefault(group.LayoutId)?.CssClass ?? DefaultGroupClass);

    /// <summary>The CSS class of a column: the layout's own class when it sets one, otherwise the built-in class for its width.</summary>
    public string GetColumnClass(EditorGroupModel group, int index)
    {
        var custom = _groupsById.GetValueOrDefault(group.LayoutId)?.Columns.ElementAtOrDefault(index)?.CssClass;
        return CssHelper.SanitizeCssClass(custom ?? $"bb-layout-column--{group.Columns[index].Width}");
    }

    /// <summary>The heading shown above a block in the editor.</summary>
    public string GetTitle(BaseBlockModel block) => block is UnknownBlockModel ? "Unknown" : GetBlock(block).Name;

    /// <summary>The component that edits a block.</summary>
    public Type GetEditorType(BaseBlockModel block) =>
        block is UnknownBlockModel ? typeof(UnknownBlockEditor) : GetBlock(block).EditorType;

    /// <summary>Names a configuration in an error message.</summary>
    public static string Describe(string? name) =>
        string.IsNullOrEmpty(name) ? "the default BlazorBlocks configuration" : $"the BlazorBlocks configuration '{name}'";
}
