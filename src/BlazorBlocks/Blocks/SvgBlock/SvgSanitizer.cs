using System.Xml;
using System.Xml.Linq;

namespace BlazorBlocks.Blocks.SvgBlock;

/// <summary>
/// Makes untrusted SVG markup safe to emit inline into a page: keeps only drawing elements, and removes event handlers,
/// unsafe references and everything that isn't an element or text.
/// </summary>
/// <remarks>
/// The markup is read as XML here, but as HTML by the browser. The two disagree on where comments, CDATA sections and
/// processing instructions end, so any of those could hide markup from this class. That is why they are never kept.
/// </remarks>
internal static class SvgSanitizer
{
    // An allowlist, because HTML elements such as form, base and meta also work when they are written inside an SVG.
    // Left out on purpose: script, style and foreignObject, and set and animate, which can change a link after it was checked.
    private static readonly HashSet<string> AllowedElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "svg", "g", "defs", "symbol", "use", "switch", "view", "a", "title", "desc",
        "path", "rect", "circle", "ellipse", "line", "polyline", "polygon", "image",
        "text", "tspan", "textPath",
        "linearGradient", "radialGradient", "stop", "pattern", "clipPath", "mask", "marker",
        "animateTransform", "animateMotion", "mpath",
        "filter", "feBlend", "feColorMatrix", "feComponentTransfer", "feComposite", "feConvolveMatrix", "feDiffuseLighting",
        "feDisplacementMap", "feDistantLight", "feDropShadow", "feFlood", "feFuncA", "feFuncB", "feFuncG", "feFuncR",
        "feGaussianBlur", "feImage", "feMerge", "feMergeNode", "feMorphology", "feOffset", "fePointLight",
        "feSpecularLighting", "feSpotLight", "feTile", "feTurbulence",
    };

    /// <summary>
    /// Parses and sanitizes SVG markup.
    /// </summary>
    /// <returns>The safe markup, or null when <paramref name="markup"/> is empty, not well-formed XML, or not an <c>svg</c> document.</returns>
    public static string? Sanitize(string? markup) => Sanitize(markup, out _);

    /// <inheritdoc cref="Sanitize(string?)"/>
    /// <param name="markup">The SVG markup.</param>
    /// <param name="error">Why the markup was rejected, or null when it is valid or empty.</param>
    public static string? Sanitize(string? markup, out string? error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(markup))
        {
            return null;
        }

        XDocument doc;
        try
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using var reader = XmlReader.Create(new StringReader(markup), settings);
            doc = XDocument.Load(reader);
        }
        catch (XmlException e)
        {
            error = e.Message;
            return null;
        }

        var root = doc.Root;
        if (root is null || !string.Equals(root.Name.LocalName, "svg", StringComparison.OrdinalIgnoreCase))
        {
            error = "The root element must be <svg>.";
            return null;
        }

        Clean(root);
        return root.ToString(SaveOptions.DisableFormatting);
    }

    private static void Clean(XElement element)
    {
        foreach (var node in element.Nodes().ToList())
        {
            switch (node)
            {
                case XElement child when AllowedElements.Contains(child.Name.LocalName):
                    break;
                case XCData cdata: // Also an XText, so it has to come first.
                    cdata.ReplaceWith(new XText(cdata.Value));
                    break;
                case XText:
                    break;
                default:
                    node.Remove();
                    break;
            }
        }

        foreach (var attribute in element.Attributes().ToList())
        {
            if (!IsSafe(attribute))
            {
                attribute.Remove();
            }
        }

        foreach (var child in element.Elements())
        {
            Clean(child);
        }
    }

    private static bool IsSafe(XAttribute attribute)
    {
        var name = attribute.Name.LocalName;
        var value = attribute.Value.Trim();

        if (name.StartsWith("on", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (name.Equals("href", StringComparison.OrdinalIgnoreCase))
        {
            return value.StartsWith('#')
                || value.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || value.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || value.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("data:image/svg", StringComparison.OrdinalIgnoreCase);
        }

        if (value.Contains("javascript:", StringComparison.OrdinalIgnoreCase)
            || name.Equals("style", StringComparison.OrdinalIgnoreCase)
               && (value.Contains("url(", StringComparison.OrdinalIgnoreCase)
                   || value.Contains("expression", StringComparison.OrdinalIgnoreCase)
                   || value.Contains('\\') // CSS escapes can spell url( in other ways.
                   || value.Contains("/*", StringComparison.Ordinal)))
        {
            return false;
        }

        return true;
    }
}
