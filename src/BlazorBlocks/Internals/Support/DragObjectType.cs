using System.ComponentModel;

namespace BlazorBlocks.Internals.Support;
/// <summary>What is being dragged in the editor.</summary>
/// <remarks>Public only because the editor's Razor components are.</remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public enum DragObjectType
{
    /// <summary>A group.</summary>
    Group,

    /// <summary>A block.</summary>
    Block
}