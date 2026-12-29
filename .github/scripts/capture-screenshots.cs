#:package Microsoft.Playwright@1.64.1
// Playwright serializes messages through reflection, which file-based apps turn off by default.
#:property PublishAot=false

// Captures images/ from demos built with -BaseUrl https://zzzkan.github.io/Kiji.Templates:
//   dotnet run .github/scripts/capture-screenshots.cs -- dist images
using Microsoft.Playwright;

const string baseUrl = "https://zzzkan.github.io/Kiji.Templates/";
var pages = new Dictionary<string, string[]>
{
    ["kiji-minimal"] = [""],
    ["kiji-blog"] = ["", "posts/", "tags/notebook/", "posts/keeping-a-notebook/", "about/", "policy/", "404.html"],
    ["kiji-doc"] = ["", "docs/getting-started/", "docs/writing/", "docs/customizing/", "docs/deployment/", "404.html"],
    ["kiji-interactive"] = ["", "counter/", "weather/", "404.html"],
    ["kiji-fluent"] = ["", "resources/", "404.html"],
};

if (args is not [var demos, var images])
{
    Console.Error.WriteLine("Usage: dotnet run capture-screenshots.cs -- <demos directory> <images directory>");
    return 1;
}

var failed = false;
using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync();
await Task.WhenAll(pages.Select(async pair =>
{
    var (template, paths) = pair;
    // The README image shows the first screen of the home page.
    await Capture($"{template}/", $"{template}.png", 1280, ColorScheme.Light, fullPage: false);
    foreach (var path in paths)
    {
        var name = path is "" ? "home" : path.Replace(".html", "").TrimEnd('/').Replace('/', '-');
        await Capture($"{template}/{path}", $"{template}/{name}.webp", 1280, ColorScheme.Light);
        await Capture($"{template}/{path}", $"{template}/{name}-dark.webp", 1280, ColorScheme.Dark);
        await Capture($"{template}/{path}", $"{template}/{name}-mobile.webp", 390, ColorScheme.Light);
    }
}));
return failed ? 1 : 0;

async Task Capture(string path, string image, int width, ColorScheme scheme, bool fullPage = true)
{
    var webp = image.EndsWith(".webp");
    var page = await browser.NewPageAsync(new()
    {
        ColorScheme = scheme,
        DeviceScaleFactor = 2,
        Locale = "en-US",
        ViewportSize = new() { Width = width, Height = 800 },
    });
    page.Response += (_, response) => Check(response.Ok, $"{response.Status} {response.Url}");
    page.RequestFailed += (_, request) => Check(false, $"{request.Failure} {request.Url}");
    await page.RouteAsync($"{baseUrl}**", route =>
    {
        var file = Path.Combine(demos, Uri.UnescapeDataString(route.Request.Url.Split('?', '#')[0][baseUrl.Length..]));
        if (file.EndsWith('/'))
            file += "index.html";
        return route.FulfillAsync(File.Exists(file) ? new() { Path = file } : new() { Status = 404 });
    });
    await page.GotoAsync(baseUrl + path, new() { WaitUntil = WaitUntilState.NetworkIdle });
    await page.ScreenshotAsync(new()
    {
        Path = Path.Combine(images, image),
        FullPage = fullPage,
        Type = webp ? ScreenshotType.Webp : ScreenshotType.Png,
        Quality = webp ? 80 : null,
        // Headless Chromium hides scrollbars but leaves an empty strip where a page reserves space for one.
        Style = ":root { scrollbar-gutter: auto }",
    });
    await page.CloseAsync();
    Console.WriteLine(image);
}

void Check(bool passed, string message)
{
    if (passed)
        return;
    failed = true;
    Console.Error.WriteLine(message);
}
