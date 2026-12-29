using Microsoft.Playwright;
using Xunit;

namespace Kiji.Templates.Tests;

public class InteractiveTests(TemplateFixture fixture) : PublishedSiteTest(fixture)
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        ViewportSize = new() { Width = 1280, Height = 800 },
        Locale = "en-US",
        TimezoneId = "America/Los_Angeles",
    };

    [Theory]
    [InlineData(false, "/")]
    [InlineData(true, "/Kiji.Templates/interactive/")]
    public Task PublishedInteractiveWorks(bool subpath, string prefix)
        => VerifySite("interactive", subpath, async (baseUrl, diagnostics) =>
    {
        await Page.GotoAsync(baseUrl);
        await ExpectPageHead("Kiji Interactive", "Familiar Blazor template pages with JavaScript interactions.", $"https://example.com{prefix}");
        await Expect(Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync($"""
            - main:
              - radiogroup "Color theme":
                - radio "Light"
                - radio "Dark"
                - radio "Auto" [checked]
              - link "About":
                - /url: https://github.com/zzzkan/kiji
              - article:
                - heading "Hello, world!" [level=1]
                - heading "How a page becomes interactive" [level=2]
                - heading "Examples" [level=2]
                - heading "Counter" [level=3]:
                  - link "Counter":
                    - /url: {prefix}counter/
                - heading "Weather" [level=3]:
                  - link "Weather":
                    - /url: {prefix}weather/
            """);
        await File.WriteAllTextAsync(Path.Combine(diagnostics, "home.aria.yml"),
            await Page.GetByRole(AriaRole.Main).AriaSnapshotAsync(), TestContext.Current.CancellationToken);
        var navigation = Page.GetByRole(AriaRole.Navigation);
        await Expect(navigation).ToMatchAriaSnapshotAsync($"""
            - navigation "Main navigation":
              - /children: equal
              - link "Home":
                - /url: {prefix}
              - link "Counter":
                - /url: {prefix}counter/
              - link "Weather":
                - /url: {prefix}weather/
            """);
        await File.WriteAllTextAsync(Path.Combine(diagnostics, "navigation.aria.yml"),
            await navigation.AriaSnapshotAsync(), TestContext.Current.CancellationToken);
        await Expect(navigation.GetByRole(AriaRole.Link, new() { Name = "Home", Exact = true }))
            .ToHaveAttributeAsync("aria-current", "page");
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Navigation menu" })).ToBeHiddenAsync();
        // Bootstrap must survive both package exclusions and Kiji's asset pipeline.
        await Expect(Page.Locator(".sidebar")).ToHaveCSSAsync("width", "250px");
        await Expect(Page.Locator(".navbar-toggler-icon")).ToHaveCSSAsync("width", "30px");
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "home-desktop.png"), FullPage = true });
        await navigation.GetByRole(AriaRole.Link, new() { Name = "Counter", Exact = true }).ClickAsync();
        await ExpectPageHead("Counter - Kiji Interactive", "A simple interactive counter.", $"https://example.com{prefix}counter/");
        var increment = Page.GetByRole(AriaRole.Button, new() { Name = "Click me" });
        var reset = Page.GetByRole(AriaRole.Button, new() { Name = "Reset" });
        await Expect(reset).ToBeDisabledAsync();
        await Expect(increment).ToHaveCSSAsync("background-color", "rgb(27, 110, 194)");
        await increment.ClickAsync();
        await increment.ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Current count: 2");
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "counter-desktop.png"), FullPage = true });
        await reset.ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Current count: 0");
        await Expect(reset).ToBeDisabledAsync();

        var weather = navigation.GetByRole(AriaRole.Link, new() { Name = "Weather", Exact = true });
        await weather.ClickAsync();
        await ExpectPageHead("Weather - Kiji Interactive", "Weather forecasts loaded from sample data.", $"https://example.com{prefix}weather/");
        await Expect(Page.GetByRole(AriaRole.Table)).ToMatchAriaSnapshotAsync("""
            - table "Weather forecast":
              - /children: equal
              - caption: Weather forecast
              - rowgroup:
                - row:
                  - /children: equal
                  - columnheader "Date"
                  - columnheader "Temperature"
                  - columnheader "Summary"
              - rowgroup:
                - /children: equal
                - row "Mon, Jan 5 -4°C Freezing"
                - row "Tue, Jan 6 2°C Bracing"
                - row "Wed, Jan 7 7°C Chilly"
                - row "Thu, Jan 8 12°C Cool"
                - row "Fri, Jan 9 18°C Mild"
            """);
        await File.WriteAllTextAsync(Path.Combine(diagnostics, "weather.aria.yml"),
            await Page.GetByRole(AriaRole.Table).AriaSnapshotAsync(), TestContext.Current.CancellationToken);
        await Expect(Page.GetByRole(AriaRole.Status)).ToBeHiddenAsync();
        await Expect(weather).ToHaveAttributeAsync("aria-current", "page");
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "desktop.png"), FullPage = true });
        await Page.GetByText("Fahrenheit", new() { Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Row, new() { Name = "Mon, Jan 5 25°F Freezing" })).ToBeVisibleAsync();

        await Page.SetViewportSizeAsync(390, 844);
        await Page.GotoAsync(baseUrl);
        var toggle = Page.GetByRole(AriaRole.Button, new() { Name = "Navigation menu", IncludeHidden = true });
        await Expect(navigation).ToBeHiddenAsync();
        await Expect(toggle).ToHaveAttributeAsync("aria-expanded", "false");
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "mobile-collapsed.png"), FullPage = true });
        await toggle.ClickAsync();
        await Expect(toggle).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(navigation).ToBeVisibleAsync();
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "mobile.png"), FullPage = true });
        await toggle.ClickAsync();
        await Expect(navigation).ToBeHiddenAsync();

        await Page.SetViewportSizeAsync(641, 844);
        await Expect(navigation).ToBeVisibleAsync();
        await Expect(toggle).ToBeHiddenAsync();
        await Page.SetViewportSizeAsync(640, 844);
        await Expect(navigation).ToBeHiddenAsync();
        await Expect(toggle).ToHaveAttributeAsync("aria-expanded", "false");
        await toggle.FocusAsync();
        await Page.Keyboard.PressAsync("Space");
        await Expect(navigation).ToBeVisibleAsync();
        await navigation.GetByRole(AriaRole.Link, new() { Name = "Counter", Exact = true }).ClickAsync();
        await Expect(navigation).ToBeHiddenAsync();
        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Current count: 0");

        var notices = await Page.APIRequest.GetAsync($"{baseUrl}THIRD-PARTY-NOTICES.txt");
        Assert.True(notices.Ok);
        Assert.Contains("Copyright (c) .NET Foundation and Contributors", await notices.TextAsync());
        Assert.Contains("Copyright (c) 2019-2024 The Bootstrap Authors", await notices.TextAsync());

        await Page.GotoAsync($"{baseUrl}404.html");
        await ExpectPageHead("Not Found - Kiji Interactive", "Sorry, the content you are looking for does not exist.", $"https://example.com{prefix}404.html");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Level = 1 })).ToHaveTextAsync("Not Found");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Go to the home page" })).ToHaveAttributeAsync("href", prefix);

        await using var noJs = await Browser.NewContextAsync(new()
        {
            JavaScriptEnabled = false,
            ViewportSize = new() { Width = 390, Height = 844 },
        });
        var staticPage = await noJs.NewPageAsync();
        await staticPage.GotoAsync(baseUrl);
        await Expect(staticPage.GetByRole(AriaRole.Navigation)).ToBeVisibleAsync();
        await Expect(staticPage.GetByRole(AriaRole.Button, new() { Name = "Navigation menu" })).ToBeHiddenAsync();
        await Expect(staticPage.GetByRole(AriaRole.Radiogroup, new() { Name = "Color theme" })).ToBeHiddenAsync();
    });

    [Fact]
    public Task ColorThemeIsRememberedAndSetBeforeFirstPaint()
        => VerifySite("interactive", false, async (baseUrl, diagnostics) =>
    {
        const string light = "rgb(255, 255, 255)";
        const string dark = "rgb(33, 37, 41)";
        var body = Page.Locator("body");
        // Nothing is painted until the body exists, so record the theme at that moment.
        await Page.AddInitScriptAsync("""
            new MutationObserver((_, observer) => {
                if (document.body) {
                    window.firstTheme = document.documentElement.dataset.bsTheme;
                    observer.disconnect();
                }
            }).observe(document, { childList: true, subtree: true });
            """);

        await Page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });
        await Page.GotoAsync(baseUrl);
        await Expect(body).ToHaveCSSAsync("background-color", dark);
        Assert.Equal("dark", await Page.EvaluateAsync<string>("firstTheme"));
        await Page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "home-dark.png"), FullPage = true });
        await Page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Light });
        await Expect(body).ToHaveCSSAsync("background-color", light);

        await Page.GetByText("Dark", new() { Exact = true }).ClickAsync();
        await Expect(body).ToHaveCSSAsync("background-color", dark);
        await Page.ReloadAsync();
        await Expect(Page.GetByRole(AriaRole.Radio, new() { Name = "Dark" })).ToBeCheckedAsync();
        await Expect(body).ToHaveCSSAsync("background-color", dark);
        Assert.Equal("dark", await Page.EvaluateAsync<string>("firstTheme"));

        await Page.GetByText("Auto", new() { Exact = true }).ClickAsync();
        await Expect(body).ToHaveCSSAsync("background-color", light);
    });

    [Fact]
    public Task WeatherCanBeLoadedAgainAfterAFailure()
        => VerifySite("interactive", false, async (baseUrl, diagnostics) =>
    {
        // VerifySite rejects failed requests on Page, so fail this one on its own page.
        var page = await Context.NewPageAsync();
        await page.RouteAsync("**/weather*.json", route => route.FulfillAsync(new() { Status = 503 }));
        var logged = page.WaitForConsoleMessageAsync(new()
        {
            Predicate = message => message.Text.Contains("Weather request failed: 503", StringComparison.Ordinal),
        });
        await page.GotoAsync($"{baseUrl}weather/");
        await Expect(page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Unable to load the weather forecast.");
        await logged;
        await page.ScreenshotAsync(new() { Path = Path.Combine(diagnostics, "weather-failure.png"), FullPage = true });

        await page.UnrouteAsync("**/weather*.json");
        var retry = page.GetByRole(AriaRole.Button, new() { Name = "Try again" });
        await retry.ClickAsync();
        await Expect(page.GetByRole(AriaRole.Row, new() { Name = "Mon, Jan 5" })).ToBeVisibleAsync();
        await Expect(retry).ToBeHiddenAsync();
    });

    private async Task ExpectPageHead(string title, string description, string canonicalUrl)
    {
        await Expect(Page).ToHaveTitleAsync(title);
        await Expect(Page.Locator("head title")).ToHaveCountAsync(1);
        await Expect(Page.Locator("head meta[charset]")).ToHaveAttributeAsync("charset", "utf-8");
        await Expect(Page.Locator("head meta[name=viewport]")).ToHaveAttributeAsync("content", "width=device-width, initial-scale=1");
        await Expect(Page.Locator("head link[rel=stylesheet]")).ToHaveCountAsync(3);
        await Expect(Page.Locator("head link[rel=icon]")).ToHaveCountAsync(1);
        await Expect(Page.Locator("head meta[name=description]")).ToHaveAttributeAsync("content", description);
        await Expect(Page.Locator("head meta[name=author]")).ToHaveAttributeAsync("content", "zzzkan");
        await Expect(Page.Locator("head meta[property='og:site_name']")).ToHaveAttributeAsync("content", "Kiji Interactive");
        await Expect(Page.Locator("head link[rel=canonical]")).ToHaveAttributeAsync("href", canonicalUrl);
        await Expect(Page.Locator("head meta[property='og:title']")).ToHaveAttributeAsync("content", title);
        await Expect(Page.Locator("head meta[property='og:description']")).ToHaveAttributeAsync("content", description);
        await Expect(Page.Locator("head meta[property='og:url']")).ToHaveAttributeAsync("content", canonicalUrl);
        await Expect(Page.Locator("head meta[property='og:type']")).ToHaveAttributeAsync("content", "website");
    }
}
