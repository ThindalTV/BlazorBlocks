using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;

namespace BlazorBlocks.Blocks.VideoBlock;

/// <summary>
/// Turns a pasted YouTube or Vimeo link into the address of an embeddable player.
/// The result is built only from parts that were checked (host, video ID, hash, start time), never from the pasted text.
/// </summary>
internal static partial class VideoLink
{
    private static readonly HashSet<string> YouTubeHosts = new(StringComparer.Ordinal)
    {
        "youtube.com", "www.youtube.com", "m.youtube.com", "music.youtube.com",
    };

    private static readonly HashSet<string> YouTubeNoCookieHosts = new(StringComparer.Ordinal)
    {
        "youtube-nocookie.com", "www.youtube-nocookie.com",
    };

    private static readonly HashSet<string> VimeoHosts = new(StringComparer.Ordinal)
    {
        "vimeo.com", "www.vimeo.com",
    };

    private const string YouTubeShortHost = "youtu.be";
    private const string VimeoPlayerHost = "player.vimeo.com";
    private const int MaxStartSeconds = 359_999;

    [GeneratedRegex("^[A-Za-z0-9_-]{11}\\z")]
    private static partial Regex YouTubeId();

    [GeneratedRegex("^[0-9]{1,12}\\z")]
    private static partial Regex VimeoId();

    [GeneratedRegex("^[0-9a-fA-F]{6,20}\\z")]
    private static partial Regex VimeoHash();

    [GeneratedRegex("^(?:(?<h>[0-9]{1,6})h)?(?:(?<m>[0-9]{1,6})m)?(?:(?<s>[0-9]{1,6})s?)?\\z")]
    private static partial Regex Time();

    /// <summary>The embed address for a link, or null when the link is empty, from another site, or not a video link.</summary>
    public static string? ToEmbedUrl(string? link)
    {
        if (!TryParse(link, out var uri))
        {
            return null;
        }

        var host = uri.IdnHost.ToLowerInvariant();
        var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var query = HttpUtility.ParseQueryString(uri.Query);

        if (YouTubeHosts.Contains(host))
        {
            var id = segments switch
            {
                ["watch"] => query["v"],
                ["shorts" or "live" or "embed" or "v", var s] => s,
                _ => null,
            };
            return YouTube(id, query);
        }

        if (YouTubeNoCookieHosts.Contains(host))
        {
            return segments is ["embed", var s] ? YouTube(s, query) : null;
        }

        if (host == YouTubeShortHost)
        {
            return segments is [var s] ? YouTube(s, query) : null;
        }

        if (VimeoHosts.Contains(host))
        {
            return segments switch
            {
                [var id] => Vimeo(id, query["h"]),
                [var id, var hash] => Vimeo(id, hash),
                _ => null,
            };
        }

        if (host == VimeoPlayerHost)
        {
            return segments is ["video", var id] ? Vimeo(id, query["h"]) : null;
        }

        return null;
    }

    private static bool TryParse(string? link, out Uri uri)
    {
        uri = null!;
        var text = link?.Trim();
        if (string.IsNullOrEmpty(text) || text.Any(c => char.IsControl(c) || char.IsWhiteSpace(c)))
        {
            return false;
        }

        if (text.StartsWith("//", StringComparison.Ordinal))
        {
            text = "https:" + text;
        }
        else if (!text.Contains("://", StringComparison.Ordinal))
        {
            text = "https://" + text;
        }

        if (!Uri.TryCreate(text, UriKind.Absolute, out var parsed)
            || parsed.Scheme is not ("http" or "https")
            || parsed.UserInfo.Length > 0
            || !parsed.IsDefaultPort
            || text.Contains('@'))
        {
            return false;
        }

        uri = parsed;
        return true;
    }

    private static string? YouTube(string? id, System.Collections.Specialized.NameValueCollection query)
    {
        if (id is null || !YouTubeId().IsMatch(id))
        {
            return null;
        }

        var start = ParseStart(query["start"] ?? query["t"]);
        return "https://www.youtube-nocookie.com/embed/" + id + (start is > 0 ? "?start=" + start.Value.ToString(CultureInfo.InvariantCulture) : "");
    }

    private static string? Vimeo(string? id, string? hash)
    {
        if (id is null || !VimeoId().IsMatch(id))
        {
            return null;
        }

        var url = "https://player.vimeo.com/video/" + id + "?";
        if (hash is not null && VimeoHash().IsMatch(hash))
        {
            url += "h=" + hash.ToLowerInvariant() + "&";
        }

        return url + "dnt=1";
    }

    /// <summary>Reads "90", "90s", "1m30s" or "1h2m3s" as seconds. Anything else gives null.</summary>
    private static int? ParseStart(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        var match = Time().Match(value);
        if (!match.Success)
        {
            return null;
        }

        long Part(string name) => match.Groups[name].Success ? long.Parse(match.Groups[name].Value, CultureInfo.InvariantCulture) : 0;
        var seconds = Part("h") * 3600 + Part("m") * 60 + Part("s");
        return seconds is > 0 and <= MaxStartSeconds ? (int)seconds : null;
    }
}
