namespace Kiji.Fluent.Models;

public sealed record Resource(string Title, string Category, string Description, string Url, string Emoji)
{
    public static IReadOnlyList<Resource> All { get; } =
    [
        new("Create your first site", "Build",
            "Set up a Kiji project and learn how pages, layouts, and content fit together.",
            "https://kiji-docs.zzzkan.workers.dev/docs/getting-started/", "🏗️"),
        new("Fluent UI Blazor components", "Design",
            "Browse the components used on this site, with live examples and code.",
            "https://www.fluentui-blazor.net/", "🎨"),
        new("Publish with GitHub Pages", "Publish",
            "Host a static site from a repository and update it with every push.",
            "https://docs.github.com/en/pages/getting-started-with-github-pages/what-is-github-pages", "🌐"),
        new("Share Razor components", "Build",
            "Move components and styles into a class library that several sites can use.",
            "https://learn.microsoft.com/aspnet/core/blazor/components/class-libraries", "🧩"),
        new("Design for every audience", "Design",
            "Learn the Fluent principles for clear, inclusive, and accessible pages.",
            "https://fluent2.microsoft.design/", "🤝"),
        new("Read the Kiji source", "Publish",
            "See the code that generates this site, report a problem, or suggest a change.",
            "https://github.com/zzzkan/kiji", "📖"),
    ];
}
