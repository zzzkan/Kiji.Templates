# Kiji.Fluent

A corporate website with [Fluent UI Blazor](https://github.com/microsoft/fluentui-blazor). It has a home page, a searchable resource library, responsive light and dark layouts, and a sitemap.

Create a site:

```sh
dotnet new kiji-fluent -o MySite --base-url https://example.org/ --site-name "Your Company"
cd MySite
dotnet watch
```

| Parameter            | Description                                   | Default                                                                            |
| -------------------- | --------------------------------------------- | ---------------------------------------------------------------------------------- |
| `--base-url`         | Public URL, including any deployment subpath. | `https://example.com/`                                                             |
| `--site-name`        | Site display name.                            | `Kiji Fluent`                                                                      |
| `--site-description` | Site description.                             | `A corporate website with Fluent UI components and a searchable resource library.` |
| `--site-language`    | Language tag, such as `en` or `ja`.           | `en`                                                                               |
| `--site-author`      | Site author.                                  | `zzzkan`                                                                           |

You can change these values later in `Program.cs`. The language tag only sets
document metadata, so translate the page text yourself.

## Make it yours

- Replace the sample text in `Pages/Home.razor`.
- Edit resource links and categories in `Models/Resource.cs`. The home page shows
  the first three, and `/resources/` shows them all.
- Change the header, footer, and navigation links in `Layout/MainLayout.razor`.
- Adjust the design in `wwwroot/css/app.css`. Colors use Fluent UI's theme
  tokens, which follow the system's light or dark setting.
- Edit search and filters in `Pages/Resources.razor.js`. The page address keeps the
  current filter, so you can link to `/resources/?category=Design` or
  `/resources/?q=components`.

This is a static site. Use JavaScript for browser interactions, because Blazor's
`@onclick` and `@bind` do not run.

## Publish

Set your public `BaseUrl` in `Program.cs`, including any subpath such as
`https://example.org/my-site/`, then run:

```sh
dotnet publish -c Release -o dist
```

Upload the contents of `dist/` to your static host. The site does not need a
.NET server.

See the [Kiji documentation](https://kiji-docs.zzzkan.workers.dev/) and
[Fluent UI Blazor components](https://www.fluentui-blazor.net/) for more ideas.
