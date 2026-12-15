# SfMarkdownViewer for WinForms

A live tour of the Markdown rendering, styling, navigation, image, source, and accessibility features.

> This demo loads a local Markdown file. The SVG diagram beside it demonstrates relative local-image rendering.

## At a glance

| Area | What to try |
|---|---|
| Markdown | Headings, emphasis, lists, task lists, quotes, code, rules, and tables |
| Mermaid | Render diagrams from `mermaid` fenced code blocks (enabled by default) |
| Navigation | Click the in-page link or the sample external link below |
| Images | View the local SVG diagram and its alternative text |
| Appearance | The host applies the `Office2019Colorful` theme and customizes the H1 style |
| Sources | Inline text, file paths, file URIs, and HTTP/HTTPS URLs |
| Accessibility | Semantic headings, links, tables, and image alternative text |

## Document structure and typography

### Heading level 3

#### Heading level 4

##### Heading level 5

###### Heading level 6

Paragraphs support **bold**, *italic*, ~~strikethrough~~, and `inline code`. A link can jump to the [theme and style section](#theme-and-style).

## Lists and tasks

- Unordered list item
- Another item
  - Nested item

1. Ordered list item
2. Another ordered item

- [x] Completed task

- [ ] Pending task

Each task marker is shown as a disabled, read-only checkbox.

## Quotes and code

> Markdown block quotes are styled separately from normal paragraphs.
>
> They can contain multiple paragraphs.

Use inline code such as `markdownViewer.GetHtmlText()` for API names.

```csharp
markdownViewer.Source = @"C:\Docs\Guide.md";
string renderedHtml = markdownViewer.GetHtmlText();
```

Fenced code blocks preserve formatting:

```text
First line
    Indented line
Last line
```

## Mermaid diagrams

Mermaid is enabled by default. Fenced blocks tagged `mermaid` render as diagrams.

~~~mermaid
graph TD
    Source[Markdown source] --> Convert[Markdown conversion]
    Convert --> Viewer[Styled WinForms viewer]
~~~

```csharp
markdownViewer.Style.MermaidStyle.Font = new Font("Segoe UI", 13f);
markdownViewer.Style.MermaidStyle.BackColor = Color.FromArgb(245, 248, 252);
```

## Tables and thematic breaks

| Element | Example | Notes |
|---|---|---|
| Table header | Feature / Behavior | Styled independently |
| Table body | Local image | Loaded from the source folder |

---

## Images

![A diagram showing Markdown flowing through conversion and styling into the WinForms viewer](MarkdownViewer-Feature-Map.svg)

Relative local images are resolved from the Markdown file's folder and restricted to that folder. HTTPS and data images are supported by the document policy; plain HTTP images are blocked. If an image cannot load, its alternative text is shown.

## Links and navigation

- [Jump back to the top](#sfmarkdownviewer-for-winforms) stays within this document.
- [Click to demonstrate HyperlinkClicked](https://example.com/markdownviewer-demo) raises the WinForms event. This demo cancels navigation and displays the URL.

The host can cancel link navigation with `MarkdownHyperlinkClickedEventArgs.Cancel`.

## Theme and style

This demo applies the `Office2019Colorful` theme and customizes the H1 foreground. The selected theme loads its XML values into the matching style properties. `MarkdownStyle` can customize the document background, paragraphs, H1-H6, links, lists, tables, code blocks, block quotes, inline code, and thematic breaks.

```csharp
markdownViewer.ThemeName = "Office2019Colorful";
markdownViewer.Style.H1Style.ForeColor = Color.FromArgb(25, 82, 150);
```

Style updates are applied to the rendered document without reloading the Markdown source.

## Source options and retrieval

`Source` accepts raw Markdown, a local file path, a file URI, or an HTTP/HTTPS URL. File and URL sources load asynchronously.

```csharp
markdownViewer.Source = "# Inline Markdown";
markdownViewer.Source = @"C:\Docs\Guide.md";
markdownViewer.Source = new Uri(@"C:\Docs\Guide.md").AbsoluteUri;
markdownViewer.Source = "https://example.com/guide.md";

string html = markdownViewer.GetHtmlText();
```

`GetHtmlText()` returns the HTML generated for the current document.

## Accessibility, direction, and designer preview

- Headings, links, tables, and image alternative text are exposed through the rendered document for assistive technology.
- Set the inherited WinForms `RightToLeft` property to `RightToLeft.Yes` to render a document in right-to-left layout.
- The designer can preview inline Markdown and local files; network sources are not loaded in the designer.

## Safe rendering notes

- Raw HTML is displayed inertly; scripts from Markdown are not executed.
- External navigation and downloads are handled by the viewer rather than replacing the document.
