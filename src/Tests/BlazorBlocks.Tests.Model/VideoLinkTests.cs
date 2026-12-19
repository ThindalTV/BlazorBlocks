using BlazorBlocks.Blocks.VideoBlock;

namespace BlazorBlocks.Tests.Model;

/// <summary>Which links the video block accepts, and the embed address it builds from them (issue #68).</summary>
public class VideoLinkTests
{
    private const string Yt = "dQw4w9WgXcQ";
    private const string YtEmbed = "https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ";

    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://youtube.com/watch?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://m.youtube.com/watch?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://music.youtube.com/watch?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("http://www.youtube.com/watch?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("HTTPS://WWW.YOUTUBE.COM/watch?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://www.youtube.com/watch?feature=share&v=dQw4w9WgXcQ&list=PL1", YtEmbed)]
    [InlineData("https://www.youtube.com/watch/?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://youtu.be/dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://youtu.be/dQw4w9WgXcQ?si=abc", YtEmbed)]
    [InlineData("https://www.youtube.com/shorts/dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://www.youtube.com/live/dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://www.youtube.com/live/dQw4w9WgXcQ?feature=share", YtEmbed)]
    [InlineData("https://www.youtube.com/embed/dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://youtube-nocookie.com/embed/dQw4w9WgXcQ", YtEmbed)]
    [InlineData("  https://youtu.be/dQw4w9WgXcQ  ", YtEmbed)]
    [InlineData("youtu.be/dQw4w9WgXcQ", YtEmbed)]
    [InlineData("www.youtube.com/watch?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("//www.youtube.com/watch?v=dQw4w9WgXcQ", YtEmbed)]
    [InlineData("https://www.youtube.com/watch?v=a-_B1234567", "https://www.youtube-nocookie.com/embed/a-_B1234567")]
    public void YouTubeLinks_GiveAnEmbedAddress(string link, string expected) =>
        Assert.Equal(expected, VideoLink.ToEmbedUrl(link));

    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=90", 90)]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=90s", 90)]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=1m30s", 90)]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=1h2m3s", 3723)]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=2h", 7200)]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ&start=45", 45)]
    [InlineData("https://www.youtube.com/embed/dQw4w9WgXcQ?start=45", 45)]
    [InlineData("https://youtu.be/dQw4w9WgXcQ?t=12", 12)]
    [InlineData("https://www.youtube.com/shorts/dQw4w9WgXcQ?t=5", 5)]
    public void YouTubeStartTimes_AreKept(string link, int seconds) =>
        Assert.Equal($"{YtEmbed}?start={seconds}", VideoLink.ToEmbedUrl(link));

    [Theory]
    [InlineData("&t=0")]
    [InlineData("&t=abc")]
    [InlineData("&t=-5")]
    [InlineData("&t=1x")]
    [InlineData("&t=99999999999999")]
    [InlineData("&t=\"onload=alert(1)")]
    [InlineData("&t=10&autoplay=1")]
    [InlineData("&t=")]
    public void BadYouTubeStartTimes_AreLeftOut(string query)
    {
        var embed = VideoLink.ToEmbedUrl("https://www.youtube.com/watch?v=" + Yt + query);

        Assert.True(embed is YtEmbed or YtEmbed + "?start=10", embed);
        Assert.DoesNotContain("autoplay", embed);
    }

    [Theory]
    [InlineData("https://vimeo.com/76979871", "https://player.vimeo.com/video/76979871?dnt=1")]
    [InlineData("https://www.vimeo.com/76979871", "https://player.vimeo.com/video/76979871?dnt=1")]
    [InlineData("vimeo.com/76979871", "https://player.vimeo.com/video/76979871?dnt=1")]
    [InlineData("https://vimeo.com/76979871/", "https://player.vimeo.com/video/76979871?dnt=1")]
    [InlineData("https://vimeo.com/76979871?share=copy", "https://player.vimeo.com/video/76979871?dnt=1")]
    [InlineData("https://player.vimeo.com/video/76979871", "https://player.vimeo.com/video/76979871?dnt=1")]
    [InlineData("https://vimeo.com/76979871/abcdef1234", "https://player.vimeo.com/video/76979871?h=abcdef1234&dnt=1")]
    [InlineData("https://vimeo.com/76979871?h=abcdef1234", "https://player.vimeo.com/video/76979871?h=abcdef1234&dnt=1")]
    [InlineData("https://player.vimeo.com/video/76979871?h=abcdef1234&title=0", "https://player.vimeo.com/video/76979871?h=abcdef1234&dnt=1")]
    [InlineData("https://vimeo.com/76979871/ABCDEF1234", "https://player.vimeo.com/video/76979871?h=abcdef1234&dnt=1")]
    public void VimeoLinks_GiveAnEmbedAddress(string link, string expected) =>
        Assert.Equal(expected, VideoLink.ToEmbedUrl(link));

    [Theory]
    [InlineData("https://vimeo.com/76979871/not-a-hash")]
    [InlineData("https://vimeo.com/76979871?h=zzzzzzzz")]
    [InlineData("https://vimeo.com/76979871?h=abc")]
    public void BadVimeoHash_IsLeftOut(string link) =>
        Assert.True(VideoLink.ToEmbedUrl(link) is null or "https://player.vimeo.com/video/76979871?dnt=1");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not a link")]
    [InlineData("hello")]
    [InlineData("https://example.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://www.dailymotion.com/video/x7tgad0")]
    // Look-alike and unlisted hosts
    [InlineData("https://youtube.com.evil.test/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com.evil.test/embed/dQw4w9WgXcQ")]
    [InlineData("https://evil-youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://notyoutube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://evil.test/youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://evil.test/?u=youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://youtu.be.evil.test/dQw4w9WgXcQ")]
    [InlineData("https://vimeo.com.evil.test/76979871")]
    [InlineData("https://evilvimeo.com/76979871")]
    [InlineData("https://foo.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://gaming.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://youtube.com./watch?v=dQw4w9WgXcQ")]
    [InlineData("https://www.youtu.be/dQw4w9WgXcQ")]
    [InlineData("https://player.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://m.vimeo.com/76979871")]
    // User info
    [InlineData("https://user@www.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://user:pass@www.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com@evil.test/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://evil.test\\@www.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com:evil@evil.test/")]
    // Other schemes and ports
    [InlineData("javascript:alert(1)")]
    [InlineData("javascript://www.youtube.com/%0Aalert(1)")]
    [InlineData("data:text/html,<script>alert(1)</script>")]
    [InlineData("ftp://www.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("file:///c:/x")]
    [InlineData("https://www.youtube.com:8443/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com:evil/watch?v=dQw4w9WgXcQ")]
    // Wrong paths and IDs
    [InlineData("https://www.youtube.com/")]
    [InlineData("https://www.youtube.com/watch")]
    [InlineData("https://www.youtube.com/watch?v=")]
    [InlineData("https://www.youtube.com/watch?v=short")]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQtoolong")]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXc!")]
    [InlineData("https://www.youtube.com/watch?v=\"><script>x</script>")]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ/../../x")]
    [InlineData("https://www.youtube.com/@channel")]
    [InlineData("https://www.youtube.com/playlist?list=PL12345678901")]
    [InlineData("https://www.youtube.com/results?search_query=dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com/embed/")]
    [InlineData("https://www.youtube.com/embed/dQw4w9WgXcQ/extra")]
    [InlineData("https://www.youtube.com/shorts/short")]
    [InlineData("https://www.youtube-nocookie.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://youtu.be/")]
    [InlineData("https://youtu.be/dQw4w9WgXcQ/extra")]
    [InlineData("https://youtu.be/%64Q")]
    [InlineData("https://vimeo.com/")]
    [InlineData("https://vimeo.com/abc")]
    [InlineData("https://vimeo.com/channels/staffpicks")]
    [InlineData("https://vimeo.com/1234567890123")]
    [InlineData("https://vimeo.com/76979871/abcdef1234/extra")]
    [InlineData("https://player.vimeo.com/video/")]
    [InlineData("https://player.vimeo.com/76979871")]
    [InlineData("https://player.vimeo.com/video/76979871/extra")]
    // Whitespace and control characters
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ extra")]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ%0A")]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ\n<script>")]
    [InlineData("https://www.youtube.com/\twatch?v=dQw4w9WgXcQ")]
    [InlineData("java\nscript:alert(1)")]
    public void OtherLinks_AreRejected(string? link) => Assert.Null(VideoLink.ToEmbedUrl(link));

    [Fact]
    public void ThePastedTextIsNeverCopiedIntoTheAddress()
    {
        var embed = VideoLink.ToEmbedUrl("https://www.youtube.com/watch?v=dQw4w9WgXcQ&autoplay=1&list=x#frag");

        Assert.Equal(YtEmbed, embed);
    }

    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ")]
    [InlineData("https://youtu.be/dQw4w9WgXcQ?t=1m")]
    [InlineData("https://vimeo.com/76979871/abcdef1234")]
    public void EveryEmbedAddress_IsHttpsOnAnEmbedHost(string link)
    {
        var uri = new Uri(VideoLink.ToEmbedUrl(link)!);

        Assert.Equal("https", uri.Scheme);
        Assert.Contains(uri.Host, new[] { "www.youtube-nocookie.com", "player.vimeo.com" });
        Assert.Empty(uri.UserInfo);
    }
}
