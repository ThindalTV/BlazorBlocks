namespace BlazorBlocks.Sample.WASM;

/// <summary>The page the demo starts with: every built-in block, Markdown and rich text, in all six group layouts.</summary>
public static class StarterPage
{
    public const string Json = """
    {
      "version": 1,
      "groups": [
        {
          "layout": "bb.one-column",
          "columns": [
            { "width": 12, "blocks": [
              { "type": "bb.title", "data": { "titleSize": "Huge", "title": "Build pages from blocks" } },
              { "type": "bb.markdown", "data": { "markdown": "This page is made of **groups**, **columns** and **blocks**, and you can change all of it. Edit a block, drag it somewhere else, add a new one, and watch the live preview follow along." } }
            ] }
          ]
        },
        {
          "layout": "bb.one-two",
          "columns": [
            { "width": 4, "blocks": [
              { "type": "bb.image", "data": { "imageUrl": "images/hero.svg", "altText": "Colourful rounded blocks stacked into a page", "caption": "An image block, with a caption." } }
            ] },
            { "width": 8, "blocks": [
              { "type": "bb.title", "data": { "titleSize": "Medium", "title": "Rich text and Markdown" } },
              { "type": "bb.rich-text", "data": { "content": "<p>A page is a list of <strong>groups</strong>. A group has <em>columns</em>, and a column holds <strong>blocks</strong>.</p><ul><li>Pick a layout for each group.</li><li>Fill the columns with blocks.</li><li>Drag blocks between columns.</li></ul>" } },
              { "type": "bb.markdown", "data": { "markdown": "This paragraph is a **Markdown** block: *emphasis*, `code` and [links](https://github.com/ThindalTV/BlazorBlocks) work too." } }
            ] }
          ]
        },
        {
          "layout": "bb.three-columns",
          "columns": [
            { "width": 4, "blocks": [
              { "type": "bb.title", "data": { "titleSize": "Small", "title": "Quote" } },
              { "type": "bb.quote", "data": { "quote": "Simplicity is the ultimate sophistication.", "attribution": "Leonardo da Vinci (attributed)" } }
            ] },
            { "width": 4, "blocks": [
              { "type": "bb.title", "data": { "titleSize": "Small", "title": "SVG" } },
              { "type": "bb.svg", "data": { "altText": "Four rounded squares in four colours", "markup": "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 120 120\"><rect x=\"10\" y=\"10\" width=\"60\" height=\"60\" rx=\"14\" fill=\"#512bd4\"/><rect x=\"76\" y=\"10\" width=\"34\" height=\"60\" rx=\"14\" fill=\"#f2b134\"/><rect x=\"10\" y=\"76\" width=\"34\" height=\"34\" rx=\"14\" fill=\"#1f9d8a\"/><rect x=\"50\" y=\"76\" width=\"60\" height=\"34\" rx=\"14\" fill=\"#e8527a\"/></svg>" } }
            ] },
            { "width": 4, "blocks": [
              { "type": "bb.title", "data": { "titleSize": "Small", "title": "Buttons" } },
              { "type": "bb.button", "data": { "text": "Primary button", "url": "https://github.com/ThindalTV/BlazorBlocks", "style": "Primary", "alignment": "Left", "openInNewTab": true } },
              { "type": "bb.button", "data": { "text": "Secondary button", "url": "https://github.com/ThindalTV/BlazorBlocks/issues", "style": "Secondary", "alignment": "Left", "openInNewTab": true } }
            ] }
          ]
        },
        {
          "layout": "bb.two-columns",
          "columns": [
            { "width": 6, "blocks": [
              { "type": "bb.title", "data": { "titleSize": "Small", "title": "Video" } },
              { "type": "bb.video", "data": { "url": "https://www.youtube.com/watch?v=aqz-KE-bpKQ", "title": "Big Buck Bunny, an open movie by the Blender Foundation" } }
            ] },
            { "width": 6, "blocks": [
              { "type": "bb.title", "data": { "titleSize": "Small", "title": "Raw text and image" } },
              { "type": "bb.raw-text", "data": { "content": "<p>Raw text is <mark>published exactly as written</mark>, HTML included, so only trusted authors should get this block.</p>" } },
              { "type": "bb.image", "data": { "imageUrl": "images/landscape.svg", "altText": "Green hills below blue mountains and a low sun" } }
            ] }
          ]
        },
        {
          "layout": "bb.one-column",
          "columns": [
            { "width": 12, "blocks": [ { "type": "bb.divider", "data": { "kind": "Line", "size": "Medium" } } ] }
          ]
        },
        {
          "layout": "bb.four-columns",
          "columns": [
            { "width": 3, "blocks": [ { "type": "bb.markdown", "data": { "markdown": "**Drag and drop**\n\nMove blocks and groups, also between columns." } } ] },
            { "width": 3, "blocks": [ { "type": "bb.markdown", "data": { "markdown": "**JSON**\n\nSave a page as JSON and load it back." } } ] },
            { "width": 3, "blocks": [ { "type": "bb.markdown", "data": { "markdown": "**Themes**\n\nRestyle it with `--bb-*` CSS variables." } } ] },
            { "width": 3, "blocks": [ { "type": "bb.markdown", "data": { "markdown": "**Your blocks**\n\nAdd a model, an editor and a renderer." } } ] }
          ]
        },
        {
          "layout": "bb.one-two-full",
          "columns": [
            { "width": 4, "blocks": [ { "type": "bb.title", "data": { "titleSize": "Medium", "title": "Keep exploring" } } ] },
            { "width": 8, "blocks": [ { "type": "bb.markdown", "data": { "markdown": "The other pages of this demo save and load a page, add a custom block, run two editors side by side and change the theme." } } ] },
            { "width": 12, "blocks": [
              { "type": "acme.sample", "data": { "tone": "Tip", "title": "Try it", "text": "This note is a custom block that lives in the sample app. Add another one from the Add new block dialog." } }
            ] }
          ]
        }
      ]
    }
    """;

    public const string Article = """
    { "version": 1, "groups": [ { "layout": "demo.one", "columns": [ { "width": 12, "blocks": [
      { "type": "bb.title", "data": { "titleSize": "Big", "title": "An article" } },
      { "type": "bb.markdown", "data": { "markdown": "This editor offers titles, Markdown, images and quotes in one or two columns." } }
    ] } ] } ] }
    """;

    public const string Promo = """
    { "version": 1, "groups": [ { "layout": "demo.side", "columns": [
      { "width": 4, "blocks": [ { "type": "bb.title", "data": { "titleSize": "Medium", "title": "Spring sale" } } ] },
      { "width": 8, "blocks": [ { "type": "bb.button", "data": { "text": "See the offers", "url": "https://github.com/ThindalTV/BlazorBlocks", "style": "Primary", "alignment": "Left" } } ] }
    ] } ] }
    """;

    public const string CustomBlock = """
    { "version": 1, "groups": [ { "layout": "bb.one-column", "columns": [ { "width": 12, "blocks": [
      { "type": "acme.sample", "data": { "tone": "Info", "title": "A custom block", "text": "Edit this note, or add more with the Add new block dialog." } }
    ] } ] } ] }
    """;
}
