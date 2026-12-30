namespace Kiji.Blog.Models;

public static class BlogPostExtensions
{
    public static IEnumerable<BlogPost> NewestFirst(this IEnumerable<BlogPost> posts) => posts
        .OrderByDescending(post => post.Content.FrontMatter.Date)
        .ThenBy(post => post.Slug, StringComparer.Ordinal);
}
