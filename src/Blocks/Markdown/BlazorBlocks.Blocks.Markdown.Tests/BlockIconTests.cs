using System.Reflection;
using System.Xml.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorBlocks.Blocks.Markdown.Tests;

public sealed class BlockIconTests
{
    private const string PackageName = "BlazorBlocks.Blocks.Markdown";

    private static string IconDirectory()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, PackageName, "wwwroot", "icons");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("The icons folder of the package was not found.");
    }

    // The registrations are internal to BlazorBlocks, so they are read with reflection.
    private static string?[] IconUrls()
    {
        BlazorBlocksBuilder? captured = null;
        new ServiceCollection().AddBlazorBlocks("Icons", b => captured = b.AddMarkdownBlock());
        var blocks = (System.Collections.IEnumerable)typeof(BlazorBlocksBuilder)
            .GetProperty("Blocks", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(captured)!;
        return [.. blocks.Cast<object>().Select(r => (string?)r.GetType().GetProperty("IconUrl")!.GetValue(r))];
    }

    [Fact]
    public void TheIconIsRelativeToThePackageAndExists()
    {
        var url = Assert.Single(IconUrls());

        Assert.Equal($"_content/{PackageName}/icons/markdown.svg", url);
        Assert.False(Uri.TryCreate(url, UriKind.Absolute, out _));
        Assert.True(File.Exists(Path.Combine(IconDirectory(), "markdown.svg")));
    }

    [Fact]
    public void TheIconIsWellFormedSvgWithoutScriptsOrExternalReferences()
    {
        foreach (var file in Directory.GetFiles(IconDirectory(), "*.svg"))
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
                    Assert.False(attribute.Name.LocalName.StartsWith("on", StringComparison.OrdinalIgnoreCase));
                    Assert.DoesNotContain("http", attribute.Value.Replace("http://www.w3.org/2000/svg", ""));
                    Assert.DoesNotContain("javascript:", attribute.Value, StringComparison.OrdinalIgnoreCase);
                }
            }
        }
    }
}
