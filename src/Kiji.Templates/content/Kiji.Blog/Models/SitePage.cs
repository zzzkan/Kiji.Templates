using Kiji.Markdown;

namespace Kiji.Blog.Models;

public sealed record SitePage(string Slug, MarkdownContent<PageFrontMatter> Content)
{
    public static SitePage Create(MarkdownContent<PageFrontMatter> content)
    {
        if (string.IsNullOrWhiteSpace(content.FrontMatter.Title))
        {
            throw new InvalidOperationException($"{content.Id}: pages require a title.");
        }

        return new SitePage(ContentSlug.FromPath(content.Id), content);
    }
}
