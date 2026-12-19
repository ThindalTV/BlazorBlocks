using Microsoft.JSInterop;

namespace BlazorBlocks.Sample.WASM;

/// <summary>
/// The page that the demo's pages share, and its saved copy. The copy goes in the browser's localStorage and
/// nowhere else.
/// </summary>
public sealed class DemoPage(BlazorBlocksService blocks, IJSRuntime js)
{
    private const string StorageKey = "blazorblocks-demo-page";

    public BlazorBlocksModel Model { get; private set; } = blocks.Load(StarterPage.Json);

    public string Json => blocks.GetJson(Model);

    public void StartOver() => Model = blocks.Load(StarterPage.Json);

    /// <exception cref="BlazorBlocksFormatException">The JSON is not a saved page.</exception>
    public void Replace(string json) => Model = blocks.Load(json);

    public BlazorBlocksModel Parse(string json) => blocks.Load(json);

    public ValueTask<string?> GetSaved(CancellationToken ct) =>
        js.InvokeAsync<string?>("localStorage.getItem", ct, StorageKey);

    public ValueTask Save(CancellationToken ct) =>
        js.InvokeVoidAsync("localStorage.setItem", ct, StorageKey, Json);

    public ValueTask DeleteSaved(CancellationToken ct) =>
        js.InvokeVoidAsync("localStorage.removeItem", ct, StorageKey);

    public ValueTask Copy(string text, CancellationToken ct) =>
        js.InvokeVoidAsync("navigator.clipboard.writeText", ct, text);
}
