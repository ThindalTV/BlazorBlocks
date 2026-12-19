using BlazorBlocks.Internals.Configuration;
using BlazorBlocks.Internals.Support;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks;

/// <summary>Registers BlazorBlocks with dependency injection.</summary>
public static class BlazorBlocksServiceCollectionExtensions
{
    /// <summary>
    /// Adds the default editor configuration, used by <c>&lt;BlazorBlocksEditor&gt;</c> without a <c>Name</c>
    /// and by an injected <see cref="BlazorBlocksService"/> without a key.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">
    /// Chooses the blocks and groups. The configuration then gets exactly what is added here, so include
    /// <see cref="BlazorBlocksBuilder.AddDefaultBlocks"/> and <see cref="BlazorBlocksBuilder.AddDefaultGroups"/> to keep
    /// the built-in ones. When omitted, all built-in blocks and groups are added.
    /// </param>
    /// <returns>The builder, for adding more to the same configuration.</returns>
    public static BlazorBlocksBuilder AddBlazorBlocks(this IServiceCollection services, Action<BlazorBlocksBuilder>? configure = null) =>
        Add(services, null, configure);

    /// <summary>
    /// Adds an editor configuration with a name of its own, used by <c>&lt;BlazorBlocksEditor Name="..."&gt;</c> and
    /// <c>[Inject(Key = "...")] BlazorBlocksService</c>. Calling it again with the same name adds to the same configuration.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="name">The name of the configuration. Case-sensitive.</param>
    /// <param name="configure">
    /// Chooses the blocks and groups. The configuration then gets exactly what is added here, so include
    /// <see cref="BlazorBlocksBuilder.AddDefaultBlocks"/> and <see cref="BlazorBlocksBuilder.AddDefaultGroups"/> to keep
    /// the built-in ones. When omitted, all built-in blocks and groups are added.
    /// </param>
    /// <returns>The builder, for adding more to the same configuration.</returns>
    public static BlazorBlocksBuilder AddBlazorBlocks(this IServiceCollection services, string name, Action<BlazorBlocksBuilder>? configure = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Add(services, name, configure);
    }

    private static BlazorBlocksBuilder Add(IServiceCollection services, string? name, Action<BlazorBlocksBuilder>? configure)
    {
        ArgumentNullException.ThrowIfNull(services);

        var builder = GetRegistry(services).GetOrAdd(services, name);
        if (configure is null)
        {
            builder.AddDefaultGroups().AddDefaultBlocks();
        }
        else
        {
            configure(builder);
        }

        return builder;
    }

    private static EditorConfigurationRegistry GetRegistry(IServiceCollection services)
    {
        var registry = services
            .Select(d => d.IsKeyedService ? null : d.ImplementationInstance)
            .OfType<EditorConfigurationRegistry>()
            .FirstOrDefault();
        if (registry is not null)
        {
            return registry;
        }

        registry = new EditorConfigurationRegistry();
        services.AddSingleton(registry);
        services.AddSingleton(_ => new EditorConfigurations(registry.Builders));
        services.AddScoped<DragService>();

        services.AddScoped(sp => CreateService(sp, null));
        // One registration for every key, so an unknown name reaches our own error instead of a generic one.
        services.AddKeyedScoped(KeyedService.AnyKey, (sp, key) => CreateService(sp, key?.ToString()));
        return registry;
    }

    private static BlazorBlocksService CreateService(IServiceProvider services, string? name) =>
        new(services.GetRequiredService<EditorConfigurations>().Get(name), services);
}
