using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorBlocks.Internals.Support;

internal static class FocusExtensions
{
    /// <summary>Focuses an element, and does nothing if it or the browser connection is gone by then.</summary>
    public static async Task TryFocus(this ElementReference element, CancellationToken ct)
    {
        if (ct.IsCancellationRequested)
        {
            return;
        }

        try
        {
            await element.FocusAsync();
        }
        catch (Exception e) when (e is JSException or JSDisconnectedException or OperationCanceledException)
        {
        }
    }
}
