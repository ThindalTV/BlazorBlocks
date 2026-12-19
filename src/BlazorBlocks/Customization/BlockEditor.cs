using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Customization;

/// <summary>Base class for the component that edits a block. Call <see cref="OnValuesChanged"/> after every change to the model.</summary>
/// <typeparam name="T">The block model to edit.</typeparam>
public abstract class BlockEditor<T> : ComponentBase, IDisposable where T : BaseBlockModel
{
    private readonly string _idPrefix = $"bb-f{BlockEditorIds.Next()}";

    private readonly CancellationTokenSource _disposal = new();

    /// <summary>Creates the editor.</summary>
    protected BlockEditor() => DisposalToken = _disposal.Token;

    /// <summary>Cancelled when the editor is removed from the page. Pass it to everything an event handler awaits.</summary>
    protected CancellationToken DisposalToken { get; }

    /// <summary>The page editor that the block is in.</summary>
    [CascadingParameter]
    protected BlazorBlocksEditor Editor { get; set; } = null!;

    /// <summary>The block being edited.</summary>
    [Parameter, EditorRequired]
    public required T Model { get; set; }

    /// <summary>
    /// An element ID that is unique to this editor instance, for example for connecting a <c>label for</c> to its input.
    /// Two editors of the same kind on one page get different IDs.
    /// </summary>
    /// <param name="name">A name for the field, unique within this editor.</param>
    protected string FieldId(string name) => $"{_idPrefix}-{name}";

    /// <summary>Lets the model update derived values, and then tells the page editor that the block has changed. Made for <c>@bind:after</c>.</summary>
    protected async Task OnValuesChanged()
    {
        await Model.OnValuesChanged(DisposalToken);

        await Editor.OnModelUpdated.InvokeAsync();
    }

    /// <summary>
    /// Cancels <see cref="DisposalToken"/>. Call it when you override it, and also from <c>DisposeAsync</c> if you add
    /// <see cref="IAsyncDisposable"/>, because Blazor then only calls that one.
    /// </summary>
    public virtual void Dispose()
    {
        _disposal.Cancel();
        _disposal.Dispose();
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Numbers the block editors. A static field in <see cref="BlockEditor{T}"/> itself would exist once per block type,
/// so editors of different blocks would get the same number.
/// </summary>
internal static class BlockEditorIds
{
    private static int _last;

    public static int Next() => Interlocked.Increment(ref _last);
}
