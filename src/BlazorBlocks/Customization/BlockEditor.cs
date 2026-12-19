using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Customization;

/// <summary>Base class for the component that edits a block. Call <see cref="OnValuesChanged"/> after every change to the model.</summary>
/// <typeparam name="T">The block model to edit.</typeparam>
public abstract class BlockEditor<T> : ComponentBase, IDisposable where T : BaseBlockModel
{
    private readonly CancellationTokenSource _disposed = new();

    protected BlockEditor() => DisposalToken = _disposed.Token;

    /// <summary>Cancelled when the editor is removed from the page. Pass it to everything an event handler awaits.</summary>
    protected CancellationToken DisposalToken { get; }

    /// <summary>The page editor that the block is in.</summary>
    [CascadingParameter]
    protected BlazorBlocksEditor Editor { get; set; } = null!;

    /// <summary>The block being edited.</summary>
    [Parameter, EditorRequired]
    public required T Model { get; set; }

    /// <summary>Tells the page editor, and then the model, that the block has changed. Made for <c>@bind:after</c>.</summary>
    protected async Task OnValuesChanged()
    {
        await Editor.OnModelUpdated.InvokeAsync();

        await Model.OnValuesChanged(DisposalToken);
    }

    /// <summary>
    /// Cancels <see cref="DisposalToken"/>. Call it when you override it, and also from <c>DisposeAsync</c> if you add
    /// <see cref="IAsyncDisposable"/>, because Blazor then only calls that one.
    /// </summary>
    public virtual void Dispose()
    {
        _disposed.Cancel();
        _disposed.Dispose();
        GC.SuppressFinalize(this);
    }
}
