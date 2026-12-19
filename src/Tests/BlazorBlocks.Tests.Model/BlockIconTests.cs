using System.Xml.Linq;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Tests.Model;

/// <summary>Covers the block icons and descriptions in the "Add new block" dialog (issues #59 and #60).</summary>
public sealed class BlockIconTests : TestContext
{
    private const string CoreIconPrefix = "_content/BlazorBlocks/icons/";

    public BlockIconTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private static string CoreIconDirectory()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "BlazorBlocks", "wwwroot", "icons");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("The icons folder of the BlazorBlocks project was not found.");
    }

    private IRenderedComponent<BlazorBlocksEditor> OpenDialog(Action<BlazorBlocksBuilder>? configure = null)
    {
        if (configure is null)
        {
            Services.AddBlazorBlocks();
        }
        else
        {
            Services.AddBlazorBlocks("Custom", configure);
        }

        var editor = RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, TestPages.With()).Add(c => c.Name, configure is null ? null : "Custom"));
        editor.Find(".bb-editor__add-row-button--block").Click();
        return editor;
    }

    [Fact]
    public void EveryDefaultBlockHasAnIconInTheCorePackage()
    {
        var tiles = OpenDialog().FindAll(".bb-editor button.bb-dialog-tile");

        Assert.Equal(5, tiles.Count);
        foreach (var tile in tiles)
        {
            var src = tile.QuerySelector("img")?.GetAttribute("src");
            Assert.NotNull(src);
            Assert.StartsWith(CoreIconPrefix, src);
            Assert.True(File.Exists(Path.Combine(CoreIconDirectory(), src[CoreIconPrefix.Length..])), src);
        }
    }

    [Fact]
    public void NoIconUrlIsAbsolute()
    {
        foreach (var src in OpenDialog().FindAll(".bb-editor button.bb-dialog-tile img").Select(i => i.GetAttribute("src")))
        {
            Assert.False(Uri.TryCreate(src, UriKind.Absolute, out _), src);
            Assert.DoesNotContain("//", src);
            Assert.DoesNotContain(":", src);
        }
    }

    [Fact]
    public void EveryCoreIconFileIsWellFormedSvg()
    {
        var files = Directory.GetFiles(CoreIconDirectory(), "*.svg");
        Assert.NotEmpty(files);
        foreach (var file in files)
        {
            AssertSafeSvg(file);
        }
    }

    // The same rules are checked for the Markdown and rich text packages in their own test projects.
    private static void AssertSafeSvg(string file)
    {
        var svg = XDocument.Load(file).Root!;
        Assert.Equal("svg", svg.Name.LocalName);
        Assert.Equal("0 0 24 24", (string?)svg.Attribute("viewBox"));
        foreach (var element in svg.DescendantsAndSelf())
        {
            Assert.NotEqual("script", element.Name.LocalName);
            Assert.NotEqual("image", element.Name.LocalName);
            Assert.NotEqual("foreignObject", element.Name.LocalName);
            foreach (var attribute in element.Attributes())
            {
                Assert.False(attribute.Name.LocalName.StartsWith("on", StringComparison.OrdinalIgnoreCase), attribute.Name.LocalName);
                Assert.DoesNotContain("http", attribute.Value.Replace("http://www.w3.org/2000/svg", ""));
                Assert.DoesNotContain("javascript:", attribute.Value, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    [Fact]
    public void TheDialogShowsTheDescriptionAndNamesTheButtonAfterTheBlock()
    {
        var editor = OpenDialog();

        var raw = editor.FindAll(".bb-editor button.bb-dialog-tile").Skip(4).First();
        var nameId = raw.GetAttribute("aria-labelledby")!;
        var descriptionId = raw.GetAttribute("aria-describedby")!;

        Assert.Equal("Raw Text", raw.QuerySelector($"[id='{nameId}']")!.TextContent);
        var description = raw.QuerySelector($"[id='{descriptionId}']")!.TextContent;
        Assert.Contains("Text or HTML", description);
        Assert.Contains("exactly as written", description);
    }

    [Fact]
    public void TileIdsAreUniqueAcrossColumns()
    {
        Services.AddBlazorBlocks();
        var editor = RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, TestPages.With()));
        // Two groups: every column has a dialog of its own, and the IDs must not repeat.
        editor.Find(".bb-editor__add-row-button--group").Click();
        editor.FindAll("dialog:not(.bb-editor dialog) button.bb-dialog-tile").First(b => b.TextContent.Contains("2 columns")).Click();

        var ids = editor.FindAll(".bb-dialog-tile--block [id]").Select(e => e.Id).ToList();

        Assert.True(ids.Count >= 20, ids.Count.ToString());
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void BlocksWithoutIconOrDescriptionStillRenderAsATile()
    {
        var editor = OpenDialog(b => b.AddBlock<ConfigurationTests.NoteModel, ConfigurationTests.NoteEditor, ConfigurationTests.NoteRenderer>("test.note", "Note"));

        var tile = editor.FindAll(".bb-editor button.bb-dialog-tile").Single();

        Assert.Null(tile.QuerySelector("img"));
        Assert.Null(tile.QuerySelector(".bb-dialog-tile__description"));
        Assert.Null(tile.GetAttribute("aria-describedby"));
        Assert.Equal("Note", tile.QuerySelector($"[id='{tile.GetAttribute("aria-labelledby")}']")!.TextContent);
    }
}
