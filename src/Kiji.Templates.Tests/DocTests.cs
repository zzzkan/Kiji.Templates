using Microsoft.Playwright;
using Xunit;

namespace Kiji.Templates.Tests;

public sealed class DocTests(TemplateFixture fixture) : PublishedSiteTest(fixture)
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        ViewportSize = new() { Width = 1440, Height = 1000 },
        ColorScheme = ColorScheme.Light,
    };

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task DocumentationNavigationAndCodeWork(bool subpath) => VerifySite("doc", subpath, async (baseUrl, diagnostics) =>
    {
        var requests = new List<string>();
        Page.Request += (_, request) => requests.Add(request.Url);
        await Page.GotoAsync(baseUrl);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Level = 1 })).ToHaveTextAsync("Kiji Doc");
        await Expect(Page).ToHaveTitleAsync("Kiji Doc");
        var main = Page.GetByRole(AriaRole.Main);
        await Expect(main.GetByRole(AriaRole.Heading, new() { Level = 2 })).ToHaveTextAsync(["Basics", "Your site"]);
        await Expect(main.GetByRole(AriaRole.Listitem).GetByRole(AriaRole.Link)).ToHaveTextAsync(
            ["Getting started", "Writing documentation", "Customizing the site", "Deployment"]);
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "home-desktop.png"), FullPage = true });
        await main.GetByRole(AriaRole.Link, new() { Name = "Read the docs" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(baseUrl + "docs/getting-started/");
        await Expect(Page).ToHaveTitleAsync("Getting started - Kiji Doc");
        var navigation = Page.Locator(".side-nav");
        await Expect(navigation.GetByRole(AriaRole.Link)).ToHaveTextAsync(
            ["Getting started", "Writing documentation", "Customizing the site", "Deployment"]);
        await Expect(navigation.Locator("[aria-current=page]")).ToHaveTextAsync("Getting started");
        await Expect(Page.Locator("h1")).ToHaveTextAsync("Getting started");
        await Expect(Page.Locator("link[rel=canonical]")).ToHaveAttributeAsync("href",
            "https://example.com" + new Uri(baseUrl).AbsolutePath + "docs/getting-started/");
        var code = Page.Locator("pre code.language-csharp");
        await Expect(code.Locator(".token.keyword").First).ToHaveTextAsync("new");
        var keyword = code.Locator(".token.keyword").First;
        var lightColor = await keyword.EvaluateAsync<string>("element => getComputedStyle(element).color");
        var lightBackground = await Page.Locator("body").EvaluateAsync<string>("element => getComputedStyle(element).backgroundColor");
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "article-desktop.png"), FullPage = true });
        await Page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });
        await Expect(keyword).Not.ToHaveCSSAsync("color", lightColor);
        await Expect(Page.Locator("body")).Not.ToHaveCSSAsync("background-color", lightBackground);
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "article-dark.png"), FullPage = true });
        await main.GetByRole(AriaRole.Link, new() { Name = "write documentation" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(baseUrl + "docs/writing/");
        await Expect(Page.Locator("h1")).ToHaveTextAsync("Writing documentation");
        var callout = Page.Locator(".markdown-alert-warning");
        await Expect(callout.Locator(".markdown-alert-title")).ToHaveTextAsync("Warning");
        await Expect(callout).Not.ToContainTextAsync("[!WARNING]");
        await Page.GetByRole(AriaRole.Navigation, new() { Name = "Previous and next articles" })
            .GetByRole(AriaRole.Link, new() { Name = "Next" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(baseUrl + "docs/customizing/");
        await Page.GotoAsync(baseUrl + "404.html");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Back to home" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(baseUrl);
        Assert.DoesNotContain(requests, url => url.Contains("/_framework/", StringComparison.Ordinal)
            || url.EndsWith(".wasm", StringComparison.Ordinal));

        await using var noJs = await Browser.NewContextAsync(new()
        {
            JavaScriptEnabled = false,
            ViewportSize = new() { Width = 390, Height = 844 },
        });
        var mobile = await noJs.NewPageAsync();
        await mobile.GotoAsync(baseUrl);
        await Expect(mobile.Locator(".mobile-nav")).ToBeHiddenAsync();
        var menu = mobile.GetByRole(AriaRole.Checkbox, new() { Name = "Toggle documentation menu" });
        await menu.FocusAsync();
        await mobile.Keyboard.PressAsync("Space");
        await Expect(menu).ToBeCheckedAsync();
        await Expect(mobile.Locator(".mobile-nav")).ToBeVisibleAsync();
        await mobile.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "home-mobile-menu.png"), FullPage = true });
        await mobile.GetByRole(AriaRole.Navigation, new() { Name = "Documentation", Exact = true })
            .GetByRole(AriaRole.Link, new() { Name = "Getting started" }).ClickAsync();
        await Expect(mobile).ToHaveURLAsync(baseUrl + "docs/getting-started/");
        await Expect(mobile.Locator("h1")).ToHaveTextAsync("Getting started");
        await Expect(mobile.Locator(".side-nav")).ToBeHiddenAsync();
        await Expect(mobile.Locator(".outline")).ToBeHiddenAsync();
        Assert.True(await mobile.EvaluateAsync<bool>("document.documentElement.scrollWidth <= innerWidth"));
        await mobile.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "article-mobile.png"), FullPage = true });
        await mobile.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });
        await mobile.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "article-mobile-dark.png"), FullPage = true });
    });

    [Fact]
    public Task OutlineFollowsHeadings() => VerifySite("doc", subpath: false, async (baseUrl, _) =>
    {
        await using var noJs = await Browser.NewContextAsync(new()
        {
            JavaScriptEnabled = false,
            ViewportSize = new() { Width = 1280, Height = 800 },
        });
        foreach (var page in new[] { await noJs.NewPageAsync(), Page })
        {
            await page.GotoAsync(baseUrl + "docs/writing/");
            var links = page.GetByRole(AriaRole.Navigation, new() { Name = "On this page" }).GetByRole(AriaRole.Link);
            var headings = page.GetByRole(AriaRole.Article).Locator("h2, h3");
            await Expect(links).ToHaveTextAsync(await headings.AllTextContentsAsync());
            for (var index = 0; index < await links.CountAsync(); index++)
                await Expect(links.Nth(index)).ToHaveAttributeAsync("href", "#" + await headings.Nth(index).GetAttributeAsync("id"));
            await links.GetByText("Add a callout").ClickAsync();
            await Expect(headings.GetByText("Add a callout")).ToBeInViewportAsync();
        }

        var current = Page.Locator(".outline [aria-current=true]");
        await Expect(current).ToHaveTextAsync("Add a callout");
        await Page.EvaluateAsync("scrollTo(0, 0)");
        await Expect(current).ToHaveTextAsync("Add an article");
    });

    [Fact]
    public Task CodeBlocksCanBeCopied() => VerifySite("doc", subpath: false, async (baseUrl, _) =>
    {
        await Context.GrantPermissionsAsync(["clipboard-read", "clipboard-write"]);
        await Page.GotoAsync(baseUrl + "docs/getting-started/");
        await Page.Locator("pre").First.HoverAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Copy" }).First.ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Copied" })).ToBeVisibleAsync();
        Assert.Equal("dotnet watch", await Page.EvaluateAsync<string>("navigator.clipboard.readText()"));
    });
}
