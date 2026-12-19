using System.Text.Json;
using BlazorBlocks.Models;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace BlazorBlocks.Blocks.Wysiwyg.Tests;

/// <summary>Starting and stopping TinyMCE through JavaScript.</summary>
public sealed class WysiwygBlockEditorTests : TestContext
{
    /// <summary>Stands in for the browser, the block's JavaScript module and the editor that it creates.</summary>
    private sealed class FakeBrowser : IJSRuntime, IJSObjectReference
    {
        public List<(string Name, object?[] Arguments)> Calls { get; } = [];
        public Dictionary<string, Exception> Failures { get; } = [];
        public TaskCompletionSource? ImportPending { get; init; }

        public async ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            Calls.Add((identifier, args ?? []));
            if (Failures.TryGetValue(identifier, out var failure))
            {
                throw failure;
            }

            if (identifier == "import" && ImportPending is not null)
            {
                await ImportPending.Task;
            }

            return typeof(TValue) == typeof(IJSObjectReference) ? (TValue)(object)this : default!;
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => InvokeAsync<TValue>(identifier, default, args);

        public ValueTask DisposeAsync()
        {
            Calls.Add(("released", []));
            return ValueTask.CompletedTask;
        }

        public int Count(string name) => Calls.Count(c => c.Name == name);
    }

    private IRenderedComponent<BlazorBlocksEditor> Render(FakeBrowser browser, string? name = null)
    {
        Services.AddBlazorBlocks().AddWysiwygBlock();
        Services.AddBlazorBlocks("Named").AddWysiwygBlock(o =>
        {
            o.ScriptUrl = "/tinymce.js";
            o.LicenseKey = "key";
            o.Height = 500;
        });
        Services.AddSingleton<IJSRuntime>(browser);
        return RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Name, name).Add(c => c.Model, new BlazorBlocksModel
        {
            Groups = [new EditorGroupModel { LayoutId = "a", Columns = [new EditorColumnModel { Width = 12, Blocks = [new EditorBlockModel { Block = new WysiwygBlockModel { Content = "<p>hi</p>" } }] }] }],
        }));
    }

    [Fact]
    public void Starts_WithTheContentAndTheOptionsOfItsConfiguration()
    {
        var browser = new FakeBrowser();

        Render(browser, "Named");

        var arguments = Assert.Single(browser.Calls, c => c.Name == "create").Arguments;
        Assert.Equal("<p>hi</p>", arguments[2]);
        Assert.Equal("""{"scriptUrl":"/tinymce.js","licenseKey":"key","height":500}""", JsonSerializer.Serialize(arguments[3]));
    }

    [Fact]
    public void LoadsItsModule_FromAFileInThePackage()
    {
        var browser = new FakeBrowser();

        Render(browser);

        var path = Assert.IsType<string>(Assert.Single(browser.Calls, c => c.Name == "import").Arguments[0]);
        var file = path.Replace("./_content/BlazorBlocks.Blocks.Wysiwyg/", "");
        Assert.True(File.Exists(Path.Combine(PackageFolder(), "wwwroot", file)), path);
    }

    private static string PackageFolder()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "BlazorBlocks.slnx")))
        {
            folder = folder.Parent!;
        }

        return Path.Combine(folder.FullName, "Blocks", "Wysiwyg", "BlazorBlocks.Blocks.Wysiwyg");
    }

    [Theory]
    [InlineData("import")]
    [InlineData("create")]
    public void AFailedStart_ShowsAMessage_AndKeepsTheContent(string call)
    {
        var browser = new FakeBrowser { Failures = { [call] = new JSException("Could not load TinyMCE") } };

        var editor = Render(browser);

        // Find() doesn't work here: bUnit 1 can't handle the AngleSharp version that the sanitizer needs.
        Assert.Contains("role=\"alert\">Could not load TinyMCE", editor.Markup);
        Assert.Equal("<p>hi</p>", ((WysiwygBlockModel)editor.Instance.Model.Groups[0].Columns[0].Blocks[0].Block).Content);
    }

    [Fact]
    public void Removing_StopsTheEditorAndReleasesEverything()
    {
        var browser = new FakeBrowser();
        Render(browser);

        DisposeComponents();

        Assert.Equal(1, browser.Count("dispose"));
        Assert.Equal(2, browser.Count("released")); // The editor and the module.
    }

    [Fact]
    public void RemovingWhileStarting_DoesNotCreateAnEditor()
    {
        var import = new TaskCompletionSource();
        var browser = new FakeBrowser { ImportPending = import };
        var editor = Render(browser);

        DisposeComponents();
        import.SetResult();

        editor.WaitForAssertion(() => Assert.Equal(1, browser.Count("released")));
        Assert.Equal(0, browser.Count("create"));
    }

    [Fact]
    public void Removing_AfterTheConnectionIsLost_DoesNotFail()
    {
        var browser = new FakeBrowser { Failures = { ["dispose"] = new JSDisconnectedException("gone") } };
        Render(browser);

        DisposeComponents();

        Assert.Equal(1, browser.Count("dispose"));
    }
}
