using System.ComponentModel;
using BlazorBlocks.Internals.Configuration;

namespace BlazorBlocks.Internals.Components.Dialogs;

/// <remarks>Public only because the editor's Razor components are.</remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public record NewGroupDialogResult(GroupRegistration GroupType, int InsertIndex);