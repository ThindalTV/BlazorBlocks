namespace BlazorBlocks.Models;

/// <summary>A group on a page: a layout and its columns.</summary>
public sealed class EditorGroupModel : BaseModel
{
    /// <summary>
    /// The ID of the layout, as registered with <see cref="BlazorBlocksBuilder.AddGroup(string, string, IReadOnlyList{int})"/>.
    /// </summary>
    /// <exception cref="ArgumentException">The value is blank.</exception>
    public required string LayoutId
    {
        get;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = value;
        }
    }

    /// <summary>The columns, in order.</summary>
    public List<EditorColumnModel> Columns { get; set; } = [];
}
