using BlazorBlocks.Blocks;

namespace BlazorBlocks.Tests.Model;

public class SafeLinkTests
{
    [Theory]
    [InlineData("https://example.com/a?b=c:d#e")]
    [InlineData("HTTP://example.com")]
    [InlineData("mailto:someone@example.com")]
    [InlineData("tel:+46123")]
    [InlineData("/about")]
    [InlineData("about/us")]
    [InlineData("#section:1")]
    [InlineData("?time=10:30")]
    [InlineData("//example.com")]
    public void AllowedLinks_AreKept(string url) => Assert.Equal(url, SafeLink.Clean(url));

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData(" JaVaScRiPt:alert(1)")]
    [InlineData("java\nscript:alert(1)")]
    [InlineData("\u0001javascript:alert(1)")]
    [InlineData("javascript\t:alert(1)")]
    [InlineData("javascript :alert(1)")]
    [InlineData("\u00A0javascript:alert(1)")]
    [InlineData("data:text/html,<script>alert(1)</script>")]
    [InlineData("vbscript:x")]
    [InlineData("file:///c:/x")]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void OtherLinks_AreRejected(string? url) => Assert.Null(SafeLink.Clean(url));
}
