namespace Kiji.Doc.Models;

public static class ArticleExtensions
{
    public static IEnumerable<IGrouping<string, Article>> BySection(this IEnumerable<Article> articles) =>
        articles.OrderBy(article => article.Content.FrontMatter.Order)
            .ThenBy(article => article.Slug, StringComparer.Ordinal)
            .GroupBy(article => article.Section)
            .OrderBy(section => section.Key.Length > 0);

    public static IEnumerable<Article> InOrder(this IEnumerable<Article> articles) =>
        articles.BySection().SelectMany(section => section);
}
