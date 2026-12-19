# Security

BlazorBlocks turns content that authors write into HTML for your visitors. This page says what it does to that content, so that you know what you must do yourself.

To report a vulnerability, see [SECURITY.md](../SECURITY.md).

## The short version

- Every built-in block **encodes** or **sanitizes** its content, except **Raw Text**, which publishes exactly what it is given.
- **Treat saved JSON as untrusted** when it comes from a user. Loading it is safe. What your app does with it is up to you.
- The editor is not a security boundary. **Check who may save, on the server.**

## What each block does

| Block | Text | Links and addresses | HTML |
|---|---|---|---|
| Title | Encoded | none | none |
| Quote | Encoded | Source link: only relative, `http`, `https`, `mailto`, `tel` | none |
| Image | Caption and alt text are encoded | Link: same rule as above. The picture's address is written as given. | none |
| Video | Title is encoded | Built from a checked YouTube or Vimeo video ID. The pasted link is never copied. | none |
| Button | Encoded | Same rule as the quote's link | none |
| Divider | none | none | none |
| SVG | Alt text is encoded | See below | **Sanitized** |
| Markdown | Encoded | `javascript:`, `vbscript:` and `data:` links become `#` | Raw HTML is shown as text |
| Rich text | none | none | **Sanitized** with HtmlSanitizer |
| **Raw Text** | **Not encoded** | **Not checked** | **Published as written** |

"Encoded" means that `<`, `>`, `&` and quotes are written as entities, so authors can't add markup.

A link that isn't allowed is left out. The editor tells the author. A `javascript:` link can run script when it is clicked, so every link a block writes is checked, including links with spaces or control characters in the scheme.

### Raw Text

Raw Text is meant for trusted authors. Everything in it is written to the page, including `<script>`, event handlers and `<iframe>`. Whoever can use it can run code in your visitors' browsers, and in the browser of an administrator who views the page. Give it only to people you would trust with your site's templates. To keep it from others, leave it out of their editor configuration. See [Several editors](./multiple-editors.md).

### SVG

The SVG block parses the markup as XML. It keeps only a fixed list of drawing elements, such as shapes, text, gradients and filters, and removes:

- every other element, including `script`, `style`, `foreignObject`, `set`, `animate` and all HTML elements,
- comments and processing instructions,
- every attribute that starts with `on`,
- `href` values other than `#id`, `http://`, `https://` and raster `data:image/` addresses,
- attributes with `javascript:` in them, and `style` attributes with `url(`, `expression`, comments or escapes.

DTDs are not processed. Markup that isn't a well-formed `<svg>` document is not published.

The clean-up is not a promise about everything an SVG can do. An allowed `https://` address in an `<image>` or `<use>` element makes the visitor's browser load that address, so an author can make visitors contact another site. Treat the SVG block as being for authors you trust a little, and use an Image block with an SVG file for isolation: a browser does not run scripts in an SVG that an `<img>` shows.

### Markdown

Raw HTML is disabled, and the output of the converter is written without further changes. Images and links can point to other sites. See [Markdown](./markdown.md#safety).

### Rich text

The saved HTML is cleaned each time the page is rendered, not when it is saved. The unchanged HTML stays in the JSON, so if you read it yourself, for example for a search index, don't write it to a page without sanitizing it. See [Rich text](./rich-text.md#safety).

### Image addresses

An address that an author gives for a picture is written as it is. A browser doesn't run script from an `img` address, but it does contact the address, and it can be a tracking pixel. If this matters, store images yourself with an [image store](./image-storage.md), and check addresses in your own code.

### Group and column classes

CSS classes of layouts come from your registration, not from the saved page. The saved JSON has only the layout ID and the width, so JSON can't add a class to your page. A layout ID that you don't have uses the built-in grid. Class names are limited to letters, digits, `-` and `_`.

## JSON from users

`Load` reads text into a page. It checks the structure and the types, and throws `BlazorBlocksFormatException` for anything it doesn't like. That makes it safe to call on hostile text in the sense that the result is a page, rendered with the same rules as above. Still:

- **A user can send any page.** If your save endpoint takes JSON from the browser, the user can send blocks that the editor wouldn't let them add, such as Raw Text, even when their editor configuration doesn't have it. Load the JSON with the configuration that the user is allowed to use, and then look at what it holds. A block that the configuration doesn't have loads as an `UnknownBlockModel`. **Check for it, and refuse the page or remove those blocks**, because it is saved back as written and can hold anything:

```csharp
using BlazorBlocks.Blocks.UnknownBlock;

static bool HasOnlyKnownBlocks(BlazorBlocksModel page) =>
    page.Groups
        .SelectMany(g => g.Columns)
        .SelectMany(c => c.Blocks)
        .All(b => b.Block is not UnknownBlockModel);
```

- **Limit the size.** Set a request size limit on the endpoint. Embedded images make pages large.
- **A custom block's model decides what is read.** Every public property of your model can be set by whoever sends the JSON. Don't trust any value in it, for example a user ID or a price. Check it on the server against your own data.
- **Authorize.** Only signed-in users who may edit pages should be able to save. See [Image storage](./image-storage.md#validate-and-authorize) for uploads.
- **Stored pages are rendered for everyone.** Save the JSON, and render it for visitors with `BlazorBlocksView` or `GetHtml`. Don't render HTML that comes straight from a browser.

## Writing a custom block

- Write author content with Razor's `@Model.Text`, which encodes it. Don't use `MarkupString`, `AddMarkupContent` or `innerHTML` on content from the model, unless you have sanitized it.
- Check links before you write them to `href` or `src`. Razor does not change a `javascript:` address. Allow relative links and `http`, `https`, `mailto` and `tel` only. For other kinds of content, use an allow list.
- Never build a CSS class, an element name or an attribute name from the model. Use a fixed set, chosen by an enum.
- Test the renderer with hostile input in every text property. See [Custom blocks](./custom-blocks.md#testing).

## Content Security Policy

The output of the built-in blocks uses no inline script and no inline event handlers. The editor and the Blazor runtime need their own settings. Rich text loads TinyMCE from a CDN unless you host it yourself, and the Video block needs `frame-src` for `www.youtube-nocookie.com` and `player.vimeo.com`.

## Where the editor runs

The editor only changes the page in the user's browser, or on the server in interactive server mode. Neither is a check. Anything that matters, such as who may save, which blocks are allowed and how large a page may be, must be checked where the page is saved.
