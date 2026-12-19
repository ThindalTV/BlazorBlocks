using AngleSharp.Html.Parser;
using BlazorBlocks.Blocks.SvgBlock;

namespace BlazorBlocks.Tests.Model;

/// <summary>
/// The sanitizer reads the markup as XML, but a browser reads the result as HTML, and the two disagree on where comments,
/// CDATA sections and processing instructions end. These tests read the result the way a browser does.
/// </summary>
public class SvgSanitizerBrowserTests
{
    private const string Svg = "<svg xmlns=\"http://www.w3.org/2000/svg\">";

    [Theory]
    [InlineData("<!--><img src=\"x\" onerror=\"alert(1)\">-->")]
    [InlineData("<g><!--><img src=\"x\" onerror=\"alert(1)\">--></g>")]
    [InlineData("<title><![CDATA[><img src=\"x\" onerror=\"alert(1)\">]]></title>")]
    [InlineData("<desc><![CDATA[><script>alert(1)</script>]]></desc>")]
    [InlineData("<?x ><img src=\"x\" onerror=\"alert(1)\">?>")]
    [InlineData("<form action=\"java&#9;script:alert(1)\"><button>Click</button></form>")]
    [InlineData("<button formaction=\"java&#10;script:alert(1)\">Click</button>")]
    [InlineData("<base href=\"https://evil.test/\"/>")]
    [InlineData("<meta http-equiv=\"refresh\" content=\"0;url=https://evil.test/\"/>")]
    [InlineData("<link rel=\"stylesheet\" href=\"https://evil.test/x.css\"/>")]
    [InlineData("<a href=\"java&#9;script:alert(1)\"><text>Click</text></a>")]
    [InlineData("<rect style=\"fill:u\\72l(https://evil.test/x)\"/>")]
    public void HostileMarkup_IsHarmlessInABrowser(string content)
    {
        var html = SvgSanitizer.Sanitize($"{Svg}{content}<circle r=\"4\"/></svg>");

        Assert.NotNull(html);
        var body = new HtmlParser().ParseDocument($"<body>{html}</body>");
        Assert.NotNull(body.QuerySelector("svg circle"));
        Assert.Empty(body.QuerySelectorAll("img, script, form, button, base, body meta, body link"));
        foreach (var attribute in body.QuerySelectorAll("*").SelectMany(e => e.Attributes))
        {
            Assert.False(attribute.Name.StartsWith("on", StringComparison.OrdinalIgnoreCase), attribute.Name);
            Assert.DoesNotContain("script:", attribute.Value);
            Assert.DoesNotContain("evil.test", attribute.Value);
        }
    }
}
