namespace BlazorBlocks.Customization;

/// <summary>
/// Base class for the data of a block. Public properties are saved with the page; mark others with <c>[JsonIgnore]</c>.
/// </summary>
public abstract class BaseBlockModel
{
    /// <summary>Called after the user has changed the block in the editor, for example to update derived values.</summary>
    /// <param name="ct">Cancelled when the block's editor is removed from the page.</param>
    public virtual Task OnValuesChanged(CancellationToken ct) => Task.CompletedTask;
}
