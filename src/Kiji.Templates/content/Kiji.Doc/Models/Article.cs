using Kiji.Markdown;
using System.Text.RegularExpressions;

namespace Kiji.Doc.Models;

public sealed record Article(string Slug, MarkdownContent<FrontMatter> Content)
{
    public string UrlPath => $"docs/{Slug}/";
    public string Section => Content.FrontMatter.Section ?? string.Empty;

    public static Article Create(MarkdownContent<FrontMatter> content)
    {
        if (string.IsNullOrWhiteSpace(content.FrontMatter.Title))
            throw new InvalidOperationException($"{content.Id}: articles require a title.");

        var name = string.Equals(Path.GetFileName(content.Id), "index.md", StringComparison.OrdinalIgnoreCase)
            ? Path.GetFileName(Path.GetDirectoryName(content.Id))!
            : Path.GetFileNameWithoutExtension(content.Id);
        var slug = Regex.Replace(name.ToLowerInvariant(), @"[^a-z0-9-]+", "-").Trim('-');
        if (slug.Length == 0)
            throw new InvalidOperationException(
                $"{content.Id}: name the file, or the directory that contains index.md, with ASCII letters or digits.");

        return new Article(slug, content);
    }
}
