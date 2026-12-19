using BlazorBlocks.Customization;

namespace BlazorBlocks.Internals.Configuration;

/// <summary>A block type an editor configuration offers: how it is presented, and the types that make it up.</summary>
internal sealed record BlockRegistration(
    string Name,
    string? Description,
    string? IconUrl,
    Type ModelType,
    Type EditorType,
    Type RendererType,
    Func<BaseBlockModel> CreateModel);
