namespace BlazorBlocks.Sample.Server;

/// <summary>
/// Keeps one page as JSON in a file. It returns text and not a <see cref="BlazorBlocksModel"/>, because the editor changes
/// the model directly and a shared one would be edited by everybody at once.
/// </summary>
public sealed class PageStore(IWebHostEnvironment environment)
{
    private readonly string _startPath = Path.Combine(environment.ContentRootPath, "start-page.json");
    private readonly string _path = Path.Combine(
        Directory.CreateDirectory(Path.Combine(environment.ContentRootPath, "App_Data")).FullName, "page.json");

    // Two people can save at the same time. The last one wins.
    private readonly SemaphoreSlim _lock = new(1);

    public async Task<string> Load(CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            return await File.ReadAllTextAsync(File.Exists(_path) ? _path : _startPath, ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task Save(string json, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            // Through another file, so that a save that is interrupted doesn't leave half a page.
            await File.WriteAllTextAsync(_path + ".new", json, ct);
            File.Move(_path + ".new", _path, overwrite: true);
        }
        finally
        {
            _lock.Release();
        }
    }
}
