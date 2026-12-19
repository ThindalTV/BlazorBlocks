using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BlazorBlocks.Blocks.Wysiwyg.Tests;

public sealed class WysiwygBlockTests : IDisposable
{
    private static readonly BlazorBlocksService Blocks = new ServiceCollection()
        .AddBlazorBlocks().AddWysiwygBlock().Services
        .BuildServiceProvider()
        .GetRequiredService<BlazorBlocksService>();

    private readonly CancellationTokenSource _cts = new();

    public void Dispose() => _cts.Dispose();

    [Fact]
    public void OnlyTheIntendedTypesArePublic() =>
        Assert.Equal(
            ["WysiwygBlockBuilderExtensions", "WysiwygBlockEditor", "WysiwygBlockModel", "WysiwygBlockOptions", "WysiwygBlockRenderer"],
            typeof(WysiwygBlockModel).Assembly.GetExportedTypes().Where(t => t.Name != "_Imports").Select(t => t.Name).Order(StringComparer.Ordinal));

    private Task<string> Render(string content) => Blocks.GetHtml(new WysiwygBlockModel { Content = content }, _cts.Token);

    [Fact]
    public async Task RendersFormattedContent() =>
        Assert.Equal("""<div class="bb-wysiwyg"><p>Hello <strong>world</strong></p></div>""", await Render("<p>Hello <strong>world</strong></p>"));

    [Fact]
    public async Task Empty_RendersEmptyContainer() =>
        Assert.Equal("""<div class="bb-wysiwyg"></div>""", await Render(""));

    [Fact]
    public async Task KeepsInlineStyles()
    {
        var html = await Render("""<p style="text-align: center; color: red;">x</p>""");
        Assert.Contains("text-align", html);
    }

    [Fact]
    public async Task RemovesScriptsAndEventHandlers()
    {
        var html = await Render("""<p onclick="alert(1)">x</p><script>alert(2)</script><img src="a.png" onerror="alert(3)">""");
        Assert.DoesNotContain("script", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onclick", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onerror", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("<img", html);
    }

    [Fact]
    public async Task RemovesScriptLinks()
    {
        var html = await Render("""<a href="javascript:alert(1)">x</a>""");
        Assert.DoesNotContain("javascript:", html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void SurvivesARoundTrip_StoringTheContentOnly()
    {
        const string json = """{"version":1,"groups":[{"layout":"a","columns":[{"width":12,"blocks":[{"type":"bb.rich-text","data":{"content":"\u003Cp\u003Ea\u003C/p\u003E"}}]}]}]}""";

        var page = Blocks.Load(json);

        Assert.Equal("<p>a</p>", Assert.IsType<WysiwygBlockModel>(page.Groups[0].Columns[0].Blocks[0].Block).Content);
        Assert.Equal(json, Blocks.GetJson(page));
    }

    [Fact]
    public async Task NamedConfigurations_HaveTheirOwnOptions()
    {
        var services = new ServiceCollection();
        services.AddBlazorBlocks().AddWysiwygBlock(o => o.Height = 100);
        services.AddBlazorBlocks("Articles", editor => editor.AddWysiwygBlock(o => o.Height = 200));
        var provider = services.BuildServiceProvider();

        var options = provider.GetRequiredService<IOptionsMonitor<WysiwygBlockOptions>>();
        Assert.Equal(100, options.Get(null).Height);
        Assert.Equal(200, options.Get("Articles").Height);
        Assert.Contains("<p>x</p>", await provider.GetRequiredKeyedService<BlazorBlocksService>("Articles")
            .GetHtml(new WysiwygBlockModel { Content = "<p>x</p>" }, _cts.Token));
    }
}
