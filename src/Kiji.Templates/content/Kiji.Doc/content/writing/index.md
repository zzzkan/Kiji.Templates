---
title: Writing documentation
description: Add Markdown articles, arrange the navigation, and use callouts and code blocks.
section: Basics
order: 20
---

## Add an article

Create `content/your-topic/index.md`, or use a single file such as
`content/your-topic.md`. Both publish at `docs/your-topic/`.
Use unique names made of lowercase ASCII letters, digits, and hyphens.

```yaml
---
title: Your topic
description: A short explanation of what readers will learn.
section: Guides
order: 50
---
```

Write your content after the front matter. The title becomes the page's main
heading, so start the body with `##` headings.

### Front matter fields

| Field | Purpose |
| --- | --- |
| `title` | Required page heading and navigation label |
| `description` | Home page summary and search engine description |
| `section` | Navigation group, empty by default |
| `order` | Navigation position, zero by default |

## Arrange the navigation

The sidebar, mobile menu, and home page find articles automatically.
Lower `order` values appear first, and ties sort by the URL slug.

Articles with the same `section` appear together. A section takes the position of
its first article. Articles without a section appear before all sections. The
previous and next links under each article follow the same order.

## Link to other pages

Link between articles with relative links such as
`[Getting started](../getting-started/)`, including the trailing slash. Relative
links keep working when the site is published under a subpath.

Every `##` and `###` heading also has its own link target, such as
`../writing/#add-an-article`. On wide screens, articles with at least two of these
headings show an outline next to the text.

## Add a callout

Start a quote with a callout type to make a note stand out:

```markdown
> [!WARNING]
> This command deletes the output directory.
```

It looks like this:

> [!WARNING]
> This command deletes the output directory.

The types are `NOTE`, `TIP`, `IMPORTANT`, `WARNING`, and `CAUTION`.

## Show code

Add a language to a fenced code block, such as `csharp`, `sh`, or `json`.
Prism loads the matching grammar from its CDN, and each block gets a **Copy** button.

````markdown
```json
{ "retries": 3 }
```
````
