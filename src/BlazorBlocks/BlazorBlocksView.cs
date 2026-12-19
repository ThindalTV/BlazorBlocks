using BlazorBlocks.Blocks.UnknownBlock;
using BlazorBlocks.Internals.Configuration;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace BlazorBlocks;

/// <summary>
/// Shows a saved page: its groups, columns and blocks, each block through its registered renderer.
/// It needs no JavaScript and no editor styles, so it works with static server rendering,
/// interactive server and WebAssembly, and components inside blocks can be interactive.
/// It adds no wrapper element: the output is the same as <see cref="BlazorBlocksService.GetHtml(BlazorBlocksModel, CancellationToken)"/>.
/// </summary>
public sealed class BlazorBlocksView : ComponentBase
{
    [Inject]
    private EditorConfigurations Configurations { get; set; } = null!;

    /// <summary>The page to show.</summary>
    [Parameter, EditorRequired]
    public required BlazorBlocksModel Model { get; set; }

    /// <summary>
    /// The name of the configuration, as given to <c>AddBlazorBlocks("name")</c>. Leave it out for the default.
    /// </summary>
    [Parameter]
    public string? Name { get; set; }

    private EditorConfiguration _configuration = null!;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        ArgumentNullException.ThrowIfNull(Model);
        _configuration = Configurations.Get(Name);
    }

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        foreach (var group in Model.Groups)
        {
            builder.OpenElement(0, "div");
            builder.SetKey(group.Id);
            builder.AddAttribute(1, "class", _configuration.GetGroupClass(group));
            for (var i = 0; i < group.Columns.Count; i++)
            {
                var column = group.Columns[i];
                builder.OpenElement(2, "div");
                builder.SetKey(column.Id);
                builder.AddAttribute(3, "class", _configuration.GetColumnClass(group, i));
                foreach (var item in column.Blocks)
                {
                    // Unknown blocks are saved but have nothing to show.
                    if (item.Block is UnknownBlockModel)
                    {
                        continue;
                    }

                    builder.OpenComponent(4, _configuration.GetBlock(item.Block).RendererType);
                    builder.SetKey(item.Id);
                    builder.AddComponentParameter(5, "Model", item.Block);
                    builder.CloseComponent();
                }

                builder.CloseElement();
            }

            builder.CloseElement();
        }
    }
}
