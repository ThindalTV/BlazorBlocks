using System.Diagnostics.CodeAnalysis;
using BlazorBlocks.Blocks.ButtonBlock;
using BlazorBlocks.Blocks.DividerBlock;
using BlazorBlocks.Blocks.ImageBlock;
using BlazorBlocks.Blocks.QuoteBlock;
using BlazorBlocks.Blocks.RawTextBlock;
using BlazorBlocks.Blocks.SvgBlock;
using BlazorBlocks.Blocks.TitleBlock;
using BlazorBlocks.Blocks.VideoBlock;
using BlazorBlocks.Customization;
using BlazorBlocks.Internals.Configuration;
using BlazorBlocks.Internals.Images;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BlazorBlocks;

/// <summary>
/// Chooses the blocks and groups of one editor configuration. Returned by <c>AddBlazorBlocks</c>.
/// Packages with extra blocks add them through extension methods on this type, for example <c>AddMarkdownBlock</c>.
/// </summary>
public sealed class BlazorBlocksBuilder
{
    private const string IconPath = "_content/BlazorBlocks/icons/";

    private readonly List<BlockRegistration> _blocks = [];
    private readonly List<GroupRegistration> _groups = [];
    private readonly EditorConfigurationRegistry _registry;
    private ImageUploadSettings _embeddedImages = ImageUploadSettings.Embedded();
    private ImageUploadSettings? _storedImages;

    internal BlazorBlocksBuilder(IServiceCollection services, string? name, EditorConfigurationRegistry registry)
    {
        _registry = registry;
        Services = services;
        Name = name;
    }

    /// <summary>The service collection, for blocks that need services of their own.</summary>
    public IServiceCollection Services { get; }

    /// <summary>The name of the configuration, or null for the default.</summary>
    public string? Name { get; }

    internal IReadOnlyList<BlockRegistration> Blocks => _blocks;

    internal IReadOnlyList<GroupRegistration> Groups => _groups;

    internal ImageUploadSettings Images => _storedImages ?? _embeddedImages;

    /// <summary>
    /// Adds a block. Adding a block that the configuration already has replaces the earlier registration and keeps its
    /// place in the list, so a built-in block can be given another name, icon, editor or renderer.
    /// </summary>
    /// <typeparam name="TModel">The block's data.</typeparam>
    /// <typeparam name="TEditor">The component that edits the block.</typeparam>
    /// <typeparam name="TRenderer">The component that produces the block's public HTML.</typeparam>
    /// <param name="typeId">
    /// Identifies the block in saved JSON, for example <c>acme.product</c>. Never change it once pages have been saved.
    /// A prefix of your own avoids clashes; <c>bb.</c> is used by the blocks that come with BlazorBlocks.
    /// </param>
    /// <param name="name">The name shown in the editor.</param>
    /// <param name="description">A short explanation of what the block is for, shown below its name in the "Add new block" dialog.</param>
    /// <param name="iconUrl">
    /// The address of the block's icon, shown in the "Add new block" dialog. Use a path inside your own package, such as
    /// <c>_content/Acme.Blocks/icons/product.svg</c>, not another website. It is shown as an image, so it cannot use <c>currentColor</c>.
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// The type ID is used for another model, or the model has another type ID, in this or another configuration.
    /// </exception>
    public BlazorBlocksBuilder AddBlock<TModel, TEditor, TRenderer>(
        string typeId, string name, string? description = null, string? iconUrl = null)
        where TModel : BaseBlockModel, new()
        where TEditor : BlockEditor<TModel>
        where TRenderer : BlockRenderer<TModel>
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _registry.CheckTypeId(typeId, typeof(TModel));

