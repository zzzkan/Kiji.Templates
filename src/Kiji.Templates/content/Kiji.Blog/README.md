# Kiji.Blog

A Markdown blog with dated posts in `content/posts/` and general pages in
`content/pages/`. It includes tags, an archive by year, RSS, a generated
`sitemap.xml`, inline images, Prism syntax highlighting via CDN, and automatic
light/dark colors.

Create a site:

```sh
dotnet new kiji-blog -o MyBlog --base-url https://example.org/ --site-name "My Blog" --site-description "My personal site." --site-language en --site-author "Your Name"
cd MyBlog
```

| Parameter | Description | Default |
| --- | --- | --- |
| `--base-url` | Public URL, including any deployment subpath. | `https://example.com/` |
| `--site-name` | Site display name. | `Kiji Blog` |
| `--site-description` | Site description. | `A Markdown blog with RSS and light/dark colors.` |
| `--site-language` | Language tag, such as `en` or `ja`. | `en` |
| `--site-author` | Site author. | `zzzkan` |

The template writes these values to `SiteInfo` in `Program.cs`, where you can
change them later.

Run `dotnet watch` to start a local preview at <http://localhost:8080>.
The site rebuilds when you edit files. Press `Ctrl+C` to stop.

## Write a post

Add `content/posts/my-post/index.md` or `content/posts/my-post.md`. Both are
published at `/posts/my-post/`.

```markdown
---
title: My post
description: One sentence about the post.
date: 2026-06-01
tags: [notebook, habits]
---

Write the post here.
```

| Field | Description |
| --- | --- |
| `title` | Required. |
| `date` | Required for posts. Lists and the feed show the newest post first. |
| `description` | Shown in post lists, search results, and the feed. |
| `tags` | Each tag gets a page at `/tags/{tag}/`. A tag cannot contain `/`. Use the same capitalization in every post. |

A page in `content/pages/` has only `title` and `description`. `about.md` is
published at `/about/`. To link a new page from the menu, edit
`Layout/MainLayout.razor`.

The home page shows the 5 newest posts, `/posts/` shows all posts and tags, and
the feed has the 20 newest posts.

## Change how dates look

Dates use the culture that `Program.cs` sets, not the language of your computer, so
every machine publishes the same dates. For example, for Japanese month names:

```csharp
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("ja-JP");
```

The order of day, month, and year is a format such as `dd MMM yyyy`. Change it in
`Components/PostDate.razor`, and in `Pages/Archive.razor` for the archive. For
Japanese, use `yyyy年M月d日` and `M月d日`.

## Keep a draft

Start the file or directory name with `_`, such as `content/posts/_my-post.md` or
`content/posts/_my-post/index.md`. `dotnet watch` shows the draft, and
`dotnet publish` leaves it out. Remove the `_` to publish it. This also works for
pages.

## Add an image

Put the image next to `index.md` and use its file name:

```markdown
![A description of the image](photo.jpg)
```

Publishing creates smaller WebP versions for small screens.

## Publish

To publish, run `dotnet publish -c Release -o dist` and upload the contents of `dist/`
to your static host. The site does not need a .NET server.

To learn more about creating pages and customizing your site, see the
[Kiji documentation](https://kiji-docs.zzzkan.workers.dev/).
