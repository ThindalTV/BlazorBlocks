using System.ComponentModel;

namespace BlazorBlocks.Internals.Configuration;

/// <summary>A group layout an editor configuration offers.</summary>
/// <remarks>Public only because the editor's Razor components are.</remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed record GroupRegistration(string LayoutId, string Name, string CssClass, IReadOnlyList<GroupColumn> Columns);
