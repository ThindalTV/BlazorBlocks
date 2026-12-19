using BlazorBlocks.Customization;

namespace BlazorBlocks.Internals.Configuration;

/// <summary>A block type an editor configuration offers: how it is saved and presented, and the types that make it up.</summary>
internal sealed record BlockRegistration(
    string TypeId,
    string Name,
    string? Description,
    string? IconUrl,
    Type ModelType,
    Type EditorType,
    Type RendererType,
    Func<BaseBlockModel> CreateModel);
