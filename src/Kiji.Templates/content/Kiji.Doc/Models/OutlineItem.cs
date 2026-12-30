using System.Net;
using System.Text.RegularExpressions;

namespace Kiji.Doc.Models;

public sealed partial record OutlineItem(string Id, string Title, int Level)
{
    public static IReadOnlyList<OutlineItem> Parse(string html) =>
        [.. Heading().Matches(html).Select(match => new OutlineItem(
            WebUtility.HtmlDecode(match.Groups["id"].Value),
            WebUtility.HtmlDecode(Tag().Replace(match.Groups["title"].Value, string.Empty)),
            int.Parse(match.Groups["level"].ValueSpan)))];

    [GeneratedRegex("""<h(?<level>[23]) id="(?<id>[^"]+)"[^>]*>(?<title>.*?)</h\k<level>>""", RegexOptions.Singleline)]
    private static partial Regex Heading();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tag();
}
