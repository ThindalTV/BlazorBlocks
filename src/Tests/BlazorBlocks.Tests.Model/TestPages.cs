using BlazorBlocks.Customization;
using BlazorBlocks.Models;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Tests.Model;

internal static class TestPages
{
    /// <summary>A service for the default configuration with all built-in blocks, shared by every test.</summary>
    public static BlazorBlocksService Default { get; } = Create(services => services.AddBlazorBlocks());

    /// <summary>Builds a container and gets the service for one of its configurations, or for the default.</summary>
    public static BlazorBlocksService Create(Action<IServiceCollection> register, string? name = null)
    {
        var services = new ServiceCollection();
        register(services);
        var provider = services.BuildServiceProvider();
        return name is null
            ? provider.GetRequiredService<BlazorBlocksService>()
            : provider.GetRequiredKeyedService<BlazorBlocksService>(name);
    }

    /// <summary>A page with one group and one column holding the blocks.</summary>
    public static BlazorBlocksModel With(params BaseBlockModel[] blocks) => new()
    {
        Groups =
        [
            new EditorGroupModel
            {
                LayoutId = "bb.one-column",
                Columns = [new EditorColumnModel { Blocks = [.. blocks.Select(b => new EditorBlockModel { Block = b })] }],
            },
        ],
    };

    /// <summary>The blocks of a page, in order.</summary>
    public static IReadOnlyList<BaseBlockModel> BlocksOf(BlazorBlocksModel page) =>
        [.. page.Groups.SelectMany(g => g.Columns).SelectMany(c => c.Blocks).Select(b => b.Block)];
}