        AddOrReplace(
            _blocks,
            new BlockRegistration(typeId, name, description, iconUrl, typeof(TModel), typeof(TEditor), typeof(TRenderer), () => new TModel()),
            b => b.TypeId == typeId);
        return this;
    }

    /// <summary>Adds a group layout that uses the built-in grid.</summary>
    /// <param name="layoutId">
    /// Identifies the layout in saved JSON, for example <c>acme.sidebar</c>. Never change it once pages have been saved.
    /// Adding an ID that the configuration already has replaces the earlier layout.
    /// </param>
    /// <param name="name">The name shown in the editor.</param>
    /// <param name="columnWidths">The width of each column in twelfths, so 6, 6 gives two equal columns.</param>
    public BlazorBlocksBuilder AddGroup(string layoutId, string name, params IReadOnlyList<int> columnWidths) =>
        AddGroup(layoutId, name, EditorConfiguration.DefaultGroupClass, [.. columnWidths.Select(w => new GroupColumn(w))]);

    /// <summary>
    /// Adds a group layout with your own CSS classes. The classes are not saved with the page, so they can be changed later.
    /// </summary>
    /// <param name="layoutId">
    /// Identifies the layout in saved JSON, for example <c>acme.sidebar</c>. Never change it once pages have been saved.
    /// Adding an ID that the configuration already has replaces the earlier layout.
    /// </param>
    /// <param name="name">The name shown in the editor.</param>
    /// <param name="cssClass">The CSS class of the group.</param>
    /// <param name="columns">The columns, in order.</param>
    public BlazorBlocksBuilder AddGroup(string layoutId, string name, string cssClass, params IReadOnlyList<GroupColumn> columns)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(layoutId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (columns.Count == 0)
        {
            throw new ArgumentException("A group needs at least one column.", nameof(columns));
        }

        AddOrReplace(_groups, new GroupRegistration(layoutId, name, cssClass, [.. columns]), g => g.LayoutId == layoutId);
        return this;
    }

    /// <summary>Adds the built-in blocks: quote, title, image, SVG, raw text, button, divider and video.</summary>
    public BlazorBlocksBuilder AddDefaultBlocks() =>
        AddBlock<QuoteBlockModel, QuoteBlockEditor, QuoteBlockRenderer>("bb.quote", "Quote",
                "A highlighted quotation.",
                IconPath + "quote.svg")
            .AddBlock<TitleBlockModel, TitleBlockEditor, TitleBlockRenderer>("bb.title", "Title",
                "A heading, in one of several sizes.",
                IconPath + "title.svg")
            .AddBlock<ImageBlockModel, ImageBlockEditor, ImageBlockRenderer>("bb.image", "Image",
                "A picture, with alternative text for screen readers.",
                IconPath + "image.svg")
            .AddBlock<SvgBlockModel, SvgBlockEditor, SvgBlockRenderer>("bb.svg", "SVG",
                "An inline vector graphic, written as SVG markup.",
                IconPath + "svg.svg")
            .AddBlock<RawTextBlockModel, RawTextBlockEditor, RawTextBlockRenderer>("bb.raw-text", "Raw Text",
                "Text or HTML. HTML is published exactly as written, so only trusted authors should use it.",
                IconPath + "raw-text.svg")
            .AddBlock<ButtonBlockModel, ButtonBlockEditor, ButtonBlockRenderer>("bb.button", "Button",
                "A link that looks like a button.",
                IconPath + "button.svg")
            .AddBlock<DividerBlockModel, DividerBlockEditor, DividerBlockRenderer>("bb.divider", "Divider",
                "A line or empty space between content.",
                IconPath + "divider.svg")
            .AddBlock<VideoBlockModel, VideoBlockEditor, VideoBlockRenderer>("bb.video", "Video",
                "A YouTube or Vimeo video.",
                IconPath + "video.svg");

    /// <summary>Adds the built-in group layouts: one to four equal columns, 1+2, and 1+2 with a full-width column below.</summary>
    public BlazorBlocksBuilder AddDefaultGroups() =>
        AddGroup("bb.one-column", "1 column", 12)
            .AddGroup("bb.two-columns", "2 columns", 6, 6)
            .AddGroup("bb.three-columns", "3 columns", 4, 4, 4)
            .AddGroup("bb.four-columns", "4 columns", 3, 3, 3, 3)
            .AddGroup("bb.one-two", "1+2 columns", 4, 8)
            .AddGroup("bb.one-two-full", "1+2+full columns", 4, 8, 12);

    /// <summary>
    /// Lets the app store uploaded images itself. Without it, uploaded images are embedded in the saved JSON.
    /// Applies to this editor configuration only, so call it for each one that needs it. Calling it again replaces the store.
    /// </summary>
    /// <typeparam name="TStore">
    /// The app's image store. It is added as a scoped service, unless the app registers it itself, for example with
    /// another lifetime or a factory. One instance can be asked to store several images at the same time.
    /// </typeparam>
    /// <param name="configure">Changes the size limit and the allowed types for this editor configuration.</param>
    /// <exception cref="ArgumentException">The limit is not positive, or an allowed type is not an image type.</exception>
    public BlazorBlocksBuilder AddImageStore<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TStore>(
        Action<ImageUploadOptions>? configure = null)
        where TStore : class, IImageStore
    {
        _storedImages = ImageUploadSettings.Stored(services => services.GetRequiredService<TStore>(), configure);
        Services.TryAddScoped<TStore>();
        return this;
    }

    /// <summary>
    /// Changes the size limit and the allowed types of images that are embedded in the saved JSON. Has no effect in an
    /// editor configuration with an image store, which doesn't embed images.
    /// </summary>
    /// <param name="configure">Changes the limits. Keep them low, because every embedded image makes the page heavier.</param>
    /// <exception cref="ArgumentException">The limit is not positive, or an allowed type is not an image type.</exception>
    public BlazorBlocksBuilder ConfigureEmbeddedImages(Action<ImageUploadOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        _embeddedImages = ImageUploadSettings.Embedded(configure);
        return this;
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
