# Theming

BlazorBlocks styles itself with CSS custom properties that start with `--bb-`, and with class names that start with `bb-`. Change the properties to change the look. Add your own CSS for the classes.

## Stylesheets

| File | For |
|---|---|
| `_content/BlazorBlocks/blazorblocks-editor.css` | Pages with the editor, together with your app's own style bundle, `YourApp.styles.css`. It includes everything below. |
| `_content/BlazorBlocks/blazorblocks.css` | Pages that only show a saved page. |

`blazorblocks.css` imports three files: `blazorblocks-variables.css` (the properties), `blazorblocks-layout.css` (the grid) and `blazorblocks-blocks.css` (the built-in blocks). The editor's file adds the editor's own styles.

Every rule starts with a `bb-` class, so linking the files doesn't restyle the rest of your page. The titles of the Title block are plain `h1` to `h4` and the Raw Text block is a plain `div`, so your site's own CSS styles those.

## Change the properties

Set the properties after the stylesheet is linked, on `:root`:

```css
:root {
    --bb-color-primary: #7a1fa2;
    --bb-color-primary-hover: #5f187e;
    --bb-font-family: "Source Sans 3", sans-serif;
    --bb-button-block-primary-bg: #7a1fa2;
    --bb-button-block-primary-bg-hover: #5f187e;
}
```

Set them on `:root`, not on a wrapper element. The properties of the blocks refer to the general ones, such as `--bb-button-block-radius: var(--bb-border-radius-md)`, and that is worked out on `:root`.

Keep the contrast of text on a background at 4.5:1 or more. The built-in button colours meet that.

## Dark mode

```css
@media (prefers-color-scheme: dark) {
    :root {
        --bb-color-background-white: #1b1b1f;
        --bb-color-background-light: #26262b;
        --bb-color-neutral-700: #e8e8ea;
        --bb-color-border-light: #55555c;
        --bb-divider-block-color: #8a8a92;
    }
}
```

The editor uses more colours than this, so test it before you rely on it.

## The properties

### Colours

| Property | Default | Used for |
|---|---|---|
| `--bb-color-primary`, `-hover`, `-border`, `-border-hover` | `#1b6ec2` family | The main buttons of the editor |
| `--bb-color-secondary`, `-hover`, `-border` | `#117a8b` family | Secondary buttons of the editor |
| `--bb-color-neutral-100` to `-900` | greys | Text, borders and backgrounds |
| `--bb-color-background-light`, `-white` | `#f6f6f6`, `#fff` | Backgrounds |
| `--bb-color-success`, `--bb-color-error` | `#26b050`, `#c82333` | Messages |
| `--bb-color-link`, `--bb-color-link-hover` | `#0071c1`, `#005a9c` | Links in the editor |
| `--bb-color-border-light`, `-medium`, `-dark` | `#ccc`, `#aaa`, `#666` | Borders. `-light` is also the quote's bar. |
| `--bb-color-hover`, `--bb-color-hover-danger` | translucent | Hover backgrounds in the editor |
| `--bb-color-drop-target` | `#080` | The drop position while dragging |
| `--bb-color-backdrop` | translucent black | Behind dialogs |
| `--bb-color-focus-ring`, `--bb-color-focus-border` | `#1a73e8`, `#80bdff` | Keyboard focus. Also used by the Button block. |

### Spacing, type and shape

| Property | Default |
|---|---|
| `--bb-spacing-xs`, `-sm`, `-md`, `-lg`, `-xl` | `0.25rem`, `0.5rem`, `1rem`, `1.5rem`, `3rem` |
| `--bb-spacing-gutter` | `0.75rem`. The space between columns, shared by both sides. |
| `--bb-font-family` | Helvetica Neue, Helvetica, Arial |
| `--bb-font-size-base`, `-lg`, `-xl`, `-2xl`, `-4xl` | `1rem`, `1.25rem`, `1.5rem`, `2rem`, `4rem` |
| `--bb-font-weight-normal`, `--bb-line-height-base` | `400`, `1.5` |
| `--bb-border-width` | `1px` |
| `--bb-border-radius-sm`, `-md`, `-circle` | `0.25rem`, `5px`, `50%` |
| `--bb-shadow-focus`, `--bb-shadow-focus-input` | The focus ring of the editor |
| `--bb-transition-fast` | `0.15s ease-in-out` |
| `--bb-layout-container-height`, `--bb-layout-icon-size` | Sizes in the editor |
| `--bb-opacity-disabled`, `--bb-opacity-hover` | `0.5`, `0.6` |

### Built-in blocks

| Property | Default |
|---|---|
| `--bb-button-block-primary-bg`, `-bg-hover`, `-text` | `#1b6ec2`, `#155a9f`, `#fff` |
| `--bb-button-block-secondary-bg`, `-bg-hover`, `-text`, `-border` | `#f8f9fa`, `#e2e6ea`, `#212529`, `#495057` |
| `--bb-button-block-radius` | `var(--bb-border-radius-md)` |
| `--bb-button-block-padding` | `0.6rem 1.25rem` |
| `--bb-divider-block-color` | `#767676` |
| `--bb-divider-block-space-small`, `-medium`, `-large` | `1rem`, `1.5rem`, `3rem` |

## The output classes

These are the classes in the HTML that `BlazorBlocksView` and `GetHtml` write. Style them freely.

| Where | Class | Element |
|---|---|---|
| Group | `bb-layout-grid` | The group. A flex container with negative side margins that balance the column padding. |
| Column | `bb-layout-column--1` to `--12` | A column, `N` twelfths wide from 768 pixels up. Also `bb-layout-column--md-1` to `--md-12`. Below that, columns are full width. |
| Title | none | `h1` to `h4` |
| Quote | `bb-quote`, `bb-quote__text`, `bb-quote__caption`, `bb-quote__attribution`, `bb-quote__source` | `figure`, `blockquote`, `figcaption`, `span`, `cite` |
| Image | `bb-image` | `img` |
| Image with caption | `bb-image-figure`, `bb-image-figure__caption` | `figure`, `figcaption` |
| Video | `bb-video` | `iframe`, 16:9 |
| Button | `bb-button-block`, `bb-button-block--left`, `--center`, `--right`; `bb-button-block__link`, `bb-button-block__link--primary`, `--secondary` | `div`, `a` |
| Divider | `bb-divider-block`, `bb-divider-block--line`, `--space`, `--small`, `--medium`, `--large` | `hr` or `div` |
| SVG | `bb-svg` | `div` around the `svg` |
| Raw Text | none | `div` |
| Markdown | `bb-markdown` | `div` |
| Rich text | `bb-wysiwyg` | `div` |

The layout file also makes every `img` in a group at most as wide as its column, and every inline SVG too.

### An example

```css
.bb-quote {
    border-left-color: var(--bb-color-primary);
    font-size: 1.25rem;
}

.bb-markdown table {
    border-collapse: collapse;
}
```

## The editor's classes

The editor's own classes (`bb-editor`, `bb-dialog`, `bb-field`, `bb-button`, `bb-input` and others) may change between versions. Use the properties above to restyle the editor, and `bb-field`, `bb-field__label`, `bb-field__hint`, `bb-field__error`, `bb-button`, `bb-button--primary`, `bb-button--secondary` and `bb-input` in [custom block editors](./custom-blocks.md).

## Custom blocks and groups

Use your own prefix for a custom block's classes, as in `acme-product`, and read the `--bb-*` properties for colours and spacing so that the block follows the theme:

```css
.acme-product__link {
    color: var(--bb-color-link);
}
```

For group classes see [Groups](./groups.md#your-own-css-classes).
