namespace BlazorBlocks.Internals.Configuration;

/// <summary>Every editor configuration in a service container. A snapshot, so registering more afterwards does not change it.</summary>
internal sealed class EditorConfigurations
{
    private readonly Dictionary<string, EditorConfiguration> _configurations;

    public EditorConfigurations(IEnumerable<BlazorBlocksBuilder> builders)
    {
        _configurations = builders.ToDictionary(
            b => b.Name ?? string.Empty,
            b => new EditorConfiguration(b.Name, b.Blocks, b.Groups, b.Images));
    }

    /// <summary>Gets a configuration by name. Null or empty means the default.</summary>
    /// <exception cref="InvalidOperationException">No configuration has that name.</exception>
    public EditorConfiguration Get(string? name)
    {
        if (_configurations.TryGetValue(name ?? string.Empty, out var configuration))
        {
            return configuration;
        }

        var call = string.IsNullOrEmpty(name) ? "AddBlazorBlocks()" : $"AddBlazorBlocks(\"{name}\")";
        var registered = _configurations.Keys
            .Order(StringComparer.Ordinal)
            .Select(key => key.Length == 0 ? "(default)" : $"'{key}'");
        throw new InvalidOperationException(
            $"{Capitalize(EditorConfiguration.Describe(name))} is not registered. " +
            $"Registered configurations: {string.Join(", ", registered)}. Names are case-sensitive. Add it with {call}.");
    }

    private static string Capitalize(string text) => char.ToUpperInvariant(text[0]) + text[1..];
}
