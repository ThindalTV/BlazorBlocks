using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.RawTextBlock;
using BlazorBlocks.Blocks.SvgBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Customization;
using BlazorBlocks.Internals.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks;

/// <summary>
/// Chooses the blocks and groups of one editor configuration. Returned by <c>AddBlazorBlocks</c>.
/// Packages with extra blocks add them through extension methods on this type, for example <c>AddMarkdownBlock</c>.
/// </summary>
public sealed class BlazorBlocksBuilder
{
    private readonly List<BlockRegistration> _blocks = [];
    private readonly List<GroupRegistration> _groups = [];

    internal BlazorBlocksBuilder(IServiceCollection services, string? name)
    {
        Services = services;
        Name = name;
    }

    /// <summary>The service collection, for blocks that need services of their own.</summary>
    public IServiceCollection Services { get; }

    /// <summary>The name of the configuration, or null for the default.</summary>
    public string? Name { get; }

    internal IReadOnlyList<BlockRegistration> Blocks => _blocks;

    internal IReadOnlyList<GroupRegistration> Groups => _groups;

    /// <summary>
    /// Adds a block. Adding a model that the configuration already has replaces the earlier registration and keeps its
    /// place in the list, so a built-in block can be given another name, icon, editor or renderer.
    /// </summary>
    /// <typeparam name="TModel">The block's data.</typeparam>
    /// <typeparam name="TEditor">The component that edits the block.</typeparam>
    /// <typeparam name="TRenderer">The component that produces the block's public HTML.</typeparam>
    /// <param name="name">The name shown in the editor.</param>
    /// <param name="description">A short explanation of what the block is for.</param>
    /// <param name="iconUrl">The address of the block's icon.</param>
    public BlazorBlocksBuilder AddBlock<TModel, TEditor, TRenderer>(string name, string? description = null, string? iconUrl = null)
        where TModel : BaseBlockModel, new()
        where TEditor : BlockEditor<TModel>
        where TRenderer : BlockRenderer<TModel>
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        AddOrReplace(
            _blocks,
            new BlockRegistration(name, description, iconUrl, typeof(TModel), typeof(TEditor), typeof(TRenderer), () => new TModel()),
            b => b.ModelType == typeof(TModel));
        return this;
    }

    /// <summary>
    /// Adds a group layout. Adding a name that the configuration already has replaces the earlier layout.
    /// </summary>
    /// <param name="name">The name shown in the editor.</param>
    /// <param name="cssClass">The CSS class of the group.</param>
    /// <param name="columns">The columns, in order.</param>
    public BlazorBlocksBuilder AddGroup(string name, string cssClass, params IReadOnlyList<ColumnRegistration> columns)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        AddOrReplace(_groups, new GroupRegistration(name, cssClass, [.. columns]), g => g.Name == name);
        return this;
    }

    /// <summary>Adds the built-in blocks: quote, title, image, SVG and raw text.</summary>
    public BlazorBlocksBuilder AddDefaultBlocks() =>
        AddBlock<QuoteBlockModel, QuoteBlockEditor, QuoteBlockRenderer>("Quote")
            .AddBlock<TitleBlockModel, TitleEditorBlock, TitleBlockRenderer>("Title")
            .AddBlock<ImageBlockModel, ImageBlockEditor, ImageBlockRenderer>("Image")
            .AddBlock<SvgBlockModel, SvgBlockEditor, SvgBlockRenderer>("SVG")
            .AddBlock<RawTextBlockModel, RawTextEditorBlock, RawTextBlockRenderer>("Raw Text",
                iconUrl: "https://icon-sets.iconify.design/logo-iconify.svg");

    /// <summary>Adds the built-in group layouts: one to four equal columns, 1+2, and 1+2 with a full-width column below.</summary>
    public BlazorBlocksBuilder AddDefaultGroups()
    {
        Add("1 column", 12);
        Add("2 columns", 6, 6);
        Add("3 columns", 4, 4, 4);
        Add("4 columns", 3, 3, 3, 3);
        Add("1+2 columns", 4, 8);
        Add("1+2+full columns", 4, 8, 12);
        return this;

        void Add(string name, params int[] widths) =>
            AddGroup(name, "bb-layout-grid", [.. widths.Select(w => new ColumnRegistration($"bb-layout-column--{w}"))]);
    }

    private static void AddOrReplace<T>(List<T> registrations, T registration, Predicate<T> isSame)
    {
        var index = registrations.FindIndex(isSame);
        if (index < 0)
        {
            registrations.Add(registration);
        }
        else
        {
            registrations[index] = registration;
        }
    }
}
