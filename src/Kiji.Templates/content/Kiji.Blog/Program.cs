using System.Globalization;
using Kiji;
using Kiji.Blog.Layout;
using Kiji.Blog.Models;
using Kiji.Blog.Pages;
using Kiji.Feeds;
using Kiji.Markdown;
using Kiji.Sitemaps;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Dates use this culture on every machine. For example, Japanese is CultureInfo.GetCultureInfo("ja-JP").
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = StaticSite.CreateBuilder(args);
builder.UseSiteInfo(new SiteInfo
{
    BaseUrl = new Uri("__KIJI_BASE_URL__"),
    Name = "__KIJI_SITE_NAME__",
    Description = "__KIJI_DESCRIPTION__",
    Language = "__KIJI_SITE_LANGUAGE__",
    Author = "__KIJI_SITE_AUTHOR__",
});

builder.AddMarkdownContent<PostFrontMatter, BlogPost>(BlogPost.Create,
    options =>
    {
        options.Directory = "content/posts";
        options.FileFilter = IsVisible;
    });
builder.AddMarkdownContent<PageFrontMatter, SitePage>(SitePage.Create,
    options =>
    {
        options.Directory = "content/pages";
        options.FileFilter = IsVisible;
    });

builder.UseNotFoundPage<NotFound>();
builder.UseDefaultLayout<MainLayout>();

builder.AddPageParameters<Post>(services =>
{
    var posts = services.GetRequiredService<ContentCollection<BlogPost>>().NewestFirst().ToArray();
    return posts.Select((post, index) => new
    {
        post.Slug,
        PostContent = post,
        Newer = posts.ElementAtOrDefault(index - 1),
        Older = posts.ElementAtOrDefault(index + 1),
    });
});
builder.AddPageParameters<TagPage>(services => services.GetRequiredService<ContentCollection<BlogPost>>()
    .SelectMany(post => post.Content.FrontMatter.Tags)
    .Distinct(StringComparer.Ordinal)
    .Select(tag => new { Tag = tag }));
builder.AddPageParameters<Page>(services => services.GetRequiredService<ContentCollection<SitePage>>()
    .Select(page => new { page.Slug, PageContent = page }));

builder.AddRssFeed(services => services.GetRequiredService<ContentCollection<BlogPost>>()
    .NewestFirst()
    .Take(20)
    .Select(post => new FeedItem(post.Content.FrontMatter.Title, post.Content.FrontMatter.Description,
        post.Content.FrontMatter.Date, post.RelativePath)));
builder.AddSitemap();

await builder.Build().RunAsync();

bool IsVisible(FileInfo file) => builder.Environment.IsDevelopment() || !ContentSlug.IsDraft(file.FullName);
