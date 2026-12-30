using Kiji.Markdown;

namespace Kiji.Blog.Models;

public sealed record BlogPost(string Slug, MarkdownContent<PostFrontMatter> Content)
{
    public string RelativePath => $"posts/{Uri.EscapeDataString(Slug)}/";

    public static BlogPost Create(MarkdownContent<PostFrontMatter> content)
    {
        if (string.IsNullOrWhiteSpace(content.FrontMatter.Title) || content.FrontMatter.Date == default)
        {
            throw new InvalidOperationException($"{content.Id}: posts require a title and date.");
        }

        if (content.FrontMatter.Tags is not { } tags || tags.Any(tag => string.IsNullOrWhiteSpace(tag) || tag.Contains('/')))
        {
            throw new InvalidOperationException($"{content.Id}: tags must be a list of names without '/', such as [notebook, habits].");
        }

        return new BlogPost(ContentSlug.FromPath(content.Id), content);
    }
}
