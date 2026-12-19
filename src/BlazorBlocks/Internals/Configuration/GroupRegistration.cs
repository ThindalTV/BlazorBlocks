namespace BlazorBlocks.Internals.Configuration;

/// <summary>A group layout an editor configuration offers.</summary>
public sealed record GroupRegistration(string Name, string CssClass, IReadOnlyList<ColumnRegistration> Columns);
