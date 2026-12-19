using System.ComponentModel;
using BlazorBlocks.Models;

namespace BlazorBlocks.Internals;

/// <remarks>Public only because the editor's Razor components are.</remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public record ObjectDroppedResult(int Index, BaseModel? ParentColumn, BaseModel? Model);