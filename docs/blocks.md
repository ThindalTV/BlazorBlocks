# Built-in blocks

A block is one piece of content in a column. These blocks come with the `BlazorBlocks` package. `AddBlazorBlocks()` adds all of them. Markdown and rich text are separate packages: see [Markdown](./markdown.md) and [Rich text](./rich-text.md).

| Block | Type ID | For |
|---|---|---|
| [Title](#title) | `bb.title` | Headings |
| [Quote](#quote) | `bb.quote` | A quotation with a source |
| [Image](#image) | `bb.image` | A picture, with caption and link |
| [Video](#video) | `bb.video` | A YouTube or Vimeo video |
| [Button](#button) | `bb.button` | A link that looks like a button |
| [Divider](#divider) | `bb.divider` | A line or empty space |
| [SVG](#svg) | `bb.svg` | An inline vector graphic |
| [Raw Text](#raw-text) | `bb.raw-text` | HTML or text that is published as written |

The HTML below is what each block writes. Class names that start with `bb-` are the ones you can style. See [Theming](./theming.md). A block that has nothing to show, for example an image without an address, writes nothing.

## Title

A heading.

| Option | Meaning |
|---|---|
| Title size | `Huge` (`h1`), `Big` (`h2`), `Medium` (`h3`) or `Small` (`h4`). |
| Title text | The text. |

```html
<h2>Welcome</h2>
```

The text is encoded. The size decides the heading level, so choose it for the structure of the page and not only for how big it looks. A page should have one `h1`. The title has no class: style `h1` to `h4` with your own CSS.

## Quote

A quotation, with optional attribution and source.

| Option | Meaning |
|---|---|
| Quote | The text. Line breaks are kept. |
| Who said it | Optional name. |
| Source title | Optional title of the work. |
| Source link | Optional address. Relative links and `http`, `https`, `mailto` and `tel` links only. |

```html
<figure class="bb-quote"><blockquote class="bb-quote__text">To be, or not to be</blockquote><figcaption class="bb-quote__caption"><span class="bb-quote__attribution">William Shakespeare</span>, <cite class="bb-quote__source"><a href="https://example.com/hamlet">Hamlet</a></cite></figcaption></figure>
```

The caption is left out when there is no attribution and no source. All text is encoded. A link that isn't allowed is dropped, and the source title is shown without a link.

## Image

A picture.

| Option | Meaning |
|---|---|
| Image source | `Url`, or an upload. Uploads are embedded in the JSON as base64, or stored by your app. See [Image storage](./image-storage.md). |
| Image Url | The address of the picture. |
| Image height | Optional height in pixels. The width follows the proportions, and never goes past the column. |
| Image Alt | Alternative text for people who can't see the picture. |
| Caption | Optional text below the picture. |
| Link to | Optional address that the picture links to. Same rules as the quote's source link. |

```html
<img class="bb-image" src="/images/cat.png" alt="A cat on a sofa" height="200" />
```

With a caption and a link:

```html
<figure class="bb-image-figure"><a href="/cats"><img class="bb-image" src="/images/cat.png" alt="A cat on a sofa" /></a><figcaption class="bb-image-figure__caption">Our cat</figcaption></figure>
```

Write alternative text that says what the picture shows or where the link goes. Leave it empty for a picture that is only decoration. The `alt` attribute is always written, empty if need be, so that screen readers skip the picture and don't read out the file name.

The block writes the address as it is. A picture on another site is loaded from that site when a visitor views your page.

## Video

A YouTube or Vimeo video, shown in a player frame.

| Option | Meaning |
|---|---|
| YouTube or Vimeo link | The link that the author pasted. |
| Title | Describes the video for screen reader users. It is the title of the frame. |

```html
<iframe class="bb-video" src="https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ" title="Rick Astley, Never Gonna Give You Up" loading="lazy" allowfullscreen allow="encrypted-media; picture-in-picture" referrerpolicy="strict-origin-when-cross-origin"></iframe>
```

The block doesn't copy the pasted link into the page. It reads the video ID from the link, and builds the address of the player itself. Only these forms are understood. A link with a scheme other than `http` or `https`, with a user name, with a port or with spaces is not. The `https://` can be left out.

**YouTube**

| Link | Example |
|---|---|
| Watch page | `youtube.com/watch?v=dQw4w9WgXcQ` |
| Short link | `youtu.be/dQw4w9WgXcQ` |
| Shorts, live, embed | `youtube.com/shorts/dQw4w9WgXcQ`, `/live/...`, `/embed/...` |
| Other hosts | `www.youtube.com`, `m.youtube.com`, `music.youtube.com`, `youtube-nocookie.com/embed/...` |
| Start time | `?t=90`, `?t=90s`, `?t=1m30s`, `?t=1h2m3s`, or `?start=90` |

**Vimeo**

| Link | Example |
|---|---|
| Video page | `vimeo.com/76979871` |
| Private video with hash | `vimeo.com/76979871/abc123def4` or `player.vimeo.com/video/76979871?h=abc123def4` |

The editor tells the author when a link isn't supported. The page then shows nothing for the block.

**Privacy.** The player frame loads from YouTube or Vimeo when the visitor's browser shows the page, so that company can see the visit. The block uses the `youtube-nocookie.com` address for YouTube and adds `dnt=1` for Vimeo, which ask the player to keep tracking to a minimum. The frame loads lazily, when the visitor scrolls near it. Whether you need the visitor's consent before showing a video depends on your law and your site. If you do, show the block only after consent, for example by not rendering the group before then.

## Button

A link that looks like a button.

| Option | Meaning |
|---|---|
| Button text | The label. |
| Link | Relative links and `http`, `https`, `mailto` and `tel` links only. |
| Style | `Primary` (filled) or `Secondary` (outlined). |
| Alignment | `Left`, `Center` or `Right`. |
| Open in a new tab | Adds `target="_blank"` and `rel="noopener"`. |

```html
<div class="bb-button-block bb-button-block--left"><a class="bb-button-block__link bb-button-block__link--primary" href="/contact">Contact us</a></div>
```

Nothing is written if the text is empty or the link is empty or not allowed.

## Divider

A line or empty space between content.

| Option | Meaning |
|---|---|
| Divider type | `Line` or `Space`. |
| Size | `Small`, `Medium` or `Large`. The room around a line, or the height of the space. |

```html
<hr class="bb-divider-block bb-divider-block--line bb-divider-block--medium" />
```

Space is an empty `div` with `aria-hidden="true"`:

```html
<div class="bb-divider-block bb-divider-block--space bb-divider-block--large" aria-hidden="true"></div>
```

## SVG

An inline vector graphic, written as SVG markup, pasted or loaded from a file of up to 256 KB.

| Option | Meaning |
|---|---|
| SVG markup | A complete `<svg>` document. |
| Alt text | A description. Without it, the graphic is hidden from screen readers. |

```html
<div class="bb-svg" role="img" aria-label="A red circle"><svg viewBox="0 0 10 10"><circle cx="5" cy="5" r="4" fill="red"></circle></svg></div>
```

The markup is cleaned when the page is rendered. See [Security](./security.md#svg). If the markup isn't valid SVG, nothing is shown, and the editor says why.

The SVG is part of your page, so it can use the page's CSS and `currentColor`. An image block with an SVG file is an alternative that is isolated from the page.

## Raw Text

Text or HTML that is published exactly as written, with no encoding and no cleaning.

| Option | Meaning |
|---|---|
| Text or HTML | Anything. |

```html
<div><p>Hello <b>world</b></p></div>
```

> [!WARNING]
> Scripts, event handlers and styles in this block are published too. Anyone who can use this block can run script on your site, in every visitor's browser. Only give it to authors that you trust as much as your own developers, or leave it out of the configuration.

### When to use Raw Text

Use it when no other block can do the job, and the author is trusted. Typical cases:

- An embed code from a service that isn't YouTube or Vimeo, such as a map or a form.
- A snippet of HTML or a custom element that your site understands.
- A page that you write yourself, as a developer.

Don't use it when another block fits:

| Instead of | Use |
|---|---|
| Plain paragraphs | [Markdown](./markdown.md) or [rich text](./rich-text.md). They keep the formatting but not script. |
| Headings | Title |
| A picture | Image |
| A link styled as a button | Button |

Markdown and rich text are for authors that you don't fully trust, because their output is safe. Raw Text is for developers. To keep it away from other authors, give them a configuration without it. See [Several editors](./multiple-editors.md):

```csharp
builder.Services.AddBlazorBlocks("Articles", editor => editor
    .AddDefaultGroups()
    .AddBlock<TitleBlockModel, TitleBlockEditor, TitleBlockRenderer>("bb.title", "Title")
    .AddBlock<ImageBlockModel, ImageBlockEditor, ImageBlockRenderer>("bb.image", "Image"));
```

## Unknown blocks

A block that a configuration doesn't have appears as a placeholder. See [Renaming and removing](./renaming-and-removing.md).
