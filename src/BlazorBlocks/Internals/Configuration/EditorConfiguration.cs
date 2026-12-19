using BlazorBlocks.Blocks.UnknownBlock;
using BlazorBlocks.Customization;

namespace BlazorBlocks.Internals.Configuration;

/// <summary>The finished, immutable set of blocks and groups registered under one name.</summary>
internal sealed class EditorConfiguration
{
    private readonly Dictionary<Type, BlockRegistration> _blocksByModel;

    public EditorConfiguration(string? name, IEnumerable<BlockRegistration> blocks, IEnumerable<GroupRegistration> groups)
    {
        Name = name;
        Blocks = [.. blocks];
        Groups = [.. groups];
        _blocksByModel = Blocks.ToDictionary(b => b.ModelType);
    }

    /// <summary>The configuration's name, or null for the default.</summary>
    public string? Name { get; }

    /// <summary>The blocks, in the order they were registered.</summary>
    public IReadOnlyList<BlockRegistration> Blocks { get; }

    /// <summary>The group layouts, in the order they were registered.</summary>
    public IReadOnlyList<GroupRegistration> Groups { get; }

    /// <summary>Gets the registration for a block on a page.</summary>
    /// <exception cref="InvalidOperationException">The block's model is not registered in this configuration.</exception>
    public BlockRegistration GetBlock(BaseBlockModel block) =>
        _blocksByModel.GetValueOrDefault(block.GetType())
        ?? throw new InvalidOperationException(
            $"The block model '{block.GetType().Name}' is not registered in {Describe(Name)}. " +
            "Register it with AddBlock, and load the page with the same configuration as it is edited and rendered with.");

    /// <summary>The heading shown above a block in the editor.</summary>
    public string GetTitle(BaseBlockModel block) => block is UnknownBlockModel ? "Unknown" : GetBlock(block).Name;

    /// <summary>The component that edits a block.</summary>
    public Type GetEditorType(BaseBlockModel block) =>
        block is UnknownBlockModel ? typeof(UnknownBlockEditor) : GetBlock(block).EditorType;

    /// <summary>Names a configuration in an error message.</summary>
    public static string Describe(string? name) =>
        string.IsNullOrEmpty(name) ? "the default BlazorBlocks configuration" : $"the BlazorBlocks configuration '{name}'";
}
