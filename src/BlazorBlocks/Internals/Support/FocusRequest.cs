using BlazorBlocks.Internals.Models;

namespace BlazorBlocks.Internals.Support;

/// <summary>The controls that can get the keyboard focus back after the document has changed.</summary>
internal enum EditorControl
{
    MoveUp,
    MoveDown,
    MoveToColumn,
    Add
}

/// <summary>
/// Asks for the focus to be put on a control once it has been rendered. Needed because moving or deleting an item
/// takes its elements out of the page, and the browser then drops the focus.
/// </summary>
/// <param name="Owner">The moved item, or for <see cref="EditorControl.Add"/> the column (null for the list of groups).</param>
/// <param name="Control">The control to focus.</param>
/// <param name="Index">The position of the "add" control. Not used for other controls.</param>
internal readonly record struct FocusRequest(BaseModel? Owner, EditorControl Control, int Index = 0);
