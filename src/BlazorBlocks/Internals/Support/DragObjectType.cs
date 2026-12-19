using System.ComponentModel;

namespace BlazorBlocks.Internals.Support;
/// <remarks>Public only because the editor's Razor components are.</remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public enum DragObjectType
{
    Group,
    Block
}