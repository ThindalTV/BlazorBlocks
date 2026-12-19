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
            builder = new BlazorBlocksBuilder(services, name);
            _builders.Add(key, builder);
        }

        return builder;
    }
}
