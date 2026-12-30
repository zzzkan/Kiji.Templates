---
title: Customizing the site
description: Change the colors and layout, and add your own front matter fields.
section: Your site
order: 30
---

## Change the colors

`wwwroot/css/app.css` starts with the colors for the whole site. Change `--accent` for
links and buttons. The light values come first, and the dark values follow in the
`prefers-color-scheme` block.

```css
:root {
    --accent: #0f766e;
    --accent-hover: #115e59;
    --accent-soft: #e6f4f1;
}
```

> [!IMPORTANT]
> Change both blocks, then check that text is still easy to read in light and dark mode.

## Edit the layout

| File | Contents |
| --- | --- |
| `Layout/MainLayout.razor` | Header, sidebar, and footer |
| `Layout/NavMenu.razor` | Links in the sidebar and mobile menu |
| `Pages/HomePage.razor` | Introduction and article cards |
| `Pages/ArticlePage.razor` | Article, outline, and previous and next links |
| `Components/PageHead.razor` | Page title, icon, metadata, and scripts |

The styles for a component are in the file next to it, such as
`Layout/NavMenu.razor.css`. Styles for Markdown content are in `wwwroot/css/app.css`.

## Add a front matter field

Add a property to `Models/FrontMatter.cs`:

```csharp
public string AppliesTo { get; init; } = string.Empty;
```

Show it under the heading in `Pages/ArticlePage.razor`:

```razor
@if (frontMatter.AppliesTo.Length > 0)
{
    <p>Applies to @frontMatter.AppliesTo</p>
}
```

Then set it in an article with `appliesTo: Version 2 and later`. Front matter uses
camel case names, and a field without a matching property fails the build.
