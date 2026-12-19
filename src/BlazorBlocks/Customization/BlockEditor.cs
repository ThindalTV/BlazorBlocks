using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Customization;

public class BlockEditor<T> : ComponentBase where T : BaseBlockModel
{
    private static int _nextInstance;

    private readonly string _idPrefix = $"bb-f{Interlocked.Increment(ref _nextInstance)}";

    [CascadingParameter]
    public required BlazorBlocksEditor Editor { get; set; }

    [Parameter, EditorRequired]
    public required T Model { get; set; }

    /// <summary>
    /// An element ID that is unique to this editor instance, for example for connecting a <c>label for</c> to its input.
    /// Two editors of the same kind on one page get different IDs.
    /// </summary>
    /// <param name="name">A name for the field, unique within this editor.</param>
    protected string FieldId(string name) => $"{_idPrefix}-{name}";

    protected async Task OnValuesChanged()
    {
        await Editor.OnModelUpdated.InvokeAsync();

        await Model.OnValuesChanged();
    }
}
