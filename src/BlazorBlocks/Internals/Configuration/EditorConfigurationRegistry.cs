using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Internals.Configuration;

/// <summary>Collects the builders while services are being registered. One instance lives in each service collection.</summary>
internal sealed class EditorConfigurationRegistry
{
    private readonly Dictionary<string, BlazorBlocksBuilder> _builders = [];

    public IReadOnlyCollection<BlazorBlocksBuilder> Builders => _builders.Values;

    public BlazorBlocksBuilder GetOrAdd(IServiceCollection services, string? name)
    {
        var key = name ?? string.Empty;
        if (!_builders.TryGetValue(key, out var builder))
        {
            builder = new BlazorBlocksBuilder(services, name, this);
            _builders.Add(key, builder);
        }

        return builder;
    }

    /// <summary>
    /// Checks that a type ID and a block model always belong together, in every configuration. Otherwise a page saved
    /// with one configuration would be read as something else by another.
    /// </summary>
    public void CheckTypeId(string typeId, Type modelType)
    {
        foreach (var block in _builders.Values.SelectMany(b => b.Blocks))
        {
            if (block.TypeId == typeId && block.ModelType != modelType)
            {
                throw new InvalidOperationException(
                    $"The block type ID '{typeId}' cannot be used for '{modelType.FullName}', because it is already used for " +
                    $"'{block.ModelType.FullName}'. Give each block an ID of its own.");
            }

            if (block.ModelType == modelType && block.TypeId != typeId)
            {
                throw new InvalidOperationException(
                    $"The block model '{modelType.FullName}' cannot have the type ID '{typeId}', because it is already " +
                    $"registered as '{block.TypeId}'. Use the same ID everywhere.");
            }
        }
    }
}
