using BlazorBlocks.Models;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Blocks.Markdown.Tests;

public sealed class MarkdownBlockTests : IDisposable
{
    private static readonly BlazorBlocksService Blocks = new ServiceCollection()
        .AddBlazorBlocks().AddMarkdownBlock().Services
        .BuildServiceProvider()
        .GetRequiredService<BlazorBlocksService>();

    private readonly CancellationTokenSource _cts = new();

    public void Dispose() => _cts.Dispose();

    [Fact]
    public void OnlyTheIntendedTypesArePublic() =>
        Assert.Equal(
            ["MarkdownBlockBuilderExtensions", "MarkdownBlockEditor", "MarkdownBlockModel", "MarkdownBlockRenderer"],
            typeof(MarkdownBlockModel).Assembly.GetExportedTypes().Where(t => t.Name != "_Imports").Select(t => t.Name).Order(StringComparer.Ordinal));

    private Task<string> Render(string markdown) => Blocks.GetHtml(new MarkdownBlockModel { Markdown = markdown }, _cts.Token);

    [Fact]
    public async Task RendersHeadingAndEmphasis() =>
        Assert.Equal("""<div class="bb-markdown"><h1>Title</h1>""" + "\n" + """<p>some <strong>bold</strong> and <em>italic</em></p></div>""",
            (await Render("# Title\n\nsome **bold** and *italic*")).Replace("\r\n", "\n"));

    [Fact]
    public async Task Empty_RendersEmptyContainer() =>
        Assert.Equal("""<div class="bb-markdown"></div>""", await Render(""));

    [Fact]
    public async Task RendersAdvancedExtensions_Tables()
    {
        var html = await Render("| a | b |\n|---|---|\n| 1 | 2 |");
        Assert.Contains("<table>", html);
        Assert.Contains("<td>1</td>", html);
    }

    [Fact]
    public async Task RawHtml_IsNotPassedThrough()
    {
        var html = await Render("hi <script>alert(1)</script> <img src=x onerror=alert(1)>");
        Assert.DoesNotContain("<script>", html);
        Assert.DoesNotContain("<img", html);
    }

    [Theory]
    [InlineData("[x](javascript:alert(1))")]
    [InlineData("[x](JaVaScRiPt:alert(1))")]
    [InlineData("[x](data:text/html;base64,AAAA)")]
    public async Task ScriptLinks_AreNeutralized(string markdown)
    {
        var html = await Render(markdown);
        Assert.DoesNotContain("javascript", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("data:", html);
        Assert.Contains("""href="#" """.TrimEnd(), html);
    }

    [Fact]
    public async Task NormalLinks_AreKept() =>
        Assert.Contains("""<a href="https://example.com">x</a>""", await Render("[x](https://example.com)"));

    [Fact]
    public void Model_SurvivesJsonRoundTrip()
    {
        var group = new EditorGroupModel
        {
            LayoutId = "bb.one-column",
            Columns = [new() { Blocks = [new() { Block = new MarkdownBlockModel { Markdown = "# Hi" } }] }]
        };

        var loaded = Blocks.Load(Blocks.GetJson(new BlazorBlocksModel { Groups = [group] }));

        var block = Assert.IsType<MarkdownBlockModel>(loaded.Groups[0].Columns[0].Blocks[0].Block);
        Assert.Equal("# Hi", block.Markdown);
    }

    [Fact]
    public async Task CanBeAddedToANamedConfigurationOnly()
    {
        var services = new ServiceCollection();
        services.AddBlazorBlocks();
        services.AddBlazorBlocks("Articles", editor => editor.AddMarkdownBlock().AddMarkdownBlock());
        var provider = services.BuildServiceProvider();
        var block = new MarkdownBlockModel { Markdown = "x" };

        Assert.Contains("<p>x</p>", await provider.GetRequiredKeyedService<BlazorBlocksService>("Articles").GetHtml(block, _cts.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            provider.GetRequiredService<BlazorBlocksService>().GetHtml(block, _cts.Token));
    }
}
