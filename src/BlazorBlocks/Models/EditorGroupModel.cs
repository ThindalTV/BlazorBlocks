namespace BlazorBlocks.Models;

/// <summary>A group on a page: a layout and its columns.</summary>
public sealed class EditorGroupModel : BaseModel
{
    /// <summary>The columns, in order.</summary>
    public List<EditorColumnModel> Columns { get; set; } = [];

    public string GroupTypeName { get; set; } = "Unset";

    public string CssClass { get; set; } = "bb-layout-grid";
}
