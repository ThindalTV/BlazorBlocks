using System.Text;
using System.Text.Json;
using BlazorBlocks.Blocks.UnknownBlock;
using BlazorBlocks.Customization;
using BlazorBlocks.Internals;
using BlazorBlocks.Internals.Configuration;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorBlocks;

/// <summary>
/// Loads, saves and renders pages with the blocks and groups of one editor configuration.
/// Inject it without a key for the default configuration, or with <c>[Inject(Key = "name")]</c>
/// (<c>[FromKeyedServices("name")]</c> in constructors) for a named one.
/// </summary>
public sealed class BlazorBlocksService
{
    private readonly EditorConfiguration _configuration;
    private readonly IServiceProvider _services;
    private readonly JsonSerializerOptions _jsonOptions;

    internal BlazorBlocksService(EditorConfiguration configuration, IServiceProvider services)
    {
        _configuration = configuration;
        _services = services;
        _jsonOptions = new JsonSerializerOptions { Converters = { new BlockJsonConverter(configuration.Blocks) } };
    }

    /// <summary>The name of the configuration, or null for the default.</summary>
    public string? Name => _configuration.Name;

    /// <summary>
    /// Creates a page from saved JSON. Blocks the configuration does not have become <see cref="UnknownBlockModel"/>
    /// placeholders, which are saved back unchanged and left out of the HTML.
    /// </summary>
    /// <param name="json">The saved JSON. Null or blank gives an empty page.</param>
    public BlazorBlocksModel Load(string? json) =>
        string.IsNullOrWhiteSpace(json)
            ? new BlazorBlocksModel()
            : JsonSerializer.Deserialize<BlazorBlocksModel>(json, _jsonOptions) ?? new BlazorBlocksModel();

    /// <summary>Gets the JSON to store for a page.</summary>
    public string GetJson(BlazorBlocksModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        return JsonSerializer.Serialize(model, _jsonOptions);
    }

    /// <summary>Gets the public HTML of a page.</summary>
    public async Task<string> GetHtml(BlazorBlocksModel model, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(model);

        await using var renderer = CreateRenderer();
        var html = new StringBuilder();
        foreach (var group in model.Groups)
        {
            html.Append($"<div class=\"{CssHelper.SanitizeCssClass(group.CssClass)}\">");
            foreach (var column in group.Columns)
            {
                html.Append($"<div class=\"{CssHelper.SanitizeCssClass(column.ColumnClass)}\">");
                foreach (var block in column.Blocks)
                {
                    html.Append(await RenderBlock(renderer, block.Block, ct));
                }

                html.Append("</div>");
            }

            html.Append("</div>");
        }

        return html.ToString();
    }

    /// <summary>Gets the public HTML of a single block, without the group and column around it.</summary>
    public async Task<string> GetHtml(BaseBlockModel block, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(block);

        await using var renderer = CreateRenderer();
        return await RenderBlock(renderer, block, ct);
    }

    // A renderer keeps every component it has rendered until it is disposed, so each call gets its own.
    private HtmlRenderer CreateRenderer() =>
        new(_services, _services.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance);

    private Task<string> RenderBlock(HtmlRenderer renderer, BaseBlockModel block, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (block is UnknownBlockModel)
        {
            return Task.FromResult(string.Empty);
        }

        var rendererType = _configuration.GetBlock(block).RendererType;
        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?> { ["Model"] = block });
        return renderer.Dispatcher
            .InvokeAsync(async () => (await renderer.RenderComponentAsync(rendererType, parameters)).ToHtmlString())
            .WaitAsync(ct);
    }
}
